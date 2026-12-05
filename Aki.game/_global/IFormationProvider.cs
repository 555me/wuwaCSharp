public interface IFormationProvider
{
	Vector? GetRoleSkinOffset(int skinId);

	int ResolveSafePlayerId(int? slotPlayerId);

	bool IsCurrentDungeonDangoAbyss();

	bool IsDangoInMatch();

	bool ResolveSpecialTrialDeadState(int roleId);
}
