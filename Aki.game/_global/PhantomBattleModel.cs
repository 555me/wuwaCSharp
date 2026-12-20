using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.PhantomBattle;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class PhantomBattleModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetDragCurve_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public PhantomBattleModel _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleModel CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0115;
					}
					if (CS_0024_003C_003E8__locals5.LoadingCurvePromise == null)
					{
						CS_0024_003C_003E8__locals5.LoadingCurvePromise = new CustomPromise<UCurveFloat>();
						ResourceSystem.Instance.LoadAsync<UCurveFloat>(PhantomBattleConfig.Instance.GetVisionDragCurve(), (Action<UCurveFloat, string>)((UCurveFloat? value, string _) =>
						{
							CS_0024_003C_003E8__locals5.LoadingCurvePromise.SetResult(value);
						}), 100, "Ui.PhantomUi");
					}
					val = CS_0024_003C_003E8__locals5.LoadingCurvePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CGetDragCurve_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val = CS_0024_003C_003E8__locals5.LoadingCurvePromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CGetDragCurve_003Ed__43>(ref val, ref this);
					return;
				}
				goto IL_0115;
				IL_0115:
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<int, PhantomBattleData> RobotDataMap;

	private readonly Dictionary<int, PhantomRoleEquipmentData> BattleDataMap;

	private readonly Dictionary<int, int> PhantomEquipmentRoleMap;

	private readonly Dictionary<int, PhantomBattleInstance> PhantomInstanceMap;

	private readonly Dictionary<int, PhantomBattleData> PhantomBattleDataMap;

	private List<PhantomBattleData> UnEquipVisionArray;

	private bool UnEquipVisionArrayRefreshTag;

	private Dictionary<int, int[]>? FetterGroupMonsterMap;

	public PhantomBattleData? CurrentSelectData;

	public int CurrentEquipmentSelectIndex;

	public int CurrentSelectUniqueId;

	private CustomPromise<UCurveFloat>? LoadingCurvePromise;

	public bool LevelUpConfirmTipsNotShow;

	private FVector PhantomMeshZoom;

	private FVector PhantomMeshLocation;

	private FRotator PhantomMeshRotator;

	private readonly Dictionary<int, int> LevelUpItemData;

	private TItem[] TempSaveItemList;

	private LevelUpPastVisionData? PastVisionLevelUpData;

	private bool VisionLevelUpTag;

	private int CurrentDraggingIndex;

	private int CurrentMaxCost;

	private int[]? UnlockSkin;

	private readonly Dictionary<int, int[]> MonsterSkinMap;

	private readonly Dictionary<int, int> MonsterSkinMonsterIdMap;

	private Dictionary<int, int>? MainAttributeMap;

	private Dictionary<int, int>? MainPercentageAttributeMap;

	private Dictionary<int, int>? SubAttributeMap;

	private Dictionary<int, int>? SubPercentageAttributeMap;

	private Dictionary<int, int>? MainAttributeCostMap;

	private EVisionLevelUpMaterialPutInMode VisionLevelUpMaterialPutInMode;

	private EVisionLevelUpMaterialUseType VisionLevelUpMaterialUseType;

	private EVisionLevelUpIdentify VisionLevelUpIdentify;

	public bool PhantomRefineAcceptIgnore;

	public bool PhantomRefineRejectIgnore;

	private int NeedCameraFocusMethodDisableViewCount;

	private Nullable Fetter;

	public int CurrentSelectFetterGroupId;

	private RecommendData? RecommendData;

	private readonly List<VisionUnlockQualityData> QualityUnlockTips;

	protected PhantomManagerConfigData PhantomConfigData = new PhantomManagerConfigData();

	private static PhantomBattleModel? _Instance;

	public Nullable CurrentSelectedFetter
	{
		get
		{
			return Fetter;
		}
		set
		{
			Fetter = value;
		}
	}

	public RecommendData? PhantomRecommendData => RecommendData;

	public List<VisionUnlockQualityData> QualityUnlockTipsList => QualityUnlockTips;

	public static PhantomBattleModel Instance => _Instance;

	public PhantomBattleModel()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		RobotDataMap = new Dictionary<int, PhantomBattleData>();
		BattleDataMap = new Dictionary<int, PhantomRoleEquipmentData>();
		PhantomEquipmentRoleMap = new Dictionary<int, int>();
		PhantomInstanceMap = new Dictionary<int, PhantomBattleInstance>();
		PhantomBattleDataMap = new Dictionary<int, PhantomBattleData>();
		UnEquipVisionArray = new List<PhantomBattleData>();
		PhantomMeshZoom = new FVector();
		PhantomMeshLocation = new FVector();
		PhantomMeshRotator = new FRotator();
		LevelUpItemData = new Dictionary<int, int>();
		TempSaveItemList = new TItem[0];
		CurrentDraggingIndex = 999;
		MonsterSkinMap = new Dictionary<int, int[]>();
		MonsterSkinMonsterIdMap = new Dictionary<int, int>();
		VisionLevelUpMaterialPutInMode = EVisionLevelUpMaterialPutInMode.AllIn;
		VisionLevelUpMaterialUseType = EVisionLevelUpMaterialUseType.OnlyLevelUpMaterial;
		VisionLevelUpIdentify = EVisionLevelUpIdentify.DisableIdentify;
		QualityUnlockTips = new List<VisionUnlockQualityData>();
	}

	public void SetCurrentDragIndex(int index)
	{
		CurrentDraggingIndex = index;
	}

	public void ClearCurrentDragIndex()
	{
		CurrentDraggingIndex = 999;
	}

	public bool CheckIfCurrentDragIndex(int index)
	{
		return CurrentDraggingIndex == index;
	}

	public bool CheckIfCanDrag()
	{
		return CurrentDraggingIndex == 999;
	}

	protected override bool OnInit()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomItem phantomItem in PhantomBattleConfig.Instance.GetPhantomItemList())
		{
			PhantomItem current = phantomItem;
			int key = ((current.ParentMonsterId != 0) ? current.ParentMonsterId : current.MonsterId);
			if (!MonsterSkinMap.TryGetValue(key, out int[] value))
			{
				value = new int[0];
			}
			if (current.ParentMonsterId != 0)
			{
				List<int> list = new List<int>(value);
				list.Add(current.ItemId);
				MonsterSkinMap[key] = list.ToArray();
			}
			else if (current.PhantomType == 1 && current.QualityId == 2)
			{
				List<int> list2 = new List<int>();
				list2.Add(current.ItemId);
				list2.AddRange(value);
				MonsterSkinMap[key] = list2.ToArray();
			}
			if (current.ParentMonsterId != 0)
			{
				MonsterSkinMonsterIdMap[current.MonsterId] = current.ParentMonsterId;
			}
		}
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	private void OnWorldDone()
	{
		VisionLevelUpMaterialPutInMode = LocalStorage.GetPlayer<EVisionLevelUpMaterialPutInMode?>(ELocalStoragePlayerKey.VisionLevelUpMaterialPutInMode).GetValueOrDefault();
		VisionLevelUpMaterialUseType = LocalStorage.GetPlayer<EVisionLevelUpMaterialUseType?>(ELocalStoragePlayerKey.VisionLevelUpMaterialUseType).GetValueOrDefault();
		VisionLevelUpIdentify = LocalStorage.GetPlayer<EVisionLevelUpIdentify?>(ELocalStoragePlayerKey.VisionLevelUpIdentify).GetValueOrDefault();
	}

	[AsyncStateMachine(typeof(_003CGetDragCurve_003Ed__43))]
	public UniTask<UCurveFloat> GetDragCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetDragCurve_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetDragCurve_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetDefaultSkin(int monsterId, int skinId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, PhantomBattleData> item in PhantomBattleDataMap)
		{
			PhantomBattleData value = item.Value;
			PhantomItem config = value.GetConfig();
			if (monsterId == config.MonsterId)
			{
				value.SetSkinId(skinId);
			}
		}
	}

	public void SetUnlockSkinList(int[] skins)
	{
		UnlockSkin = skins;
	}

	public void ConcatUnlockSkinList(IEnumerable<int> skins)
	{
		List<int> list = new List<int>(UnlockSkin);
		list.AddRange(skins);
		UnlockSkin = list.ToArray();
	}

	public bool GetSkinIsUnlock(int skinId)
	{
		if (UnlockSkin != null)
		{
			return Array.IndexOf(UnlockSkin, skinId) >= 0;
		}
		return false;
	}

	public int[]? GetMonsterSkinListByMonsterId(int monsterId)
	{
		if (MonsterSkinMap.TryGetValue(monsterId, out int[] value))
		{
			return Array.FindAll(value, (int skinId) => !LinkedItemConfig.Instance.ShouldHide(skinId, GetSkinIsUnlock(skinId)));
		}
		return null;
	}

	public bool GetMonsterSkinListHasNew(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(itemId);
		if (!phantomItemById.HasValue)
		{
			return false;
		}
		PhantomItem value = phantomItemById.Value;
		int num;
		if (value.ParentMonsterId == 0)
		{
			value = phantomItemById.Value;
			num = value.MonsterId;
		}
		else
		{
			value = phantomItemById.Value;
			num = value.ParentMonsterId;
		}
		int key = num;
		if (!MonsterSkinMap.TryGetValue(key, out int[] value2))
		{
			return false;
		}
		int[] array = value2;
		foreach (int value3 in array)
		{
			if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.VisionSkin, value3))
			{
				return true;
			}
		}
		return false;
	}

	public int? GetMonsterSkinMonsterIdMapByMonsterId(int monsterId)
	{
		if (MonsterSkinMonsterIdMap.TryGetValue(monsterId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetMaxCost(int cost)
	{
		CurrentMaxCost = cost;
	}

	public int GetMaxCost()
	{
		return CurrentMaxCost;
	}

	public void SetRobotPhantomData(int incrId, PhantomTrialBattleData data)
	{
		RobotDataMap[incrId] = data;
	}

	public PhantomBattleData NewPhantomBattleData(PhantomItem phantomItemInfo)
	{
		PhantomBattleData phantomBattleData = new PhantomBattleData();
		phantomBattleData.SetData(phantomItemInfo);
		PhantomBattleDataMap[phantomItemInfo.IncrId] = phantomBattleData;
		UnEquipVisionArrayRefreshTag = true;
		return phantomBattleData;
	}

	public PhantomBattleData? UpdatePhantomBattleData(PhantomItem phantomItemInfo)
	{
		RemovePhantomBattleData(phantomItemInfo.IncrId);
		if (PhantomStackUtil.IsUpdateInfoRemoved(phantomItemInfo))
		{
			return null;
		}
		PhantomBattleData phantomBattleData = new PhantomBattleData();
		phantomBattleData.SetData(phantomItemInfo);
		PhantomBattleDataMap[phantomItemInfo.IncrId] = phantomBattleData;
		UnEquipVisionArrayRefreshTag = true;
		return phantomBattleData;
	}

	public void RemovePhantomBattleData(int uniqueId)
	{
		PhantomBattleDataMap.Remove(uniqueId);
		UnEquipVisionArrayRefreshTag = true;
	}

	public PhantomDataBase? GetPhantomDataBase(int uniqueId)
	{
		return GetPhantomBattleData(uniqueId);
	}

	public PhantomBattleData? GetPhantomBattleData(int uniqueId)
	{
		if (uniqueId < 0)
		{
			if (RobotDataMap.TryGetValue(uniqueId, out PhantomBattleData value))
			{
				return value;
			}
			return null;
		}
		if (PhantomBattleDataMap.TryGetValue(uniqueId, out PhantomBattleData value2))
		{
			return value2;
		}
		return null;
	}

	public PhantomBattleInstance GetPhantomInstanceByItemId(int itemId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!PhantomInstanceMap.TryGetValue(itemId, out PhantomBattleInstance value))
		{
			value = new PhantomBattleInstance(PhantomBattleConfig.Instance.GetPhantomItemById(itemId).Value);
			PhantomInstanceMap[itemId] = value;
		}
		return value;
	}

	public LevelUpPastVisionData CreatePhantomLevelCacheData(int incId)
	{
		return new LevelUpPastVisionData
		{
			Level = GetPhantomBattleData(incId).GetPhantomLevel(),
			AttrListScrollData = GetPhantomBattleData(incId).GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType),
			SlotData = GetPhantomBattleData(incId).GetCurrentSlotData(),
			UniqueId = incId,
			SubProp = GetPhantomBattleData(incId).GetPhantomSubProp()
		};
	}

	public void CachePhantomLevelUpData(LevelUpPastVisionData data)
	{
		PastVisionLevelUpData = data;
	}

	public LevelUpPastVisionData? GetCachePhantomLevelUpData()
	{
		return PastVisionLevelUpData;
	}

	public ILevelUpSuccessAttributeData GetLevelUpSuccessData(int uniqueId)
	{
		ILevelInfo levelInfo = null;
		LevelUpPastVisionData cachePhantomLevelUpData = Instance.GetCachePhantomLevelUpData();
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		bool value = Instance.CheckPhantomIfLevelMax(uniqueId);
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(uniqueId);
		if (cachePhantomLevelUpData.Level != phantomItemDataByUniqueId.GetPhantomLevel())
		{
			AttrListScrollData[] levelUpSuccessAttributeData = GetLevelUpSuccessAttributeData(cachePhantomLevelUpData, phantomItemDataByUniqueId);
			foreach (AttrListScrollData attrData in levelUpSuccessAttributeData)
			{
				list.Add(RoleLevelUpSuccessController.ConvertsAttrListScrollDataToAttributeInfo(attrData));
			}
			levelInfo = new LevelInfo
			{
				PreUpgradeLv = cachePhantomLevelUpData.Level,
				UpgradeLv = phantomItemDataByUniqueId.GetPhantomLevel(),
				FormatStringId = "VisionLevel",
				IsMaxLevel = value
			};
		}
		string title = null;
		int count = cachePhantomLevelUpData.SubProp.Count;
		int count2 = phantomItemDataByUniqueId.GetPhantomSubProp().Count;
		List<AttrListScrollData> subPropShowAttributeList = phantomItemDataByUniqueId.GetSubPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		List<AttrListScrollData> list2 = new List<AttrListScrollData>();
		for (int j = count; j < count2; j++)
		{
			subPropShowAttributeList[j].AddValue = subPropShowAttributeList[j].BaseValue;
			subPropShowAttributeList[j].BaseValue = 0.0;
			list2.Add(subPropShowAttributeList[j]);
		}
		int levelUnlockSubPropSlotCount = phantomItemDataByUniqueId.GetLevelUnlockSubPropSlotCount(cachePhantomLevelUpData.Level);
		int num = phantomItemDataByUniqueId.GetLevelUnlockSubPropSlotCount(phantomItemDataByUniqueId.GetPhantomLevel()) - levelUnlockSubPropSlotCount - list2.Count;
		if (list2.Count > 0 || num > 0)
		{
			list.Add(new AttributeInfo
			{
				IsLine = true
			});
		}
		foreach (AttrListScrollData item in list2)
		{
			IAttributeInfo attributeInfo = RoleLevelUpSuccessController.ConvertsAttrListScrollDataToAttributeInfo(item);
			attributeInfo.ShowArrow = false;
			attributeInfo.PreText = null;
			list.Add(attributeInfo);
		}
		if (list2.Count > 0)
		{
			title = "IdentifySuccess";
		}
		if (num > 0)
		{
			for (int k = 0; k < num; k++)
			{
				AttributeInfo attributeInfo2 = new AttributeInfo();
				attributeInfo2.Name = "UnlockSlot";
				attributeInfo2.ShowArrow = false;
				attributeInfo2.PreText = "";
				attributeInfo2.CurText = ConfigMultiTextLang.GetLocalTextNew("Text_PhantomUnlock_Text", (string)null);
				attributeInfo2.IconPath = PhantomBattleConfig.Instance.GetVisionLevelUpTexture();
				list.Add(attributeInfo2);
			}
		}
		return new LevelUpSuccessAttributeData
		{
			Title = title,
			LevelInfo = levelInfo,
			WiderScrollView = false,
			AttributeInfo = list
		};
	}

	private AttrListScrollData[] GetLevelUpSuccessAttributeData(LevelUpPastVisionData data, PhantomBattleData visionData)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> attrListScrollData = data.AttrListScrollData;
		List<AttrListScrollData> mainPropShowAttributeList = visionData.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		int count = mainPropShowAttributeList.Count;
		int count2 = attrListScrollData.Count;
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		for (int i = 0; i < count; i++)
		{
			AttrListScrollData attrListScrollData2 = mainPropShowAttributeList[i];
			AttrListScrollData attrListScrollData3 = null;
			for (int j = 0; j < count2; j++)
			{
				if (attrListScrollData[j].Id == attrListScrollData2.Id && i == j)
				{
					attrListScrollData3 = attrListScrollData[j];
					break;
				}
			}
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attrListScrollData2.Id);
			int id = attrListScrollData2.Id;
			double baseValue = attrListScrollData3.BaseValue;
			double baseValue2 = attrListScrollData2.BaseValue;
			PropertyIndex value = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(id, baseValue, baseValue2, value.Priority, attrListScrollData3.IsRatio, CommonComponentDefine.EAttributeType.VisionLevelUp));
		}
		return list.ToArray();
	}

	public void PhantomLevelUpReceiveItem(Dictionary<int, int> itemMap)
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in itemMap)
		{
			int key = item2.Key;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), item2.Value);
			list.Add(item);
		}
		TempSaveItemList = list.ToArray();
		Array.Sort(TempSaveItemList, (TItem a, TItem b) =>
		{
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemData.ItemId);
			return InventoryConfig.Instance.GetItemConfigData(b.ItemData.ItemId).QualityId - itemConfigData.QualityId;
		});
		VisionLevelUpTag = true;
		EventSystem.Instance.Emit(EEventName.PhantomLevelUpReceiveItem, (IReadOnlyList<TItem>)list);
	}

	public bool GetVisionLevelUpTag()
	{
		return VisionLevelUpTag;
	}

	public void ClearVisionLevelUp()
	{
		VisionLevelUpTag = false;
	}

	public TItem[] GetTempSaveItemList()
	{
		return TempSaveItemList;
	}

	public TItem? ShiftTempSaveItemList()
	{
		if (TempSaveItemList.Length == 0)
		{
			return null;
		}
		TItem value = TempSaveItemList[0];
		List<TItem> list = new List<TItem>(TempSaveItemList);
		list.RemoveAt(0);
		TempSaveItemList = list.ToArray();
		return value;
	}

	public void ClearTempSaveItemList()
	{
		TempSaveItemList = new TItem[0];
	}

	public IPhantomItemData[] GetVisionSortUseDataList(int filterFetterGroupId = 0, int cost = 0)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		List<IPhantomItemData> list = new List<IPhantomItemData>();
		InventoryModel instance = InventoryModel.Instance;
		foreach (PhantomBattleData value in Instance.GetPhantomBattleDataMap().Values)
		{
			int uniqueId = value.GetUniqueId();
			if ((filterFetterGroupId <= 0 || value.GetFetterGroupId() == filterFetterGroupId) && (cost <= 0 || value.GetCost() == cost) && IsMatchVisionRecommendFilter(value))
			{
				PhantomItemData phantomItemData = instance.GetPhantomItemData(uniqueId);
				PhantomItem config = value.GetConfig();
				CSharpScript.Game.PhantomBattle.PhantomItemData item = new CSharpScript.Game.PhantomBattle.PhantomItemData
				{
					IsPhantomData = true,
					Id = value.GetUniqueId(),
					Quality = config.QualityId,
					IsEquip = PhantomBattleController.Instance.CheckIsEquip(uniqueId),
					Role = PhantomBattleController.Instance.GetEquipRole(uniqueId).GetValueOrDefault(),
					Level = value.GetPhantomLevel(),
					IsBreach = value.IsBreach(),
					MonsterId = config.MonsterId,
					MainPropMap = value.GetMainPropArray(),
					SubPropMap = value.GetSubPropArray(),
					IsLock = phantomItemData.GetIsLock(),
					IsDeprecate = phantomItemData.GetIsDeprecated(),
					ConfigId = phantomItemData.GetConfigId(),
					Rarity = config.Rarity
				};
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	private static bool IsMatchVisionRecommendFilter(PhantomBattleData phantomBattleData)
	{
		if (phantomBattleData.CheckIfHaveSelectRecommendSubAttr() && phantomBattleData.CheckIfHaveSelectRecommendMainAttr())
		{
			return phantomBattleData.CheckIfHaveSelectMainPhantomType();
		}
		return false;
	}

	public void FillVisionSortUseCountMap(Dictionary<int, int> countMap)
	{
		countMap.Clear();
		int num = 0;
		foreach (PhantomBattleData value in GetPhantomBattleDataMap().Values)
		{
			if (IsMatchVisionRecommendFilter(value))
			{
				int fetterGroupId = value.GetFetterGroupId();
				countMap[fetterGroupId] = countMap.GetValueOrDefault(fetterGroupId, 0) + 1;
				num++;
			}
		}
		countMap[0] = num;
	}

	public IPhantomItemData[] GetVisionSortUseDataListByMultiGroup(IReadOnlySet<int> filterFetterGroupIds, int cost = 0)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		List<IPhantomItemData> list = new List<IPhantomItemData>();
		InventoryModel instance = InventoryModel.Instance;
		foreach (PhantomBattleData value in Instance.GetPhantomBattleDataMap().Values)
		{
			int uniqueId = value.GetUniqueId();
			if ((filterFetterGroupIds.Count <= 0 || filterFetterGroupIds.Contains(value.GetFetterGroupId())) && (cost <= 0 || value.GetCost() == cost) && IsMatchVisionRecommendFilter(value))
			{
				PhantomItemData phantomItemData = instance.GetPhantomItemData(uniqueId);
				PhantomItem config = value.GetConfig();
				CSharpScript.Game.PhantomBattle.PhantomItemData item = new CSharpScript.Game.PhantomBattle.PhantomItemData
				{
					IsPhantomData = true,
					Id = value.GetUniqueId(),
					Quality = config.QualityId,
					IsEquip = PhantomBattleController.Instance.CheckIsEquip(uniqueId),
					Role = PhantomBattleController.Instance.GetEquipRole(uniqueId).GetValueOrDefault(),
					Level = value.GetPhantomLevel(),
					IsBreach = value.IsBreach(),
					MonsterId = config.MonsterId,
					MainPropMap = value.GetMainPropArray(),
					SubPropMap = value.GetSubPropArray(),
					IsLock = phantomItemData.GetIsLock(),
					IsDeprecate = phantomItemData.GetIsDeprecated(),
					ConfigId = phantomItemData.GetConfigId(),
					Rarity = config.Rarity
				};
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public Dictionary<int, PhantomBattleData> GetPhantomBattleDataMap()
	{
		return PhantomBattleDataMap;
	}

	public PhantomBattleData[] GetUnEquipVisionArray()
	{
		if (UnEquipVisionArrayRefreshTag)
		{
			UnEquipVisionArray = new List<PhantomBattleData>();
			UnEquipVisionArrayRefreshTag = false;
			foreach (KeyValuePair<int, PhantomBattleData> item in GetPhantomBattleDataMap())
			{
				if (!CheckPhantomIsEquip(item.Key))
				{
					UnEquipVisionArray.Add(item.Value);
				}
			}
		}
		return UnEquipVisionArray.ToArray();
	}

	public void UpdateRoleEquipmentData(RolePhantomEquipInfo data)
	{
		PhantomRoleEquipmentData battleDataById = GetBattleDataById(data.RoleId);
		foreach (int incrId in battleDataById.GetIncrIdList())
		{
			PhantomEquipmentRoleMap.Remove(incrId);
		}
		foreach (int item in data.PhantomItemIncrId)
		{
			int? phantomEquipOnRoleId = GetPhantomEquipOnRoleId(item);
			if (phantomEquipOnRoleId > 0)
			{
				GetBattleDataById(phantomEquipOnRoleId.Value).RemoveIncrIdLocal(item);
			}
			PhantomEquipmentRoleMap[item] = data.RoleId;
		}
		UnEquipVisionArrayRefreshTag = true;
		battleDataById.Phrase(data);
	}

	public void UpdateRoleEquipmentPropData(RolePhantomPropInfo data)
	{
		GetBattleDataById(data.RoleId).Phrase(data);
	}

	public PhantomRoleEquipmentData GetBattleDataById(int roleId)
	{
		if (!BattleDataMap.TryGetValue(roleId, out PhantomRoleEquipmentData value))
		{
			value = new PhantomRoleEquipmentData();
		}
		BattleDataMap[roleId] = value;
		return value;
	}

	public bool CheckPhantomIsEquip(int uniqueId)
	{
		if (uniqueId < 0)
		{
			return true;
		}
		if (uniqueId == 0)
		{
			return false;
		}
		return PhantomEquipmentRoleMap.ContainsKey(uniqueId);
	}

	public bool CheckPhantomIsMain(int uniqueId)
	{
		if (uniqueId < 0)
		{
			return (GetPhantomDataBase(uniqueId) as PhantomTrialBattleData).GetIfMain();
		}
		if (!CheckPhantomIsEquip(uniqueId))
		{
			return false;
		}
		int roleId = PhantomEquipmentRoleMap[uniqueId];
		return GetBattleDataById(roleId).CheckPhantomIsMain(uniqueId);
	}

	public bool CheckPhantomIsSub(int uniqueId)
	{
		if (!CheckPhantomIsEquip(uniqueId))
		{
			return false;
		}
		int roleId = PhantomEquipmentRoleMap[uniqueId];
		return GetBattleDataById(roleId).CheckPhantomIsSub(uniqueId);
	}

	public int? GetPhantomEquipOnRoleId(int uniqueId)
	{
		if (!CheckPhantomIsEquip(uniqueId))
		{
			return null;
		}
		return PhantomEquipmentRoleMap[uniqueId];
	}

	public bool CheckPhantomIndexIsEquipOnRole(int roleId, int index)
	{
		return GetBattleDataById(roleId).GetIndexPhantomId(index) != -1;
	}

	public int GetPhantomSumLevelByRoleId(int roleId)
	{
		return GetBattleDataById(roleId).GetSumEquipLevel();
	}

	public bool GetPhantomIsUnlock(int monsterId)
	{
		foreach (KeyValuePair<int, List<ICalabashDevelopConditionState>> unlockCalabashDevelopReward in CalabashModel.Instance.GetUnlockCalabashDevelopRewards())
		{
			if (monsterId == unlockCalabashDevelopReward.Key)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckPhantomIfLevelMax(int uniqueId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(uniqueId);
		int phantomLevel = phantomItemDataByUniqueId.GetPhantomLevel();
		PhantomQuality value = PhantomBattleConfig.Instance.GetPhantomQualityByItemQuality(phantomItemDataByUniqueId.GetQuality()).Value;
		return phantomLevel == value.LevelLimit;
	}

	public bool CheckMonsterIsEquipOnRole(int roleId, int monsterId)
	{
		return GetBattleDataById(roleId).CheckMonsterIsEquip(monsterId);
	}

	public int GetVisionIndexOnRole(int uniqueId, int roleId)
	{
		return GetBattleDataById(roleId).GetIndexPhantomId(uniqueId);
	}

	public bool GetRoleIfEquipVision(int roleId)
	{
		List<int> incrIdList = Instance.GetBattleDataById(roleId).GetIncrIdList();
		int count = incrIdList.Count;
		for (int i = 0; i < count; i++)
		{
			if (incrIdList[i] != 0)
			{
				return true;
			}
		}
		return false;
	}

	public int GetRoleIndexPhantomId(int roleId, int index)
	{
		return GetBattleDataById(roleId).GetIndexPhantomId(index);
	}

	public int GetPhantomIndexOfRole(int roleId, int phantomId)
	{
		List<int> incrIdList = Instance.GetBattleDataById(roleId).GetIncrIdList();
		int count = incrIdList.Count;
		for (int i = 0; i < count; i++)
		{
			if (incrIdList[i] == phantomId)
			{
				return i;
			}
		}
		return -1;
	}

	public EEquipType GetRolePhantomEquipState(int roleId, int index, int uniqueId)
	{
		if (!CheckPhantomIsEquip(uniqueId))
		{
			return EEquipType.Equip;
		}
		return GetBattleDataById(roleId).GetPhantomOperationState(index, uniqueId);
	}

	public int GetPhantomMaxLevel(int uniqueId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomBattleData = GetPhantomBattleData(uniqueId);
		PhantomQuality value = PhantomBattleConfig.Instance.GetPhantomQualityByItemQuality(phantomBattleData.GetQuality()).Value;
		return value.LevelLimit;
	}

	public FTransform GetMeshTransform(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		FRotator meshRotator = GetMeshRotator(itemId);
		FVector meshLocation = GetMeshLocation(itemId);
		FVector meshZoom = GetMeshZoom(itemId);
		return new FTransform(ref meshRotator, ref meshLocation, ref meshZoom);
	}

	private FVector GetMeshZoom(int itemId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		float[] modelZoom = GetPhantomInstanceByItemId(itemId).GetModelZoom();
		if (modelZoom.Length != 0)
		{
			PhantomMeshZoom.Set(modelZoom[0], modelZoom[1], modelZoom[2]);
			return PhantomMeshZoom;
		}
		return new FVector();
	}

	private FVector GetMeshLocation(int itemId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		float[] modelLocation = GetPhantomInstanceByItemId(itemId).GetModelLocation();
		if (modelLocation.Length != 0)
		{
			PhantomMeshLocation.Set(modelLocation[0], modelLocation[1], modelLocation[2]);
			return PhantomMeshLocation;
		}
		return new FVector();
	}

	private FRotator GetMeshRotator(int itemId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		float[] modelRotator = GetPhantomInstanceByItemId(itemId).GetModelRotator();
		if (modelRotator.Length != 0)
		{
			PhantomMeshRotator.Roll = modelRotator[0];
			PhantomMeshRotator.Pitch = modelRotator[1];
			PhantomMeshRotator.Yaw = modelRotator[2];
			return PhantomMeshRotator;
		}
		return new FRotator();
	}

	public string GetStandAnim(int itemId)
	{
		return GetPhantomInstanceByItemId(itemId).GetStandAnim();
	}

	public EVisionLevelUpMaterialPutInMode GetVisionLevelUpMaterialPutInMode()
	{
		return VisionLevelUpMaterialPutInMode;
	}

	public void SetVisionLevelUpMaterialPutInMode(EVisionLevelUpMaterialPutInMode mode)
	{
		if (VisionLevelUpMaterialPutInMode != mode)
		{
			VisionLevelUpMaterialPutInMode = mode;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionLevelUpMaterialPutInMode, mode);
			EventSystem.Instance.Emit(EEventName.OnVisionLevelUpMaterialPutInModeChange);
		}
	}

	public EVisionLevelUpMaterialUseType GetVisionLevelUpMaterialUseType()
	{
		return VisionLevelUpMaterialUseType;
	}

	public void SetVisionLevelUpMaterialUseType(EVisionLevelUpMaterialUseType type)
	{
		if (VisionLevelUpMaterialUseType != type)
		{
			VisionLevelUpMaterialUseType = type;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionLevelUpMaterialUseType, type);
		}
	}

	public EVisionLevelUpIdentify GetVisionLevelUpIdentify()
	{
		return VisionLevelUpIdentify;
	}

	public void SetVisionLevelUpIdentify(EVisionLevelUpIdentify type)
	{
		if (VisionLevelUpIdentify != type)
		{
			VisionLevelUpIdentify = type;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionLevelUpIdentify, type);
			EventSystem.Instance.Emit(EEventName.OnVisionLevelUpIdentifyChange);
		}
	}

	public PhantomBattleData GetPhantomBattleDataByPhantomItem(PhantomItem data)
	{
		PhantomBattleData phantomBattleData = new PhantomBattleData();
		phantomBattleData.SetData(data);
		return phantomBattleData;
	}

	public void AddNeedCameraFocusMethodDisableViewCount()
	{
		NeedCameraFocusMethodDisableViewCount++;
		UpdateCameraFocusMethod();
	}

	public void ReduceNeedCameraFocusMethodDisableViewCount()
	{
		NeedCameraFocusMethodDisableViewCount--;
		UpdateCameraFocusMethod();
	}

	public void UpdateCameraFocusMethod()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ECameraFocusMethod cameraFocusMethod = (ECameraFocusMethod)((NeedCameraFocusMethodDisableViewCount <= 0) ? 1 : 3);
		UiCameraModel.Instance.GetOrCreateCamera().GetUiCameraComponent<UiCameraDisplayComponent>().SetCameraFocusMethod(cameraFocusMethod);
	}

	public PhantomFetter[] GetFetterListByRoleId(int roleId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		List<int> targetRoleFetterList = GetTargetRoleFetterList(roleId);
		if (targetRoleFetterList.Count == 0)
		{
			return new PhantomFetter[0];
		}
		List<PhantomFetter> list = new List<PhantomFetter>();
		foreach (int item in targetRoleFetterList)
		{
			list.Add(PhantomBattleConfig.Instance.GetPhantomFetterById(item));
		}
		return list.ToArray();
	}

	public void UpdateFetterList(int roleId)
	{
		RolePhantomData phantomData = RoleModel.Instance.GetRoleDataById(roleId).GetPhantomData();
		Dictionary<int, PhantomDataBase> dataMap = phantomData.GetDataMap();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, PhantomDataBase> item in dataMap)
		{
			PhantomDataBase value = item.Value;
			if (value != null)
			{
				list.Add(value.GetIncrId());
			}
		}
		phantomData.ClearPhantomFettersList();
		DoFettersList(list.ToArray(), phantomData.GetPhantomFettersList());
	}

	private void DoFettersList(int[] incIdArray, List<int> outList)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int uniqueId in incIdArray)
		{
			PhantomDataBase phantomDataBase = GetPhantomDataBase(uniqueId);
			if (phantomDataBase != null)
			{
				if (!dictionary.TryGetValue(phantomDataBase.GetFetterGroupId(), out var value))
				{
					value = 0;
				}
				int value2 = value + 1;
				dictionary[phantomDataBase.GetFetterGroupId()] = value2;
			}
		}
		foreach (int item in PhantomBattleConfig.Instance.GetFetterResultBySuitMap(dictionary))
		{
			outList.Add(item);
		}
	}

	public int[] GetPreviewFetterAdd(PhantomDataBase phantomData, int index, int roleId)
	{
		List<int> incrIdList = GetBattleDataById(roleId).GetIncrIdList();
		List<int> list = new List<int>();
		int count = incrIdList.Count;
		for (int i = 0; i < count; i++)
		{
			if (GetPhantomBattleData(incrIdList[i]) != null && i != index)
			{
				list.Add(incrIdList[i]);
			}
		}
		List<int> list2 = new List<int>();
		List<int> targetRoleFetterList = GetTargetRoleFetterList(roleId);
		List<int> list3 = new List<int>();
		list.Add(phantomData.GetIncrId());
		DoFettersList(list.ToArray(), list2);
		foreach (int item in list2)
		{
			if (targetRoleFetterList.IndexOf(item) < 0)
			{
				list3.Add(item);
			}
		}
		return list3.ToArray();
	}

	public int[] GetPreviewFettersDel(PhantomDataBase phantomData, int index, int roleId)
	{
		List<int> incrIdList = GetBattleDataById(roleId).GetIncrIdList();
		List<int> list = new List<int>();
		int count = incrIdList.Count;
		for (int i = 0; i < count; i++)
		{
			if (GetPhantomBattleData(incrIdList[i]) != null && i != index)
			{
				list.Add(incrIdList[i]);
			}
		}
		List<int> list2 = new List<int>();
		List<int> targetRoleFetterList = GetTargetRoleFetterList(roleId);
		List<int> list3 = new List<int>();
		list.Add(phantomData.GetIncrId());
		DoFettersList(list.ToArray(), list2);
		foreach (int item in targetRoleFetterList)
		{
			bool flag = false;
			foreach (int item2 in list2)
			{
				if (item2 == item)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list3.Add(item);
			}
		}
		return list3.ToArray();
	}

	public bool CheckFetterActiveState(int roleId, int fetterId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter[] fetterListByRoleId = GetFetterListByRoleId(roleId);
		if (fetterListByRoleId == null || fetterListByRoleId.Length == 0)
		{
			return false;
		}
		PhantomFetter[] array = fetterListByRoleId;
		for (int i = 0; i < array.Length; i++)
		{
			PhantomFetter val = array[i];
			if (val.Id == fetterId)
			{
				return true;
			}
		}
		return false;
	}

	public int[] GetTargetCanActiveFettersList(int incId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		PhantomDataBase phantomDataBase = GetPhantomDataBase(incId);
		List<int> list = new List<int>();
		if (phantomDataBase != null)
		{
			dictionary[phantomDataBase.GetFetterGroupId()] = 999;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			PhantomFetterGroup value = ConfigPhantomFetterGroupById.GetConfig(item.Key, true).Value;
			Dictionary<int, int> dictionary2 = value.FetterMap();
			int num = 0;
			foreach (KeyValuePair<int, int> item2 in dictionary2)
			{
				int key = item2.Key;
				int value2 = item2.Value;
				if (item.Value >= key)
				{
					num = value2;
					list.Add(num);
				}
			}
		}
		return list.ToArray();
	}

	public VisionFetterData[] GetRoleFetterData(int roleId)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		List<VisionFetterData> list = new List<VisionFetterData>();
		List<int> incrIdList = Instance.GetBattleDataById(roleId).GetIncrIdList();
		int count = incrIdList.Count;
		List<PhantomDataBase> list2 = new List<PhantomDataBase>();
		for (int i = 0; i < count; i++)
		{
			PhantomBattleData phantomBattleData = Instance.GetPhantomBattleData(incrIdList[i]);
			if (phantomBattleData != null)
			{
				list2.Add(phantomBattleData);
			}
		}
		Dictionary<int, int> dictionary = PhantomDataBase.CalculateFetterByPhantomBattleData(list2);
		for (int j = 0; j < count; j++)
		{
			PhantomBattleData phantomBattleData2 = Instance.GetPhantomBattleData(incrIdList[j]);
			if (phantomBattleData2 == null)
			{
				continue;
			}
			Nullable config = ConfigPhantomFetterGroupById.GetConfig(phantomBattleData2.GetFetterGroupId(), true);
			PhantomFetterGroup value = config.Value;
			int fetterMapLength = value.FetterMapLength;
			for (int k = 0; k < fetterMapLength; k++)
			{
				value = config.Value;
				Nullable val = value.FetterMap(k);
				VisionFetterData visionFetterData = new VisionFetterData();
				DicIntInt value2 = val.Value;
				visionFetterData.FetterId = value2.Value;
				visionFetterData.FetterGroupId = phantomBattleData2.GetFetterGroupId();
				visionFetterData.ActiveFetterGroupNum = (dictionary.TryGetValue(phantomBattleData2.GetFetterGroupId(), out var value3) ? value3 : 0);
				int activeState;
				if (dictionary.TryGetValue(phantomBattleData2.GetFetterGroupId(), out var value4))
				{
					int num = value4;
					value2 = val.Value;
					activeState = ((num >= value2.Key) ? 1 : 0);
				}
				else
				{
					activeState = 0;
				}
				visionFetterData.ActiveState = (byte)activeState != 0;
				list.Add(visionFetterData);
			}
		}
		return list.ToArray();
	}

	public List<int> GetTargetRoleFetterList(int roleId)
	{
		return RoleModel.Instance.GetRoleDataById(roleId).GetPhantomData().GetPhantomFettersList();
	}

	public ItemInfo[] GetPhantomLevelUpItemSortList(int uniqueId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> list = new List<ItemInfo>();
		IReadOnlyList<PhantomExpItem> phantomExpItemList = PhantomBattleConfig.Instance.GetPhantomExpItemList();
		if (phantomExpItemList != null)
		{
			foreach (PhantomExpItem item in phantomExpItemList)
			{
				PhantomExpItem current = item;
				Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(current.ItemId);
				if (config.HasValue)
				{
					list.Add(config.Value);
				}
			}
		}
		return list.ToArray();
	}

	public bool GetIfHasMonsterInInventory(int monsterId)
	{
		int[] phantomItemIdArrayByMonsterId = GetPhantomItemIdArrayByMonsterId(monsterId);
		if (phantomItemIdArrayByMonsterId == null || phantomItemIdArrayByMonsterId.Length == 0)
		{
			return false;
		}
		bool result = false;
		int[] array = phantomItemIdArrayByMonsterId;
		foreach (int itemConfigId in array)
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(itemConfigId) > 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckPhantomIfNewQuality(int uniqueId)
	{
		PhantomDataBase phantomDataBase = GetPhantomDataBase(uniqueId);
		bool flag = false;
		foreach (KeyValuePair<int, PhantomBattleData> item in PhantomBattleDataMap)
		{
			if (item.Value.GetMonsterId() == phantomDataBase?.GetMonsterId() && item.Key != uniqueId && item.Value.GetQuality() == phantomDataBase.GetQuality())
			{
				flag = true;
				break;
			}
		}
		return !flag;
	}

	public string GetEquipRoleName(int uniqueId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int? phantomEquipOnRoleId = Instance.GetPhantomEquipOnRoleId(uniqueId);
		if (phantomEquipOnRoleId > 0)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(phantomEquipOnRoleId.Value);
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			return instance.GetRoleName(value.Name);
		}
		return "";
	}

	public int GetRoleCurrentPhantomCost(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		int num = 0;
		if (roleDataById != null && roleDataById.IsTrialRole())
		{
			Dictionary<int, PhantomDataBase> dataMap = roleDataById.GetPhantomData().GetDataMap();
			for (int i = 0; i < 5; i++)
			{
				if (dataMap.TryGetValue(i, out var value) && value != null)
				{
					num += value.GetCost();
				}
			}
		}
		else
		{
			foreach (int incrId in GetBattleDataById(roleId).GetIncrIdList())
			{
				PhantomBattleData phantomBattleData = GetPhantomBattleData(incrId);
				if (phantomBattleData != null)
				{
					num += phantomBattleData.GetCost();
				}
			}
		}
		return num;
	}

	public int GetLevelUpNeedCost(int exp)
	{
		return (int)Math.Floor((float)exp * PhantomBattleConfig.Instance.GetPhantomLevelUpCostRatio());
	}

	public void ResetLevelUpItemData()
	{
		LevelUpItemData.Clear();
	}

	public int[] GetPhantomItemIdArrayByMonsterId(int monsterId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomItem>? phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
		List<int> list = new List<int>();
		foreach (PhantomItem item in phantomItemByMonsterId)
		{
			PhantomItem current = item;
			list.Add(current.ItemId);
		}
		return list.ToArray();
	}

	public int GetMonsterRarity(int monsterId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId)[0];
		return val.Rarity;
	}

	public AttrListScrollData[] GetShowAttrList(int roleId)
	{
		List<AttrListScrollData> propShowAttributeList = GetBattleDataById(roleId).GetPropShowAttributeList();
		propShowAttributeList.Sort(SortAttrList);
		return propShowAttributeList.ToArray();
	}

	public List<AttrListScrollData> GetExtraAttrList(int roleId)
	{
		List<AttrListScrollData> propDetailAttributeList = GetBattleDataById(roleId).GetPropDetailAttributeList();
		propDetailAttributeList.Sort(SortAttrList);
		return propDetailAttributeList;
	}

	public int[] GetFetterGroupMonsterIdArray(int fetterGroupId)
	{
		if (GetFetterGroupMonsterMap().TryGetValue(fetterGroupId, out int[] value))
		{
			return value;
		}
		return new int[0];
	}

	public int GetMonsterFindCountByMonsterIdArray(int[] monsterIdList)
	{
		int num = 0;
		foreach (int id in monsterIdList)
		{
			if (HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, id) != null)
			{
				num++;
			}
		}
		return num;
	}

	public int GetMonsterFindCountByMonsterIdArrayWithoutCost4(int[] monsterIdList)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (int num2 in monsterIdList)
		{
			if (HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, num2) == null)
			{
				continue;
			}
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(num2);
			if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count != 0)
			{
				PhantomItem val = phantomItemByMonsterId[0];
				int rarity = val.Rarity;
				PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
				if (value.Cost != 4)
				{
					num++;
				}
			}
		}
		return num;
	}

	public Dictionary<int, int[]> GetFetterGroupMonsterMap()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (FetterGroupMonsterMap != null)
		{
			return FetterGroupMonsterMap;
		}
		FetterGroupMonsterMap = new Dictionary<int, int[]>();
		foreach (PhantomFetterGroup item2 in PhantomBattleConfig.Instance.GetFetterGroupArray())
		{
			PhantomFetterGroup current = item2;
			int[] fetterGroupSourceMonster = PhantomBattleConfig.Instance.GetFetterGroupSourceMonster(current.Id);
			List<int> list = new List<int>();
			int[] array = fetterGroupSourceMonster;
			foreach (int item in array)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			FetterGroupMonsterMap[current.Id] = list.ToArray();
		}
		return FetterGroupMonsterMap;
	}

	public AttrListScrollData[] GetTrialRoleDetailAttrList(int roleDataId)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainViewExtraAttribute");
		AttrListScrollData[] trialRoleAttrList = GetTrialRoleAttrList(roleDataId);
		int num = trialRoleAttrList.Length;
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		bool flag = false;
		foreach (int item in intArrayConfig)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item);
			flag = false;
			for (int i = 0; i < num; i++)
			{
				if (trialRoleAttrList[i].Id == item)
				{
					list.Add(trialRoleAttrList[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				PropertyIndex value = propertyIndexInfo.Value;
				list.Add(new AttrListScrollData(item, 0.0, 0.0, value.Priority, isRatio: false, CommonComponentDefine.EAttributeType.PhantomType));
			}
		}
		return list.ToArray();
	}

	public AttrListScrollData[] GetTrialRoleAttrList(int roleDataId)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		RoleRobotData roleRobotData = RoleModel.Instance.GetRoleRobotData(roleDataId);
		IReadOnlyList<PropertyIndex> propertyIndexList = PropertyIndexConfig.Instance.GetPropertyIndexList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<AttributeValueData> list2 = new List<AttributeValueData>();
		foreach (KeyValuePair<int, PhantomDataBase> item in roleRobotData.GetPhantomData().GetDataMap())
		{
			PhantomTrialBattleData phantomTrialBattleData = item.Value as PhantomTrialBattleData;
			foreach (AttributeValueData value3 in phantomTrialBattleData.GetMainTrailProp().Values)
			{
				list2.Add(value3);
			}
			foreach (AttributeValueData value4 in phantomTrialBattleData.GetSubTrailPropMap().Values)
			{
				list2.Add(value4);
			}
		}
		CalculateAttribute(list2.ToArray(), dictionary, roleDataId);
		foreach (PropertyIndex item2 in propertyIndexList)
		{
			PropertyIndex current3 = item2;
			if (current3.IsShow)
			{
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(current3.Id);
				if (!dictionary.TryGetValue(current3.Id, out var value))
				{
					value = 0;
				}
				int num = value;
				int id = current3.Id;
				double addValue = num;
				PropertyIndex value2 = propertyIndexInfo.Value;
				list.Add(new AttrListScrollData(id, 0.0, addValue, value2.Priority, isRatio: false, CommonComponentDefine.EAttributeType.PhantomType));
			}
		}
		list.Sort(SortAttrList);
		return list.ToArray();
	}

	private void CalculateAttribute(AttributeValueData[] attributeDataList, Dictionary<int, int> outMap, int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		foreach (AttributeValueData attributeValueData in attributeDataList)
		{
			int num = 0;
			int num2 = attributeValueData.AttributeId;
			if (attributeValueData.AttributeId > 10000)
			{
				num2 -= 10000;
			}
			num = ((!attributeValueData.IsRatio) ? ((int)attributeValueData.AttributeValue) : ((int)((double)roleDataById.GetBaseAttributeValueById(num2) * (attributeValueData.AttributeValue / 10000.0))));
			if (!outMap.ContainsKey(num2))
			{
				outMap[num2] = num;
				continue;
			}
			int num3 = outMap[num2];
			outMap[num2] = num3 + num;
		}
	}

	protected int SortAttrList(AttrListScrollData dataA, AttrListScrollData dataB)
	{
		bool flag = dataA.Priority != 0;
		bool flag2 = dataB.Priority != 0;
		if (flag & flag2)
		{
			return dataA.Priority - dataB.Priority;
		}
		if (flag)
		{
			return -1;
		}
		if (flag2)
		{
			return 1;
		}
		return dataA.Id - dataB.Id;
	}

	public IFettersObtainData[] GetFettersObtainDataList(int[] fetterId)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		List<IFettersObtainData> list = new List<IFettersObtainData>();
		foreach (int num in fetterId)
		{
			int[] phantomItemIdArrayByMonsterId = GetPhantomItemIdArrayByMonsterId(num);
			if (phantomItemIdArrayByMonsterId == null || phantomItemIdArrayByMonsterId.Length == 0)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "该怪物没有对应道具，请检查幻象道具表是否正确", new ReadOnlySpan<(string, object)>(("monsterId", (object)num)));
				continue;
			}
			int num2 = 0;
			int[] array = phantomItemIdArrayByMonsterId;
			foreach (int itemConfigId in array)
			{
				num2 = InventoryModel.Instance.GetItemCountByConfigId(itemConfigId);
				if (num2 > 0)
				{
					break;
				}
			}
			PhantomBattleInstance phantomInstanceByItemId = GetPhantomInstanceByItemId(phantomItemIdArrayByMonsterId[0]);
			Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(num);
			MonsterInfoConfig instance = MonsterInfoConfig.Instance;
			CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
			string monsterIcon = instance.GetMonsterIcon(value.MonsterInfoId);
			FettersObtainData fettersObtainData = new FettersObtainData
			{
				Id = num
			};
			PhantomItem value2 = phantomInstanceByItemId.PhantomItem.Value;
			fettersObtainData.Name = value2.MonsterName;
			fettersObtainData.Icon = monsterIcon;
			fettersObtainData.IsGet = num2 != 0;
			FettersObtainData item = fettersObtainData;
			list.Add(item);
		}
		return list.ToArray();
	}

	public void SetPhantomRecommendData(PhantomRecommendResponse? data)
	{
		RecommendData = new RecommendData();
		RecommendData.RoleId = data.RoleId;
		RecommendData.MonsterIdList = new List<int>((IEnumerable<int>)data.MonsterIdList);
		RecommendData.MainPropId = data.MainPropId;
		RecommendData.FetterGroupId = data.FetterGroupId;
	}

	public bool CheckIfHasPhantomSatisfiedLevelCondition(int itemId, int level)
	{
		List<PhantomItemData> list = ((itemId == 0) ? InventoryModel.Instance.GetPhantomItemDataList() : InventoryModel.Instance.GetPhantomItemDataListByPhantomItemId(itemId));
		if (list.Count == 0)
		{
			return false;
		}
		foreach (PhantomItemData item in list)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(item.GetUniqueId());
			if (phantomItemDataByUniqueId != null && phantomItemDataByUniqueId.GetPhantomLevel() >= level)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIfHasPhantomLevelMax()
	{
		foreach (PhantomBattleData value in GetPhantomBattleDataMap().Values)
		{
			if (GetPhantomMaxLevel(value.GetUniqueId()) == value.GetPhantomLevel())
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIfExistPhantomCanEquipInItemList(int[] itemIdList)
	{
		foreach (int itemId in itemIdList)
		{
			List<PhantomItemData> phantomItemDataListByPhantomItemId = InventoryModel.Instance.GetPhantomItemDataListByPhantomItemId(itemId);
			if (phantomItemDataListByPhantomItemId.Count == 0)
			{
				return false;
			}
			foreach (PhantomItemData item in phantomItemDataListByPhantomItemId)
			{
				if (!CheckPhantomIsEquip(item.GetUniqueId()))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int GetPhantomItemNumByItemId(int itemId)
	{
		List<PhantomItemData> phantomItemDataList = InventoryModel.Instance.GetPhantomItemDataList();
		if (phantomItemDataList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (PhantomItemData item in phantomItemDataList)
		{
			if (item.GetConfigId() == itemId)
			{
				num++;
			}
		}
		return num;
	}

	public static AttrListScrollData[] FilterShowAttribute(AttrListScrollData[] input)
	{
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainViewShowAttribute");
		foreach (AttrListScrollData attrListScrollData in input)
		{
			if (ListExtensions.IndexOf<int>(intArrayConfig, attrListScrollData.Id) >= 0)
			{
				list.Add(attrListScrollData);
			}
		}
		return list.ToArray();
	}

	public List<PhantomDataBase> GetCurrentViewShowPhantomList(RoleDataBase roleData)
	{
		bool flag = roleData.IsTrialRole();
		List<PhantomDataBase> list = new List<PhantomDataBase>();
		if (flag)
		{
			Dictionary<int, PhantomDataBase> dataMap = roleData.GetPhantomData().GetDataMap();
			for (int i = 0; i < 5; i++)
			{
				if (dataMap.TryGetValue(i, out var value))
				{
					list.Add(value);
				}
			}
			return list;
		}
		List<int> incrIdList = Instance.GetBattleDataById(roleData.GetRoleId()).GetIncrIdList();
		int count = incrIdList.Count;
		for (int j = 0; j < count; j++)
		{
			PhantomBattleData phantomBattleData = Instance.GetPhantomBattleData(incrIdList[j]);
			list.Add(phantomBattleData);
		}
		return list;
	}

	public ItemDataBase[] GetSortedExpMaterialList(int uniqueId, int qualityId, bool withoutPhantom)
	{
		List<ItemDataBase> list = new List<ItemDataBase>(GetExpMaterialList(uniqueId, qualityId, checkLock: true, withoutPhantom));
		list.Sort(MaterialSort);
		return list.ToArray();
	}

	private int MaterialSort(ItemDataBase a, ItemDataBase b)
	{
		if (a.GetType() != b.GetType())
		{
			return a.GetType().Value - b.GetType().Value;
		}
		if (a.GetQuality() != b.GetQuality())
		{
			return a.GetQuality() - b.GetQuality();
		}
		PhantomBattleData phantomBattleData = GetPhantomBattleData(a.GetUniqueId());
		PhantomBattleData phantomBattleData2 = GetPhantomBattleData(a.GetUniqueId());
		if (phantomBattleData != null && phantomBattleData2 != null && phantomBattleData.GetPhantomLevel() != phantomBattleData2.GetPhantomLevel())
		{
			return phantomBattleData.GetPhantomLevel() - phantomBattleData2.GetPhantomLevel();
		}
		return b.GetUniqueId() - a.GetUniqueId();
	}

	public ItemDataBase[] GetExpMaterialList(int uniqueId, int quality = 0, bool checkLock = false, bool withoutPhantom = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> levelUpItemList = PhantomBattleController.Instance.GetLevelUpItemList(uniqueId);
		List<ItemDataBase> list = new List<ItemDataBase>();
		foreach (ItemInfo item in levelUpItemList)
		{
			ItemInfo current = item;
			List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(current.Id);
			int count = itemDataBaseByConfigId.Count;
			for (int i = 0; i < count; i++)
			{
				ItemDataBase itemDataBase = itemDataBaseByConfigId[i];
				if (quality <= 0 || itemDataBase.GetQuality() <= quality)
				{
					list.Add(itemDataBase);
				}
			}
		}
		if (withoutPhantom)
		{
			return list.ToArray();
		}
		foreach (ItemDataBase item2 in InventoryModel.Instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Phantom))
		{
			if (item2.GetType() == InventoryDefine.EItemType.Phantom)
			{
				if (item2.GetUniqueId() == uniqueId || (checkLock && item2.GetIsLock()) || (quality > 0 && item2.GetQuality() > quality))
				{
					continue;
				}
				PhantomBattleData phantomBattleData = GetPhantomBattleData(item2.GetUniqueId());
				if ((phantomBattleData.GetPhantomLevel() == 0 && phantomBattleData.GetExp() == 0) || (PhantomEquipmentRoleMap.ContainsKey(item2.GetUniqueId()) && PhantomEquipmentRoleMap.TryGetValue(item2.GetUniqueId(), out var value) && value != 0))
				{
					continue;
				}
			}
			list.Add(item2);
		}
		return list.ToArray();
	}

	public bool GetIfSimpleState(int key)
	{
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.IsSimpleDetail);
		if (player == null)
		{
			return false;
		}
		if (player.TryGetValue(key, out var value))
		{
			return value;
		}
		return false;
	}

	public void SaveIfSimpleState(int key, bool state)
	{
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.IsSimpleDetail);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, bool>();
		}
		dictionary[key] = state;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.IsSimpleDetail, dictionary);
		EventSystem.Instance.Emit(EEventName.ChangeVisionSimplyState);
	}

	public void SaveVisionSkillState(int key, bool state)
	{
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.VisionSpecialSkillShowMap);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, bool>();
		}
		dictionary[key] = state;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionSpecialSkillShowMap, dictionary);
	}

	public bool GetIfVisionSkillState(int key)
	{
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.VisionSpecialSkillShowMap);
		if (player == null)
		{
			return false;
		}
		if (player.TryGetValue(key, out var value))
		{
			return value;
		}
		return false;
	}

	public Dictionary<int, int> CalculateExpBackItem(int exp)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomExpItem> phantomExpItemList = PhantomBattleConfig.Instance.GetPhantomExpItemList();
		int count = phantomExpItemList.Count;
		int num = exp;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			float num3 = num;
			PhantomExpItem val = phantomExpItemList[num2];
			int num4 = (int)Math.Floor(num3 / (float)val.Exp);
			int num5 = num;
			val = phantomExpItemList[num2];
			num = num5 % val.Exp;
			if (num4 > 0)
			{
				val = phantomExpItemList[num2];
				dictionary[val.ItemId] = num4;
			}
		}
		return dictionary;
	}

	public bool CheckVisionIdentifyRedDot(int uniqueId)
	{
		PhantomDataBase phantomDataBase = GetPhantomDataBase(uniqueId);
		if (phantomDataBase != null)
		{
			bool ifHaveUnIdentifySubProp = phantomDataBase.GetIfHaveUnIdentifySubProp();
			bool ifHaveEnoughIdentifyConsumeItem = phantomDataBase.GetIfHaveEnoughIdentifyConsumeItem(1);
			return ifHaveUnIdentifySubProp & ifHaveEnoughIdentifyConsumeItem;
		}
		return false;
	}

	public bool CheckVisionLevelUpSettingRedDot()
	{
		return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.VisionLevelUpSettingRedDot, defaultValue: false) || !LocalStorage.GetPlayer(ELocalStoragePlayerKey.VisionLevelUpIdentifyRedDot, defaultValue: false);
	}

	public bool IsVisionHighQuality(PhantomBattleData data)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int visionLevelUpQualityLimit = PhantomBattleConfig.Instance.GetVisionLevelUpQualityLimit();
		PhantomItem config = data.GetConfig();
		return config.QualityId > visionLevelUpQualityLimit;
	}

	public bool IsVisionHighLevel(PhantomBattleData data)
	{
		int visionLevelUpLevelLimit = PhantomBattleConfig.Instance.GetVisionLevelUpLevelLimit();
		return data.GetPhantomLevel() > visionLevelUpLevelLimit;
	}

	public bool IsVisionHighRare(PhantomBattleData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int visionLevelUpRareLimit = PhantomBattleConfig.Instance.GetVisionLevelUpRareLimit();
		PhantomRarity value = data.GetRareConfig().Value;
		return value.Rare > visionLevelUpRareLimit;
	}

	public void CacheNewSkinData(int skinId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		VisionUnlockQualityData visionUnlockQualityData = new VisionUnlockQualityData();
		visionUnlockQualityData.SkinId = skinId;
		visionUnlockQualityData.MonsterItemId = skinId;
		visionUnlockQualityData.IsUnlockMonster = false;
		PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(skinId).Value;
		int qualityId = value.QualityId;
		visionUnlockQualityData.UnlockQuality = qualityId;
		Instance.QualityUnlockTipsList.Add(visionUnlockQualityData);
	}

	public void CacheNewQualityData(PhantomUnlockNotify notify)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		foreach (int unlockQualityItem in notify.UnlockQualityItemList)
		{
			VisionUnlockQualityData visionUnlockQualityData = new VisionUnlockQualityData();
			PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(unlockQualityItem).Value;
			int qualityId = value.QualityId;
			visionUnlockQualityData.MonsterItemId = unlockQualityItem;
			visionUnlockQualityData.UnlockQuality = qualityId;
			visionUnlockQualityData.IsUnlockMonster = false;
			Instance.QualityUnlockTipsList.Add(visionUnlockQualityData);
		}
	}

	public int GetMainAttributeKey(int key)
	{
		if (GetSortMainAttributeMap().TryGetValue(key, out var value))
		{
			return value;
		}
		if (GetSortMainPercentageAttributeMap().TryGetValue(key, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public int GetMainAttributeCost(int key)
	{
		if (!GetSortMainAttributeCostMap().TryGetValue(key, out var value))
		{
			return 0;
		}
		return value;
	}

	public Dictionary<int, int> GetSortMainAttributeCostMap()
	{
		if (MainAttributeCostMap == null)
		{
			MainAttributeCostMap = new Dictionary<int, int>();
			MainAttributeCostMap[1001] = 4;
			MainAttributeCostMap[1002] = 3;
			MainAttributeCostMap[1003] = 1;
			MainAttributeCostMap[1004] = 4;
			MainAttributeCostMap[1005] = 3;
			MainAttributeCostMap[1006] = 1;
			MainAttributeCostMap[1007] = 4;
			MainAttributeCostMap[1008] = 3;
			MainAttributeCostMap[1009] = 1;
		}
		return MainAttributeCostMap;
	}

	public int GetSortRuleIdByPropIndex(int propIndex, int addType)
	{
		foreach (KeyValuePair<int, int> item in (addType == 2) ? GetSortMainPercentageAttributeMap() : GetSortMainAttributeMap())
		{
			if (propIndex == item.Value)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public Dictionary<int, int> GetSortMainAttributeMap()
	{
		if (MainAttributeMap == null)
		{
			MainAttributeMap = new Dictionary<int, int>();
			MainAttributeMap[8] = 10007;
			MainAttributeMap[6] = 10002;
			MainAttributeMap[10] = 10010;
			MainAttributeMap[12] = 8;
			MainAttributeMap[13] = 9;
			MainAttributeMap[14] = 35;
			MainAttributeMap[15] = 21;
			MainAttributeMap[16] = 22;
			MainAttributeMap[17] = 23;
			MainAttributeMap[18] = 24;
			MainAttributeMap[19] = 25;
			MainAttributeMap[20] = 26;
			MainAttributeMap[21] = 27;
			MainAttributeMap[22] = 11;
		}
		return MainAttributeMap;
	}

	public Dictionary<int, int> GetSortMainPercentageAttributeMap()
	{
		if (MainPercentageAttributeMap == null)
		{
			MainPercentageAttributeMap = new Dictionary<int, int>();
			MainPercentageAttributeMap[9] = 10007;
			MainPercentageAttributeMap[7] = 10002;
			MainPercentageAttributeMap[11] = 10010;
			MainPercentageAttributeMap[1001] = 10002;
			MainPercentageAttributeMap[1002] = 10002;
			MainPercentageAttributeMap[1003] = 10002;
			MainPercentageAttributeMap[1004] = 10007;
			MainPercentageAttributeMap[1005] = 10007;
			MainPercentageAttributeMap[1006] = 10007;
			MainPercentageAttributeMap[1007] = 10010;
			MainPercentageAttributeMap[1008] = 10010;
			MainPercentageAttributeMap[1009] = 10010;
		}
		return MainPercentageAttributeMap;
	}

	public int GetSubAttributeKey(int key)
	{
		if (GetSortSubAttributeMap().TryGetValue(key, out var value))
		{
			return value;
		}
		if (GetSortSubPercentageAttributeMap().TryGetValue(key, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public Dictionary<int, int> GetSortSubAttributeMap()
	{
		if (SubAttributeMap == null)
		{
			SubAttributeMap = new Dictionary<int, int>();
			SubAttributeMap[25] = 10007;
			SubAttributeMap[23] = 10002;
			SubAttributeMap[27] = 10010;
			SubAttributeMap[29] = 8;
			SubAttributeMap[30] = 9;
			SubAttributeMap[36] = 25;
			SubAttributeMap[37] = 26;
			SubAttributeMap[38] = 27;
			SubAttributeMap[39] = 11;
			SubAttributeMap[47] = 14;
			SubAttributeMap[48] = 17;
			SubAttributeMap[49] = 18;
			SubAttributeMap[50] = 19;
		}
		return SubAttributeMap;
	}

	public Dictionary<int, int> GetSortSubPercentageAttributeMap()
	{
		if (SubPercentageAttributeMap == null)
		{
			SubPercentageAttributeMap = new Dictionary<int, int>();
			SubPercentageAttributeMap[26] = 10007;
			SubPercentageAttributeMap[24] = 10002;
			SubPercentageAttributeMap[28] = 10010;
		}
		return SubPercentageAttributeMap;
	}

	public void GmClearData()
	{
		QualityUnlockTips.Clear();
	}

	public void RecordVisionRecoveryRedDot(bool value)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)22) as ServerStorageBoolean)?.Set(value);
		EventSystem.Instance.Emit(EEventName.OnVisionRecoveryStorage);
	}

	public bool GetVisionRecoveryBatchRedDot()
	{
		bool flag = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)22) as ServerStorageBoolean)?.Get() ?? true;
		return FunctionModel.Instance.IsOpen(10024001) & flag;
	}

	public void RecordVisionRecoveryAimRedDot(bool value)
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.VisionAim))
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)23) as ServerStorageBoolean).Set(value);
			EventSystem.Instance.Emit(EEventName.OnVisionRecoveryStorage);
		}
	}

	public bool GetVisionRecoveryBatchAimRedDot()
	{
		bool flag = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)23) as ServerStorageBoolean).Get() ?? true;
		return FunctionModel.Instance.IsOpen(EFunctionType.VisionAim) & flag;
	}

	public List<PhantomItemData> GetVisionRecoverySortPhantomItemList(List<AddCountItemInfo> itemInfos)
	{
		List<PhantomItemData> phantomItemDataListByAddCountItemInfo = InventoryModel.Instance.GetPhantomItemDataListByAddCountItemInfo(itemInfos);
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(3);
		hashSet.Add(4);
		SortModel.Instance.SortDataByData(phantomItemDataListByAddCountItemInfo, ESortDataType.Phantom, hashSet, isAscending: false);
		return phantomItemDataListByAddCountItemInfo;
	}

	public void RecordVisionRefineRedDot(bool value)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)39) as ServerStorageBoolean).Set(value);
		EventSystem.Instance.Emit(EEventName.OnVisionRefineStorage);
	}

	public bool GetVisionRefineRedDot()
	{
		bool flag = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)39) as ServerStorageBoolean).Get() ?? true;
		return FunctionModel.Instance.IsOpen(10083) & flag;
	}

	public Dictionary<int, int>? GetVisionRefineMaterialCost(int uniqueId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PhantomDataBase phantomDataBase = Instance.GetPhantomDataBase(uniqueId);
		if (phantomDataBase != null)
		{
			PhantomRarity value = phantomDataBase.GetRareConfig().Value;
			return value.PolishCost();
		}
		return null;
	}

	public Dictionary<int, int>? GetVisionListRefineMainMaterialCost(List<int> uniqueIdList)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int uniqueId in uniqueIdList)
		{
			Dictionary<int, int> visionRefineMaterialCost = GetVisionRefineMaterialCost(uniqueId);
			if (visionRefineMaterialCost == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in visionRefineMaterialCost)
			{
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					dictionary[item.Key] = value + item.Value;
				}
				else
				{
					dictionary[item.Key] = item.Value;
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return null;
		}
		return dictionary;
	}

	public Dictionary<int, int>? GetVisionRefineSubMaterialCost(int lockCount)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomVicePolishCostByLockCount = PhantomBattleConfig.Instance.GetPhantomVicePolishCostByLockCount(lockCount);
		if (!phantomVicePolishCostByLockCount.HasValue)
		{
			return null;
		}
		PhantomVicePolishConfig value = phantomVicePolishCostByLockCount.Value;
		return value.Cost();
	}

	public Dictionary<int, int>? GetVisionRefineMaterialDefaultCost()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomRarity> phantomRareConfigAll = PhantomBattleConfig.Instance.GetPhantomRareConfigAll();
		if (phantomRareConfigAll.Count > 0)
		{
			PhantomRarity val = phantomRareConfigAll[0];
			return val.PolishCost();
		}
		return null;
	}

	public Dictionary<int, int>? GetVisionRefineSubMaterialDefaultCost()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomVicePolishConfig> phantomVicePolishConfigAll = PhantomBattleConfig.Instance.GetPhantomVicePolishConfigAll();
		if (phantomVicePolishConfigAll != null && phantomVicePolishConfigAll.Count > 0)
		{
			PhantomVicePolishConfig val = phantomVicePolishConfigAll[0];
			Dictionary<int, int> dictionary = val.Cost();
			if (dictionary.Count > 0)
			{
				int key = 0;
				using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						key = enumerator.Current.Key;
					}
				}
				return new Dictionary<int, int> { { key, 0 } };
			}
		}
		return null;
	}

	public bool IsVisionRefineMaterialEnough(int uniqueId)
	{
		Dictionary<int, int> visionRefineMaterialCost = GetVisionRefineMaterialCost(uniqueId);
		if (visionRefineMaterialCost == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in visionRefineMaterialCost)
		{
			int value = item.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < value)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsVisionListRefineMainMaterialEnough(List<int> uniqueIdList)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int uniqueId in uniqueIdList)
		{
			Dictionary<int, int> visionRefineMaterialCost = GetVisionRefineMaterialCost(uniqueId);
			if (visionRefineMaterialCost == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in visionRefineMaterialCost)
			{
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					dictionary[item.Key] = value + item.Value;
				}
				else
				{
					dictionary[item.Key] = item.Value;
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int value2 = item2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(item2.Key) < value2)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsVisionRefineSubMaterialEnough(int count)
	{
		Dictionary<int, int> visionRefineSubMaterialCost = GetVisionRefineSubMaterialCost(count);
		if (visionRefineSubMaterialCost == null)
		{
			return false;
		}
		using (Dictionary<int, int>.Enumerator enumerator = visionRefineSubMaterialCost.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				return InventoryModel.Instance.GetItemCountByConfigId(current.Key) >= current.Value;
			}
		}
		return false;
	}

	public int GetPhantomMainRandGroupId(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(itemId).Value;
		PhantomPropRandom value2 = value.MainProp.Value;
		int randGroupId = value2.RandGroupId;
		if (randGroupId == 0)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)76, "获取幻象主属性组配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)itemId)));
			return -1;
		}
		return randGroupId;
	}

	public int[] GetPhantomMainPropItemRefineAvailableIdList(int itemId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int phantomMainRandGroupId = GetPhantomMainRandGroupId(itemId);
		IReadOnlyList<PhantomMainProperty> phantomMainPropertyByRandGroupId = PhantomBattleConfig.Instance.GetPhantomMainPropertyByRandGroupId(phantomMainRandGroupId);
		if (phantomMainPropertyByRandGroupId == null || phantomMainPropertyByRandGroupId.Count == 0)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)76, "获取幻象主属性池失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)itemId)));
			return new int[0];
		}
		List<int> list = new List<int>();
		foreach (PhantomMainProperty item in phantomMainPropertyByRandGroupId)
		{
			PhantomMainProperty current = item;
			int[] array = current.PropGroup();
			list.Add(array[0]);
		}
		return list.ToArray();
	}

	public void SetSelfPhantomConfigCode(string value)
	{
		PhantomConfigData.SelfPhantomConfigCode = value;
	}

	public PhantomManagerConfigData GetPhantomConfigData()
	{
		return PhantomConfigData;
	}

	public string GetSelfPhantomConfigCode()
	{
		return PhantomConfigData.SelfPhantomConfigCode;
	}

	public void UpdatePhantomConfigData(PhBaOneAllSuitPlan allPlan)
	{
		PhantomConfigData.UpdateFetterMap((IEnumerable<PhBaOneSuitPlan>)allPlan.SuitPlanList);
	}

	public void CacheShareConfigData(PhBaOneAllSuitPlan allPlan)
	{
		PhantomConfigData.CacheShareFetterMap((IEnumerable<PhBaOneSuitPlan>)allPlan.SuitPlanList);
	}

	public static PhantomBattleModel GetOrCreateInstance()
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
		_Instance = new PhantomBattleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomBattleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
