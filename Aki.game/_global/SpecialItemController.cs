using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Ui;
using UnrealEngine;

[TickController(0)]
public class SpecialItemController : UiControllerBase
{
	private List<(int ConfigId, EntityHandle? EntityHandle)> RecordListForRefreshSpecialItemAllowReqUse = new List<(int, EntityHandle)>();

	private readonly List<SpecialItemDefine.ESpecialItemType> DivingAllowedItemTypes;

	private readonly Action OnChangeModeFinish;

	private static SpecialItemController? _Instance;

	public static SpecialItemController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, OnItemUse);
		EventSystem.Instance.Add<int, int>(EEventName.OnSpecialItemUse, OnSpecialItemUse);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemNotify, OnAddSpecialItem);
		EventSystem.Instance.Add<int?>(EEventName.OnSpecialItemUpdate, OnSpecialItemUpdate);
		EventSystem.Instance.Add<int, bool>(EEventName.EquipAndSwitchSpecialItem, EquipAndSwitchSpecialItem);
		EventSystem.Instance.Add<int>(EEventName.UnEquipSpecialItem, OnUnEquipSpecialItem);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, OnChangeModeFinish);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Remove(EEventName.OnSpecialItemUse, (Delegate)new Action<int, int>(OnSpecialItemUse));
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemNotify, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddSpecialItem));
		EventSystem.Instance.Remove(EEventName.OnSpecialItemUpdate, (Delegate)new Action<int?>(OnSpecialItemUpdate));
		EventSystem.Instance.Remove(EEventName.EquipAndSwitchSpecialItem, (Delegate)new Action<int, bool>(EquipAndSwitchSpecialItem));
		EventSystem.Instance.Remove(EEventName.UnEquipSpecialItem, (Delegate)new Action<int>(OnUnEquipSpecialItem));
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, OnChangeModeFinish);
	}

	protected override bool OnInit()
	{
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override void OnTick(float delta)
	{
		((ControllerBase)this).PauseTick();
		RefreshSpecialItemAllowReqUse();
	}

	private void RecordToRefreshSpecialItemAllowReqUse(int configId, EntityHandle? entityHandle)
	{
		foreach (var item in RecordListForRefreshSpecialItemAllowReqUse)
		{
			if (item.ConfigId == configId && object.Equals(item.EntityHandle, entityHandle))
			{
				return;
			}
		}
		RecordListForRefreshSpecialItemAllowReqUse.Add((configId, entityHandle));
		((ControllerBase)this).ResumeTick();
	}

	private void RefreshSpecialItemAllowReqUse()
	{
		if (RecordListForRefreshSpecialItemAllowReqUse.Count == 0)
		{
			return;
		}
		if (RecordListForRefreshSpecialItemAllowReqUse.Count > 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Count", RecordListForRefreshSpecialItemAllowReqUse.Count);
			buffer[1] = ("List", RecordListForRefreshSpecialItemAllowReqUse);
			instance.Warn((ELogModule)54, (ELogAuthor)40, "RefreshSpecialItemAllowReqUse单Tick派发次数过多，可能存在性能问题", (ReadOnlySpan<(string, object)>)buffer);
		}
		List<(int ConfigId, EntityHandle? EntityHandle)> recordListForRefreshSpecialItemAllowReqUse = RecordListForRefreshSpecialItemAllowReqUse;
		RecordListForRefreshSpecialItemAllowReqUse = new List<(int, EntityHandle)>();
		foreach (var (p, p2) in recordListForRefreshSpecialItemAllowReqUse)
		{
			EventSystem.Instance.Emit(EEventName.OnRefreshSpecialItemAllowReqUse, p, p2);
		}
	}

	private void OnSpecialItemUpdate(int? configId)
	{
		if (!configId.HasValue)
		{
			StopListenSpecialItemRelatedTags();
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		ListenSpecialItemRelatedTags(configId.Value, getCurrentEntity);
	}

	public bool IsSpecialItem(int configId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (configId == 0)
		{
			return false;
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(configId);
		if (itemConfig.HasValue)
		{
			ItemInfo valueOrDefault = itemConfig.GetValueOrDefault();
			if (valueOrDefault.SpecialItem)
			{
				return true;
			}
		}
		return false;
	}

	public bool AllowReqUseSpecialItem(int configId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = SpecialItemConfig.Instance.GetConfig(configId);
		if (!config.HasValue)
		{
			return false;
		}
		SpecialItem value = config.Value;
		if (!value.UseInstance && GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		value = config.Value;
		if (!value.UseInMultiMode && GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null)
		{
			value = config.Value;
			return value.AllowTags().Length == 0;
		}
		int num = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"];
		value = config.Value;
		string[] array = value.AllowTags();
		for (int i = 0; i < array.Length; i++)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(array[i]);
			if (!baseTagComponent.HasTag(tagIdByName) && (tagIdByName != num || !IsDivingAllowedAsGround(configId)))
			{
				return false;
			}
		}
		value = config.Value;
		array = value.BanTags();
		for (int i = 0; i < array.Length; i++)
		{
			int tagIdByName2 = GameplayTagUtils.GetTagIdByName(array[i]);
			if (baseTagComponent.HasTag(tagIdByName2))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsDivingAllowedItem(int configId)
	{
		return DivingAllowedItemTypes.Contains((SpecialItemDefine.ESpecialItemType)configId);
	}

	private bool IsDivingAllowedAsGround(int configId)
	{
		if (!IsDivingAllowedItem(configId))
		{
			return false;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		return ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CharacterDivingComponent>()?.IsDivingMode()) == true;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		int? tagWatchedItemId = SpecialItemModel.Instance.TagWatchedItemId;
		if (tagWatchedItemId.HasValue && tagWatchedItemId != 0)
		{
			StopListenSpecialItemRelatedTags();
			ListenSpecialItemRelatedTags(tagWatchedItemId.Value, newEntity);
			RecordToRefreshSpecialItemAllowReqUse(tagWatchedItemId.Value, newEntity);
		}
	}

	public void ListenSpecialItemRelatedTags(int configId, EntityHandle? entityHandle)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSpecialItem(configId))
		{
			return;
		}
		Nullable config = SpecialItemConfig.Instance.GetConfig(configId);
		if (config.HasValue)
		{
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
			BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
			StopListenSpecialItemRelatedTags();
			SpecialItem value = config.Value;
			string[] array = value.AllowTags();
			for (int i = 0; i < array.Length; i++)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(array[i]);
				baseTagComponent?.AddTagAddOrRemoveListener(tagIdByName, OnSpecialItemRelatedTagAddOrRemove);
				SpecialItemModel.Instance.WatchedAllowTagIds.Add(tagIdByName);
			}
			value = config.Value;
			array = value.BanTags();
			for (int i = 0; i < array.Length; i++)
			{
				int tagIdByName2 = GameplayTagUtils.GetTagIdByName(array[i]);
				baseTagComponent?.AddTagAddOrRemoveListener(tagIdByName2, OnSpecialItemRelatedTagAddOrRemove);
				SpecialItemModel.Instance.WatchedBanTagIds.Add(tagIdByName2);
			}
			WorldEntity worldEntity = entityHandle?.Entity;
			if (worldEntity != null && IsDivingAllowedItem(configId))
			{
				EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(worldEntity, EEventName.CharMovementModeChanged, OnSpecialItemMovementModeChanged);
			}
			SpecialItemModel.Instance.TagWatchedItemId = configId;
			SpecialItemModel.Instance.TagWatchedEntityHandle = entityHandle;
		}
	}

	public void StopListenSpecialItemRelatedTags()
	{
		SpecialItemModel instance = SpecialItemModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? tagWatchedEntityHandle = instance.TagWatchedEntityHandle;
			if (tagWatchedEntityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = tagWatchedEntityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null)
		{
			foreach (int watchedAllowTagId in SpecialItemModel.Instance.WatchedAllowTagIds)
			{
				baseTagComponent.RemoveTagAddOrRemoveListener(watchedAllowTagId, OnSpecialItemRelatedTagAddOrRemove);
			}
		}
		SpecialItemModel.Instance.WatchedAllowTagIds.Clear();
		if (baseTagComponent != null)
		{
			foreach (int watchedBanTagId in SpecialItemModel.Instance.WatchedBanTagIds)
			{
				baseTagComponent.RemoveTagAddOrRemoveListener(watchedBanTagId, OnSpecialItemRelatedTagAddOrRemove);
			}
		}
		SpecialItemModel.Instance.WatchedBanTagIds.Clear();
		WorldEntity worldEntity = SpecialItemModel.Instance.TagWatchedEntityHandle?.Entity;
		if (worldEntity != null && EventSystem.Instance.HasWithTarget<int, EMovementMode, EMovementMode, byte, byte>(worldEntity, EEventName.CharMovementModeChanged, OnSpecialItemMovementModeChanged))
		{
			EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(worldEntity, EEventName.CharMovementModeChanged, OnSpecialItemMovementModeChanged);
		}
		SpecialItemModel.Instance.TagWatchedItemId = 0;
		SpecialItemModel.Instance.TagWatchedEntityHandle = null;
	}

	private void OnSpecialItemRelatedTagAddOrRemove(int tagId, bool tagExist)
	{
		int? tagWatchedItemId = SpecialItemModel.Instance.TagWatchedItemId;
		EntityHandle tagWatchedEntityHandle = SpecialItemModel.Instance.TagWatchedEntityHandle;
		if (tagWatchedItemId.HasValue && tagWatchedItemId != 0)
		{
			RecordToRefreshSpecialItemAllowReqUse(tagWatchedItemId.Value, tagWatchedEntityHandle);
		}
	}

	private void OnSpecialItemMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		bool num = (int)prevMovementMode == 6 && prevCustomMode == 18;
		bool flag = (int)newMovementMode == 6 && newCustomMode == 18;
		if (num != flag)
		{
			int? tagWatchedItemId = SpecialItemModel.Instance.TagWatchedItemId;
			EntityHandle tagWatchedEntityHandle = SpecialItemModel.Instance.TagWatchedEntityHandle;
			if (tagWatchedItemId.HasValue && tagWatchedItemId != 0)
			{
				RecordToRefreshSpecialItemAllowReqUse(tagWatchedItemId.Value, tagWatchedEntityHandle);
			}
		}
	}

	private void OnAddSpecialItem(IReadOnlyList<IProto_NormalItem> itemList)
	{
		foreach (IProto_NormalItem item in itemList)
		{
			if (IsSpecialItem(item.Id))
			{
				EquipSpecialItem(item.Id);
			}
		}
	}

	private void OnSpecialItemUse(int configId, int useCount)
	{
		if (!IsSpecialItem(configId))
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)38, "特殊道具不存在,请检查是否配置t.特殊道具", new ReadOnlySpan<(string, object)>(("Id", (object)configId)));
		}
		else if (SpecialItemDefine.SpecialItemIdSet.Contains((SpecialItemDefine.ESpecialItemType)configId))
		{
			SpecialItemLogicBase specialItemLogic = SpecialItemModel.Instance.GetSpecialItemLogic((SpecialItemDefine.ESpecialItemType)configId);
			if (specialItemLogic.CheckUseCondition())
			{
				specialItemLogic.OnUse();
			}
		}
	}

	private void EquipAndSwitchSpecialItem(int configId, bool needSwitch)
	{
		EquipSpecialItem(configId, needSwitch);
	}

	private void OnUnEquipSpecialItem(int configId)
	{
		UnEquipSpecialItem(configId);
	}

	public bool EquipSpecialItem(int configId, bool needSwitch = true, bool needTips = true, EExploreSkillLayer layer = EExploreSkillLayer.Roulette)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		ERouletteType rouletteType = RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType;
		if (!RouletteModel.Instance.IsExploreRouletteOpen())
		{
			return false;
		}
		Nullable config = SpecialItemConfig.Instance.GetConfig(configId);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)38, "特殊道具不存在,请检查是否配置t.特殊道具", new ReadOnlySpan<(string, object)>(("Id", (object)configId)));
			return false;
		}
		SpecialItem value = config.Value;
		if (value.SpecialItemType != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", configId);
			ref(string, object) reference = ref buffer[1];
			value = config.Value;
			reference = ("SpecialItemType", value.SpecialItemType);
			instance.Info((ELogModule)54, (ELogAuthor)38, "特殊道具配置类型无法装备", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (InventoryModel.Instance.GetItemCountByConfigId(configId) <= 0)
		{
			Log.Instance.Info((ELogModule)54, (ELogAuthor)38, "背包中没有对应特殊道具,无法切换", new ReadOnlySpan<(string, object)>(("Id", (object)configId)));
			return false;
		}
		if (!IsSpecialItemCanShowOrEquipInRoulette(configId, rouletteType))
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)121, $"该特殊道具（id = {configId}）不可装备在该类型的轮盘上（type = {rouletteType}）", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (SpecialItemModel.Instance.GetEquipSpecialItemId() != configId)
		{
			RouletteController.Instance.SaveExploreRouletteExtraItemId(configId, (bool success) =>
			{
				if (success)
				{
					if (needSwitch)
					{
						RouletteController.Instance.EquipItemSetRequest(configId, null, layer);
					}
					if (needTips)
					{
						ScrollingTipsController.Instance.ShowTipsById("ItemEquiped");
					}
				}
			}, rouletteType);
			return true;
		}
		if (needSwitch)
		{
			RouletteController.Instance.EquipItemSetRequest(configId, null, layer);
		}
		return true;
	}

	public void UnEquipSpecialItem(int configId)
	{
		ERouletteType rouletteType = RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType;
		if (SpecialItemModel.Instance.GetEquipSpecialItemId() == configId)
		{
			RouletteController.Instance.SaveExploreRouletteExtraItemId(0, null, rouletteType);
		}
	}

	public bool AutoEquipOrUnEquipSpecialItem(int configId)
	{
		if (SpecialItemModel.Instance.GetEquipSpecialItemId() == configId)
		{
			UnEquipSpecialItem(configId);
			return false;
		}
		ERouletteType rouletteType = RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType;
		if (!IsSpecialItemCanShowOrEquipInRoulette(configId, rouletteType))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WheelMechaTips004");
			return false;
		}
		return EquipSpecialItem(configId);
	}

	private void OnItemUse(int configId, int useCount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(configId);
		ItemInfo value = itemConfig.Value;
		if (value.Parameters().Count != 0 && IsSpecialItem(configId))
		{
			value = itemConfig.Value;
			if (value.Parameters().TryGetValue(21, out var value2))
			{
				HandleItemUseExploreSkill(configId, useCount, value2);
			}
		}
	}

	private void HandleItemUseExploreSkill(int configId, int useCount, int exploreSkillId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			CharacterSkillComponent component = ((Entity)entity).GetComponent<CharacterSkillComponent>();
			if (((EntityComponent)component).Valid)
			{
				component.BeginSkillAsync(exploreSkillId, new SkillParam
				{
					Reason = "Explore skill item: UseSkill"
				});
			}
		}
	}

	public bool IsSpecialItemCanShowOrEquipInRoulette(int specialItemConfigId, ERouletteType rouletteType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = SpecialItemConfig.Instance.GetConfig(specialItemConfigId);
		if (!config.HasValue)
		{
			return false;
		}
		SpecialItem value = config.Value;
		int[] exploreRouletteTypesToShowArray = value.GetExploreRouletteTypesToShowArray();
		if (exploreRouletteTypesToShowArray == null || exploreRouletteTypesToShowArray.Length == 0)
		{
			return rouletteType == ERouletteType.Explore;
		}
		for (int i = 0; i < exploreRouletteTypesToShowArray.Length; i++)
		{
			if (exploreRouletteTypesToShowArray[i] == (int)rouletteType)
			{
				return true;
			}
		}
		return false;
	}

	public static SpecialItemController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SpecialItemController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpecialItemController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SpecialItemController()
	{
		int num = 1;
		List<SpecialItemDefine.ESpecialItemType> list = new List<SpecialItemDefine.ESpecialItemType>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = SpecialItemDefine.ESpecialItemType.EntityCamera;
		DivingAllowedItemTypes = list;
		OnChangeModeFinish = () =>
		{
			int? tagWatchedItemId = SpecialItemModel.Instance.TagWatchedItemId;
			EntityHandle tagWatchedEntityHandle = SpecialItemModel.Instance.TagWatchedEntityHandle;
			if (tagWatchedItemId.HasValue && tagWatchedItemId != 0)
			{
				Instance.RecordToRefreshSpecialItemAllowReqUse(tagWatchedItemId.Value, tagWatchedEntityHandle);
			}
		};
		base._002Ector();
	}
}
