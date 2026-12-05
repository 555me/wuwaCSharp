using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class PotatoInputLayer : InputLayer
{
	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Potato;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (5 == (byte)action)
		{
			ExecSkillDodge();
		}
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

	private void ExecSkillDodge()
	{
		KscSubControllerBase curSubController = KuroSimpleCombatController.Instance.CurSubController;
		if (curSubController != null && curSubController is PotatoSubController)
		{
			((PotatoSubController)curSubController).ExecSkillDodge();
		}
	}
}
