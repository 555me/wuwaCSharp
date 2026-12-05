namespace CSharpScript.Game.Input.InputActionLogic;

public class DodgeInputActionLogic : InputActionLogicBase
{
	public override bool IsAllowReleaseInput(EInputDataType inputDataType)
	{
		if (inputDataType == EInputDataType.NormalWorldMotor)
		{
			return false;
		}
		return true;
	}
}
