using System.Runtime.InteropServices;

namespace CSharpScript.Game.Module.Audio;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public readonly struct EStateInBattle
{
	public const string StateGroupName = "music_group";

	public const string InBattle = "battle";

	public const string NotInBattle = "field";
}
