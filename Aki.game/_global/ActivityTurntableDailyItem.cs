using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityTurntableDailyItem : GridProxyAbstract<ActivityTaskData>
{
	private class EDailyItemComponents
	{
		public const int SpriteFinished = 0;

		public const int Name = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ActivityTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(0)).SetUIActive(data.Status == EActivityTaskState.FinishedAndClaimed);
		Nullable turntableTaskByTaskId = ActivityTurntableConfig.Instance.GetTurntableTaskByTaskId(data.Id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		TurntableTask value = turntableTaskByTaskId.Value;
		instance.SetLocalTextNew(text, value.TaskDescription, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			data.Current.ToString(),
			data.Target.ToString()
		}));
	}
}
