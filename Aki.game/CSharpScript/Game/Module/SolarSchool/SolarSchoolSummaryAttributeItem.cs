using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSummaryAttributeItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtValue = 2;

		public const int TexScore = 3;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	public void RefreshAttr((ESolarSchoolSecondAttr, int) data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolSecondAttr item = data.Item1;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(instance.ActivityId, (int)item);
		if (val.HasValue)
		{
			SolarSchoolAttr value = val.Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
			SetTextureByPath(value.YellowIconSmall, GetTexture(0));
			int item2 = data.Item2;
			string text = $"<color=#badbfd>{item2}</color>";
			if (item2 != 0)
			{
				string text2 = StringUtils.Format((item2 > 0) ? "+{0}" : "-{0}", new string[1] { Math.Abs(item2).ToString() });
				text = ((item2 > 0) ? ("<color=#adef80>" + text2 + "</color>") : ("<color=#ff6e8d>" + text2 + "</color>"));
			}
			GetText(2).SetText(text, true);
		}
	}

	public void SetTextVisible(bool isVisible)
	{
		((UUIItem)GetText(2)).SetUIActive(isVisible);
	}

	public void TryPlayValueShowSequence()
	{
		LevelSequencePlayer?.PlayOrReplaySequenceByName("ValueShow");
	}

	public void Dispose()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}
}
