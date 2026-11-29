using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class JumpOffRailConfig
{
	public readonly CommonConfig CommonConfig = new CommonConfig();

	public int SkillId = 100010016;

	public float SideOffsetAbs = 300f;

	public readonly ParabolaMoveConfig ParabolaMoveConfig = new ParabolaMoveConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig_JumpOffRail data)
	{
		CommonConfig.UpdateFromUeData(data.CommonConfig);
		SkillId = data.SkillId;
		SideOffsetAbs = data.SideOffsetAbs;
		ParabolaMoveConfig.UpdateFromUeData(data.ParabolaMove);
	}

	public void DeepCopy(JumpOffRailConfig other)
	{
		CommonConfig.DeepCopy(other.CommonConfig);
		SkillId = other.SkillId;
		SideOffsetAbs = other.SideOffsetAbs;
		ParabolaMoveConfig.DeepCopy(other.ParabolaMoveConfig);
	}
}
