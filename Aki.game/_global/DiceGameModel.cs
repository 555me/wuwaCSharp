using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Model(0)]
public class DiceGameModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenBpLevelUpViewAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int bpLevel;

		public DiceGameModel _003C_003E4__this;

		private DiceGameLevelUpViewData _003Cdata_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameModel diceGameModel = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					_003Cdata_003E5__2 = new DiceGameLevelUpViewData
					{
						BpLevel = bpLevel
					};
					diceGameModel.PendingLevelUpData = _003Cdata_003E5__2;
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameLevelUpView, _003Cdata_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenBpLevelUpViewAsync_003Ed__13>(ref val, ref this);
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
				if (diceGameModel.PendingLevelUpData == _003Cdata_003E5__2)
				{
					diceGameModel.PendingLevelUpData = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
			_003C_003Et__builder.SetResult();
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

	private DiceGameLevelUpViewData? PendingLevelUpData;

	internal readonly HashSet<EDiceGameConfirmId> NotShowAgainConfirmIds = new HashSet<EDiceGameConfirmId>();

	private static DiceGameModel? _Instance;

	public static DiceGameModel Instance => _Instance;

	public event Action<int>? ViewDataChanged;

	internal void NotifyBpDataChanged(int activityId)
	{
		ViewDataChanged?.Invoke(activityId);
		EventSystem.Instance.Emit(EEventName.RefreshDiceGameRedDot, activityId);
	}

	internal IReadOnlyList<DiceGameMapNpcData> GetMapNpcList(int activityId)
	{
		return DiceGameMapData.BuildNpcList(activityId, GetViewData(activityId));
	}

	internal DiceGameMapNpcData? GetDefaultMapNpc(int activityId, int requestedNpcId = 0)
	{
		return DiceGameMapData.FindDefault(GetMapNpcList(activityId), requestedNpcId);
	}

	internal DiceGameMapNpcData? GetMapNpc(int activityId, int npcId)
	{
		foreach (DiceGameMapNpcData mapNpc in GetMapNpcList(activityId))
		{
			if (mapNpc.NpcId == npcId)
			{
				return mapNpc;
			}
		}
		return null;
	}

	internal DiceGameMapNpcData? GetMapNpcByMarkId(int activityId, int markId)
	{
		foreach (DiceGameMapNpcData mapNpc in GetMapNpcList(activityId))
		{
			if (mapNpc.MarkId == markId)
			{
				return mapNpc;
			}
		}
		return null;
	}

	internal DiceGameMapNpcData? GetMapNpcByEntityId(int activityId, int entityId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameMapNpcData mapNpc in GetMapNpcList(activityId))
		{
			DiceGameNpc config = mapNpc.Config;
			if (config.EntityId == entityId)
			{
				return mapNpc;
			}
		}
		return null;
	}

	internal void NotifyViewDataChanged(int activityId, DiceGameViewData? viewData)
	{
		ViewDataChanged?.Invoke(activityId);
		RefreshRedDot(activityId);
	}

	internal void ShowBpLevelUp(int bpLevel)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!(UiManager.Instance.GetViewByName(EUiViewName.DiceGameLevelUpView) is DiceGameLevelUpView diceGameLevelUpView) || !diceGameLevelUpView.TryReplay(bpLevel))
		{
			if (PendingLevelUpData != null && UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLevelUpView))
			{
				PendingLevelUpData.BpLevel = bpLevel;
			}
			else
			{
				UniTaskExtensions.Forget(OpenBpLevelUpViewAsync(bpLevel));
			}
		}
	}

	[AsyncStateMachine(typeof(_003COpenBpLevelUpViewAsync_003Ed__13))]
	private UniTask OpenBpLevelUpViewAsync(int bpLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBpLevelUpViewAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bpLevel = bpLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBpLevelUpViewAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DiceGameViewData? GetViewData(int activityId)
	{
		return DiceGameController.Instance.GetActivityData(activityId)?.GetViewData();
	}

	public int GetDiceItemCount(int configId)
	{
		DiceGameViewData defaultActivityViewData = GetDefaultActivityViewData();
		if (defaultActivityViewData == null)
		{
			return 0;
		}
		return DiceGameLoadoutRules.OwnedDiceCount(defaultActivityViewData, configId);
	}

	public int GetBadgeItemCount(int configId)
	{
		DiceGameViewData defaultActivityViewData = GetDefaultActivityViewData();
		if (defaultActivityViewData == null || !DiceGameLoadoutRules.OwnsBadge(defaultActivityViewData, configId))
		{
			return 0;
		}
		return 1;
	}

	public int GetCoreBadgeItemCount(int configId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(configId);
		if (!coreBadge.HasValue)
		{
			return 0;
		}
		DiceGameCoreBadge value = coreBadge.Value;
		DiceGameViewData viewData = GetViewData(value.ActivityId);
		if (viewData == null || !DiceGameLoadoutRules.OwnsCoreBadge(viewData, configId))
		{
			return 0;
		}
		return 1;
	}

	internal int GetCoreBadgeLevel(int coreBadgeId, int activityId = 0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!DiceGameConfig.IsCoreBadgeId(coreBadgeId))
		{
			return 0;
		}
		int num;
		if (activityId <= 0)
		{
			Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(coreBadgeId);
			if (!coreBadge.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
				num = valueOrDefault.ActivityId;
			}
		}
		else
		{
			num = activityId;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return 0;
		}
		DiceGameViewData viewData = GetViewData(num2);
		if (viewData == null)
		{
			return 0;
		}
		return DiceGameLoadoutRules.CoreBadgeLevel(viewData, coreBadgeId);
	}

	internal string GetEffectiveCoreBadgeIcon(int coreBadgeId, int activityId = 0)
	{
		return DiceGamePresentationConfig.GetCoreBadgeIcon(coreBadgeId, GetCoreBadgeLevel(coreBadgeId, activityId));
	}

	private DiceGameViewData? GetDefaultActivityViewData()
	{
		foreach (DiceGameActivityData currentActivityData in DiceGameController.Instance.GetCurrentActivityDataList())
		{
			DiceGameViewData viewData = currentActivityData.GetViewData();
			if (viewData != null)
			{
				return viewData;
			}
		}
		return null;
	}

	public void ClearMatch()
	{
		DiceGameMatchController.Instance.ClearGate();
	}

	protected override bool OnClear()
	{
		ViewDataChanged = null;
		PendingLevelUpData = null;
		NotShowAgainConfirmIds.Clear();
		return ((ModelBase)this).OnClear();
	}

	private static ServerStorageSet? GetReadSet(EClientStorageSystemIdType type)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return ServerStorageModel.Instance.Get(type) as ServerStorageSet;
	}

	private static bool IsSharedItem(int id)
	{
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(id);
		if ((uint)(itemDataTypeByConfigId - 39) <= 1u)
		{
			return true;
		}
		return false;
	}

	private static bool TryGetStorageKey(int activityId, int id, out int key)
	{
		key = 0;
		if (IsSharedItem(id))
		{
			key = id;
			return true;
		}
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(activityId);
		if (activityData == null)
		{
			return false;
		}
		long num = (long)id * 10L + activityData.StorageSlot;
		if ((num < int.MinValue || num > int.MaxValue) ? true : false)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", activityId);
			buffer[1] = ("Id", id);
			instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGame][RedDot] 存储 Key 溢出 int", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		key = (int)num;
		return true;
	}

	private static bool IsRead(EClientStorageSystemIdType type, int activityId, int id)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetStorageKey(activityId, id, out var key))
		{
			return GetReadSet(type)?.Has(key) ?? false;
		}
		return false;
	}

	private static bool WriteRead(EClientStorageSystemIdType type, int activityId, int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageSet readSet = GetReadSet(type);
		if (readSet == null || !TryGetStorageKey(activityId, id, out var key) || readSet.Has(key))
		{
			return false;
		}
		readSet.Add(key);
		return true;
	}

	internal void RefreshRedDot(int activityId)
	{
		EventSystem.Instance.Emit(EEventName.RefreshDiceGameRedDot, activityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	internal bool HasRedDot(int activityId)
	{
		if (!HasClaimableReward(activityId))
		{
			return HasNewEquipItem(activityId);
		}
		return true;
	}

	internal bool HasConstructRedDot(int activityId)
	{
		if (!HasNewEquipItem(activityId))
		{
			return HasNewPreset(activityId);
		}
		return true;
	}

	internal bool HasClaimableReward(int activityId)
	{
		return ActivityModel.Instance.HasBpRedDot(activityId);
	}

	internal bool HasNewEquipItem(int activityId)
	{
		if (!HasNewDice(activityId) && !HasNewBadge(activityId))
		{
			return HasNewCoreBadge(activityId);
		}
		return true;
	}

	internal bool HasNewDice(int activityId)
	{
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null)
		{
			return false;
		}
		foreach (DiceGameDiceSnapshot dice in viewData.DiceList)
		{
			if (dice.Id > 0 && dice.Num > 0 && IsDiceNew(activityId, dice.Id))
			{
				return true;
			}
		}
		return false;
	}

	internal bool HasNewBadge(int activityId)
	{
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null)
		{
			return false;
		}
		foreach (DiceGameBadgeSnapshot badge in viewData.BadgeList)
		{
			if (badge.Id > 0 && IsBadgeNew(activityId, badge.Id))
			{
				return true;
			}
		}
		return false;
	}

	internal bool HasNewCoreBadge(int activityId)
	{
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null)
		{
			return false;
		}
		foreach (int obtainableCoreBadgeId in viewData.ObtainableCoreBadgeIds)
		{
			if (DiceGameLoadoutRules.OwnsCoreBadge(viewData, obtainableCoreBadgeId) && IsCoreBadgeNew(activityId, obtainableCoreBadgeId))
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsDiceNew(int activityId, int diceId)
	{
		return !IsRead((EClientStorageSystemIdType)110, activityId, diceId);
	}

	internal bool IsBadgeNew(int activityId, int badgeId)
	{
		return !IsRead((EClientStorageSystemIdType)110, activityId, badgeId);
	}

	internal bool IsCoreBadgeNew(int activityId, int coreBadgeId)
	{
		return !IsRead((EClientStorageSystemIdType)110, activityId, coreBadgeId);
	}

	internal void MarkItemRead(int activityId, int id)
	{
		if (WriteRead((EClientStorageSystemIdType)110, activityId, id))
		{
			RefreshItemRedDot(activityId, IsSharedItem(id));
		}
	}

	internal void MarkItemsRead(int activityId, IEnumerable<int> ids)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (int id in ids)
		{
			if (WriteRead((EClientStorageSystemIdType)110, activityId, id))
			{
				flag = true;
				flag2 |= IsSharedItem(id);
			}
		}
		if (flag)
		{
			RefreshItemRedDot(activityId, flag2);
		}
	}

	private void RefreshItemRedDot(int activityId, bool shared)
	{
		if (!shared)
		{
			RefreshRedDot(activityId);
			return;
		}
		foreach (DiceGameActivityData currentActivityData in DiceGameController.Instance.GetCurrentActivityDataList())
		{
			RefreshRedDot(currentActivityData.Id);
		}
	}

	internal bool IsPresetNew(int activityId, int presetId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null || !DiceGameLoadoutRules.TryGetPreset(activityId, presetId, out var preset))
		{
			return false;
		}
		if (DiceGameLoadoutRules.IsPresetUnlocked(viewData, preset))
		{
			return !IsRead((EClientStorageSystemIdType)114, activityId, presetId);
		}
		return false;
	}

	internal bool HasNewPreset(int activityId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null)
		{
			return false;
		}
		foreach (DiceGamePreset preset in DiceGameConfig.Instance.GetPresets(activityId))
		{
			DiceGamePreset current = preset;
			if (DiceGameLoadoutRules.IsPlayerPreset(current, activityId) && DiceGameLoadoutRules.IsPresetUnlocked(viewData, current) && !IsRead((EClientStorageSystemIdType)114, activityId, current.Id))
			{
				return true;
			}
		}
		return false;
	}

	internal void MarkPresetRead(int activityId, int presetId)
	{
		if (WriteRead((EClientStorageSystemIdType)114, activityId, presetId))
		{
			RefreshRedDot(activityId);
		}
	}

	internal void MarkPresetsRead(int activityId, IEnumerable<int> presetIds)
	{
		bool flag = false;
		foreach (int presetId in presetIds)
		{
			if (IsPresetNew(activityId, presetId))
			{
				flag |= WriteRead((EClientStorageSystemIdType)114, activityId, presetId);
			}
		}
		if (flag)
		{
			RefreshRedDot(activityId);
		}
	}

	internal bool IsNpcNew(int activityId, int npcId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMapNpcData mapNpc = GetMapNpc(activityId, npcId);
		if (mapNpc != null)
		{
			return DiceGameMapData.IsNpcRowNew(activityId, mapNpc.Config, mapNpc.State);
		}
		return false;
	}

	internal bool HasNewNpc(int activityId)
	{
		foreach (DiceGameMapNpcData mapNpc in GetMapNpcList(activityId))
		{
			if (mapNpc.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsNpcRead(int activityId, int npcId)
	{
		return IsRead((EClientStorageSystemIdType)113, activityId, npcId);
	}

	internal void MarkNpcRead(int activityId, int npcId)
	{
		if (WriteRead((EClientStorageSystemIdType)113, activityId, npcId))
		{
			RefreshRedDot(activityId);
		}
	}

	private static int GetBadgeSlotReadId(int slotIndex)
	{
		return -slotIndex;
	}

	private int GetUnlockedBadgeSlots(int activityId)
	{
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData != null)
		{
			return DiceGameEntryController.GetUnlockedBadgeSlots(activityId, viewData.RankInfo?.RankLevel ?? 0);
		}
		return 0;
	}

	internal bool HasUnusedNewBadgeSlot(int activityId)
	{
		int unlockedBadgeSlots = GetUnlockedBadgeSlots(activityId);
		for (int i = 1; i < unlockedBadgeSlots; i++)
		{
			if (!IsRead((EClientStorageSystemIdType)110, activityId, GetBadgeSlotReadId(i)))
			{
				return true;
			}
		}
		return false;
	}

	internal int MarkBadgeSlotsSeen(int activityId)
	{
		int unlockedBadgeSlots = GetUnlockedBadgeSlots(activityId);
		int num = unlockedBadgeSlots;
		for (int i = 1; i < unlockedBadgeSlots; i++)
		{
			if (WriteRead((EClientStorageSystemIdType)110, activityId, GetBadgeSlotReadId(i)) && num == unlockedBadgeSlots)
			{
				num = i;
			}
		}
		if (num < unlockedBadgeSlots)
		{
			RefreshRedDot(activityId);
		}
		return num;
	}

	internal bool TryTakeCollectUnlockAnim(int activityId, int id)
	{
		if (IsRead((EClientStorageSystemIdType)112, activityId, id) || !CollectUnlockedIds(activityId).Contains(id))
		{
			return false;
		}
		return WriteRead((EClientStorageSystemIdType)112, activityId, id);
	}

	private HashSet<int> CollectUnlockedIds(int activityId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		DiceGameViewData viewData = GetViewData(activityId);
		if (viewData == null)
		{
			return hashSet;
		}
		hashSet.UnionWith(viewData.UnlockDiceConfig);
		hashSet.UnionWith(viewData.UnlockBadgeConfig);
		hashSet.UnionWith(viewData.UnlockCoreBadgeConfig);
		hashSet.UnionWith(viewData.UnlockWeather);
		return hashSet;
	}

	public static DiceGameModel GetOrCreateInstance()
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
		_Instance = new DiceGameModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGameModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
