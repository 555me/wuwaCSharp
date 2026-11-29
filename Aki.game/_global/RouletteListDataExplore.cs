using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class RouletteListDataExplore : RouletteListDataBase
{
	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> ExploreRouletteMap = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>
	{
		(new List<int> { 1 }, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Explore),
		(new List<int> { 2 }, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Explore),
		(new List<int> { 3 }, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Explore),
		(new List<int> { 4 }, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Explore),
		(new List<int> { 5 }, ERouletteComponentNode.RouletteItem5, ERouletteGridType.Explore),
		(new List<int> { 6 }, ERouletteComponentNode.RouletteItem6, ERouletteGridType.Explore),
		(new List<int> { 7 }, ERouletteComponentNode.RouletteItem7, ERouletteGridType.Explore),
		(new List<int> { 8 }, ERouletteComponentNode.RouletteItem8, ERouletteGridType.EquipItem)
	};

	private EntityHandle? RelatedTagEntityHandle;

	private readonly List<int> RelatedTagIdPriorityList = new List<int>();

	private readonly List<bool> RelatedTagIdExistPriorityList = new List<bool>();

	private readonly Dictionary<int, int> ReplaceTagId2ReplaceId = new Dictionary<int, int>();

	private int? ReplaceId;

	private readonly List<int> RouletteIdListReplace = new List<int>();

	private int ExtraItemIdReplace;

	private int RecordEquipExploreSkillId;

	private readonly NormalExtraItemIdProxy DefaultExtraItemIdProxy;

	private IExtraItemIdProxy ActiveExtraItemIdProxy;

	public override ERouletteType RouletteType => ERouletteType.Explore;

	public override ERoulettePriority Priority => ERoulettePriority.Explore;

	public RouletteListDataExplore()
	{
		DefaultExtraItemIdProxy = new NormalExtraItemIdProxy(this);
		ActiveExtraItemIdProxy = DefaultExtraItemIdProxy;
	}

	public void SetExtraItemIdProxy(IExtraItemIdProxy? proxy)
	{
		ActiveExtraItemIdProxy = proxy ?? DefaultExtraItemIdProxy;
	}

	public IExtraItemIdProxy GetExtraItemIdProxy()
	{
		return ActiveExtraItemIdProxy;
	}

	public override List<int> GetRouletteIdList()
	{
		if (IsRouletteReplace())
		{
			return RouletteIdListReplace;
		}
		return RouletteIdListServer;
	}

	public override int GetExtraItemId()
	{
		if (IsRouletteReplace())
		{
			return ExtraItemIdReplace;
		}
		return ActiveExtraItemIdProxy.GetExtraItemId();
	}

	public override int GetEquipExploreSkillId()
	{
		return EquipExploreSkillIdServer;
	}

	public override void Init()
	{
		InitExploreRouletteReplaceConfig();
		OnAddEvents();
	}

	public override void Clear()
	{
		OnRemoveEvents();
	}

	public override void UpdateData(ExploreSkillRoulette exploreList)
	{
		RouletteIdListServer = NoLinq.ToList<int>((IEnumerable<int>)exploreList.SkillIds);
		bool flag = CheckIsSpecialItem();
		ExtraItemIdServer = exploreList.ExtraItemId;
		DefaultExtraItemIdProxy.ApplyServerSnapshot(ExtraItemIdServer);
		if (CheckIsSpecialItem())
		{
			EventSystem.Instance.Emit(EEventName.OnSpecialItemUpdate, (int?)GetExtraItemId());
		}
		else if (flag)
		{
			EventSystem.Instance.Emit<int?>(EEventName.OnSpecialItemUpdate, null);
		}
		EquipExploreSkillIdServer = exploreList.ExploreSkill;
		if (ExtraItemIdServer == 0 && EquipExploreSkillIdServer == 3001)
		{
			IRouletteListSaveData rouletteListSaveData = GetRouletteListSaveData();
			rouletteListSaveData.EquipExploreSkillId = 3002;
			RouletteController.Instance.SaveRouletteDataRequest(rouletteListSaveData);
		}
		else if (ExtraItemIdServer != 0 && EquipExploreSkillIdServer == 3002)
		{
			IRouletteListSaveData rouletteListSaveData2 = GetRouletteListSaveData();
			rouletteListSaveData2.EquipExploreSkillId = 3001;
			RouletteController.Instance.SaveRouletteDataRequest(rouletteListSaveData2);
		}
	}

	public override bool IsActivate()
	{
		return true;
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
	}

	public override bool IsRouletteReplace()
	{
		if (ReplaceId.HasValue)
		{
			return true;
		}
		return false;
	}

	public bool SetExtraItemIdReplace(int itemId)
	{
		if (!IsRouletteReplace())
		{
			return false;
		}
		ExtraItemIdReplace = itemId;
		return true;
	}

	public override bool IsRouletteOpen()
	{
		return FunctionModel.Instance.IsOpen(10026);
	}

	public override bool IsMainRouletteCanOpenView(bool checkTips)
	{
		return RouletteModel.Instance.IsExploreRouletteOpen(checkTips);
	}

	public override Dictionary<ERouletteGridType, List<AssemblyGridData>> CreateAssemblyGridData()
	{
		return new Dictionary<ERouletteGridType, List<AssemblyGridData>>
		{
			{
				ERouletteGridType.Explore,
				CreateAllAssemblyDataExplore()
			},
			{
				ERouletteGridType.EquipItem,
				CreateAllAssemblyDataEquipItem()
			}
		};
	}

	public override int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay)
	{
		switch (type)
		{
		case ERouletteGridType.Explore:
			if (useDisplay)
			{
				List<int> rouletteIdList = GetRouletteIdList();
				if (index >= 0 && index < rouletteIdList.Count)
				{
					return rouletteIdList[index];
				}
				return null;
			}
			if (index >= 0 && index < RouletteIdListServer.Count)
			{
				return RouletteIdListServer[index];
			}
			return null;
		case ERouletteGridType.EquipItem:
			if (useDisplay)
			{
				return GetExtraItemId();
			}
			return ExtraItemIdServer;
		default:
			return null;
		}
	}

	public override RouletteMainViewProxyBase GetRouletteMainViewProxy()
	{
		return new RouletteMainViewProxy();
	}

	public override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return ExploreRouletteMap;
	}

	private void InitExploreRouletteReplaceConfig()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ReplaceTagId2ReplaceId.Clear();
		RelatedTagIdPriorityList.Clear();
		RelatedTagIdExistPriorityList.Clear();
		IReadOnlyList<ExploreRouletteReplace> allReplaceConfig = RouletteConfig.Instance.GetAllReplaceConfig();
		List<IRouletteReplaceParam> list = new List<IRouletteReplaceParam>();
		foreach (ExploreRouletteReplace item2 in allReplaceConfig)
		{
			ExploreRouletteReplace current = item2;
			for (int i = 0; i < current.TagsInForceLength; i++)
			{
				string text = current.TagsInForce(i);
				int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
				if (tagIdByName == 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ReplaceId", current.Id);
					buffer[1] = ("tagName", text);
					instance.Error((ELogModule)61, (ELogAuthor)38, "[ExploreRoulette] 探索工具轮盘替换配置Tag不存在,请检查配置", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					RouletteReplaceParam item = new RouletteReplaceParam
					{
						TagId = tagIdByName,
						SortId = current.Priority,
						ReplaceId = current.Id
					};
					list.Add(item);
					ReplaceTagId2ReplaceId.Add(tagIdByName, current.Id);
				}
			}
		}
		list.Sort((IRouletteReplaceParam a, IRouletteReplaceParam b) => a.SortId - b.SortId);
		foreach (IRouletteReplaceParam item3 in list)
		{
			RelatedTagIdPriorityList.Add(item3.TagId);
			RelatedTagIdExistPriorityList.Add(item: false);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		StopListenRelatedTags();
		ListenRelatedTags(newEntity);
	}

	private void ListenRelatedTags(EntityHandle? entityHandle)
	{
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleTagComponent>() : null);
		}
		RoleTagComponent roleTagComponent = (RoleTagComponent)obj;
		StopListenRelatedTags();
		List<int> relatedTagIdPriorityList = RelatedTagIdPriorityList;
		List<bool> relatedTagIdExistPriorityList = RelatedTagIdExistPriorityList;
		for (int i = 0; i < relatedTagIdPriorityList.Count; i++)
		{
			int tagId = relatedTagIdPriorityList[i];
			roleTagComponent?.AddTagAddOrRemoveListener(tagId, OnRelatedTagAddOrRemove);
			relatedTagIdExistPriorityList[i] = roleTagComponent?.HasTag(tagId) ?? false;
		}
		RelatedTagEntityHandle = entityHandle;
		RefreshReplaceConfig(relatedTagIdPriorityList, relatedTagIdExistPriorityList);
	}

	protected void StopListenRelatedTags()
	{
		EntityHandle relatedTagEntityHandle = RelatedTagEntityHandle;
		if (relatedTagEntityHandle == null)
		{
			return;
		}
		WorldEntity? entity = relatedTagEntityHandle.Entity;
		RoleTagComponent roleTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<RoleTagComponent>() : null);
		if (roleTagComponent != null)
		{
			foreach (int relatedTagIdPriority in RelatedTagIdPriorityList)
			{
				roleTagComponent.RemoveTagAddOrRemoveListener(relatedTagIdPriority, OnRelatedTagAddOrRemove);
			}
		}
		RelatedTagEntityHandle = null;
	}

	private void OnRelatedTagAddOrRemove(int tagId, bool tagExist)
	{
		EntityHandle? relatedTagEntityHandle = RelatedTagEntityHandle;
		object obj;
		if (relatedTagEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = relatedTagEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleTagComponent>() : null);
		}
		if (obj != null)
		{
			List<int> relatedTagIdPriorityList = RelatedTagIdPriorityList;
			List<bool> relatedTagIdExistPriorityList = RelatedTagIdExistPriorityList;
			int num = relatedTagIdPriorityList.IndexOf(tagId);
			if (num >= 0)
			{
				relatedTagIdExistPriorityList[num] = tagExist;
			}
			RefreshReplaceConfig(relatedTagIdPriorityList, relatedTagIdExistPriorityList);
		}
	}

	private void RefreshReplaceConfig(List<int> tagIdList, List<bool> existList)
	{
		for (int i = 0; i < existList.Count; i++)
		{
			if (existList[i])
			{
				int tagId = tagIdList[i];
				ActiveReplaceConfig(tagId);
				return;
			}
		}
		DisActiveReplaceConfig();
	}

	private void ActiveReplaceConfig(int tagId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		if (!ReplaceTagId2ReplaceId.TryGetValue(tagId, out var value) || ReplaceId == value)
		{
			return;
		}
		ReplaceId = value;
		Nullable replaceConfigById = RouletteConfig.Instance.GetReplaceConfigById(value);
		if (replaceConfigById.HasValue)
		{
			RouletteIdListReplace.Clear();
			ExploreRouletteReplace value2 = replaceConfigById.Value;
			int[] rouletteSkillIdListArray = value2.GetRouletteSkillIdListArray();
			int num = 8;
			if (num > rouletteSkillIdListArray.Length)
			{
				num = rouletteSkillIdListArray.Length;
			}
			List<int> list = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(rouletteSkillIdListArray[i]);
			}
			RouletteIdListReplace.AddRange(list);
			int count = RouletteIdListReplace.Count;
			for (int j = 0; j < 8 - count; j++)
			{
				RouletteIdListReplace.Add(0);
			}
			int? extraItemIdReplaceOverride = ActiveExtraItemIdProxy.GetExtraItemIdReplaceOverride();
			int? num2 = extraItemIdReplaceOverride;
			int value3;
			if (!num2.HasValue)
			{
				value2 = replaceConfigById.Value;
				value3 = value2.RouletteItemId;
			}
			else
			{
				value3 = num2.GetValueOrDefault();
			}
			int? num3 = value3;
			if (!extraItemIdReplaceOverride.HasValue && num3.HasValue && num3.Value != 0 && InventoryModel.Instance.GetItemCountByConfigId(num3.Value) <= 0)
			{
				num3 = 0;
			}
			ExtraItemIdReplace = num3.GetValueOrDefault();
			RecordEquipExploreSkillId = EquipExploreSkillIdServer;
			value2 = replaceConfigById.Value;
			int? num4 = value2.ReplaceSkillId;
			if (num4.HasValue && num4.Value != 0 && IsFirstExplorePriority() && !RecallQuestModel.Instance.CacheRecallExploreSkillId.HasValue)
			{
				CharacterExploreModel.Instance.SetExploreSkillId(num4.Value, EExploreSkillLayer.Roulette, "ActiveReplaceConfig");
				RouletteController.Instance.ExploreSkillSetRequest(num4.Value, null, autoChange: true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("ReplaceId", ReplaceId);
			buffer[1] = ("ReplaceSkillId", num4);
			buffer[2] = ("ReplaceItemId", num3);
			buffer[3] = ("RestoreSkillId", RecordEquipExploreSkillId);
			instance.Info((ELogModule)61, (ELogAuthor)38, "[ExploreRoulette] 进入替换模式", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void DisActiveReplaceConfig()
	{
		if (ReplaceId.HasValue)
		{
			ReplaceId = null;
			int recordEquipExploreSkillId = RecordEquipExploreSkillId;
			if (recordEquipExploreSkillId != 0 && IsFirstExplorePriority() && !RecallQuestModel.Instance.CacheRecallExploreSkillId.HasValue)
			{
				CharacterExploreModel.Instance.SetExploreSkillId(recordEquipExploreSkillId, EExploreSkillLayer.Roulette, "DisActiveReplaceConfig");
				RouletteController.Instance.ExploreSkillSetRequest(recordEquipExploreSkillId, null, autoChange: true);
			}
			Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "[ExploreRoulette] 退出替换模式", new ReadOnlySpan<(string, object)>(("RestoreSkillId", (object)recordEquipExploreSkillId)));
			RecordEquipExploreSkillId = 0;
		}
	}

	private bool CheckIsSpecialItem()
	{
		if (GetExtraItemId() == 0)
		{
			return false;
		}
		return SpecialItemController.Instance.IsSpecialItem(GetExtraItemId());
	}

	private List<AssemblyGridData> CreateAllAssemblyDataExplore()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		List<AssemblyExploreGridData> list = new List<AssemblyExploreGridData>();
		foreach (KeyValuePair<int, ExploreTools> item in RouletteModel.Instance.UnlockExploreSkillDataMap)
		{
			int key = item.Key;
			ExploreTools value = item.Value;
			if (!NoLinq.Contains<int>(value.GetRouletteTypeBytes(), (int)RouletteType) || !value.CanAssemblyShow)
			{
				continue;
			}
			AssemblyExploreGridData assemblyExploreGridData = new AssemblyExploreGridData();
			assemblyExploreGridData.GridType = ERouletteGridType.Explore;
			assemblyExploreGridData.IconPath = value.BackGround;
			if (value.PhantomSkillId == 7013)
			{
				Nullable config = ConfigExploreToolsByPhantomSkillId.GetConfig(RouletteModel.Instance.GetCurrentAreaVehicleId(), true);
				if (config.HasValue)
				{
					ExploreTools value2 = config.Value;
					assemblyExploreGridData.IconPath = value2.BackGround;
				}
			}
			assemblyExploreGridData.Name = value.Name;
			assemblyExploreGridData.Id = key;
			int? sort = value.GetSort((int)RouletteType);
			if (sort.HasValue && sort.Value > 0)
			{
				assemblyExploreGridData.SortId = sort.Value;
			}
			else
			{
				assemblyExploreGridData.SortId = 0;
			}
			list.Add(assemblyExploreGridData);
		}
		list.Sort((AssemblyExploreGridData a, AssemblyExploreGridData b) => a.SortId - b.SortId);
		return new List<AssemblyGridData>(list);
	}

	private List<AssemblyGridData> CreateAllAssemblyDataEquipItem()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		List<AssemblyEquipItemGridData> list = new List<AssemblyEquipItemGridData>();
		ItemInfo value2;
		foreach (CommonItemData item in InventoryModel.Instance.GetCommonItemByItemType(InventoryDefine.EItemType.SpecialItem))
		{
			Nullable config = SpecialItemConfig.Instance.GetConfig(item.GetConfigId());
			if (!config.HasValue)
			{
				continue;
			}
			SpecialItem value = config.Value;
			if (value.SpecialItemType == 0)
			{
				SpecialItemController instance = SpecialItemController.Instance;
				value = config.Value;
				if (instance.IsSpecialItemCanShowOrEquipInRoulette(value.Id, ERouletteType.Explore))
				{
					AssemblyEquipItemGridData assemblyEquipItemGridData = new AssemblyEquipItemGridData();
					assemblyEquipItemGridData.Id = item.GetConfigId();
					assemblyEquipItemGridData.GridType = ERouletteGridType.EquipItem;
					value2 = item.GetConfig().As<ItemInfo>().Value;
					assemblyEquipItemGridData.Name = value2.Name;
					assemblyEquipItemGridData.ItemNum = item.GetCount();
					assemblyEquipItemGridData.ItemType = InventoryDefine.EItemType.SpecialItem;
					assemblyEquipItemGridData.SortId = item.GetSortIndex();
					assemblyEquipItemGridData.QualityId = item.GetQuality();
					list.Add(assemblyEquipItemGridData);
				}
			}
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("Roulette_EquipItem_ShowTypeList");
		if (intArrayConfig == null)
		{
			return new List<AssemblyGridData>(list);
		}
		foreach (CommonItemData item2 in InventoryModel.Instance.GetCommonItemByItemType(InventoryDefine.EItemType.Common))
		{
			value2 = item2.GetConfig().As<ItemInfo>().Value;
			int itemBuffType = value2.ItemBuffType;
			if (NoLinq.Contains<int>((IEnumerable<int>)intArrayConfig, itemBuffType))
			{
				AssemblyEquipItemGridData assemblyEquipItemGridData2 = new AssemblyEquipItemGridData();
				assemblyEquipItemGridData2.Id = item2.GetConfigId();
				assemblyEquipItemGridData2.GridType = ERouletteGridType.EquipItem;
				value2 = item2.GetConfig().As<ItemInfo>().Value;
				assemblyEquipItemGridData2.Name = value2.Name;
				assemblyEquipItemGridData2.ItemNum = item2.GetCount();
				assemblyEquipItemGridData2.ItemType = InventoryDefine.EItemType.Common;
				assemblyEquipItemGridData2.SortId = item2.GetSortIndex();
				assemblyEquipItemGridData2.QualityId = item2.GetQuality();
				list.Add(assemblyEquipItemGridData2);
			}
		}
		return new List<AssemblyGridData>(list);
	}
}
