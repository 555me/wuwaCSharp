using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Gameplay.RollBlock;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.View;

public class RollBlockView : UiViewBase
{
	private float ForwardInputValue;

	private float RightInputValue;

	private LevelSequencePlayer? SequencePlayer;

	private UUIItem? PnlAll;

	private UUIItem? PnlTips;

	private UUIItem? BtnReset;

	private bool IsAddedEventListener;

	private TimerHandle? ResetButtonCDTimerHandle;

	public RollBlockView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnSwitchButtonClick));
		num++;
		span2[num] = (6, new Action(OnResetButtonClick));
		num++;
		span2[num] = (7, new Action(OnBackButtonClick));
		num++;
		span2[num] = (12, new Action(OnTipButtonClick));
		num++;
		span2[num] = (16, new Action(OnHelpButtonClick));
		BtnBindInfo = list2;
	}

	protected void AddEventListener()
	{
		if (!IsAddedEventListener)
		{
			IsAddedEventListener = true;
			AddInputEvent();
			BindButtonEvent();
			EventSystem.Instance.Add(EEventName.ShowRollBlockTips, (Action)ShowRollBlockTips);
			if (!EventSystem.Instance.Has(EEventName.OnRollBlockReseting, (Delegate)new Action<ERollBlockResetPhase>(OnRollBlockReseting)))
			{
				EventSystem.Instance.Add(EEventName.OnRollBlockReseting, (Delegate)new Action<ERollBlockResetPhase>(OnRollBlockReseting));
			}
		}
	}

	protected void RemoveEventListener(bool removeByReset = false)
	{
		IsAddedEventListener = false;
		RemoveInputEvent();
		RemoveButtonEvent();
		if (EventSystem.Instance.Has(EEventName.ShowRollBlockTips, ShowRollBlockTips))
		{
			EventSystem.Instance.Remove(EEventName.ShowRollBlockTips, (Action)ShowRollBlockTips);
		}
		if (!removeByReset)
		{
			EventSystem.Instance.Remove(EEventName.OnRollBlockReseting, (Delegate)new Action<ERollBlockResetPhase>(OnRollBlockReseting));
		}
	}

	protected override void OnRemoveEventListener()
	{
		RemoveEventListener();
	}

	private void AddInputEvent()
	{
		InputDistributeController.Instance.BindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.BindAxis("NavigationLeftRight", OnAxis);
		InputDistributeController.Instance.BindAction("UI方向上", OnInput);
		InputDistributeController.Instance.BindAction("UI方向下", OnInput);
		InputDistributeController.Instance.BindAction("UI方向左", OnInput);
		InputDistributeController.Instance.BindAction("UI方向右", OnInput);
	}

	private void RemoveInputEvent()
	{
		InputDistributeController.Instance.UnBindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.UnBindAxis("NavigationLeftRight", OnAxis);
		InputDistributeController.Instance.UnBindAction("UI方向上", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向下", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向左", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向右", OnInput);
	}

	private void BindButtonEvent()
	{
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向左移动", InputDistributeDefine.EActionType.Press);
			}));
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			button2.OnPointUpCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向左移动", InputDistributeDefine.EActionType.Release);
			}));
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			button3.OnPointDownCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向右移动", InputDistributeDefine.EActionType.Press);
			}));
		}
		UUIButtonComponent? button4 = GetButton(2);
		if (button4 != null)
		{
			button4.OnPointUpCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向右移动", InputDistributeDefine.EActionType.Release);
			}));
		}
		UUIButtonComponent? button5 = GetButton(3);
		if (button5 != null)
		{
			button5.OnPointDownCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向前移动", InputDistributeDefine.EActionType.Press);
			}));
		}
		UUIButtonComponent? button6 = GetButton(3);
		if (button6 != null)
		{
			button6.OnPointUpCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向前移动", InputDistributeDefine.EActionType.Release);
			}));
		}
		UUIButtonComponent? button7 = GetButton(4);
		if (button7 != null)
		{
			button7.OnPointDownCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向后移动", InputDistributeDefine.EActionType.Press);
			}));
		}
		UUIButtonComponent? button8 = GetButton(4);
		if (button8 != null)
		{
			button8.OnPointUpCallBack.Bind((Action)(() =>
			{
				RollBlockController.Instance.OnClickMoveInput("向后移动", InputDistributeDefine.EActionType.Release);
			}));
		}
	}

	private void RemoveButtonEvent()
	{
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button4 = GetButton(2);
		if (button4 != null)
		{
			((FScriptDelegate)button4.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button5 = GetButton(3);
		if (button5 != null)
		{
			((FScriptDelegate)button5.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button6 = GetButton(3);
		if (button6 != null)
		{
			((FScriptDelegate)button6.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button7 = GetButton(4);
		if (button7 != null)
		{
			((FScriptDelegate)button7.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button8 = GetButton(4);
		if (button8 != null)
		{
			((FScriptDelegate)button8.OnPointUpCallBack).Unbind();
		}
	}

	private bool CanInput()
	{
		HashSet<EUiViewName> notAllowFightInputViewNameSet = InputDistributeModel.Instance.GetNotAllowFightInputViewNameSet();
		EUiViewName[] array = new EUiViewName[notAllowFightInputViewNameSet.Count];
		notAllowFightInputViewNameSet.CopyTo(array);
		if (array.Length == 0)
		{
			return false;
		}
		if (array[^1] != ViewInfo.Name)
		{
			return false;
		}
		return true;
	}

	private void OnAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		if (!CanInput())
		{
			return;
		}
		if (axisName == "NavigationTopDown" && Math.Abs(ForwardInputValue - value) > 1E-08f)
		{
			if (value > 0.5f && ForwardInputValue <= 0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput("向后移动", InputDistributeDefine.EActionType.Release);
				RollBlockController.Instance.OnClickMoveInput("向前移动", InputDistributeDefine.EActionType.Press);
			}
			else if (value < -0.5f && ForwardInputValue >= -0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput("向前移动", InputDistributeDefine.EActionType.Release);
				RollBlockController.Instance.OnClickMoveInput("向后移动", InputDistributeDefine.EActionType.Press);
			}
			else if (value > -0.5f && value < 0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput((ForwardInputValue > 0f) ? "向前移动" : "向后移动", InputDistributeDefine.EActionType.Release);
			}
			ForwardInputValue = value;
			Log.Instance.Info((ELogModule)307, (ELogAuthor)32, "[input] ForwardInputValue", new ReadOnlySpan<(string, object)>(("Value", (object)ForwardInputValue)));
		}
		else if (axisName == "NavigationLeftRight" && Math.Abs(RightInputValue - value) > 1E-08f)
		{
			if (value > 0.5f && RightInputValue <= 0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput("向左移动", InputDistributeDefine.EActionType.Release);
				RollBlockController.Instance.OnClickMoveInput("向右移动", InputDistributeDefine.EActionType.Press);
			}
			else if (value < -0.5f && RightInputValue >= -0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput("向右移动", InputDistributeDefine.EActionType.Release);
				RollBlockController.Instance.OnClickMoveInput("向左移动", InputDistributeDefine.EActionType.Press);
			}
			else if (value > -0.5f && value < 0.5f)
			{
				RollBlockController.Instance.OnClickMoveInput((RightInputValue > 0f) ? "向右移动" : "向左移动", InputDistributeDefine.EActionType.Release);
			}
			RightInputValue = value;
			Log.Instance.Info((ELogModule)307, (ELogAuthor)32, "[input] RightInputValue", new ReadOnlySpan<(string, object)>(("Value", (object)RightInputValue)));
		}
	}

	private void OnInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (CanInput() || actionType != InputDistributeDefine.EActionType.Press)
		{
			switch (actionName)
			{
			case "UI方向上":
				RollBlockController.Instance.OnClickMoveInput("向前移动", actionType);
				break;
			case "UI方向下":
				RollBlockController.Instance.OnClickMoveInput("向后移动", actionType);
				break;
			case "UI方向左":
				RollBlockController.Instance.OnClickMoveInput("向左移动", actionType);
				break;
			case "UI方向右":
				RollBlockController.Instance.OnClickMoveInput("向右移动", actionType);
				break;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActionName", actionName);
			buffer[1] = ("ActionType", actionType.ToString());
			instance.Info((ELogModule)307, (ELogAuthor)32, "[input] OnInput", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void ShowRollBlockTips()
	{
		UUIItem? pnlTips = PnlTips;
		if (pnlTips == null || !pnlTips.bIsUIActive)
		{
			UUIItem? pnlTips2 = PnlTips;
			if (pnlTips2 != null)
			{
				pnlTips2.SetUIActive(true);
			}
			SequencePlayer?.PlayLevelSequenceByName("TipsIn");
		}
	}

	private void OnRollBlockReseting(ERollBlockResetPhase resetPhase)
	{
		switch (resetPhase)
		{
		case ERollBlockResetPhase.Start:
			RemoveEventListener(removeByReset: true);
			break;
		case ERollBlockResetPhase.Failure:
			AddEventListener();
			break;
		case ERollBlockResetPhase.Succeed:
		{
			UUIItem? pnlAll = PnlAll;
			if (pnlAll != null)
			{
				pnlAll.SetUIActive(false);
			}
			EventSystem.Instance.Once(EEventName.RollBlockAllCompleted, OnRollBlockAllCompleted);
			break;
		}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		PnlAll = GetItem(13);
		UUIItem? pnlAll = PnlAll;
		if (pnlAll != null)
		{
			pnlAll.SetUIActive(false);
		}
		PnlTips = GetItem(8);
		UUIItem? pnlTips = PnlTips;
		if (pnlTips != null)
		{
			pnlTips.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(6);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)button).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		BtnReset = (UUIItem?)((obj is UUIItem) ? obj : null);
		BP_RollBlockGameplaySetting_C gameplaySetting = RollBlockController.Instance.GameplaySetting;
		int currentDifficulty = RollBlockController.Instance.GetCurrentDifficulty();
		int totalDifficulty = RollBlockController.Instance.GetTotalDifficulty();
		LguiUtil.Instance.SetLocalTextNew(GetText(14), gameplaySetting.RollBlockMainTipKey);
		LguiUtil.Instance.SetLocalTextNew(GetText(15), gameplaySetting.RollBlockSecondTipKey, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentDifficulty, totalDifficulty }));
		LguiUtil.Instance.SetLocalTextNew(GetText(9), gameplaySetting.RollBlockPhantomTipKey);
		string text;
		switch (PlayerInfoModel.Instance.GetPlayerGender())
		{
		case EPlayerGender.None:
			return;
		default:
			text = "SP_CubeMoveTipIconF";
			break;
		case EPlayerGender.Male:
			text = "SP_CubeMoveTipIconM";
			break;
		}
		Nullable config = ConfigUiResourceById.GetConfig(text, true);
		object obj2;
		if (!config.HasValue)
		{
			obj2 = null;
		}
		else
		{
			UiResource valueOrDefault = config.GetValueOrDefault();
			obj2 = valueOrDefault.Path;
		}
		string text2 = (string)obj2;
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(text2, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			if (sprite != null && ((UnrealObject)sprite).IsValid())
			{
				UUISprite? sprite2 = GetSprite(10);
				if (sprite2 != null)
				{
					((UUISpriteBase)sprite2).SetSprite(sprite, true);
				}
			}
		}), 100, "js_undefined");
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer?.BindSequenceCloseEvent(OnSequenceClose);
		EventSystem.Instance.Once(EEventName.RollBlockAllCompleted, OnRollBlockAllCompleted);
	}

	protected override void OnBeforeDestroy()
	{
		if (ResetButtonCDTimerHandle != null)
		{
			TimerSystem.FlowTimeInstance.Remove(ResetButtonCDTimerHandle);
		}
		ResetButtonCDTimerHandle = null;
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start01")
		{
			AddEventListener();
		}
	}

	private void OnRollBlockAllCompleted()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		UUIButtonComponent? button = GetButton(5);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)button).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		((UUIItem)((obj is UUIItem) ? obj : null)).SetUIActive(RollBlockController.Instance.GetIsMultiBlock());
		UUIItem? pnlAll = PnlAll;
		if (pnlAll != null)
		{
			pnlAll.SetUIActive(true);
		}
		SequencePlayer?.PlayLevelSequenceByName("Start01");
		RollBlockController.Instance.NotifyServerShowAllBlock();
		UUIItem? btnReset = BtnReset;
		if (btnReset != null)
		{
			btnReset.SetUIActive(false);
		}
		if (ResetButtonCDTimerHandle != null)
		{
			TimerSystem.FlowTimeInstance.Remove(ResetButtonCDTimerHandle);
		}
		ResetButtonCDTimerHandle = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ResetButtonCDTimerHandle = null;
			UUIItem? btnReset2 = BtnReset;
			if (btnReset2 != null)
			{
				btnReset2.SetUIActive(true);
			}
		}), 4000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnSwitchButtonClick()
	{
		RollBlockController.Instance.OnClickSwitch();
	}

	private void OnResetButtonClick()
	{
		RollBlockController.Instance.OnClickReset();
	}

	private void OnBackButtonClick()
	{
		RollBlockController.Instance.OnClickEsc();
	}

	private void OnTipButtonClick()
	{
		RollBlockController.Instance.OnClickTip();
	}

	private void OnHelpButtonClick()
	{
		TutorialController.Instance.OpenExclusiveTutorial(EExclusiveTutorialType.RollBlock);
	}
}
