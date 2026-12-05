using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class JumpAlongRailConfig
{
	public readonly CommonConfig CommonConfig = new CommonConfig();

	public int SkillId = 100010016;

	public readonly ParabolaMoveConfig ParabolaMoveConfig = new ParabolaMoveConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig_JumpAlongRail data)
	{
		CommonConfig.UpdateFromUeData(data.CommonConfig);
		SkillId = data.SkillId;
		ParabolaMoveConfig.UpdateFromUeData(data.ParabolaMove);
	}

	public void DeepCopy(JumpAlongRailConfig other)
	{
		CommonConfig.DeepCopy(other.CommonConfig);
		SkillId = other.SkillId;
		ParabolaMoveConfig.DeepCopy(other.ParabolaMoveConfig);
	}
}
