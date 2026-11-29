using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class CardElementItem : GridProxyAbstract<ECardElement>
{
	private static class EElementItem
	{
		public const int BgSprite = 0;

		public const int ElementTexture = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(ECardElement data, bool isSelected = false, int gridIndex = 0)
	{
		RefreshElement(data);
	}

	public void RefreshElement(ECardElement elementId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (elementId == ECardElement.Physical)
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig((int)elementId);
			FColor color = FColor.FromHex(phantomBattleElementConfig.TabElementColor);
			((UUIItem)GetSprite(0)).SetColor(color);
			SetTextureByPath(phantomBattleElementConfig.CardElementIcon, texture);
		}
	}

	public void RefreshElementTabIcon(ECardElement elementId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (elementId == ECardElement.Physical)
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig((int)elementId);
			FColor color = FColor.FromHex(phantomBattleElementConfig.TabElementColor);
			((UUIItem)GetSprite(0)).SetColor(color);
			SetTextureByPath(phantomBattleElementConfig.TabIcon, texture);
		}
	}
}
