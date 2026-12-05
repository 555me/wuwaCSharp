using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffReportDetailItemProgress : GridProxyAbstract<ISheriffProgressPopInfo>
{
	private static class EItemComponent
	{
		public const int TxtTitle = 0;

		public const int TxtInfo = 1;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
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

	public override void Refresh(ISheriffProgressPopInfo data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SheriffProgress progress = data.Progress;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(progress.Title);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(progress.Context);
		}
		if (data.NeedAnim)
		{
			data.NeedAnim = false;
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Notice");
		}
	}
}
