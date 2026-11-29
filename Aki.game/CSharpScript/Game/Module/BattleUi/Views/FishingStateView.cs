using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FishingStateView : BattleVisibleChildView
{
	private enum EChildType
	{
		ItemContainer,
		Item
	}

	private BaseAttributeComponent? AttributeComp;

	private readonly List<FishingHpItem> ItemList = new List<FishingHpItem>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitChildType(EBattleUiChild.Ignore);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		EntityHandle? entityHandle = shipData.GetEntityHandle();
		object attributeComp;
		if (entityHandle == null)
		{
			attributeComp = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			attributeComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
		}
		AttributeComp = (BaseAttributeComponent?)attributeComp;
		AddEvents();
		RefreshData();
	}

	public override void Reset()
	{
		RemoveEvents();
		AttributeComp = null;
		base.Reset();
	}

	private void AddEvents()
	{
		if (AttributeComp != null)
		{
			AttributeComp.AddListener((EAttributeType)3, OnHealthChanged);
			AttributeComp.AddListener((EAttributeType)2, OnHealthChanged);
		}
	}

	private void RemoveEvents()
	{
		if (AttributeComp != null)
		{
			AttributeComp.RemoveListener((EAttributeType)3, OnHealthChanged);
			AttributeComp.RemoveListener((EAttributeType)2, OnHealthChanged);
		}
	}

	private void OnHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshData();
	}

	private void RefreshData()
	{
		if (AttributeComp == null)
		{
			return;
		}
		float currentValue = AttributeComp.GetCurrentValue((EAttributeType)2);
		float currentValue2 = AttributeComp.GetCurrentValue((EAttributeType)3);
		for (int i = ItemList.Count; (float)i < currentValue; i++)
		{
			AddSingleItem();
		}
		for (int j = 0; j < ItemList.Count; j++)
		{
			if ((float)j < currentValue)
			{
				ItemList[j].SetUiActive(visibility: true);
				ItemList[j].SetHpVisible((float)j < currentValue2);
			}
			else
			{
				ItemList[j].SetUiActive(visibility: false);
			}
		}
	}

	private void AddSingleItem()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		AActor actor;
		if (ItemList.Count != 0)
		{
			actor = LguiUtil.Instance.DuplicateActor((item2 != null) ? ((UActorComponent)item2).GetOwner() : null, (USceneComponent?)(object)item);
		}
		else
		{
			actor = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		}
		FishingHpItem fishingHpItem = new FishingHpItem();
		UniTaskExtensions.Forget(fishingHpItem.CreateThenShowByActorAsync(actor));
		ItemList.Add(fishingHpItem);
	}
}
