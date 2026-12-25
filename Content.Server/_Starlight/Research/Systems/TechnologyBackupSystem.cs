using System.Collections.Immutable;
using System.Linq;
using Content.Server.Research.Systems;
using Content.Shared._Starlight.Research.Components;
using Content.Shared._Starlight.Research.Systems;
using Content.Shared.Popups;
using Content.Shared.Research.Components;
using Content.Shared.Research.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Server._Starlight.Research.Systems;

public sealed partial class TechnologyBackupSystem : SharedTechnologyBackupSystem
{
    [Dependency] private ResearchSystem _researchSystem = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BackupableComponent,TechnologyBackupLoadEvent>(OnLoadBackup);
    }
    // Add every research on the backup that the server doesn't have to the server
    // TODO: This raises SO many more events than necessary
    private void OnLoadBackup(EntityUid uid, BackupableComponent component, TechnologyBackupLoadEvent args)
    {
        if (!TryComp<TechnologyBackupComponent>(args.Used, out var backupComponent) || !TryComp<TechnologyDatabaseComponent>(args.Target, out var database))
            return;
        // Wrapping so it doesn't complain about not having execute permissions when running Contains
        IReadOnlyList<ProtoId<TechnologyPrototype>> techs = database.UnlockedTechnologies;
        foreach (var protoId in backupComponent.UnlockedTechnologies.FindAll(id => !techs.Contains(id)))
        {
            _researchSystem.AddTechnology(uid, protoId, database);
        }
        DirtyEntity(uid);
    }

}
