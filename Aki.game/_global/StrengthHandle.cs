using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;

public class StrengthHandle : HudUnitHandleBase
{
	private readonly Stat ChangeRoleStat = Stat.Create("[ChangeRole]StrengthHandle", "", "");

	private readonly Stat ListenTagStat = Stat.Create("[StrengthHandle]ListenTag", "", "");

	private static readonly int FlyTag = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"];

	private static readonly int FlyStrengthTag = GameplayTagDefine.EGameplayTagId["功能.功能制作.翱翔体力显示"];

	private static readonly int MotorcycleFlyTag = GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态.翱翔"];

	private StrengthUnit? StrengthUnit;

	private int CurrentEntityId;

	private EntityHandle? CurrentEntity;

	private BaseTagComponent? TagComponent;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly List<EStrengthItemType> ExtraStrengthItemList = new List<EStrengthItemType>();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> ConfigTagMap = new Dictionary<int, string>();

	[StaticVariableRuleIgnore]
	private static readonly List<int> ConfigTagArray = new List<int>();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, (float x, float y)> ConfigCacheMap = new Dictionary<string, (float, float)>();

	[StaticVariableRuleIgnore]
	private static bool HasInitTagConfig = false;

	private string? CurOffsetConfig;

	protected static void InitOffsetTagConfig()
	{
		if (HasInitTagConfig)
		{
			return;
		}
		HasInitTagConfig = true;
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("StrengthUnitOffsetTags");
		IReadOnlyList<string> stringArrayConfig2 = ConfigCommonParamById.GetStringArrayConfig("StrengthUnitOffsetConfigNames");
		if (stringArrayConfig == null || stringArrayConfig2 == null || stringArrayConfig.Count != stringArrayConfig2.Count)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)114, "[StrengthHandle] 偏移Tag数量与配置数量不匹配", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < stringArrayConfig.Count; i++)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(stringArrayConfig[i]);
			if (ConfigTagMap.ContainsKey(tagIdByName))
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)114, "[StrengthHandle] 偏移Tag重复匹配", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			ConfigTagArray.Add(tagIdByName);
			ConfigTagMap[tagIdByName] = stringArrayConfig2[i];
		}
	}

	protected override void OnInitialize()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		InitOffsetTagConfig();
		UniTaskExtensions.ContinueWith<StrengthUnit>(NewHudUnit<StrengthUnit>(typeof(StrengthUnit), "UiItem_PhysicalBar"), (Action<StrengthUnit>)((StrengthUnit unit) =>
		{
			StrengthUnit = unit;
			if (StrengthUnit != null)
			{
				BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
				if (curRoleData == null)
				{
					StrengthUnit.SetVisible(bVisible: false);
				}
				else
				{
					RefreshAfterStrengthUnitCreate();
					AddEntityEvents(curRoleData);
					StrengthUnit.RefreshRoleData(curRoleData);
					UpdateStrengthUnitByRole(curRoleData);
				}
			}
		}));
	}

	protected override void OnDestroyed()
	{
		StrengthUnit = null;
		if (CurrentEntity != null)
		{
			RemoveEntity(CurrentEntity);
		}
		base.OnDestroyed();
	}

	public override void OnShowHud()
	{
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.Add<EStrengthItemType>(EEventName.AddStrengthItem, OnAddStrengthItem);
		EventSystem.Instance.Add<EStrengthItemType>(EEventName.RemoveStrengthItem, OnRemoveStrengthItem);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.Remove<EStrengthItemType>(EEventName.AddStrengthItem, OnAddStrengthItem);
		EventSystem.Instance.Remove<EStrengthItemType>(EEventName.RemoveStrengthItem, OnRemoveStrengthItem);
		EventSystem.Instance.RemoveAllTargetUseKey(this);
	}

	private void OnAddStrengthItem(EStrengthItemType strengthItemType)
	{
		if (!ExtraStrengthItemList.Contains(strengthItemType))
		{
			ExtraStrengthItemList.Add(strengthItemType);
		}
		if (StrengthUnit != null)
		{
			StrengthUnit.AddStrengthItem(strengthItemType);
		}
	}

	private void OnRemoveStrengthItem(EStrengthItemType strengthItemType)
	{
		int num = ExtraStrengthItemList.IndexOf(strengthItemType);
		if (num >= 0)
		{
			ExtraStrengthItemList.RemoveAt(num);
		}
		if (StrengthUnit != null)
		{
			StrengthUnit.RemoveStrengthItem(strengthItemType);
		}
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null)
		{
			if (CurrentEntity != null)
			{
				RemoveEntity(CurrentEntity);
			}
			StrengthUnit?.SetVisible(bVisible: false);
			return;
		}
		if (CurrentEntity != null)
		{
			RemoveEntity(CurrentEntity);
		}
		else
		{
			StrengthUnit?.SetVisible(bVisible: true);
		}
		AddEntityEvents(curRoleData);
		if (StrengthUnit != null)
		{
			StrengthUnit.RefreshRoleData(curRoleData);
			UpdateStrengthUnitByRole(curRoleData);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (CurrentEntityId == handle.Id)
		{
			RemoveEntity(handle);
		}
	}

	private void RemoveEntity(EntityHandle handle)
	{
		RemoveEntityEvents(handle);
		CurrentEntityId = 0;
		CurrentEntity = null;
		TagComponent = null;
	}

	private void AddEntityEvents(BattleUiRoleData roleData)
	{
		int id = roleData.EntityHandle.Id;
		if (CurrentEntityId == id)
		{
			return;
		}
		CurrentEntityId = id;
		CurrentEntity = roleData.EntityHandle;
		EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, roleData.EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		BaseTagComponent baseTagComponent = (TagComponent = roleData.GameplayTagComponent);
		if (baseTagComponent == null)
		{
			return;
		}
		ListenForTagAddOrRemove(baseTagComponent, FlyTag, OnFlyTagChanged);
		ListenForTagAddOrRemove(baseTagComponent, FlyStrengthTag, OnFlyStrengthTagChanged);
		ListenForTagAddOrRemove(baseTagComponent, MotorcycleFlyTag, OnMotorcycleFlyTagChanged);
		ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏体力条"], OnHideChanged, checkExistImmediately: true);
		ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.第一人称"], OnChangeToFirstPerson, checkExistImmediately: true);
		ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["功能.功能制作.越肩模式"], OnOverShoulderView, checkExistImmediately: true);
		foreach (KeyValuePair<int, string> item in ConfigTagMap)
		{
			ListenForTagAddOrRemove(baseTagComponent, item.Key, OnOffsetTagChange, checkExistImmediately: true);
		}
	}

	private void RemoveEntityEvents(EntityHandle handle)
	{
		if (!handle.Valid || CurrentEntityId != handle.Id)
		{
			return;
		}
		EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, OnRemoveEntity);
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	private void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int tagId, Action<int, bool> callback, bool checkExistImmediately = false)
	{
		if (checkExistImmediately)
		{
			callback(tagId, tagComponent.HasTag(tagId));
		}
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke, ListenTagStat);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void OnHideChanged(int tagId, bool tagExists)
	{
		StrengthUnit?.SetVisible(!tagExists, 1);
	}

	private void OnChangeToFirstPerson(int tagId, bool tagExists)
	{
		StrengthUnit?.SetFirstPersonState(tagExists);
	}

	private void OnOverShoulderView(int tagId, bool tagExists)
	{
		StrengthUnit?.SetOverShoulderState(tagExists);
	}

	private void OnOffsetTagChange(int tagId, bool tagExists)
	{
		RefreshUnitScreenOffset();
	}

	private void RefreshUnitScreenOffset()
	{
		foreach (int item in ConfigTagArray)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(item))
			{
				SetScreenOffset(ConfigTagMap[item]);
				return;
			}
		}
		SetScreenOffset(null);
	}

	private void SetScreenOffset(string? configName)
	{
		if (CurOffsetConfig == configName)
		{
			return;
		}
		if (configName == null)
		{
			StrengthUnit?.SetScreenOffset(0f, 0f);
			CurOffsetConfig = null;
			return;
		}
		CurOffsetConfig = configName;
		if (ConfigCacheMap.TryGetValue(configName, out (float, float) value))
		{
			StrengthUnit?.SetScreenOffset(value.Item1, value.Item2);
			return;
		}
		IReadOnlyList<float> readOnlyList = ConfigCommonParamById.GetFloatArrayConfig(configName) ?? new _003C_003Ez__ReadOnlyArray<float>(new float[2]);
		if (readOnlyList.Count >= 2)
		{
			ConfigCacheMap[configName] = (readOnlyList[0], readOnlyList[1]);
			StrengthUnit?.SetScreenOffset(readOnlyList[0], readOnlyList[1]);
		}
		else
		{
			ConfigCacheMap[configName] = (0f, 0f);
			StrengthUnit?.SetScreenOffset(0f, 0f);
		}
	}

	private void OnFlyTagChanged(int tagId, bool tagExists)
	{
		if (StrengthUnit != null)
		{
			RefreshFly();
		}
	}

	private void OnFlyStrengthTagChanged(int tagId, bool tagExists)
	{
		if (StrengthUnit != null)
		{
			RefreshFly();
		}
	}

	private void OnMotorcycleStateChanged(bool isDriving)
	{
		if (StrengthUnit != null)
		{
			RefreshMotorcycle();
		}
	}

	private void OnMotorcycleFlyTagChanged(int tagId, bool tagExists)
	{
		if (StrengthUnit != null)
		{
			RefreshMotorcycleFly();
		}
	}

	private void RefreshFly()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(FlyTag))
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 == null || !tagComponent2.HasTag(FlyStrengthTag))
			{
				StrengthUnit.RemoveStrengthItem(EStrengthItemType.Fly);
				return;
			}
		}
		StrengthUnit.AddStrengthItem(EStrengthItemType.Fly);
	}

	private void RefreshMotorcycle()
	{
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData != null && motorcycleData.LastDriving)
		{
			StrengthUnit.AddStrengthItem(EStrengthItemType.Motorcycle);
		}
		else
		{
			StrengthUnit.RemoveStrengthItem(EStrengthItemType.Motorcycle);
		}
	}

	private void RefreshMotorcycleFly()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(MotorcycleFlyTag))
		{
			StrengthUnit.AddStrengthItem(EStrengthItemType.MotorcycleFly);
		}
		else
		{
			StrengthUnit.RemoveStrengthItem(EStrengthItemType.MotorcycleFly);
		}
	}

	private void RefreshAfterStrengthUnitCreate()
	{
		if (TagComponent == null)
		{
			return;
		}
		foreach (EStrengthItemType extraStrengthItem in ExtraStrengthItemList)
		{
			StrengthUnit.AddStrengthItem(extraStrengthItem);
		}
	}

	private void UpdateStrengthUnitByRole(BattleUiRoleData roleData)
	{
		if (StrengthUnit != null)
		{
			RefreshFly();
			RefreshMotorcycle();
			RefreshMotorcycleFly();
			RefreshUnitScreenOffset();
		}
	}

	public void SetScreenOffsetGM(float x, float y)
	{
		StrengthUnit?.SetScreenOffsetGM(x, y);
	}

	public void ResetScreenOffsetGM()
	{
		StrengthUnit?.ResetScreenOffsetGM();
	}
}
