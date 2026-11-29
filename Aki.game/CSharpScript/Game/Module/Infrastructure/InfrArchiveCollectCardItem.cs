using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrArchiveCollectCardItem : GridProxyAbstract<int>
{
	private class EChildType
	{
		public const int BtnItem = 0;

		public const int PanelLock = 1;

		public const int TextureCardIconLock = 2;

		public const int TextLockTitle = 3;

		public const int BtnGo = 4;

		public const int PanelUnlock = 5;

		public const int TextureCardIconUnlock = 6;

		public const int TextTitle = 7;

		public const int TextureQuality = 8;

		public const int PanelNew = 9;

		public const int NiagaraIcon = 10;
	}

	private int ArchiveId;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnItem));
		num++;
		span2[num] = (4, new Action(OnClickBtnGo));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		ArchiveId = data;
		RefreshCardView();
	}

	private void RefreshCardView()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Nullable archiveItemConfig = InfrastructureConfig.Instance.GetArchiveItemConfig(ArchiveId);
		InventoryModel instance = InventoryModel.Instance;
		InfrArchiveItem value = archiveItemConfig.Value;
		bool flag = instance.GetItemCountByConfigId(value.ItemId) > 0;
		ItemConfig instance2 = ItemConfig.Instance;
		value = archiveItemConfig.Value;
		Nullable config = instance2.GetConfig(value.ItemId);
		GetItem(1).SetUIActive(!flag);
		GetItem(5).SetUIActive(flag);
		ItemInfo value2 = config.Value;
		SetTextureByPath(value2.Icon, GetTexture(2));
		value2 = config.Value;
		SetTextureByPath(value2.Icon, GetTexture(6));
		UUIText? text = GetText(7);
		value2 = config.Value;
		text.ShowTextNew(value2.Name);
		InfrastructureConfig instance3 = InfrastructureConfig.Instance;
		value2 = config.Value;
		string archiveItemQualityPath = instance3.GetArchiveItemQualityPath(value2.QualityId);
		SetTextureByPath(archiveItemQualityPath, GetTexture(8));
		GetItem(9).SetUIActive(InfrastructureModel.Instance.GetArchiveIsUnRead(ArchiveId));
		UUINiagara? uiNiagara = GetUiNiagara(10);
		value = archiveItemConfig.Value;
		uiNiagara.SetNiagaraVarInt("Subuv", value.EffectId);
	}

	private void OnClickBtnItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Nullable archiveItemConfig = InfrastructureConfig.Instance.GetArchiveItemConfig(ArchiveId);
		InventoryModel instance = InventoryModel.Instance;
		InfrArchiveItem value = archiveItemConfig.Value;
		bool flag = instance.GetItemCountByConfigId(value.ItemId) > 0;
		if (archiveItemConfig.HasValue & flag)
		{
			if (InfrastructureModel.Instance.GetArchiveIsUnRead(ArchiveId))
			{
				InfrastructureController.Instance.RequestInfrArchiveReadRequest(new int[1] { ArchiveId });
			}
			InfoDisplayController instance2 = InfoDisplayController.Instance;
			value = archiveItemConfig.Value;
			instance2.OpenInfoDisplay(value.InfoDisplayId, null, null, inPlot: false, ELayerType.Pop);
		}
	}

	private void OnClickBtnGo()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable archiveItemConfig = InfrastructureConfig.Instance.GetArchiveItemConfig(ArchiveId);
		if (archiveItemConfig.HasValue)
		{
			InfrArchiveItem value = archiveItemConfig.Value;
			SkipTaskManager.RunByConfigId(value.AccessPath);
		}
	}
}
