using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerFloatTipsView : UiViewBase
{
	protected IGuessJokerTipsData? Data;

	public GuessJokerFloatTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		Data = OpenParam as IGuessJokerTipsData;
		if (Data == null)
		{
			return;
		}
		if (Data.TextParam != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.TextId, Data.TextParam);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.TextId);
		}
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected Obj, but got Unknown
			TimerSystem.Instance.Delay((TTimerAction)((float num) =>
			{
				CloseMe();
			}), (float)GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerFloatTipTime.ToString()), (Stat)null, (string)null, true, 1f);
		});
	}
}
