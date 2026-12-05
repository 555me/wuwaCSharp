using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonSuccessView : UiViewBase
{
	private enum ECommonSuccessViewDefine
	{
		TitleText,
		SubTitleText,
		ClickText,
		CloseButton,
		ClickItem
	}

	private CommonSuccessData? Data;

	private static readonly int DelayTime = 1500;

	protected TimerHandle? TimerId;

	public CommonSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeCreate()
	{
		Data = (OpenParam as CommonSuccessData) ?? new CommonSuccessData();
		SetAudio();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(CloseClick)) };
	}

	private void CloseClick()
	{
		if (!Data.GetNeedDelay())
		{
			CloseView();
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiViewSequence.PlaySequencePurely("Xunhuan");
		DelayClose();
	}

	protected override void OnAfterShow()
	{
		SetTitleText();
		SetSubTitleText();
		SetClickText();
	}

	private void SetAudio()
	{
		string audioPath = Data.GetAudioPath();
		if (!string.IsNullOrEmpty(audioPath))
		{
			SetAudioEvent(audioPath);
		}
	}

	private void SetTitleText()
	{
		string titleText = Data.GetTitleText();
		if (!string.IsNullOrEmpty(titleText))
		{
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalText(text, titleText);
		}
	}

	private void SetSubTitleText()
	{
		string subTitleText = Data.GetSubTitleText();
		UUIText text = GetText(1);
		if (!string.IsNullOrEmpty(subTitleText))
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, subTitleText);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void SetClickText()
	{
		string clickText = Data.GetClickText();
		if (!string.IsNullOrEmpty(clickText))
		{
			GetItem(4).SetUIActive(true);
			UUIText text = GetText(2);
			LguiUtil.Instance.SetLocalText(text, clickText);
		}
	}

	private void DelayClose()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (Data.GetNeedDelay())
		{
			TimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				CloseView();
			}), (float)DelayTime, (Stat)null, (string)null, true, 1f);
		}
	}

	private void CloseView()
	{
		Data.GetClickFunction()?.Invoke();
		TimerId = null;
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
	}
}
