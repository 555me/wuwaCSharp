namespace CSharpScript.Game.Input.InputActionLogic;

public class JumpInputActionLogic : InputActionLogicBase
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
