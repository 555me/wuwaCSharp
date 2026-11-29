using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankOwnerItemV2 : TowerDefenseRankItemV2
{
	private const string OwnerNormalRankBg = "T_oNlineLordGymRankBgNor";

	protected override void RefreshRankBg()
	{
		UUITexture texture = GetTexture(0);
		((UUIItem)texture).SetUIActive(true);
		string resourceId = (RankItemData.IsTopThree ? RankItemData.RankBg : "T_oNlineLordGymRankBgNor");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, texture);
	}
}
