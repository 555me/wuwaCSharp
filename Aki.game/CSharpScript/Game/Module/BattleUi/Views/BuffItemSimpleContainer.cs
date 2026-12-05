using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BuffItemSimpleContainer
{
	private const int MAX_ITEM_COUNT = 6;

	private const int TICK_INTERVAL_FRAME_AT_MORE = 2;

	private readonly List<BuffItemInfo> BuffItemInfoList = new List<BuffItemInfo>();

	private readonly Dictionary<long, BuffItemInfo> StateBuffItemInfoMap = new Dictionary<long, BuffItemInfo>();

	private readonly List<BuffItemInfo> BuffItemInfoPool = new List<BuffItemInfo>();

	private readonly List<BuffItemBase> HidingBuffItemList = new List<BuffItemBase>();

	private readonly BuffItemPool HiddenBuffItemPool = new BuffItemPool();

	private UUIItem? BuffParentItem;

	private int MaxItemCount;

	private bool IsSmallContainer;

	private int NextTickFrame;

	public void Init(UUIItem buffParentItem, int maxItemCount = 6, bool isSmallContainer = false)
	{
		BuffParentItem = buffParentItem;
		MaxItemCount = maxItemCount;
		IsSmallContainer = isSmallContainer;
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

	public void RefreshBuff(List<long> buffIds)
	{
		ClearAll();
		foreach (long buffId in buffIds)
		{
			AddBuffByBuffId(buffId);
		}
	}

	public void AddBuffByBuffId(long buffId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
		if (buffDefinition?.GameplayCueIds == null)
		{
			return;
		}
		long[] gameplayCueIds = buffDefinition.GameplayCueIds;
		for (int i = 0; i < gameplayCueIds.Length; i++)
		{
			Nullable configById = GameplayCueController.GetConfigById(gameplayCueIds[i]);
			if (configById.HasValue)
			{
				AddBuffByCue(configById.Value, buffId);
			}
		}
	}

	public void AddBuffByCue(in GameplayCue buffCueConfig, long handleId, bool playAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (CheckCanShow(buffCueConfig))
		{
			GameplayCue val = buffCueConfig;
			long id = val.Id;
			if (StateBuffItemInfoMap.TryGetValue(id, out BuffItemInfo value))
			{
				value.BuffHandleSet.Add(handleId);
				return;
			}
			value = NewBuffItemInfo(buffCueConfig);
			value.BuffHandleSet.Add(handleId);
			StateBuffItemInfoMap[id] = value;
			AddBuffItemInfo(value, playAnim);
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

	public void RemoveBuffByBuffId(long buffId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
		if (buffDefinition?.GameplayCueIds == null)
		{
			return;
		}
		long[] gameplayCueIds = buffDefinition.GameplayCueIds;
		for (int i = 0; i < gameplayCueIds.Length; i++)
		{
			Nullable configById = GameplayCueController.GetConfigById(gameplayCueIds[i]);
			if (configById.HasValue)
			{
				RemoveBuffByCue(configById.Value, buffId);
			}
		}
	}

	public void RemoveBuffByCue(GameplayCue buffCueConfig, long handleId, bool playAnim = false)
	{
		long id = buffCueConfig.Id;
		if (StateBuffItemInfoMap.TryGetValue(id, out BuffItemInfo value) && value.BuffHandleSet.Contains(handleId))
		{
			value.BuffHandleSet.Remove(handleId);
			if (value.BuffHandleSet.Count <= 0)
			{
				StateBuffItemInfoMap.Remove(id);
				RemoveBuffItemInfo(value, playAnim);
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
	}

	private BuffItemBase NewBuffItem(Nullable cueConfig)
	{
		return HiddenBuffItemPool.GetBuffItem((USceneComponent)(object)BuffParentItem, cueConfig);
	}

	private void ActivateBuffItem(BuffItemInfo buffItemInfo, int index, bool playAnim = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BuffItemBase buffItem = buffItemInfo.BuffItem;
		buffItem.Activate(buffItemInfo.BuffCueConfig.Value, buffItemInfo.SingleBuff, playAnim);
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

	public void ClearAll()
	{
		foreach (BuffItemInfo buffItemInfo in BuffItemInfoList)
		{
			buffItemInfo.BuffItem?.DestroyCompatible();
		}
		BuffItemInfoList.Clear();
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
}
