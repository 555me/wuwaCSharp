using AkiClient.Game.Aki.Data.Fight.Enum;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IFollower
{
	void Possessed();

	void UnPossessed();

	bool SetEnable(bool enable, BPEEnableFollowShooter enableType, string reason);

	bool GetEnable();
}
