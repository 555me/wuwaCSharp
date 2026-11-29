using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationHeadIconEnergyBar
{
	private enum EVisibleReason
	{
		Default,
		RoleForeground
	}

	private enum EHeadIconEnergyBarType
	{
		Common,
		FuLuoLuo,
		JiaBeiLiNa,
		Daniya,
		Xigelika,
		Ruibeika,
		Suisui,
		Luxier
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, Func<HeadIconEnergyBarBase>> EnergyBarClassMap = new Dictionary<int, Func<HeadIconEnergyBarBase>>
	{
		[0] = () => new HeadIconEnergyBarCommon(),
		[1] = () => new HeadIconEnergyBarFuLuoLuo(),
		[2] = () => new HeadIconEnergyBarJiaBeiLiNa(),
		[3] = () => new HeadIconEnergyBarDaniya(),
		[4] = () => new HeadIconEnergyBarXigelika(),
		[5] = () => new HeadIconEnergyBarRuibeika(),
		[6] = () => new HeadIconEnergyBarSuisui(),
		[7] = () => new HeadIconEnergyBarLuxier()
	};

	private UUIItem[] ParentItemList = Array.Empty<UUIItem>();

	private readonly Dictionary<int, HeadIconEnergyBarBase> EnergyBarMap = new Dictionary<int, HeadIconEnergyBarBase>();

	private readonly HashSet<int> DisableEntityIdSet = new HashSet<int>();

	public void InitParentItem(int index, UUIItem parentItem)
	{
		if (index >= ParentItemList.Length)
		{
			UUIItem[] array = new UUIItem[index + 1];
			for (int i = 0; i < ParentItemList.Length; i++)
			{
				array[i] = ParentItemList[i];
			}
			ParentItemList = array;
		}
		ParentItemList[index] = parentItem;
	}

	public void RemoveEntity(int entityId)
	{
		if (EnergyBarMap.Remove(entityId, out HeadIconEnergyBarBase value))
		{
			value.Destroy();
		}
		else
		{
			DisableEntityIdSet.Remove(entityId);
		}
	}

	public void InitData(int position, FormationItemData formationItemData, BattleUiRoleData? roleData, int parentItemIndex)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		int? num = roleData?.EntityHandle?.Id;
		if (!num.HasValue || DisableEntityIdSet.Contains(num.Value))
		{
			return;
		}
		if (EnergyBarMap.ContainsKey(num.Value))
		{
			RefreshVisible(num.Value, roleData.IsCurEntity, parentItemIndex);
			return;
		}
		Nullable headIconEnergyBarConfig = roleData.HeadIconEnergyBarConfig;
		if (!headIconEnergyBarConfig.HasValue)
		{
			DisableEntityIdSet.Add(num.Value);
			return;
		}
		bool flag = formationItemData.PlayerId == PlayerInfoModel.Instance.GetId();
		HeadIconEnergyBar value = headIconEnergyBarConfig.Value;
		if (!value.FormationVisible && !flag)
		{
			DisableEntityIdSet.Add(num.Value);
			return;
		}
		UUIItem parentItem = ((parentItemIndex >= 0) ? ParentItemList[parentItemIndex] : ParentItemList[0]);
		LoadByConfig(parentItem, roleData, num.Value, headIconEnergyBarConfig.Value);
		RefreshVisible(num.Value, roleData.IsCurEntity);
	}

	public void RefreshVisible(int entityId, bool isCurEntity, int parentItemIndex = -1)
	{
		if (entityId == 0)
		{
			return;
		}
		HeadIconEnergyBarBase valueOrDefault = EnergyBarMap.GetValueOrDefault(entityId);
		if (valueOrDefault == null)
		{
			return;
		}
		if (isCurEntity)
		{
			valueOrDefault.SetVisible(bVisible: false, 1);
			return;
		}
		valueOrDefault.SetVisible(bVisible: true, 1);
		if (parentItemIndex >= 0)
		{
			UUIItem valueOrDefault2 = ListExtensions.GetValueOrDefault<UUIItem>((IReadOnlyList<UUIItem>)ParentItemList, parentItemIndex);
			if (valueOrDefault2 != null)
			{
				valueOrDefault.ChangeParent(valueOrDefault2);
			}
		}
	}

	public void Destroy()
	{
		foreach (HeadIconEnergyBarBase value in EnergyBarMap.Values)
		{
			value.Destroy();
		}
		EnergyBarMap.Clear();
		DisableEntityIdSet.Clear();
	}

	public void Tick(float delta)
	{
		foreach (HeadIconEnergyBarBase value in EnergyBarMap.Values)
		{
			value.Tick(delta);
		}
	}

	private void LoadByConfig(UUIItem parentItem, BattleUiRoleData roleData, int entityId, HeadIconEnergyBar config)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		HeadIconEnergyBarBase headIconEnergyBarBase = (EnergyBarClassMap.TryGetValue(config.Type, out Func<HeadIconEnergyBarBase> value) ? value() : new HeadIconEnergyBarCommon());
		headIconEnergyBarBase.InitData(roleData, config);
		EnergyBarMap[entityId] = headIconEnergyBarBase;
		headIconEnergyBarBase.InitByPath(parentItem, config.PrefabPath);
		headIconEnergyBarBase.SetVisible(bVisible: true);
	}
}
