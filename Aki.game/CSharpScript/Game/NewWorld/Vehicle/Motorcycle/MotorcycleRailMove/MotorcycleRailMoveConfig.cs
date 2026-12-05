using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleRailMoveConfig : IClear
{
	public readonly BasicRailMoveConfig BasicRailMoveConfig = new BasicRailMoveConfig();

	public readonly DirectlyEnterRailConfig DirectlyEnterRailConfig = new DirectlyEnterRailConfig();

	public readonly AccelerateAlongRailConfig AccelerateAlongRailConfig = new AccelerateAlongRailConfig();

	public readonly JumpToRailConfig JumpToRailConfig = new JumpToRailConfig();

	public readonly SwitchRailConfig SwitchRailConfig = new SwitchRailConfig();

	public readonly JumpOffRailConfig JumpOffRailConfig = new JumpOffRailConfig();

	public readonly JumpAlongRailConfig JumpAlongRailConfig = new JumpAlongRailConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig data)
	{
		if (data.EnableBasicConfig)
		{
			BasicRailMoveConfig.UpdateFromUeData(data.BasicConfig);
		}
		if (data.EnableDirectlyEnterRailConfig)
		{
			DirectlyEnterRailConfig.UpdateFromUeData(data.DirectlyEnterRailConfig);
		}
		if (data.EnableAccelerateAlongRailConfig)
		{
			AccelerateAlongRailConfig.UpdateFromUeData(data.AccelerateAlongRailConfig);
		}
		if (data.EnableJumpToRailConfig)
		{
			JumpToRailConfig.UpdateFromUeData(data.JumpToRailConfig);
		}
		if (data.EnableSwitchRailConfig)
		{
			SwitchRailConfig.UpdateFromUeData(data.SwitchRailConfig);
		}
		if (data.EnableJumpOffRailConfig)
		{
			JumpOffRailConfig.UpdateFromUeData(data.JumpOffRailConfig);
		}
		if (data.EnableJumpAlongRailConfig)
		{
			JumpAlongRailConfig.UpdateFromUeData(data.JumpAlongRailConfig);
		}
	}

	public void DeepCopy(MotorcycleRailMoveConfig other)
	{
		BasicRailMoveConfig.DeepCopy(other.BasicRailMoveConfig);
		DirectlyEnterRailConfig.DeepCopy(other.DirectlyEnterRailConfig);
		AccelerateAlongRailConfig.DeepCopy(other.AccelerateAlongRailConfig);
		JumpToRailConfig.DeepCopy(other.JumpToRailConfig);
		SwitchRailConfig.DeepCopy(other.SwitchRailConfig);
		JumpOffRailConfig.DeepCopy(other.JumpOffRailConfig);
		JumpAlongRailConfig.DeepCopy(other.JumpAlongRailConfig);
	}

	public bool ClearObject()
	{
		return true;
	}
}
