using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrMissionListItem : GridProxyAbstract<IVillageInfrBuildQuestParam>
{
	private int Id;

	private int Index;

	private int SelectId;

	private readonly SmallItemGrid Item = new SmallItemGrid();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickFunction)) };
	}

	protected override void OnStart()
	{
		Item.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		Item.BindOnCanExecuteChange((object? _, bool __, EToggleState ___) => false);
		Item.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			TItem? tItem = callbackParameter.Data as TItem?;
			ItemController.Instance.OpenItemTipsByItemId(tItem.Value.ItemData.ItemId);
		});
	}

	public override void Refresh(IVillageInfrBuildQuestParam data, bool isSelected, int gridIndex)
	{
		Id = data.Id;
		Index = gridIndex;
		SelectId = data.SelectId;
		RefreshName();
		RefreshReward();
		RefreshBtn();
	}

	private void RefreshName()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(Id);
		UUIText? text = GetText(1);
		AccessPath value = accessPathConfig.Value;
		text.ShowTextNew(value.Description);
	}

	private void RefreshReward()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId);
		int num = 0;
		InfrV2TreeBuild value = infrTreeBuild.Value;
		using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = value.Requirement().Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current;
			}
		}
		value = infrTreeBuild.Value;
		int item = value.FinishCondition(Index);
		value = infrTreeBuild.Value;
		int count = value.ItemNum(Index);
		TItem tItem = new TItem(new InventoryDefine.GetItemData(num, 0), count);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = tItem,
			ItemConfigId = num,
			BottomText = count.ToString(),
			IsReceivedVisible = VillageInfrModel.Instance.GetTreeFinishConditions().Contains(item)
		};
		Item.Apply(parameters);
	}

	private void RefreshBtn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		InfrV2TreeBuild value = VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId).Value;
		int item = value.FinishCondition(Index);
		bool flag = VillageInfrModel.Instance.GetTreeFinishConditions().Contains(item);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!flag);
	}

	private void OnClickFunction()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		InfrV2TreeBuild value = VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId).Value;
		SkipTaskManager.RunByConfigId(value.GetQuestAccessPathArray()[Index]);
		EventSystem.Instance.Emit(EEventName.VillageInfrMissionItemClick);
	}
}
