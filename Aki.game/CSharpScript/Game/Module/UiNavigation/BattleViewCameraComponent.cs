using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class BattleViewCameraComponent : HotKeyComponent
{
	private bool IsMainKeyPress;

	public BattleViewCameraComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		InputDistributeController.Instance.BindAction("组合主键", OnInputCombineButton);
	}

	protected override void OnClear()
	{
		InputDistributeController.Instance.UnBindAction("组合主键", OnInputCombineButton);
	}

	private void OnInputCombineButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		IsMainKeyPress = actionType == InputDistributeDefine.EActionType.Press;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IsMainKeyPress);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IsMainKeyPress);
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}
}
