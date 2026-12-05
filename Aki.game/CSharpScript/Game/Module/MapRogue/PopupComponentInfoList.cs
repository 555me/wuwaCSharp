using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentInfoList : UiPanelBase
{
	protected GenericLayout<InfoItem, IItemInfoData>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<InfoItem, IItemInfoData>((UUILayoutBase)(object)GetVerticalLayout(1), OnCreateInfoItem);
	}

	public void SetTextByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void Refresh(MapGridData gridData)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (gridData.OccupiedEffectIdList.Count == 0)
		{
			SetActive(visibility: false);
			return;
		}
		bool isExplore = gridData.IsExplore;
		string textId = (isExplore ? "RogueRes_Block_Captured_Buff" : "RogueRes_Block_Capture_Buff");
		SetTextByTextId(textId);
		List<IItemInfoData> list = new List<IItemInfoData>();
		foreach (int occupiedEffectId in gridData.OccupiedEffectIdList)
		{
			Nullable rogueEffectById = MapRogueConfig.Instance.GetRogueEffectById(occupiedEffectId);
			if (!rogueEffectById.HasValue)
			{
				continue;
			}
			MapRogueConfig instance = MapRogueConfig.Instance;
			RogueResEffect value = rogueEffectById.Value;
			Nullable rogueEffectTagById = instance.GetRogueEffectTagById(value.Tag);
			if (rogueEffectTagById.HasValue)
			{
				RogueResEffectTag value2 = rogueEffectTagById.Value;
				string text;
				if (!value2.IsRatio)
				{
					value = rogueEffectById.Value;
					text = value.DescIntParam.ToString();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					value = rogueEffectById.Value;
					defaultInterpolatedStringHandler.AppendFormatted(value.DescIntParam);
					defaultInterpolatedStringHandler.AppendLiteral("%");
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				string value3 = text;
				ItemInfoData itemInfoData = new ItemInfoData();
				value2 = rogueEffectTagById.Value;
				itemInfoData.TitleId = value2.Text;
				itemInfoData.Value = value3;
				itemInfoData.ValueChangeColor = isExplore;
				ItemInfoData item = itemInfoData;
				list.Add(item);
			}
		}
		ItemLayout.RefreshByData(list);
	}

	private InfoItem OnCreateInfoItem()
	{
		return new InfoItem();
	}
}
