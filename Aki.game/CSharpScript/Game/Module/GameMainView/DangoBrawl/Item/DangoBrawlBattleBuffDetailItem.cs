using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBuffDetailItem : GridProxyAbstract<DangoBrawlBattleBuffDetailItemData>
{
	private enum EComp
	{
		TexIcon,
		TxtFloorNum,
		TxtName,
		TxtDesc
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
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(3));
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(3));
	}

	public override void Refresh(DangoBrawlBattleBuffDetailItemData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleBuffItemData baseData = data.BaseData;
		Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(baseData.ConfigId);
		if (buffConfigById.HasValue)
		{
			DangoBrawlBuff value = buffConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
			UUIText? text = GetText(1);
			value = buffConfigById.Value;
			bool flag = value.BuffType == 1;
			string text2 = (flag ? "AAFF93" : "FF8888");
			string text3 = (flag ? "1F313B" : "391A1A");
			((UUIItem)text).SetColor(FColor.FromHex(text2));
			text.SetFontOutlineColor(FColor.FromHex(text3));
			text.SetText(baseData.FloorValue.ToString(), true);
			UUIText text4 = GetText(2);
			value = buffConfigById.Value;
			((UUIItem)text4).SetColor(FColor.FromHex(value.NameColor));
			LguiUtil instance = LguiUtil.Instance;
			value = buffConfigById.Value;
			instance.SetLocalTextNew(text4, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text5 = GetText(3);
			value = buffConfigById.Value;
			instance2.SetLocalTextNew(text5, value.Desc);
			PlayTween(data.IsSelected);
		}
	}

	public void PlayTween(bool isSelected)
	{
		string sequenceName = (isSelected ? "SelectIn" : "SelectOut");
		LevelSequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
	}

	public override object GetKey(DangoBrawlBattleBuffDetailItemData data, int displayIndex)
	{
		return data.BaseData.ConfigId;
	}
}
