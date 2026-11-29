namespace Aki.Game.NewWorld.Character.Role.Mecha.Stunt;

public sealed class MechStuntSession(long token, int skillId, MechStuntConfig config)
{
	public long Token { get; } = token;

	public int SkillId { get; } = skillId;

	public MechStuntConfig Config { get; } = config;

	public EMechStuntSessionState State { get; private set; }

	public void Activate()
	{
		State = EMechStuntSessionState.Active;
	}

	public void Close()
	{
		State = EMechStuntSessionState.Closed;
	}
}
