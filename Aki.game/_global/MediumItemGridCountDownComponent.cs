using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridCountDownComponent : MediumItemGridComponent
{
	private enum EComponents
	{
		Txt
	}

	private const float REFRESH_INTERVAL = 1000f;

	private long EndTime;

	private string? LastCountDownText;

	private TimerHandle? RefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		RefreshTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnTimer, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
		TimerHandle? refreshTimer = RefreshTimer;
		if (refreshTimer != null)
		{
			refreshTimer.Remove();
		}
		RefreshTimer = null;
		EndTime = 0L;
		LastCountDownText = null;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemATime";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is long num) || num <= 0)
		{
			EndTime = 0L;
			SetActive(visibility: false);
		}
		else
		{
			EndTime = num;
			RefreshCountDown();
			SetActive(visibility: true);
		}
	}

	private void OnTimer(float delta)
	{
		if (EndTime > 0 && IsUiActiveInHierarchy())
		{
			RefreshCountDown();
		}
	}

	private void RefreshCountDown()
	{
		double num = ((double)EndTime - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond;
		string text;
		if (num < TimeUtil.Instance.Minute)
		{
			string id = CommonDefine.remainTimeTextIdFormat2[(ETimeType)1];
			text = StringUtils.Format(TextConfig.Instance.GetTextById(id), new string[1] { "0" });
		}
		else
		{
			text = TimeUtil.Instance.GetRemainTimeDataFormat8(num).CountDownText;
		}
		if (LastCountDownText != text)
		{
			GetText(0).SetText(text, true);
			LastCountDownText = text;
		}
	}
}
