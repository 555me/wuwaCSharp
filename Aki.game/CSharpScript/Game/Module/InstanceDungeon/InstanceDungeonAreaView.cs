using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonAreaView : UiViewBase
{
	private enum EChildCom
	{
		AreaNameText
	}

	private const int SHOW_TIME = 3000;

	public InstanceDungeonAreaView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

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
		UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected Obj, but got Unknown
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num) =>
			{
				CloseMe();
			}), 3000f, (Stat)null, (string)null, true, 1f);
		});
	}

	private void SetName()
	{
		if (GetText(0) != null)
		{
			string instanceDungeonName = InstanceDungeonModel.Instance.GetInstanceDungeonName();
			if (!string.IsNullOrEmpty(instanceDungeonName))
			{
				GetText(0).SetText(instanceDungeonName, true);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		SetName();
	}
}
