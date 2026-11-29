using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class OverShoulderInputLayer : InputLayer
{
	protected CharacterInputComponent? InputComp;

	public void Init(Entity entity)
	{
		InputComp = entity.GetComponent<CharacterInputComponent>();
	}

	public override void Clear()
	{
		InputComp = null;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.OverShoulder;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if ((byte)action == 5)
		{
			InputComp?.TrySwitchOverShoulderSprintMode();
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if ((byte)action == 5)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if ((byte)action == 5)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}
}
