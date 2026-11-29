using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class AceAntiCheatInputLayer : InputLayer
{
	public override EInputLayer GetLayerType()
	{
		return EInputLayer.AceAntiCheat;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		AceAntiCheatController.Instance.HandlePress(action, time);
		return null;
	}
}
