using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBenchData
{
	private int ActivityId;

	private readonly Dictionary<int, DangoBrawlBenchItemData> ItemDataMap = new Dictionary<int, DangoBrawlBenchItemData>();

	private const int MAX_CAPACITY = 999;

	public int MyActivityId => ActivityId;

	public void Init(int activityId, DangoBrawlBenchServerData serverData)
	{
		ActivityId = activityId;
		InitItemDataMap(serverData);
	}

	private void InitItemDataMap(DangoBrawlBenchServerData serverData)
	{
		foreach (DangoBrawlBenchItemServerData item in serverData.GetItemList())
		{
			DangoBrawlBenchItemData dangoBrawlBenchItemData = new DangoBrawlBenchItemData(item);
			dangoBrawlBenchItemData.MyLastAnchor = new ItemSucAnchor
			{
				SourceKind = EDragSourceKind.Bench
			};
			ItemDataMap[item.Uid] = dangoBrawlBenchItemData;
		}
	}

	public void AddItemDataToMap(DangoBrawlBenchItemServerData serverData, Nullable dropLguiPos = null, EDangoBrawlRotate bagRotation = EDangoBrawlRotate.Direction0, bool emitEvent = true)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBenchItemData dangoBrawlBenchItemData = new DangoBrawlBenchItemData(serverData, bagRotation);
		dangoBrawlBenchItemData.MyDropLguiPos = dropLguiPos;
		ItemDataMap[dangoBrawlBenchItemData.MyUid] = dangoBrawlBenchItemData;
		Nullable benchPos = (dropLguiPos.HasValue ? new Nullable(new FVector2D(dropLguiPos.Value.X, dropLguiPos.Value.Y)) : ((Nullable)null));
		dangoBrawlBenchItemData.MyLastAnchor = new ItemSucAnchor
		{
			SourceKind = EDragSourceKind.Bench,
			BenchPos = benchPos
		};
		if (emitEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBenchModified, EDangoBrawlModifyType.Add, dangoBrawlBenchItemData.MyUid);
		}
	}

	public void DelItemDataFromMap(int uid, bool emitEvent = true)
	{
		if (ItemDataMap.TryGetValue(uid, out DangoBrawlBenchItemData _))
		{
			ItemDataMap.Remove(uid);
			if (emitEvent)
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlBenchModified, EDangoBrawlModifyType.Remove, uid);
			}
		}
	}

	public bool MoveItem(int uid, Nullable dropLguiPos = null, EDangoBrawlRotate? newRotation = null, bool emitEvent = true)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!ItemDataMap.TryGetValue(uid, out DangoBrawlBenchItemData value))
		{
			return false;
		}
		value.MyDropLguiPos = dropLguiPos;
		if (newRotation.HasValue)
		{
			value.MyRotation = newRotation.Value;
		}
		Nullable benchPos = (dropLguiPos.HasValue ? new Nullable(new FVector2D(dropLguiPos.Value.X, dropLguiPos.Value.Y)) : ((Nullable)null));
		value.MyLastAnchor = new ItemSucAnchor
		{
			SourceKind = EDragSourceKind.Bench,
			BenchPos = benchPos
		};
		if (emitEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBenchModified, EDangoBrawlModifyType.Modify, uid);
		}
		return true;
	}

	public DangoBrawlBenchItemData? GetItem(int uid)
	{
		if (!ItemDataMap.TryGetValue(uid, out DangoBrawlBenchItemData value))
		{
			return null;
		}
		return value;
	}

	public List<DangoBrawlBenchItemData> GetItemList()
	{
		return new List<DangoBrawlBenchItemData>(ItemDataMap.Values);
	}

	public int GetAreaCount()
	{
		return DangoBrawlConfig.Instance.GetBenchAreaSizeByActivityId(ActivityId);
	}

	public bool HasCapacityFor(int n)
	{
		return ItemDataMap.Count + n <= 999;
	}
}
