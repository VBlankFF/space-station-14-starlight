using System.Linq;
using Content.Shared._Starlight.Research.Components;
using Content.Shared.DoAfter;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Research.Components;
using Robust.Shared.Random;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.Research.Systems;

public abstract partial class SharedTechnologyBackupSystem : EntitySystem
{
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BackupableComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<BackupableComponent, ComponentInit>(OnBackupableInit);
        SubscribeLocalEvent<BackupableComponent, TechnologyBackupDoAfterEvent>(OnDoAfter);
    }

    private void OnInteractUsing(EntityUid uid, BackupableComponent comp, InteractUsingEvent args)
    {
        if (args.Handled) return;

        // This must be a backup being used on some database
        if (!TryComp<TechnologyBackupComponent>(args.Used, out var backupComponent) || !TryComp<TechnologyDatabaseComponent>(args.Target, out var database))
            return;

        args.Handled = true;

        // Can load a backup onto the same server without decrypting first so the server doesn't have to be destroyed
        // to restore research after a ninja takes it
        if (backupComponent.DecryptionKey == comp.EncryptionKey)
        {
            // Only actually load it if it does anything, as it was probably an accident otherwise
            if (backupComponent.UnlockedTechnologies.Union(database.UnlockedTechnologies).Count()
                > Math.Max(backupComponent.UnlockedTechnologies.Count, database.UnlockedTechnologies.Count))
            {
                LoadBackup(backupComponent, database, args);
            }
            else
            {
                _popup.PopupClient(Loc.GetString("technology-backup-load-pointless"), args.User, args.User);
            }
            return;
        }

        // Need to decrypt the disk (with the decrypter the original server dropped) before using it
        if (backupComponent.Encrypted)
        {
            _popup.PopupClient(Loc.GetString("technology-backup-load-fail-encrypted"), args.User, args.User);
            return;
        }

        // Backup is decrypted and has technology, load it
        if (backupComponent.UnlockedTechnologies.Count > 0)
        {
            LoadBackup(backupComponent, database, args);
            return;
        }

        // You can't back up nothing.
        if (database.UnlockedTechnologies.Count == 0)
        {
            _popup.PopupClient(Loc.GetString("technology-backup-fail-no-technologies"), args.User, args.User);
            return;
        }

        // This backup hasn't been written to yet, start writing to it
        _popup.PopupEntity(Loc.GetString("technology-backup-start"), args.Target);

        var doAfterArgs = new DoAfterArgs(EntityManager, args.User, backupComponent.Delay,
            new TechnologyBackupDoAfterEvent(), target: args.Target, used: args.Used, eventTarget: args.Target)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            MovementThreshold = 0.5f,
        };

        _doAfter.TryStartDoAfter(doAfterArgs);

    }

    private void OnDoAfter(EntityUid uid, BackupableComponent component, DoAfterEvent args)
    {
        if (!TryComp<TechnologyBackupComponent>(args.Used, out var backupComponent) || !TryComp<TechnologyDatabaseComponent>(args.Target, out var database))
            return;
        if (backupComponent.Encrypted)
        {
            _popup.PopupClient(Loc.GetString("technology-backup-load-fail-encrypted"), args.User, args.User);
            return;
        }

        // The ninja beat you to it, awkward...
        if (database.UnlockedTechnologies.Count == 0)
        {
            _popup.PopupClient(Loc.GetString("technology-backup-fail-no-technologies"), args.User, args.User);
            return;
        }
        backupComponent.DecryptionKey = component.EncryptionKey;
        backupComponent.Encrypted = true;
        backupComponent.UnlockedTechnologies = database.UnlockedTechnologies;
        _popup.PopupClient(Loc.GetString("technology-backup-success"), args.User, args.User);
    }

    private void LoadBackup(TechnologyBackupComponent backupComponent, TechnologyDatabaseComponent database, InteractUsingEvent args)
    {
        _popup.PopupClient(Loc.GetString("technology-backup-load"), args.User, args.User);
        var doAfterArgs = new DoAfterArgs(EntityManager, args.User, backupComponent.Delay,
            new TechnologyBackupLoadEvent(), target: args.Target, used: args.Used, eventTarget: args.Target)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            MovementThreshold = 0.5f,
        };
        _doAfter.TryStartDoAfter(doAfterArgs);
        if (backupComponent.DestroyAfterCopy)
        {
            QueueDel(args.Used);
        }
    }

    private void OnBackupableInit(EntityUid uid, BackupableComponent component, ComponentInit args) => component.EncryptionKey = new RobustRandom().NextLong();
}
[Serializable, NetSerializable]
public sealed partial class TechnologyBackupDoAfterEvent : SimpleDoAfterEvent
{
}
[Serializable, NetSerializable]
public sealed partial class TechnologyBackupLoadEvent : SimpleDoAfterEvent
{

}
