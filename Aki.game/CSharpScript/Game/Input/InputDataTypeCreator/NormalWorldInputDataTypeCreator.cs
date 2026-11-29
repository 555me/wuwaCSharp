using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;

namespace CSharpScript.Game.Input.InputDataTypeCreator;

public class NormalWorldInputDataTypeCreator : InputDataTypeCreator
{
	public override EInputDataType GetInputDataType()
	{
		if (MechaFunctionUtils.CurrentIsOnMecha())
		{
			return MechaFunctionUtils.GetCurrentMechaInputDataType();
		}
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData != null && motorcycleData.LastDriving)
		{
			return EInputDataType.NormalWorldMotor;
		}
		return EInputDataType.NormalWorld;
	}
}
