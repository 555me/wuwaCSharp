using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SoundAreaPlayTips : UiTickViewBase
{
	private enum EChildType
	{
		TitleText = 1,
		DesText,
		PanelHaveTitle,
		PanelNoTitle,
		ItemTagNew,
		SpriteTagBg,
		PanelClockIcon,
		TxtNew,
		ItemCheck,
		ItemInvalid,
		ItemInvalidLine
	}

	private double CloseTime;

	public SoundAreaPlayTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SilentTipsRefresh, OnSilentTipsRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SilentTipsRefresh, (Delegate)new Action<int>(OnSilentTipsRefresh));
	}

	protected override void OnStart()
	{
		SetBuffInfo((int)OpenParam);
	}

	public void SetBuffInfo(int buffId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SoundAreaPlayInfo value = ConfigSoundAreaPlayInfoById.GetConfig(buffId, true).Value;
		if (value.ShowTitle)
		{
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.BuffTitle);
		}
		else
		{
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.BuffDescription);
		if (value.Time > 0)
		{
			CloseTime = TimeUtil.Instance.GetServerTimeStamp() + (double)(value.Time * TimeUtil.Instance.InverseMillisecond);
		}
		if (value.MaxCount > 0)
		{
			SoundAreaPlayTipsModel.Instance.AddShowInfoIdCount(value.Id);
		}
	}

	protected override void OnTick(float delta)
	{
		if (CloseTime > 0.0 && TimeUtil.Instance.GetServerTimeStamp() > CloseTime)
		{
			CloseMe();
			CloseTime = 0.0;
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (CloseTime == 0.0)
		{
			CloseMe();
		}
	}

	private void OnSilentTipsRefresh(int configId)
	{
		SetBuffInfo(configId);
	}
}
