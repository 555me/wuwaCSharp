using System.Runtime.InteropServices;

namespace CSharpScript.Game.Module.Audio;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public readonly struct EStatePlayerState
{
	public const string StateGroupName = "battle_music_state";

	public const string NotContactEnemy = "none";

	public const string InBattleNotDamageEnemy = "battle_in";

	public const string InBattleDamagedEnemy = "battle_strong";
}
