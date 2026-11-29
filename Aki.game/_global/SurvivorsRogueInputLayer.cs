using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class SurvivorsRogueInputLayer : InputLayer
{
	public override EInputLayer GetLayerType()
	{
		return EInputLayer.SurvivorsRogue;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		switch (action)
		{
		case 3:
		case 5:
			return null;
		case 6:
			ExecSkillAction();
			return InputLayer.GetSwallowCommand();
		default:
			return InputLayer.GetSwallowCommand();
		}
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		return InputLayer.GetSwallowCommand();
	}

	private void ExecSkillAction()
	{
		KscSubControllerBase curSubController = KuroSimpleCombatController.Instance.CurSubController;
		if (curSubController != null)
		{
			((SurvivorsRogueSubController)curSubController).ExecSkillAction();
		}
	}
}
