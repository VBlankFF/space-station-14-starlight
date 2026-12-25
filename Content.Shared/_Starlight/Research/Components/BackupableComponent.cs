using Robust.Shared.GameStates;

namespace Content.Shared._Starlight.Research.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BackupableComponent : Component
{
    /// <summary>
    /// A randomly generated encryption key that backups are "encrypted" with.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public long EncryptionKey;
}
