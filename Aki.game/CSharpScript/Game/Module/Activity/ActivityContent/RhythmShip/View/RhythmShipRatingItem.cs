using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipRatingItem : GridProxyAbstract<IRhythmShipSubLevelRatingData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
	}

	public override void Refresh(IRhythmShipSubLevelRatingData data, bool isSelected, int gridIndex)
	{
		RefreshItemByData(data);
	}

	public void RefreshItemByData(IRhythmShipSubLevelRatingData data)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(data.RoleId);
		if (rhythmRoleById.HasValue)
		{
			((UUIItem)GetArtText(2)).SetUIActive(true);
			((UUIItem)GetTexture(6)).SetUIActive(true);
			GetText(5).SetText(data.NameText, true);
			GetText(7).SetText(data.Accuracy / 100 + "%", true);
			GetText(8).SetText(data.Score.ToString(), true);
			RhythmRole value = rhythmRoleById.Value;
			SetTextureByPath(value.RoleHeadTexture, GetTexture(6));
			int valueOrDefault = data.RankingNumber.GetValueOrDefault();
			GetArtText(2).SetText(valueOrDefault.ToString());
			string text = "";
			UUIItem item = GetItem(9);
			if (valueOrDefault > 0 && valueOrDefault <= 3)
			{
				text = "T_IconRank0" + valueOrDefault;
				item.SetUIActive(true);
				item.SetColor(RhythmShipDefine.rhythmShipRankNiaLightColor[valueOrDefault]);
			}
			else
			{
				text = "T_IconRank00";
				item.SetUIActive(false);
			}
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			SetTextureByPath(resourcePath, GetTexture(1));
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	public void RefreshItemNone()
	{
		GetText(5).SetText(PlayerInfoModel.Instance.GetPlayerName() ?? "", true);
		GetText(7).SetText("-", true);
		GetText(8).SetText("-", true);
		((UUIItem)GetArtText(2)).SetUIActive(false);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconRank00");
		SetTextureByPath(resourcePath, GetTexture(1));
		((UUIItem)GetTexture(6)).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}
}
