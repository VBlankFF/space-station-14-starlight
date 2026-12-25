using Robust.Shared.GameStates;

namespace Content.Shared._Starlight.Research.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BackupDecryptorComponent : Component
{
    /// <summary>
    /// This can decrypt a TechnologyBackupComponent with the matching key.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public long DecryptionKey;
    /// <summary>
    /// If true, this can decrypt a TechnologyBackupComponent regardless of key.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public bool GlobalDecryptor = false;
    /// <summary>
    /// If true, this entity is destroyed after successfully decrypting a TechnologyBackupComponent.
    /// </summary>
    [AutoNetworkedField]
    [DataField]
    public bool DestroyedOnDecrypt = true;
}
