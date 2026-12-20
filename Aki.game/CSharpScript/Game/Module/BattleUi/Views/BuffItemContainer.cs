using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BuffItemContainer
{
	private const int MAX_ITEM_COUNT = 6;

	private const int TICK_INTERVAL_FRAME_AT_MORE = 2;

	private readonly List<BuffItemInfo> BuffItemInfoList = new List<BuffItemInfo>();

	private readonly Dictionary<int, BuffItemInfo> BuffItemInfoMap = new Dictionary<int, BuffItemInfo>();

	private readonly Dictionary<long, BuffItemInfo> StateBuffItemInfoMap = new Dictionary<long, BuffItemInfo>();

	private readonly List<BuffItemInfo> BuffItemInfoPool = new List<BuffItemInfo>();

	private readonly List<BuffItemBase> HidingBuffItemList = new List<BuffItemBase>();

	private readonly BuffItemPool HiddenBuffItemPool = new BuffItemPool();

	private UUIItem? BuffParentItem;

	private int MaxItemCount;

	private bool IsSmallContainer;

	private bool IsPlayer;

	private bool IsRoleBuff;

	private UUIItem? ExceedTipItem;

	private CharacterBuffComponent? BuffComponent;

	private RoleBuffComponent? RoleBuffComponent;

	private int NextTickFrame;

	public void Init(UUIItem buffParentItem, int maxItemCount = 6, bool isSmallContainer = false, bool isPlayer = false, bool isRoleBuff = false, UUIItem? exceedTipItem = null)
	{
		BuffParentItem = buffParentItem;
		MaxItemCount = maxItemCount;
		IsSmallContainer = isSmallContainer;
		IsPlayer = isPlayer;
		IsRoleBuff = isRoleBuff;
		ExceedTipItem = exceedTipItem;
		RefreshExceedTipItemVisible();
	}

	public void Tick(float delta)
	{
		int frame = Time.Instance.Frame;
		if (frame < NextTickFrame)
		{
			return;
		}
		if (BuffItemInfoList.Count > 6)
		{
			NextTickFrame = frame + 2;
		}
		foreach (BuffItemInfo buffItemInfo in BuffItemInfoList)
		{
			BuffItemBase buffItem = buffItemInfo.BuffItem;
			if (buffItem == null)
			{
				break;
			}
			buffItem.Tick(delta);
		}
		for (int num = HidingBuffItemList.Count - 1; num >= 0; num--)
		{
			BuffItemBase buffItemBase = HidingBuffItemList[num];
			if (!buffItemBase.TickHiding(delta))
			{
				HidingBuffItemList.RemoveAt(num);
				buffItemBase.GetRootItem().SetHierarchyIndex(BuffItemInfoList.Count + HidingBuffItemList.Count);
				HiddenBuffItemPool.RecycleBuffItem(buffItemBase);
			}
		}
	}

	public void RefreshBuff(EntityHandle? entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsInit)
		{
			BuffComponent = null;
			RoleBuffComponent = null;
			ClearAll();
			return;
		}
		RecycleAll();
		BuffComponent = ((Entity)entityHandle.Entity).GetComponent<CharacterBuffComponent>();
		RoleBuffComponent = ((Entity)entityHandle.Entity).GetComponent<RoleBuffComponent>();
		CharacterGameplayCueComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterGameplayCueComponent>();
		AddBuffByCueComp(component);
		if (IsPlayer)
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
			PlayerGameplayCueComponent playerGameplayCueComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerGameplayCueComponent>() : null);
			if (playerGameplayCueComponent != null)
			{
				AddBuffByCueComp(playerGameplayCueComponent);
			}
		}
	}

	private void AddBuffByCueComp(BaseGameplayCueComponent cueComp)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		foreach (GameplayCueBase item in cueComp.GetAllCurrentCueRef())
		{
			GameplayCue cueConfig = item.CueConfig;
			ECueType cueType = (ECueType)cueConfig.CueType;
			if (cueType == ECueType.UITexture || cueType == ECueType.StateUITexture || cueType == ECueType.RoleUITexture || cueType == ECueType.CustomStyleUITexture)
			{
				AddBuffByCue(cueConfig, item.BuffHandleId);
			}
		}
	}

	public void AddBuffByCue(GameplayCue buffCueConfig, int handleId, bool playAnim = false)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		ECueType cueType = (ECueType)buffCueConfig.CueType;
		if (cueType == ECueType.UITexture && !IsRoleBuff)
		{
			if (CheckCanShow(buffCueConfig) && !BuffItemInfoMap.ContainsKey(handleId))
			{
				IActiveBuff buffByHandleId = GetBuffByHandleId(handleId);
				if (buffByHandleId != null)
				{
					BuffItemInfo buffItemInfo = NewBuffItemInfo(buffCueConfig);
					buffItemInfo.SingleBuff = buffByHandleId;
					BuffItemInfoMap[handleId] = buffItemInfo;
					AddBuffItemInfo(buffItemInfo, playAnim);
				}
			}
		}
		else if (cueType == ECueType.StateUITexture && !IsRoleBuff)
		{
			if (!CheckCanShow(buffCueConfig))
			{
				return;
			}
			long id = buffCueConfig.Id;
			if (StateBuffItemInfoMap.TryGetValue(id, out BuffItemInfo value))
			{
				if (value.BuffHandleSet.Add(handleId) && value.BuffItem != null)
				{
					value.BuffItem.SetNum(value.BuffHandleSet.Count);
					if (playAnim && BuffItemInfoList.IndexOf(value) < MaxItemCount)
					{
						value.BuffItem.PlayAddBuffAnim();
					}
				}
			}
			else
			{
				value = NewBuffItemInfo(buffCueConfig);
				value.BuffHandleSet.Add(handleId);
				StateBuffItemInfoMap[id] = value;
				AddBuffItemInfo(value, playAnim);
			}
		}
		else if (cueType == ECueType.RoleUITexture && IsRoleBuff)
		{
			if (CheckCanShow(buffCueConfig) && !BuffItemInfoMap.ContainsKey(handleId))
			{
				IActiveBuff buffByHandleId2 = GetBuffByHandleId(handleId);
				if (buffByHandleId2 != null)
				{
					BuffItemInfo buffItemInfo2 = NewBuffItemInfo(buffCueConfig);
					buffItemInfo2.SingleBuff = buffByHandleId2;
					BuffItemInfoMap[handleId] = buffItemInfo2;
					AddBuffItemInfo(buffItemInfo2, playAnim);
				}
			}
		}
		else if (cueType == ECueType.CustomStyleUITexture && !IsRoleBuff && !BuffItemInfoMap.ContainsKey(handleId))
		{
			IActiveBuff buffByHandleId3 = GetBuffByHandleId(handleId);
			if (buffByHandleId3 != null)
			{
				BuffItemInfo buffItemInfo3 = NewBuffItemInfo(buffCueConfig);
				buffItemInfo3.SingleBuff = buffByHandleId3;
				BuffItemInfoMap[handleId] = buffItemInfo3;
				AddBuffItemInfo(buffItemInfo3, playAnim);
			}
		}
	}

	private bool CheckCanShow(GameplayCue buffCueConfig)
	{
		if (IsSmallContainer && buffCueConfig.ParametersLength > 4 && buffCueConfig.Parameters(4) == "1")
		{
			return false;
		}
		return true;
	}

	public void RemoveBuffByCue(in GameplayCue buffCueConfig, int handleId, bool playAnim = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		GameplayCue val = buffCueConfig;
		switch ((ECueType)val.CueType)
		{
		case ECueType.UITexture:
		case ECueType.RoleUITexture:
		case ECueType.CustomStyleUITexture:
		{
			if (BuffItemInfoMap.Remove(handleId, out BuffItemInfo value2))
			{
				RemoveBuffItemInfo(value2, playAnim);
			}
			break;
		}
		case ECueType.StateUITexture:
		{
			val = buffCueConfig;
			long id = val.Id;
			if (StateBuffItemInfoMap.TryGetValue(id, out BuffItemInfo value) && value.BuffHandleSet.Remove(handleId))
			{
				if (value.BuffHandleSet.Count <= 0)
				{
					StateBuffItemInfoMap.Remove(id);
					RemoveBuffItemInfo(value, playAnim);
				}
				else if (value.BuffItem != null)
				{
					value.BuffItem.SetNum(value.BuffHandleSet.Count);
				}
			}
			break;
		}
		}
	}

	private BuffItemInfo NewBuffItemInfo(GameplayCue buffCueConfig)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		BuffItemInfo buffItemInfo = ((BuffItemInfoPool.Count > 0) ? ListExtensions.Pop<BuffItemInfo>((IList<BuffItemInfo>)BuffItemInfoPool) : new BuffItemInfo());
		buffItemInfo.SortId = BuffItemInfo.GenSortId();
		buffItemInfo.Priority = buffCueConfig.Priority;
		buffItemInfo.BuffCueConfig = buffCueConfig;
		return buffItemInfo;
	}

	private void RecycleBuffItemInfo(BuffItemInfo buffItemInfo)
	{
		buffItemInfo.Clear();
		BuffItemInfoPool.Add(buffItemInfo);
	}

	private void AddBuffItemInfo(BuffItemInfo buffItemInfo, bool playAnim = false)
	{
		int num = InsertBuffItemInfo(buffItemInfo);
		if (num < MaxItemCount)
		{
			if (BuffItemInfoList.Count > MaxItemCount)
			{
				DeactivateBuffItem(BuffItemInfoList[MaxItemCount]);
			}
			buffItemInfo.BuffItem = NewBuffItem(buffItemInfo.BuffCueConfig);
			ActivateBuffItem(buffItemInfo, num, playAnim);
		}
		RefreshExceedTipItemVisible();
	}

	private int InsertBuffItemInfo(BuffItemInfo newInfo)
	{
		int count = BuffItemInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			if (BuffItemInfo.Compare(BuffItemInfoList[i], newInfo) >= 0)
			{
				BuffItemInfoList.Insert(i, newInfo);
				return i;
			}
		}
		BuffItemInfoList.Add(newInfo);
		return count;
	}

	private void RemoveBuffItemInfo(BuffItemInfo buffItemInfo, bool playAnim = false)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int num = BuffItemInfoList.IndexOf(buffItemInfo);
		if (num < 0)
		{
			return;
		}
		BuffItemInfoList.RemoveAt(num);
		if (num < MaxItemCount)
		{
			DeactivateBuffItem(buffItemInfo, playAnim);
			if (BuffItemInfoList.Count >= MaxItemCount)
			{
				BuffItemInfo buffItemInfo2 = BuffItemInfoList[MaxItemCount - 1];
				if (buffItemInfo2.BuffItem != null)
				{
					Log instance = Log.Instance;
					ref Nullable buffCueConfig = ref buffItemInfo2.BuffCueConfig;
					long? num2;
					if (!buffCueConfig.HasValue)
					{
						num2 = null;
					}
					else
					{
						GameplayCue valueOrDefault = buffCueConfig.GetValueOrDefault();
						num2 = valueOrDefault.Id;
					}
					(string, object) reference = ("cueId", num2);
					instance.Error((ELogModule)35, (ELogAuthor)17, "有残留的buffItem引用", new ReadOnlySpan<(string, object)>(in reference));
				}
				buffItemInfo2.BuffItem = NewBuffItem(buffItemInfo2.BuffCueConfig);
				ActivateBuffItem(buffItemInfo2, MaxItemCount - 1);
			}
		}
		RecycleBuffItemInfo(buffItemInfo);
		RefreshExceedTipItemVisible();
	}

	private IActiveBuff? GetBuffByHandleId(int handleId)
	{
		IActiveBuff? buffByHandle = BuffComponent.GetBuffByHandle(handleId);
		if (buffByHandle == null)
		{
			RoleBuffComponent? roleBuffComponent = RoleBuffComponent;
			if (roleBuffComponent == null)
			{
				return null;
			}
			PlayerBuffComponent? formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			if (formationBuffComp == null)
			{
				return null;
			}
			buffByHandle = formationBuffComp.GetBuffByHandle(handleId);
		}
		return buffByHandle;
	}

	private BuffItemBase NewBuffItem(Nullable cueConfig)
	{
		return HiddenBuffItemPool.GetBuffItem((USceneComponent)(object)BuffParentItem, cueConfig);
	}

	private void ActivateBuffItem(BuffItemInfo buffItemInfo, int index, bool playAnim = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BuffItemBase buffItem = buffItemInfo.BuffItem;
		buffItem.Activate(buffItemInfo.BuffCueConfig.Value, buffItemInfo.SingleBuff, playAnim, buffItemInfo.BuffHandleSet.Count);
		if (index <= 0)
		{
			buffItem.GetRootItem().SetHierarchyIndex(0);
			return;
		}
		BuffItemBase buffItem2 = BuffItemInfoList[index - 1].BuffItem;
		if (buffItem2 != null)
		{
			buffItem.GetRootItem().SetHierarchyIndex(buffItem2.GetRootItem().GetHierarchyIndex() + 1);
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "要插入的buff图标前面的buff没有buffItem", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void DeactivateBuffItem(BuffItemInfo buffItemInfo, bool playAnim = false)
	{
		BuffItemBase buffItem = buffItemInfo.BuffItem;
		if (buffItem != null)
		{
			buffItemInfo.BuffItem = null;
			if (playAnim)
			{
				buffItem.DeactivateWithCloseAnim();
				HidingBuffItemList.Add(buffItem);
			}
			else
			{
				buffItem.Deactivate();
				buffItem.GetRootItem().SetHierarchyIndex(BuffItemInfoList.Count + HidingBuffItemList.Count);
				HiddenBuffItemPool.RecycleBuffItem(buffItem);
			}
		}
	}

	private void RefreshExceedTipItemVisible()
	{
		UUIItem? exceedTipItem = ExceedTipItem;
		if (exceedTipItem != null)
		{
			exceedTipItem.SetUIActive(BuffItemInfoList.Count > MaxItemCount);
		}
	}

	public void ClearAll()
	{
		foreach (BuffItemInfo buffItemInfo in BuffItemInfoList)
		{
			buffItemInfo.BuffItem?.DestroyCompatible();
		}
		BuffItemInfoList.Clear();
		BuffItemInfoMap.Clear();
		StateBuffItemInfoMap.Clear();
		BuffItemInfoPool.Clear();
		foreach (BuffItemBase hidingBuffItem in HidingBuffItemList)
		{
			hidingBuffItem.Deactivate();
			hidingBuffItem.DestroyCompatible();
		}
		HidingBuffItemList.Clear();
		HiddenBuffItemPool.Clear();
		NextTickFrame = 0;
	}

	public void RecycleAll()
	{
		foreach (BuffItemInfo buffItemInfo in BuffItemInfoList)
		{
			BuffItemBase buffItem = buffItemInfo.BuffItem;
			if (buffItem == null)
			{
				break;
			}
			buffItem.Deactivate();
			HiddenBuffItemPool.RecycleBuffItem(buffItem);
			RecycleBuffItemInfo(buffItemInfo);
		}
		BuffItemInfoList.Clear();
		BuffItemInfoMap.Clear();
		StateBuffItemInfoMap.Clear();
		foreach (BuffItemBase hidingBuffItem in HidingBuffItemList)
		{
			hidingBuffItem.Deactivate();
			HiddenBuffItemPool.RecycleBuffItem(hidingBuffItem);
		}
		HidingBuffItemList.Clear();
		NextTickFrame = 0;
	}
}
