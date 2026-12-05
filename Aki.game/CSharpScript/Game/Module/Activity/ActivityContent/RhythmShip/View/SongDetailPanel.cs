using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class SongDetailPanel : UiPanelBase
{
	private GenericLayout<RhythmShipPauseStarItem, bool>? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<RhythmShipPauseStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(6), () => new RhythmShipPauseStarItem());
	}

	public void RefreshPanel()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(RhythmShipModel.Instance.RhythmShipLevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return;
		}
		RhythmShipLevel value = rhythmShipLevelById.Value;
		SetTextureByPath(value.DesTexture, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = rhythmShipLevelById.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = rhythmShipLevelById.Value;
		instance2.SetLocalTextNew(text2, value.DesName);
		UUIText? text3 = GetText(5);
		string currentPauseTime = RhythmShipModel.Instance.GetCurrentPauseTime();
		value = rhythmShipLevelById.Value;
		text3.SetText(currentPauseTime + "/" + value.TimeText, true);
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(RhythmShipModel.Instance.RhythmShipSubLevelId);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return;
		}
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text4 = GetText(3);
		Dictionary<int, string> rhythmShipDifficultyText = RhythmShipDefine.rhythmShipDifficultyText;
		RhythmSubLevel value2 = rhythmShipSubLevelById.Value;
		instance3.SetLocalTextNew(text4, rhythmShipDifficultyText[value2.Difficulty]);
		IReadOnlyList<RhythmSubLevel>? obj = RhythmShipConfig.Instance.GetRhythmShipSubLevelByLevelId(RhythmShipModel.Instance.RhythmShipLevelId) ?? new List<RhythmSubLevel>();
		int num = 0;
		foreach (RhythmSubLevel item in obj)
		{
			RhythmSubLevel current = item;
			if (current.Id == RhythmShipModel.Instance.RhythmShipSubLevelId)
			{
				num = current.StarLevel;
				break;
			}
		}
		List<bool> list = new List<bool>();
		for (int i = 1; i <= 9; i++)
		{
			if (i <= num)
			{
				list.Add(item: true);
			}
			else
			{
				list.Add(item: false);
			}
		}
		StarLayout?.RefreshByData(list);
	}
}
