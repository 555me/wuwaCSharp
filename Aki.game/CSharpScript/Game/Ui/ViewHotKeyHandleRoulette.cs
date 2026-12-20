using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleRoulette : ViewHotKeyHandle
{
	private bool ActionFlag;

	private bool AxisFlag;

	private bool NeedAxisFlag;

	private float AxisDeadZone;

	public ViewHotKeyHandleRoulette(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	public override void Bind()
	{
		Init();
		InputDistributeController.Instance.BindAction(ActionName, OnRouletteInputAction);
		EventSystem.Instance.Add(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
	}

	protected override void UnBind()
	{
		InputDistributeController.Instance.UnBindAction(ActionName, OnRouletteInputAction);
		if (NeedAxisFlag)
		{
			InputDistributeController.Instance.UnBindAxes(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "LookUp", "Turn" }), OnRouletteInputAxis);
		}
		EventSystem.Instance.Remove(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
	}

	private void OnActionKeyChanged(string actionName)
	{
		if (!string.IsNullOrEmpty(ActionName) && ActionName == actionName)
		{
			SetNeedAxisFlag(IsActionCombinationAxisMainKey());
		}
	}

	private void Init()
	{
		AxisDeadZone = ConfigCommonParamById.GetFloatConfig("Roulette_Gamepad_Open_DeadLimit").GetValueOrDefault();
		SetNeedAxisFlag(IsActionCombinationAxisMainKey());
	}

	private bool IsActionCombinationAxisMainKey()
	{
		if (ActionName == null)
		{
			return false;
		}
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(ActionName);
		if (actionBinding == null)
		{
			return false;
		}
		List<string> list = new List<string>();
		actionBinding.GetGamepadKeyNameList(list);
		if (list.Count != 1)
		{
			return false;
		}
		return InputSettingsManager.Instance.IsCombinationAxisMainKey(list[0]);
	}

	private void SetNeedAxisFlag(bool flag)
	{
		if (flag != NeedAxisFlag)
		{
			if (flag)
			{
				InputDistributeController.Instance.BindAxes(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "LookUp", "Turn" }), OnRouletteInputAxis);
			}
			else
			{
				InputDistributeController.Instance.UnBindAxes(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "LookUp", "Turn" }), OnRouletteInputAxis);
			}
			NeedAxisFlag = flag;
		}
	}

	private void OnRouletteInputAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		if (NeedAxisFlag && ActionFlag && (value < 0f - AxisDeadZone || value > AxisDeadZone))
		{
			AxisFlag = true;
			OnInputAction(ActionName, InputDistributeDefine.EActionType.Press, inputIdentification);
			AxisFlag = false;
			ActionFlag = false;
		}
	}

	private void OnRouletteInputAction(string name, InputDistributeDefine.EActionType value, InputIdentification inputIdentification)
	{
		ActionFlag = value == InputDistributeDefine.EActionType.Press;
		OnInputAction(name, value, inputIdentification);
	}

	protected override bool SpecialConditionCheck()
	{
		if (Info.Instance.IsInGamepad())
		{
			if (NeedAxisFlag)
			{
				return AxisFlag;
			}
			return true;
		}
		return true;
	}

	protected override void OnOpenViewImplement()
	{
		if (!(ActionName == "机甲特技") || MechaFunctionHelper.CurrentIsOnMecha())
		{
			RouletteMainViewProxyBase currentRouletteMainViewProxy = RouletteController.Instance.GetCurrentRouletteMainViewProxy();
			currentRouletteMainViewProxy.ActionType = (ERouletteActionType)Convert.ToInt32(ViewParam[0]);
			RouletteController.Instance.OpenRouletteMainView(currentRouletteMainViewProxy);
		}
	}
}
