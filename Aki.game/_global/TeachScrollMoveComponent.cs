using System;
using Aki.Config;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;

public class TeachScrollMoveComponent : HotKeyComponent
{
	private const double THRESHOLD = 0.1;

	private float TempValue;

	private bool IsMainKeyPress;

	private TsUiNavigationBehaviorListener? Listener;

	public TeachScrollMoveComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		InputDistributeController.Instance.BindAction("组合主键", OnInputCombineButton);
	}

	protected override void OnClear()
	{
		InputDistributeController.Instance.UnBindAction("组合主键", OnInputCombineButton);
	}

	private void OnInputCombineButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		IsMainKeyPress = actionType == InputDistributeDefine.EActionType.Press;
		RefreshActiveState();
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (value == 0f || Listener == null)
		{
			return;
		}
		if ((double)Math.Abs(value) <= 0.1)
		{
			if (TempValue != 0f)
			{
				TempValue = 0f;
				UiNavigationNewController.Instance.ScrollBarChangeScheduleByListener(Listener, 0f);
			}
		}
		else
		{
			TempValue = value;
			UiNavigationNewController.Instance.ScrollBarChangeScheduleByListener(Listener, value);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			Listener = viewHandle.GetActiveListenerByTag(bindButtonTag);
			RefreshActiveState();
		}
	}

	protected void RefreshActiveState()
	{
		if (!IsMainKeyPress || !CheckInTeachDungeon() || Listener == null || !Listener.IsListenerActive())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	private bool CheckInTeachDungeon()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId == 0)
		{
			return false;
		}
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		return value.InstSubType == 7;
	}
}
