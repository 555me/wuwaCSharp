using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressSummaryTipsView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponents
	{
		TxtAchName,
		TexRegionIcon,
		BtnTips,
		TexTimeBar,
		TxtDescription
	}

	private MainLineProgressTipsViewParams Param;

	private float ElapsedMs;

	private bool IsFirstShow = true;

	private bool Closing;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Param = (MainLineProgressTipsViewParams)OpenParam;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), Param.SummaryDesc);
		SetTextureByPath(Param.SummaryIcon, GetTexture(1));
	}

	protected override void OnBeforeShow()
	{
		if (!IsFirstShow && ElapsedMs < 1500f)
		{
			ElapsedMs = 0f;
			UiViewSequence?.PlaySequence("Start");
		}
		IsFirstShow = false;
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			texture.SetFillAmount(1f - ElapsedMs / Param.DurationMs);
		}
	}

	protected override void OnTick(float delta)
	{
		if (Closing)
		{
			return;
		}
		ElapsedMs += delta;
		if (ElapsedMs >= Param.DurationMs)
		{
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				texture.SetFillAmount(0f);
			}
			CloseTips();
		}
		else
		{
			UUITexture? texture2 = GetTexture(3);
			if (texture2 != null)
			{
				texture2.SetFillAmount(1f - ElapsedMs / Param.DurationMs);
			}
		}
	}

	private void OnClick()
	{
		if (!Closing)
		{
			int regionId = Param.RegionId;
			int chapterId = Param.ChapterId;
			CloseTips();
			MainLineProgressController.Instance.LogReportUnlockJump(EMainLineProgressUnlockEntrance.Chapter, regionId, chapterId);
			MainLineProgressController.Instance.OpenChapterView(chapterId);
		}
	}

	private void CloseTips()
	{
		if (!Closing)
		{
			Closing = true;
			CloseMe();
		}
	}
}
