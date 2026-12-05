using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

public class DangoBrawlRollbackController
{
	private class AnchorRestoreEntry
	{
		public int Uid;

		public int ConfigId;

		public DangoBrawlBackpackItemData? BagItem;

		public EItemZone FromZone;

		public ItemSucAnchor? Anchor;
	}

	private readonly ActivityDangoBrawlData Data;

	private readonly Dictionary<int, ItemSucAnchor> ServerAnchors = new Dictionary<int, ItemSucAnchor>();

	public DangoBrawlRollbackController(ActivityDangoBrawlData data)
	{
		Data = data;
	}

	public void Start()
	{
		RebuildFromServerData();
	}

	public void Stop()
	{
	}

	public EItemZone ResolveZone(int uid)
	{
		if (Data.BagpackData?.GetItem(uid) != null)
		{
			return EItemZone.Bag;
		}
		if (Data.BenchData?.GetItem(uid) != null)
		{
			return EItemZone.Bench;
		}
		return EItemZone.None;
	}

	public EItemZone ResolveServerZone(int uid)
	{
		if (!ServerAnchors.TryGetValue(uid, out ItemSucAnchor value))
		{
			return EItemZone.None;
		}
		if (value.SourceKind != EDragSourceKind.Bench)
		{
			return EItemZone.Bag;
		}
		return EItemZone.Bench;
	}

	public static EBagOpKind DeriveOpKind(EItemZone from, EItemZone to)
	{
		switch (from)
		{
		case EItemZone.Bench:
			switch (to)
			{
			case EItemZone.Bag:
				return EBagOpKind.BenchToBag;
			case EItemZone.Bench:
				return EBagOpKind.BenchToBench;
			}
			break;
		case EItemZone.Bag:
			switch (to)
			{
			case EItemZone.Bag:
				return EBagOpKind.BagToBag;
			case EItemZone.Bench:
				return EBagOpKind.BagToBench;
			}
			break;
		case EItemZone.None:
			switch (to)
			{
			case EItemZone.Bag:
				return EBagOpKind.BenchToBag;
			case EItemZone.Bench:
				return EBagOpKind.BagToBench;
			}
			break;
		}
		return EBagOpKind.BagToBag;
	}

	private void CommitBagAnchor(int uid, PanelPos leftTop, EDangoBrawlRotate rotate)
	{
		ServerAnchors[uid] = new ItemSucAnchor
		{
			SourceKind = EDragSourceKind.Bag,
			BagPos = (leftTop, rotate)
		};
	}

	private void CommitBenchAnchor(int uid)
	{
		DangoBrawlBenchItemData dangoBrawlBenchItemData = Data.BenchData?.GetItem(uid);
		ServerAnchors[uid] = new ItemSucAnchor
		{
			SourceKind = EDragSourceKind.Bench,
			BenchPos = dangoBrawlBenchItemData?.MyDropLguiPos
		};
	}

	public void RebuildFromServerData()
	{
		ServerAnchors.Clear();
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData != null)
		{
			foreach (DangoBrawlBackpackItemData item in bagpackData.GetItemList())
			{
				CommitBagAnchor(item.MyUid, item.MyLeftTopPos, item.MyRotation);
			}
		}
		if (benchData == null)
		{
			return;
		}
		foreach (DangoBrawlBenchItemData item2 in benchData.GetItemList())
		{
			CommitBenchAnchor(item2.MyUid);
		}
	}

	public RestoreReport RestoreToServerAnchor(IReadOnlyCollection<int> uids)
	{
		RestoreReport restoreReport = new RestoreReport();
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null || uids.Count == 0)
		{
			return restoreReport;
		}
		HashSet<int> hashSet = new HashSet<int>();
		List<AnchorRestoreEntry> list = new List<AnchorRestoreEntry>(uids.Count);
		foreach (int uid in uids)
		{
			if (uid > 0 && hashSet.Add(uid))
			{
				DangoBrawlBackpackItemData item = bagpackData.GetItem(uid);
				DangoBrawlBenchItemData item2 = benchData.GetItem(uid);
				int num = item?.MyConfigId ?? item2?.MyConfigId ?? 0;
				if (num <= 0)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ServerAnchor] uid={uid} 两区数据均无，跳过锚点还原", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					ServerAnchors.TryGetValue(uid, out ItemSucAnchor value);
					list.Add(new AnchorRestoreEntry
					{
						Uid = uid,
						ConfigId = num,
						BagItem = item,
						FromZone = ResolveZone(uid),
						Anchor = value
					});
				}
			}
		}
		if (list.Count == 0)
		{
			return restoreReport;
		}
		foreach (AnchorRestoreEntry item5 in list)
		{
			benchData.DelItemDataFromMap(item5.Uid);
			bagpackData.RemoveItemData(item5.Uid, emitEvent: false);
		}
		bool flag = false;
		foreach (AnchorRestoreEntry item6 in SortBagConfigFirst(list))
		{
			ItemSucAnchor? anchor = item6.Anchor;
			if (anchor != null && anchor.BagPos.HasValue)
			{
				(PanelPos LeftTopPos, EDangoBrawlRotate Rotate) value2 = item6.Anchor.BagPos.Value;
				PanelPos item3 = value2.LeftTopPos;
				EDangoBrawlRotate item4 = value2.Rotate;
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = item6.BagItem ?? new DangoBrawlBackpackItemData(DangoBrawlBackPackItemServerData.MakeData(item6.Uid, item6.ConfigId, item3, item4));
				dangoBrawlBackpackItemData.MyLeftTopPos = item3;
				dangoBrawlBackpackItemData.MyRotation = item4;
				if (bagpackData.AddItemData(dangoBrawlBackpackItemData, emitEvent: false))
				{
					continue;
				}
				restoreReport.FailedUids.Add(item6.Uid);
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ServerAnchor] uid={item6.Uid} 锚点格被占（未确认乐观操作），降级入备战席 pos=[{item3.RowIndex},{item3.ColIndex}]", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				ItemSucAnchor? anchor2 = item6.Anchor;
				if (anchor2 != null && anchor2.SourceKind == EDragSourceKind.Bench)
				{
					benchData.AddItemDataToMap(DangoBrawlBenchServerData.MakeData(item6.Uid, item6.ConfigId), item6.Anchor.BenchPos);
					continue;
				}
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ServerAnchor] uid={item6.Uid} 无服务器锚点（确认点覆盖有漏？），降级入备战席", default(ReadOnlySpan<(string, object)>));
			}
			benchData.AddItemDataToMap(DangoBrawlBenchServerData.MakeData(item6.Uid, item6.ConfigId));
			flag = true;
		}
		foreach (AnchorRestoreEntry item7 in list)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, DeriveOpKind(item7.FromZone, ResolveZone(item7.Uid)), item7.Uid);
		}
		if (flag)
		{
			Audit("anchor-restore-degraded");
		}
		return restoreReport;
	}

	public void RestoreToServerAnchorWithVisualCancel(IReadOnlyCollection<int> uids, InteractionPayload entry)
	{
		RestoreToServerAnchor(uids);
		entry.Adapter.Cancel(entry.Visual, entry.LastSucAnchor);
		DangoBrawlModel.Instance?.GetTouchController()?.ReleaseHoldingSourceView(entry.SourceView);
	}

	private static List<AnchorRestoreEntry> SortBagConfigFirst(List<AnchorRestoreEntry> entries)
	{
		List<AnchorRestoreEntry> list = new List<AnchorRestoreEntry>(entries.Count);
		foreach (AnchorRestoreEntry entry in entries)
		{
			if (DangoBrawlConfig.Instance.GetItemConfigTypeById(entry.ConfigId) == EDangoBrawlItemType.Bag)
			{
				list.Add(entry);
			}
		}
		foreach (AnchorRestoreEntry entry2 in entries)
		{
			if (DangoBrawlConfig.Instance.GetItemConfigTypeById(entry2.ConfigId) != EDangoBrawlItemType.Bag)
			{
				list.Add(entry2);
			}
		}
		return list;
	}

	public OpSnapshot TakeSnapshot(OpSnapshotItem[] items)
	{
		return new OpSnapshot
		{
			Items = items
		};
	}

	public RestoreReport RestoreSnapshot(OpSnapshot snapshot)
	{
		RestoreReport restoreReport = new RestoreReport();
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null)
		{
			return restoreReport;
		}
		List<OpSnapshotItem> list = SortBagFirst(snapshot.Items);
		EItemZone[] array = new EItemZone[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			OpSnapshotItem opSnapshotItem = list[i];
			array[i] = EItemZone.None;
			if (opSnapshotItem.Item == null)
			{
				continue;
			}
			int myUid = opSnapshotItem.Item.MyUid;
			if (myUid > 0)
			{
				array[i] = ResolveZone(myUid);
				if (opSnapshotItem.RestoreTo == ERestoreZone.Bench)
				{
					bagpackData.RemoveItemData(myUid, emitEvent: false);
					benchData.DelItemDataFromMap(myUid);
					continue;
				}
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bagpackData.GetItem(myUid) ?? opSnapshotItem.Item;
				benchData.DelItemDataFromMap(myUid);
				bagpackData.RemoveItemData(myUid, emitEvent: false);
				dangoBrawlBackpackItemData.MyLeftTopPos = opSnapshotItem.Pos;
				dangoBrawlBackpackItemData.MyRotation = opSnapshotItem.Rot;
				opSnapshotItem.Item = dangoBrawlBackpackItemData;
			}
		}
		foreach (OpSnapshotItem item in list)
		{
			if (item.Item != null && item.Item.MyUid > 0)
			{
				if (item.RestoreTo == ERestoreZone.Bench)
				{
					RestoreToBench(benchData, item);
				}
				else
				{
					RestoreToBag(bagpackData, item, restoreReport);
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			OpSnapshotItem opSnapshotItem2 = list[j];
			if (opSnapshotItem2.Item != null && opSnapshotItem2.Item.MyUid > 0)
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, DeriveOpKind(array[j], ResolveZone(opSnapshotItem2.Item.MyUid)), opSnapshotItem2.Item.MyUid);
			}
		}
		return restoreReport;
	}

	public void RestoreWithVisualCancel(IReadOnlyList<OpSnapshot> snapshots, InteractionPayload entry)
	{
		foreach (OpSnapshot snapshot in snapshots)
		{
			RestoreSnapshot(snapshot);
		}
		entry.Adapter.Cancel(entry.Visual, entry.LastSucAnchor);
		DangoBrawlModel.Instance?.GetTouchController()?.ReleaseHoldingSourceView(entry.SourceView);
	}

	private static void RestoreToBag(DangoBrawlBackpackData bag, OpSnapshotItem s, RestoreReport report)
	{
		if (!bag.AddItemData(s.Item, emitEvent: false))
		{
			report.FailedUids.Add(s.Item.MyUid);
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[RollbackController] uid={s.Item.MyUid} 还原回背包失败（格子被占/越界），pos=[{s.Pos.RowIndex},{s.Pos.ColIndex}]", default(ReadOnlySpan<(string, object)>));
		}
	}

	private static void RestoreToBench(DangoBrawlBenchData bench, OpSnapshotItem s)
	{
		DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(s.Item.MyUid, s.Item.MyConfigId);
		bench.AddItemDataToMap(serverData, s.BenchDropPos);
	}

	private static List<OpSnapshotItem> SortBagFirst(OpSnapshotItem[] items)
	{
		List<OpSnapshotItem> list = new List<OpSnapshotItem>(items.Length);
		OpSnapshotItem[] array = items;
		foreach (OpSnapshotItem opSnapshotItem in array)
		{
			DangoBrawlBackpackItemData item = opSnapshotItem.Item;
			if (item != null && item.MyTemplateType == EDangoBrawlTemplateType.Bag)
			{
				list.Add(opSnapshotItem);
			}
		}
		array = items;
		foreach (OpSnapshotItem opSnapshotItem2 in array)
		{
			DangoBrawlBackpackItemData item2 = opSnapshotItem2.Item;
			if (item2 == null || item2.MyTemplateType != EDangoBrawlTemplateType.Bag)
			{
				list.Add(opSnapshotItem2);
			}
		}
		return list;
	}

	public void Audit(string reason)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null)
		{
			return;
		}
		DangoBrawlTouchController dangoBrawlTouchController = DangoBrawlModel.Instance?.GetTouchController();
		DangoBrawlItemViewRegistry? dangoBrawlItemViewRegistry = DangoBrawlModel.Instance?.GetViewRegistry();
		IDangoBrawlItemZone dangoBrawlItemZone = dangoBrawlItemViewRegistry?.GetItemZone(EDragTargetKind.Bag);
		IDangoBrawlItemZone dangoBrawlItemZone2 = dangoBrawlItemViewRegistry?.GetItemZone(EDragTargetKind.Bench);
		if (dangoBrawlTouchController == null || dangoBrawlItemZone == null || dangoBrawlItemZone2 == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int? fsmSourceUid = dangoBrawlTouchController.FsmSourceUid;
		if (fsmSourceUid.HasValue)
		{
			int valueOrDefault = fsmSourceUid.GetValueOrDefault();
			hashSet.Add(valueOrDefault);
		}
		fsmSourceUid = dangoBrawlTouchController.DraggingUid;
		if (fsmSourceUid.HasValue)
		{
			int valueOrDefault2 = fsmSourceUid.GetValueOrDefault();
			hashSet.Add(valueOrDefault2);
		}
		int num = 0;
		foreach (DangoBrawlBackpackItemData item in bagpackData.GetItemList())
		{
			num += AuditItem(item.MyUid, item, EItemZone.Bag, dangoBrawlItemZone, dangoBrawlItemZone2, hashSet, reason);
		}
		foreach (DangoBrawlBenchItemData item2 in benchData.GetItemList())
		{
			num += AuditItem(item2.MyUid, item2, EItemZone.Bench, dangoBrawlItemZone2, dangoBrawlItemZone, hashSet, reason);
		}
		num += AuditGhosts(EItemZone.Bag, dangoBrawlItemZone, hashSet, reason);
		num += AuditGhosts(EItemZone.Bench, dangoBrawlItemZone2, hashSet, reason);
		if (num > 0)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[RollbackController] 对账修正 {num} 处（{reason}）", default(ReadOnlySpan<(string, object)>));
		}
	}

	private int AuditItem(int uid, DangoBrawlItemBase itemData, EItemZone expected, IDangoBrawlItemZone own, IDangoBrawlItemZone other, HashSet<int> skipUids, string reason)
	{
		if (skipUids.Contains(uid))
		{
			return 0;
		}
		if (own.TryRefreshPanel(uid))
		{
			return 0;
		}
		DangoBrawlViewItemBase dangoBrawlViewItemBase = other.DetachPanel(uid);
		if (dangoBrawlViewItemBase != null)
		{
			own.AcceptPanel(dangoBrawlViewItemBase, itemData, playEnterSeq: false);
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[RollbackController] uid={uid} panel 区域错位，已迁回 {expected}（{reason}）", default(ReadOnlySpan<(string, object)>));
			return 1;
		}
		own.FallbackAddItemPanel(uid, playEnterSeq: false);
		Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[RollbackController] uid={uid} panel 缺失，已按数据重建于 {expected}（{reason}）", default(ReadOnlySpan<(string, object)>));
		return 1;
	}

	private int AuditGhosts(EItemZone zoneKind, IDangoBrawlItemZone zone, HashSet<int> skipUids, string reason)
	{
		List<int> list = new List<int>();
		zone.CollectPanelUids(list);
		int num = 0;
		foreach (int item in list)
		{
			if (!skipUids.Contains(item) && ResolveZone(item) == EItemZone.None)
			{
				zone.RemoveItemPanel(item);
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[RollbackController] uid={item} 幽灵视图（两区数据均无），已从 {zoneKind} 删除（{reason}）", default(ReadOnlySpan<(string, object)>));
				num++;
			}
		}
		return num;
	}
}
