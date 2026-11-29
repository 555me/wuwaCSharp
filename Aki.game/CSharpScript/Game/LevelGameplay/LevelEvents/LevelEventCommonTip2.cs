using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.CountDown;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCommonTip2 : LevelEventBase
{
	private const string BLOCK_INPUTTAG = "BlockAllInputTag";

	private EUiViewName? ViewName;

	private bool IsBlockInput;

	public LevelEventCommonTip2(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		CommonTip2 val = (CommonTip2)(object)((inParams is CommonTip2) ? inParams : null);
		if (val == null)
		{
			return;
		}
		ICommonTip2PrepareCountdown tipOption = val.TipOption;
		if ((int)((ICommonTip2Type)tipOption).Type != 0)
		{
			return;
		}
		ICommonTip2PrepareCountdown val2 = tipOption;
		IsBlockInput = val2.IsBlockPlayer == true;
		if (IsBlockInput)
		{
			if (LevelEventLockInputState.Instance.IsLockInput())
			{
				LevelEventLockInputState.Instance.InputTagNames.Add("BlockAllInputTag");
				InputDistributeController.Instance.RefreshInputTag();
			}
			else
			{
				InputDistributeModel.Instance.SetInputDistributeTag("BlockAllInputTag");
				LevelEventLockInputState.Instance.Lock(new List<string> { "BlockAllInputTag" });
			}
		}
		Nullable uiStyle = val2.UiStyle;
		if (!uiStyle.HasValue)
		{
			goto IL_00dc;
		}
		ECountDownUiStyle valueOrDefault = uiStyle.GetValueOrDefault();
		if ((int)valueOrDefault != 0)
		{
			if (valueOrDefault - 1 > 1)
			{
				goto IL_00dc;
			}
			ViewName = EUiViewName.LevelGamePlayMotorPrepareCountDown;
		}
		else
		{
			ViewName = EUiViewName.LevelGamePlayPrepareCountDown;
		}
		goto IL_00ec;
		IL_00ec:
		LevelGamePlayPrepareCountDownViewParams param = new LevelGamePlayPrepareCountDownViewParams
		{
			CountDownNum = val2.CountDownNum,
			TidText = val2.TidCountDownTxt,
			UiStyle = val2.UiStyle
		};
		UiManager.Instance.OpenView(ViewName.Value, param);
		if (IsAsync)
		{
			FinishExecute(value: true);
		}
		else
		{
			EventSystem.Instance.Add(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		}
		return;
		IL_00dc:
		ViewName = EUiViewName.LevelGamePlayPrepareCountDown;
		goto IL_00ec;
	}

	private void OnCountDownEnd()
	{
		FinishExecute(value: true);
	}

	protected override void OnFinish()
	{
		EventSystem.Instance.Remove(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		if (IsBlockInput)
		{
			LevelEventLockInputState.Instance.Unlock();
			InputDistributeController.Instance.RefreshInputTag();
		}
		IsBlockInput = false;
	}
}
