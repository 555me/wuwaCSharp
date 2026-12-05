using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsRankItem : GridProxyAbstract<IRacingBetsRankData>
{
	private enum EItemComponents
	{
		RankText,
		HeadPhoto,
		NameText,
		BgSprite,
		ObjectText,
		RankScoreText,
		PlayerItemButton
	}

	private IRacingBetsRankData? PlayerData;

	[StaticVariableRuleIgnore]
	protected static readonly string[] ColorValueList = new string[4] { "1d4970ff", "e4733eff", "b444c8ff", "0084ffff" };

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent))
		};
	}

	public override void Refresh(IRacingBetsRankData data, bool isSelected, int gridIndex)
	{
		PlayerData = data;
		UpdateItem();
	}

	private void UpdateItem()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerData == null)
		{
			return;
		}
		IRacingBetsRankData playerData = PlayerData;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(playerData.Name, true);
		}
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText($"{playerData.RankNum}", true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText($"{playerData.HitNum}", true);
		}
		UUIText? text4 = GetText(5);
		if (text4 != null)
		{
			text4.SetText($"{playerData.CashNum}", true);
		}
		UUITexture texture = GetTexture(1);
		int playerHeadPhoto = playerData.PlayerHeadPhoto;
		PlayerHeadData playerHeadData = PersonalModel.Instance?.GetPlayerHeadData(playerHeadPhoto);
		if (playerHeadData != null && texture != null)
		{
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), texture);
			int num = 3;
			string text5 = ((playerData.RankNum <= num) ? ColorValueList[playerData.RankNum] : ColorValueList[0]);
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(text5));
			}
		}
	}
}
