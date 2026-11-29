using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryBozaiTalkPanel : UiPanelBase
{
	private enum EBoZaiComponent
	{
		TxtBoZaiTalk
	}

	private readonly Dictionary<EHonamiStoryOutDialogType, double> LastTimeMap = new Dictionary<EHonamiStoryOutDialogType, double>();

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

	public void SetTalkInfoTextAndPlayAudio(Nullable config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (!config.HasValue)
		{
			return;
		}
		Dictionary<EHonamiStoryOutDialogType, double> lastTimeMap = LastTimeMap;
		HonamiStoryOutDialog value = config.Value;
		if (!lastTimeMap.TryGetValue((EHonamiStoryOutDialogType)value.Type, out var value2))
		{
			value2 = 0.0;
		}
		double num = Math.Abs(Time.Instance.ServerTimeStamp / 1000.0 - value2);
		value = config.Value;
		if (!(num < (double)value.Interval))
		{
			Dictionary<EHonamiStoryOutDialogType, double> lastTimeMap2 = LastTimeMap;
			value = config.Value;
			lastTimeMap2[(EHonamiStoryOutDialogType)value.Type] = Time.Instance.ServerTimeStamp;
			value = config.Value;
			if (!StringUtils.IsBlank(value.Desc))
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(0);
				value = config.Value;
				instance.SetLocalTextNew(text, value.Desc);
			}
			AudioSystem instance2 = AudioSystem.Instance;
			value = config.Value;
			instance2.PostEvent(value.AudioEvent);
		}
	}
}
