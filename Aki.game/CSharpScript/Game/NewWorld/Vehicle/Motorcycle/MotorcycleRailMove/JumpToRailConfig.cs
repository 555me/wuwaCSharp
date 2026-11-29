using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class JumpToRailConfig
{
	public readonly CommonConfig CommonConfig = new CommonConfig();

	public int SkillId = 100010012;

	public readonly EnterRailCondition EnterRailCondition = new EnterRailCondition();

	public readonly ParabolaMoveConfig ParabolaMoveConfig = new ParabolaMoveConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig_JumpToRail data)
	{
		CommonConfig.UpdateFromUeData(data.CommonConfig);
		SkillId = data.SkillId;
		EnterRailCondition.UpdateFromUeData(data.EnterCondition);
		ParabolaMoveConfig.UpdateFromUeData(data.ParabolaMove);
	}

	public void DeepCopy(JumpToRailConfig other)
	{
		CommonConfig.DeepCopy(other.CommonConfig);
		SkillId = other.SkillId;
		EnterRailCondition.DeepCopy(other.EnterRailCondition);
		ParabolaMoveConfig.DeepCopy(other.ParabolaMoveConfig);
	}
}
