using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchTerrainTipItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TerrainName = 0;

		public const int TerrainDesc = 1;
	}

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
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.FloroRanch,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(1));
	}

	public void RefreshInfoTipByEntity(FloroRanchEntityBase terrainEntity)
	{
		RefreshTerrainTip(terrainEntity);
	}

	private void RefreshTerrainTip(FloroRanchEntityBase terrainEntity)
	{
		if (terrainEntity == null)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			return;
		}
		FloroRanchTerrainData floroRanchTerrainData = terrainEntity.CheckGetComponent<FloroRanchTerrainDataComponent>()?.TerrainData;
		if (floroRanchTerrainData == null)
		{
			UUIItem? rootItem2 = GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(false);
			}
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(floroRanchTerrainData.Name, true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(floroRanchTerrainData.Desc, true);
		}
		UUIItem? rootItem3 = GetRootItem();
		if (rootItem3 != null)
		{
			rootItem3.SetUIActive(true);
		}
	}
}
