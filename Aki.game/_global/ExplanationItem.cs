using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ExplanationItem : GridProxyAbstract<string>
{
	private class EExplanationComponentDefine
	{
		public const int TextTitle = 0;

		public const int TextContent = 1;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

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
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void OnSelected(bool fireEvent)
	{
		LevelSequencePlayer.PlayLevelSequenceByName("SelectIn");
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!int.TryParse(data, out var result))
		{
			return;
		}
		Nullable config = ConfigTermConfigById.GetConfig(result, true);
		if (config.HasValue)
		{
			TermConfig value = config.Value;
			object[] array2;
			if (value.Placeholder().Length != 0)
			{
				object[] array = value.Placeholder();
				array2 = array;
			}
			else
			{
				array2 = new object[0];
			}
			object[] args = array2;
			string textStringId = $"Term{result}_{"Title"}";
			string textStringId2 = $"Term{result}_{"Desc"}";
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId, args);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId2, args);
			if (isSelected)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("SelectIn");
			}
			else
			{
				LevelSequencePlayer.PlayLevelSequenceByName("SelectOut");
			}
		}
	}

	public override void Clear()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlayLevelSequenceByName("SelectOut");
	}
}
