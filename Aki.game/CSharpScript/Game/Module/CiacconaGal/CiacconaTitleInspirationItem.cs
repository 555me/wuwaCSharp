using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaTitleInspirationItem : UiPanelBase
{
	private class EInspirationComponentDefine
	{
		public const int TextNum = 0;

		public const int TextTime = 1;

		public const int SpriteSplitLine = 2;

		public const int ItemTime = 3;

		public const int BtnSelf = 4;
	}

	private CiacconaGalActivityData ActivityData;

	private TimerHandle? TimerHandle;

	public CiacconaTitleInspirationItem(CiacconaGalActivityData activityData)
	{
		ActivityData = activityData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		Refresh();
		TimerHandle = TimerSystem.Instance.Forever((TTimerAction)Tick, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		EventSystem.Instance.Add(EEventName.OnCiacconaInspirationDataUpdate, (Action)OnCiacconaInspirationDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		EventSystem.Instance.Remove(EEventName.OnCiacconaInspirationDataUpdate, (Action)OnCiacconaInspirationDataUpdate);
	}

	private void Refresh()
	{
		int inspirationCount = ActivityData.InspirationCount;
		int maxInspirationCount = ActivityData.MaxInspirationCount;
		string value = ((inspirationCount == 0) ? "#c25757" : "#ffffff");
		GetText(0).SetText($"<color={value}>{inspirationCount}</color>/{maxInspirationCount}", true);
		string remainTimeToNextRefreshStr = ActivityData.RemainTimeToNextRefreshStr;
		if (!StringUtils.IsEmpty(remainTimeToNextRefreshStr))
		{
			GetText(1).SetText(remainTimeToNextRefreshStr, true);
		}
		((UUIItem)GetSprite(2)).SetUIActive(inspirationCount < maxInspirationCount);
		GetItem(3).SetUIActive(inspirationCount < maxInspirationCount);
	}

	private void Tick(float _)
	{
		Refresh();
	}

	private void OnCiacconaInspirationDataUpdate()
	{
		Refresh();
	}

	private void OnClick()
	{
		HelpController.Instance.OpenHelpById(250);
	}
}
