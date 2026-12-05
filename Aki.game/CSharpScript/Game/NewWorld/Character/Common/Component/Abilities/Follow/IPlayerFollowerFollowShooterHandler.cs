using AkiClient.Game.Aki.Data.Fight.Enum;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IPlayerFollowerFollowShooterHandler : IPlayerFollowerHandler
{
	bool SetFollowShooterEnable(bool enable, BPEEnableFollowShooter enableType, string reason);

	EntityHandle? GetFollowShooter();

	bool IsFollowShooterEnable();

	void AddFollowShooterCustomEntityId(string customKey, int entityId);

	int? GetFollowShooterCustomEntityId(string customKey);

	bool RemoveFollowShooterCustomEntityId(string customKey);
}
