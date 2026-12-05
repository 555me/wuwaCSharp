using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyDetailBookBigItem : GridProxyAbstract<KurotatoEnemyDetailBookBigItemData>
{
	private class EBigItemComponent
	{
		public const int TitleHorizontalLayout = 0;

		public const int ItemIconAll = 1;

		public const int SpriteIconAll = 2;

		public const int TextNumWave = 3;

		public const int TextTitle = 4;

		public const int ItemWarringWave = 5;

		public const int ItemDoneWave = 6;

		public const int ItemChoose = 7;

		public const int GridItemLayout = 8;

		public const int GridItem = 9;
	}

	private KurotatoEnemyDetailBookBigItemData? Data;

	private List<KurotatoEnemyData> DataList = new List<KurotatoEnemyData>();

	private readonly bool IsRefreshed;

	protected GenericLayout<KurotatoEnemyDetailBookGridItem, KurotatoEnemyData>? Layout;

	public Func<KurotatoEnemyData, bool>? CanGridItemExecuteChangeCb;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIGridLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<KurotatoEnemyDetailBookGridItem, KurotatoEnemyData>((UUILayoutBase)(object)GetGridLayout(8), InitGridItem);
	}

	private KurotatoEnemyDetailBookGridItem InitGridItem()
	{
		return new KurotatoEnemyDetailBookGridItem
		{
			OnItemClickCallback = OnClickGridItem
		};
	}

	public bool GetChildRefreshed()
	{
		return IsRefreshed;
	}

	public override void Refresh(KurotatoEnemyDetailBookBigItemData data, bool isSelected, int gridIndex)
	{
		if (Layout == null)
		{
			Layout = new GenericLayout<KurotatoEnemyDetailBookGridItem, KurotatoEnemyData>((UUILayoutBase)(object)GetGridLayout(8), InitGridItem);
		}
		DataList = data.GetMonsterGridItemDataList();
		Layout.RefreshByData(DataList, () =>
		{
			foreach (KurotatoEnemyDetailBookGridItem layoutItem in Layout.GetLayoutItemList())
			{
				UUIItem? rootItem = layoutItem.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetAlpha(1f);
				}
			}
			switch (data.TabAllOrWave)
			{
			case EKurotatoEnemyDetailBookTabAllOrWave.All:
				RefreshAsAllItem(data);
				break;
			case EKurotatoEnemyDetailBookTabAllOrWave.Wave:
				RefreshAsWaveItem(data);
				break;
			}
			if (Data.CurSelectedGridItemData != null)
			{
				int num = DataList.IndexOf(Data.CurSelectedGridItemData);
				if (num != -1)
				{
					Layout.SelectGridProxy(num);
				}
				else
				{
					Layout.DeselectCurrentGridProxy();
				}
			}
		}, playGridAnim: true);
		bool flag = data.TabAllOrWave == EKurotatoEnemyDetailBookTabAllOrWave.All;
		GetItem(1).SetUIActive(flag);
		((UUIItem)GetText(3)).SetUIActive(!flag);
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(0).SetAlpha(1f);
	}

	private void RefreshAsAllItem(KurotatoEnemyDetailBookBigItemData data)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (data is KurotatoEnemyDetailBookBigItemDataAll kurotatoEnemyDetailBookBigItemDataAll)
		{
			Nullable monsterRiskConfig = KurotatoConfig.Instance.GetMonsterRiskConfig(kurotatoEnemyDetailBookBigItemDataAll.RiskType);
			if (monsterRiskConfig.HasValue)
			{
				KurotatoMonsterRisk value = monsterRiskConfig.Value;
				string icon = value.Icon;
				value = monsterRiskConfig.Value;
				string name = value.Name;
				SetSpriteByPath(icon, GetSprite(2), setSize: false);
				LguiUtil.Instance.SetLocalTextNew(GetText(4), name);
			}
		}
	}

	private void RefreshAsWaveItem(KurotatoEnemyDetailBookBigItemData data)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (!(data is KurotatoEnemyDetailBookBigItemDataWave kurotatoEnemyDetailBookBigItemDataWave))
		{
			return;
		}
		GetText(3).SetText(kurotatoEnemyDetailBookBigItemDataWave.ThisWave.ToString().PadLeft(2, '0'), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Survivor_Wave");
		GetItem(5).SetUIActive(kurotatoEnemyDetailBookBigItemDataWave.IsHighDiff);
		bool flag = false;
		switch (kurotatoEnemyDetailBookBigItemDataWave.WaveStatus)
		{
		case EKurotatoWaveStatus.Completed:
			GetItem(6).SetUIActive(true);
			foreach (KurotatoEnemyDetailBookGridItem layoutItem in Layout.GetLayoutItemList())
			{
				UUIItem? rootItem = layoutItem.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetAlpha(0.5f);
				}
			}
			flag = false;
			break;
		case EKurotatoWaveStatus.Current:
			flag = true;
			GetItem(7).SetUIActive(true);
			break;
		case EKurotatoWaveStatus.NotCompleted:
			flag = false;
			break;
		}
		UUIText text = GetText(3);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		UUIText text2 = GetText(4);
		bool flag3 = flag;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
	}

	public void CheckSelectedStateIsInBigItem(KurotatoEnemyData data)
	{
		Layout.DeselectCurrentGridProxy();
		int gridIndex = DataList.IndexOf(data);
		Layout?.SelectGridProxy(gridIndex);
	}

	private void OnClickGridItem(KurotatoEnemyData data)
	{
		EventSystem.Instance.Emit(EEventName.KurotatoEnemyDetailBookGridItemClick, data);
	}
}
