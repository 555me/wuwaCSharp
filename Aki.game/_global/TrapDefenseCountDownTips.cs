using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseCountDownTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int CountDownText = 0;

		public const int Niagara = 1;
	}

	protected ITrapDefenseCountDownTipsData? Data;

	private float CountDownTime;

	private float ShowTextNum;

	private bool CanTick = true;

	private UUINiagara Niagara;

	private UiSequencePlayer Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUINiagara))
		};
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
		Data = OpenParam as ITrapDefenseCountDownTipsData;
		CountDownTime = Data.CountDownTime * (float)TimeUtil.Instance.InverseMillisecond;
		ShowTextNum = Data.CountDownTime;
		Niagara = GetUiNiagara(1);
		SetCountDownText(ShowTextNum);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		(Data?.Callback)?.Invoke();
	}

	protected override void OnTick(float deltaTime)
	{
		if (CanTick)
		{
			CountDownTime -= deltaTime;
			if (CountDownTime <= 0f)
			{
				CanTick = false;
				CloseMe();
			}
			else if (ShowTextNum - (float)(int)(CountDownTime / (float)TimeUtil.Instance.InverseMillisecond) >= 1f)
			{
				ShowTextNum--;
				SetCountDownText(ShowTextNum);
			}
		}
	}

	private void SetCountDownText(float num)
	{
		Niagara.SetNiagaraVarInt("Number_Start Frame", (int)(num - 1f));
		Niagara.SetNiagaraVarInt("Number_End Frame", (int)num);
		UUIArtText artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(num.ToString());
		}
		Sequence.PlaySequencePurely("Change");
	}
}
