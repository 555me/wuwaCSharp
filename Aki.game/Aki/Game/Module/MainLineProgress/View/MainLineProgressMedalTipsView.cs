using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMedalTipsView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponents
	{
		TexIcon,
		TxtTitle,
		BtnTips
	}

	private MainLineProgressTipsViewParams Param;

	private float ElapsedMs;

	private bool IsFirstShow = true;

	private bool Closing;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickMedal));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Param = (MainLineProgressTipsViewParams)OpenParam;
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(Param.RegionId);
		if (regionById.HasValue)
		{
			MainLineRegion value = regionById.Value;
			SetTextureByPath(value.BadgeIcon, GetTexture(0));
		}
	}

	protected override void OnBeforeShow()
	{
		if (!IsFirstShow && ElapsedMs < 1500f)
		{
			ElapsedMs = 0f;
			UiViewSequence?.PlaySequence("Start");
		}
		IsFirstShow = false;
	}

	protected override void OnTick(float delta)
	{
		if (!Closing)
		{
			ElapsedMs += delta;
			if (ElapsedMs >= Param.DurationMs)
			{
				CloseTips();
			}
		}
	}

	private void OnClickMedal()
	{
		if (!Closing)
		{
			int regionId = Param.RegionId;
			CloseTips();
			MainLineProgressController.Instance.LogReportUnlockJump(EMainLineProgressUnlockEntrance.Badge, regionId);
			MainLineProgressController.Instance.OpenRegionView(regionId);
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
