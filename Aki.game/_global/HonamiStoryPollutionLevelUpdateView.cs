using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryPollutionLevelUpdateView : UiViewBase
{
	private enum EComponentType
	{
		PollutionLevelText,
		MonsterLevelText
	}

	public HonamiStoryPollutionLevelUpdateView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		IHonamiStoryPollutionUpdateParams honamiStoryPollutionUpdateParams = (IHonamiStoryPollutionUpdateParams)OpenParam;
		GetText(0).SetText(honamiStoryPollutionUpdateParams.PollutionLevel.ToString(), true);
		GetText(1).SetText(honamiStoryPollutionUpdateParams.MonsterIncreaseLevel.ToString(), true);
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			CloseMe();
		}), 3500f, (Stat)null, (string)null, true, 1f);
	}
}
