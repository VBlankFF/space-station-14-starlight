using Content.Shared.Research.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Starlight.Research.Components;
/// <summary>
/// A component that makes
/// </summary>

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class TechnologyBackupComponent : Component
{
    /// <summary>
    /// The ids of all the technologies which have been unlocked.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public List<ProtoId<TechnologyPrototype>> UnlockedTechnologies = [];

    /// <summary>
    /// The key a BackupDecryptionComponent needs to decrypt this backup.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public long DecryptionKey;

    /// <summary>
    /// Is the backup encrypted? An empty, unencrypted backup is considered to not be used yet. Encrypted backups
    /// must be decrypted before the technologies can be used.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public bool Encrypted = false;

    /// <summary>
    /// Should the entity be destroyed after copying? If not, the technology list is emptied.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public bool DestroyAfterCopy = true;
    /// <summary>
    /// The amount of time it takes to make a backup.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public TimeSpan Delay = TimeSpan.FromSeconds(5);
}
