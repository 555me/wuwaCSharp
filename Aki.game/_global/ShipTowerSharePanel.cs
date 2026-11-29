using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShipTowerSharePanel : UiPanelBase
{
	private enum EShipTowerSharePanelComp
	{
		TxtJifenNum,
		TxtLunciNum,
		TexScore,
		PnlLineup,
		LineupItem,
		TxtDate,
		PnlTips,
		TxtTips
	}

	private GenericLayout<ShipTowerShareLineupItem, ShipTowerRecordItemData>? LineupLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		if (!(OpenParam is ShipTowerRecordShareData shipTowerRecordShareData))
		{
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(shipTowerRecordShareData.TotalScore.ToString(), true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(shipTowerRecordShareData.TotalWave.ToString(), true);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText(shipTowerRecordShareData.DateText, true);
		}
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			bool flag = shipTowerRecordShareData.GradeResId != null;
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(shipTowerRecordShareData.GradeResId);
				SetTextureByPath(resourcePath, texture);
			}
		}
		UUIItem? item = GetItem(4);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		LineupLayout = new GenericLayout<ShipTowerShareLineupItem, ShipTowerRecordItemData>((UUILayoutBase)(object)GetVerticalLayout(3), () => new ShipTowerShareLineupItem(), gridActor);
		LineupLayout.RefreshByData(shipTowerRecordShareData.RecordList);
	}

	public AActor? GetBlurOverrideActor()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		return (((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur)?.OverrideItem;
	}
}
