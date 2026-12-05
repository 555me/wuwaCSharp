using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class SwallowInputLayer : InputLayer
{
	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Swallow;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		return InputLayer.GetSwallowCommand();
	}
}
