using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Input.InputDataTypeCreator;

public class NormalWorldInputDataTypeCreator : InputDataTypeCreator
{
	public override EInputDataType GetInputDataType()
	{
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData != null && motorcycleData.LastDriving)
		{
			return EInputDataType.NormalWorldMotor;
		}
		return EInputDataType.NormalWorld;
	}
}
