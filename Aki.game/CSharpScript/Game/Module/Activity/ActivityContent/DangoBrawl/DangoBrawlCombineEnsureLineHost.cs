using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineEnsureLineHost
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRebuild_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineEnsureLineHost _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineEnsureLineHost dangoBrawlCombineEnsureLineHost = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					DangoBrawlCombineLineCluster[] array = dangoBrawlCombineEnsureLineHost.ComputeClusters();
					dangoBrawlCombineEnsureLineHost.UidToMainUids.Clear();
					DangoBrawlCombineLineCluster[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						DangoBrawlCombineLineCluster dangoBrawlCombineLineCluster = array2[i];
						int[] memberUids = dangoBrawlCombineLineCluster.MemberUids;
						foreach (int key in memberUids)
						{
							if (!dangoBrawlCombineEnsureLineHost.UidToMainUids.TryGetValue(key, out List<int> value))
							{
								value = new List<int>();
								dangoBrawlCombineEnsureLineHost.UidToMainUids[key] = value;
							}
							value.Add(dangoBrawlCombineLineCluster.MainUid);
						}
					}
					HashSet<int> hashSet = new HashSet<int>();
					array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						DangoBrawlCombineLineCluster dangoBrawlCombineLineCluster2 = array2[i];
						hashSet.Add(dangoBrawlCombineLineCluster2.MainUid);
					}
					List<int> list = new List<int>();
					Dictionary<int, DangoBrawlCombineEnsureLineItem>.KeyCollection.Enumerator enumerator = dangoBrawlCombineEnsureLineHost.ItemsByMainUid.Keys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (!hashSet.Contains(current))
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<int>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							int current2 = enumerator2.Current;
							dangoBrawlCombineEnsureLineHost.ItemsByMainUid[current2].Destroy();
							dangoBrawlCombineEnsureLineHost.ItemsByMainUid.Remove(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<UniTask> list2 = new List<UniTask>(array.Length);
					array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						DangoBrawlCombineLineCluster dangoBrawlCombineLineCluster3 = array2[i];
						DangoBrawlCombineLineCluster capturedCluster = dangoBrawlCombineLineCluster3;
						if (dangoBrawlCombineEnsureLineHost.ItemsByMainUid.TryGetValue(dangoBrawlCombineLineCluster3.MainUid, out DangoBrawlCombineEnsureLineItem value2))
						{
							UUIItem? rootItem = value2.GetRootItem();
							if (rootItem != null)
							{
								rootItem.SetUIActive(true);
							}
							value2.Refresh(capturedCluster);
							continue;
						}
						UUIItem val = LguiUtil.Instance.CopyItem(dangoBrawlCombineEnsureLineHost.LineTemplate, (USceneComponent?)(object)dangoBrawlCombineEnsureLineHost.LineContainer);
						val.SetUIActive(true);
						DangoBrawlCombineEnsureLineItem linePanel = new DangoBrawlCombineEnsureLineItem();
						dangoBrawlCombineEnsureLineHost.ItemsByMainUid[dangoBrawlCombineLineCluster3.MainUid] = linePanel;
						list2.Add(UniTaskExtensions.ContinueWith(linePanel.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner(), dangoBrawlCombineEnsureLineHost.ActData), (Action)(() =>
						{
							linePanel.Refresh(capturedCluster);
						})));
					}
					UniTask val2 = UniTask.WhenAll(list2.ToArray());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuild_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private readonly ActivityDangoBrawlData ActData;

	private readonly UUIItem LineTemplate;

	private readonly UUIItem LineContainer;

	private readonly UUIItem ContentGrid;

	private readonly int GridSize;

	private readonly Dictionary<int, DangoBrawlCombineEnsureLineItem> ItemsByMainUid = new Dictionary<int, DangoBrawlCombineEnsureLineItem>();

	private readonly Dictionary<int, List<int>> UidToMainUids = new Dictionary<int, List<int>>();

	private bool NeedsRebuild;

	public DangoBrawlCombineEnsureLineHost(ActivityDangoBrawlData actData, UUIItem lineTemplate, UUIItem lineContainer, UUIItem contentGrid, int gridSize)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		ActData = actData;
		LineTemplate = lineTemplate;
		LineContainer = lineContainer;
		ContentGrid = contentGrid;
		GridSize = gridSize;
		LineTemplate.SetUIActive(false);
		EventSystem.Instance.Add<EDangoBrawlModifyType, int>(EEventName.OnDangoBrawlBackpackModified, OnBackpackModified);
		EventSystem.Instance.Add<EDangoBrawlModifyType, int>(EEventName.OnDangoBrawlBenchModified, OnBenchModified);
		EventSystem.Instance.Add<EBagOpKind, int>(EEventName.OnDangoBrawlBagOperated, OnBagOperated);
		EventSystem.Instance.Add<EInteractionState>(EEventName.OnDangoBrawlInteractionStateChanged, OnInteractionState);
		EventSystem.Instance.Add<EDragSourceKind, int>(EEventName.OnDangoBrawlDragBegin, OnDragBegin);
		UniTaskExtensions.Forget(Rebuild());
	}

	public void Destroy()
	{
		EventSystem.Instance.Remove<EDangoBrawlModifyType, int>(EEventName.OnDangoBrawlBackpackModified, OnBackpackModified);
		EventSystem.Instance.Remove<EDangoBrawlModifyType, int>(EEventName.OnDangoBrawlBenchModified, OnBenchModified);
		EventSystem.Instance.Remove<EBagOpKind, int>(EEventName.OnDangoBrawlBagOperated, OnBagOperated);
		EventSystem.Instance.Remove<EInteractionState>(EEventName.OnDangoBrawlInteractionStateChanged, OnInteractionState);
		EventSystem.Instance.Remove<EDragSourceKind, int>(EEventName.OnDangoBrawlDragBegin, OnDragBegin);
		ClearActiveItems();
	}

	private void OnBackpackModified(EDangoBrawlModifyType _, int __)
	{
		OnDataDirty();
	}

	private void OnBenchModified(EDangoBrawlModifyType _, int __)
	{
		OnDataDirty();
	}

	private void OnBagOperated(EBagOpKind _, int __)
	{
		OnDataDirty();
	}

	private void OnInteractionState(EInteractionState state)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (state == EInteractionState.Idle && NeedsRebuild)
		{
			NeedsRebuild = false;
			UniTaskExtensions.Forget(Rebuild());
		}
	}

	private void OnDragBegin(EDragSourceKind _, int __)
	{
		int num = DangoBrawlModel.Instance?.GetTouchController()?.DraggingUid ?? (-1);
		if (num <= 0 || !UidToMainUids.TryGetValue(num, out List<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (ItemsByMainUid.TryGetValue(item, out DangoBrawlCombineEnsureLineItem value2))
			{
				UUIItem? rootItem = value2.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(false);
				}
			}
		}
	}

	private void OnDataDirty()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		NeedsRebuild = true;
		DangoBrawlModel instance = DangoBrawlModel.Instance;
		if (instance != null && instance.GetTouchController()?.GetInteractionFsm()?.IsIdle() == true)
		{
			NeedsRebuild = false;
			UniTaskExtensions.Forget(Rebuild());
		}
	}

	[AsyncStateMachine(typeof(_003CRebuild_003Ed__16))]
	private UniTask Rebuild()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuild_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuild_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearActiveItems()
	{
		foreach (DangoBrawlCombineEnsureLineItem value in ItemsByMainUid.Values)
		{
			value.Destroy();
		}
		ItemsByMainUid.Clear();
		UidToMainUids.Clear();
	}

	private FVector2D CalcItemLinkLgui(DangoBrawlBackpackItemData item, FVector2D contentGridAbs)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		(int RowSize, int ColSize) boundSize = DangoBrawlUtil.GetBoundSize(item.MyPanelPosList);
		int item2 = boundSize.RowSize;
		int num = boundSize.ColSize * GridSize;
		int num2 = item2 * GridSize;
		float num3 = contentGridAbs.X + (float)(item.MyLeftTopPos.ColIndex * GridSize);
		float num4 = contentGridAbs.Y - (float)(item.MyLeftTopPos.RowIndex * GridSize);
		FVector2D linkCenterOffset = DangoBrawlCombineUtil.GetLinkCenterOffset(DangoBrawlUtil.GetTemplateId(item.MyConfigId));
		return new FVector2D(num3 + (float)num * 0.5f + linkCenterOffset.X, num4 - (float)num2 * 0.5f + linkCenterOffset.Y);
	}

	private DangoBrawlCombineLineCluster[] ComputeClusters()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBackpackData bagpackData = ActData.BagpackData;
		if (bagpackData == null)
		{
			return Array.Empty<DangoBrawlCombineLineCluster>();
		}
		IReadOnlyList<DangoBrawlItemCompose> dangoBrawlAllCompose = DangoBrawlConfig.Instance.GetDangoBrawlAllCompose();
		if (dangoBrawlAllCompose == null)
		{
			return Array.Empty<DangoBrawlCombineLineCluster>();
		}
		List<DangoBrawlBackpackItemData> itemList = bagpackData.GetItemList();
		List<DangoBrawlCombineLineCluster> list = new List<DangoBrawlCombineLineCluster>();
		FVector lGUISpaceAbsolutePosition = ContentGrid.GetLGUISpaceAbsolutePosition();
		foreach (DangoBrawlItemCompose item in dangoBrawlAllCompose)
		{
			DangoBrawlItemCompose current = item;
			int[] needItemsArray = current.GetNeedItemsArray();
			if (needItemsArray == null || needItemsArray.Length < 2)
			{
				continue;
			}
			int mainItemId = current.MainItemId;
			foreach (List<DangoBrawlBackpackItemData> item2 in (mainItemId > 0) ? FindStarAssignments(needItemsArray, mainItemId, itemList) : FindAllConnectedAssignments(needItemsArray, itemList))
			{
				if (item2 == null || item2.Count < 2)
				{
					continue;
				}
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = PickMainItem(item2, mainItemId);
				if (dangoBrawlBackpackItemData == null)
				{
					continue;
				}
				(int, int)[] array = ((mainItemId > 0) ? BuildStarEdges(dangoBrawlBackpackItemData, item2) : BuildAllAdjacentEdges(item2));
				if (array.Length != 0)
				{
					int[] array2 = new int[item2.Count];
					CombineItem[] array3 = new CombineItem[item2.Count];
					Dictionary<int, FVector2D> dictionary = new Dictionary<int, FVector2D>(item2.Count);
					for (int i = 0; i < item2.Count; i++)
					{
						DangoBrawlBackpackItemData dangoBrawlBackpackItemData2 = item2[i];
						array2[i] = dangoBrawlBackpackItemData2.MyUid;
						array3[i] = new CombineItem
						{
							Uid = dangoBrawlBackpackItemData2.MyUid,
							Source = EDragSourceKind.Bag
						};
						dictionary[dangoBrawlBackpackItemData2.MyUid] = CalcItemLinkLgui(dangoBrawlBackpackItemData2, new FVector2D(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y));
					}
					DangoBrawlCombineRowData dangoBrawlCombineRowData = new DangoBrawlCombineRowData
					{
						SourceItems = array3,
						ResultItemId = current.ResultItemId,
						ComposeId = current.Id,
						CanCombine = true
					};
					if (!DangoBrawlCombineUtil.IsBlockedByUniqueWeapon(ActData, dangoBrawlCombineRowData))
					{
						list.Add(new DangoBrawlCombineLineCluster
						{
							Row = dangoBrawlCombineRowData,
							MainUid = dangoBrawlBackpackItemData.MyUid,
							MemberUids = array2,
							Edges = array,
							UidToLgui = dictionary
						});
					}
				}
			}
		}
		list.Sort((DangoBrawlCombineLineCluster a, DangoBrawlCombineLineCluster b) =>
		{
			int num4 = ((!ItemsByMainUid.ContainsKey(a.MainUid)) ? 1 : 0);
			int value2 = ((!ItemsByMainUid.ContainsKey(b.MainUid)) ? 1 : 0);
			return num4.CompareTo(value2);
		});
		List<int> list2 = new List<int>();
		Dictionary<int, List<DangoBrawlCombineLineCluster>> dictionary2 = new Dictionary<int, List<DangoBrawlCombineLineCluster>>();
		foreach (DangoBrawlCombineLineCluster item3 in list)
		{
			if (!dictionary2.TryGetValue(item3.MainUid, out var value))
			{
				value = new List<DangoBrawlCombineLineCluster>();
				dictionary2[item3.MainUid] = value;
				list2.Add(item3.MainUid);
			}
			value.Add(item3);
		}
		List<DangoBrawlCombineLineCluster> list3 = new List<DangoBrawlCombineLineCluster>(list2.Count);
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int item4 in list2)
		{
			if (hashSet.Contains(item4) || hashSet2.Contains(item4))
			{
				continue;
			}
			DangoBrawlCombineLineCluster? dangoBrawlCombineLineCluster = null;
			DangoBrawlCombineLineCluster? dangoBrawlCombineLineCluster2 = null;
			int[] memberUids;
			foreach (DangoBrawlCombineLineCluster item5 in dictionary2[item4])
			{
				bool flag = false;
				memberUids = item5.MemberUids;
				foreach (int num2 in memberUids)
				{
					if (num2 != item5.MainUid && hashSet2.Contains(num2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					dangoBrawlCombineLineCluster = item5;
					break;
				}
				DangoBrawlCombineLineCluster valueOrDefault = dangoBrawlCombineLineCluster2.GetValueOrDefault();
				if (!dangoBrawlCombineLineCluster2.HasValue)
				{
					valueOrDefault = item5;
					dangoBrawlCombineLineCluster2 = valueOrDefault;
				}
			}
			DangoBrawlCombineLineCluster? dangoBrawlCombineLineCluster3 = dangoBrawlCombineLineCluster ?? dangoBrawlCombineLineCluster2;
			if (!dangoBrawlCombineLineCluster3.HasValue)
			{
				continue;
			}
			hashSet.Add(dangoBrawlCombineLineCluster3.Value.MainUid);
			memberUids = dangoBrawlCombineLineCluster3.Value.MemberUids;
			foreach (int num3 in memberUids)
			{
				if (num3 != dangoBrawlCombineLineCluster3.Value.MainUid)
				{
					hashSet2.Add(num3);
				}
			}
			list3.Add(dangoBrawlCombineLineCluster3.Value);
		}
		return list3.ToArray();
	}

	private List<List<DangoBrawlBackpackItemData>> FindAllConnectedAssignments(int[] needItems, List<DangoBrawlBackpackItemData> allItems)
	{
		List<List<DangoBrawlBackpackItemData>> results = new List<List<DangoBrawlBackpackItemData>>();
		List<DangoBrawlBackpackItemData> picked = new List<DangoBrawlBackpackItemData>(needItems.Length);
		HashSet<int> usedUids = new HashSet<int>();
		Backtrack(0);
		return results;
		void Backtrack(int needIndex)
		{
			if (needIndex >= needItems.Length)
			{
				if (IsConnected(picked))
				{
					results.Add(new List<DangoBrawlBackpackItemData>(picked));
				}
				return;
			}
			int num = needItems[needIndex];
			foreach (DangoBrawlBackpackItemData allItem in allItems)
			{
				if (allItem.MyConfigId == num && !usedUids.Contains(allItem.MyUid))
				{
					usedUids.Add(allItem.MyUid);
					picked.Add(allItem);
					Backtrack(needIndex + 1);
					picked.RemoveAt(picked.Count - 1);
					usedUids.Remove(allItem.MyUid);
				}
			}
		}
	}

	private List<List<DangoBrawlBackpackItemData>> FindStarAssignments(int[] needItems, int mainItemId, List<DangoBrawlBackpackItemData> allItems)
	{
		List<List<DangoBrawlBackpackItemData>> list = new List<List<DangoBrawlBackpackItemData>>();
		List<int> list2 = new List<int>(needItems.Length - 1);
		bool flag = false;
		foreach (int num in needItems)
		{
			if (!flag && num == mainItemId)
			{
				flag = true;
			}
			else
			{
				list2.Add(num);
			}
		}
		if (!flag)
		{
			return list;
		}
		foreach (DangoBrawlBackpackItemData allItem in allItems)
		{
			if (allItem.MyConfigId != mainItemId)
			{
				continue;
			}
			List<DangoBrawlBackpackItemData> list3 = new List<DangoBrawlBackpackItemData> { allItem };
			HashSet<int> hashSet = new HashSet<int> { allItem.MyUid };
			bool flag2 = true;
			foreach (int item in list2)
			{
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = null;
				foreach (DangoBrawlBackpackItemData allItem2 in allItems)
				{
					if (allItem2.MyConfigId == item && !hashSet.Contains(allItem2.MyUid) && AreItemsAdjacent(allItem, allItem2))
					{
						dangoBrawlBackpackItemData = allItem2;
						break;
					}
				}
				if (dangoBrawlBackpackItemData == null)
				{
					flag2 = false;
					break;
				}
				hashSet.Add(dangoBrawlBackpackItemData.MyUid);
				list3.Add(dangoBrawlBackpackItemData);
			}
			if (flag2)
			{
				list.Add(list3);
			}
		}
		return list;
	}

	private static bool IsConnected(List<DangoBrawlBackpackItemData> members)
	{
		if (members.Count == 0)
		{
			return false;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = members[0];
		foreach (DangoBrawlBackpackItemData member in members)
		{
			if (DangoBrawlCombineUtil.IsMoreTopLeft(member.MyLeftTopPos, dangoBrawlBackpackItemData.MyLeftTopPos))
			{
				dangoBrawlBackpackItemData = member;
			}
		}
		HashSet<int> hashSet = new HashSet<int> { dangoBrawlBackpackItemData.MyUid };
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData> { dangoBrawlBackpackItemData };
		for (int i = 0; i < list.Count; i++)
		{
			foreach (DangoBrawlBackpackItemData member2 in members)
			{
				if (!hashSet.Contains(member2.MyUid) && AreItemsAdjacent(list[i], member2))
				{
					hashSet.Add(member2.MyUid);
					list.Add(member2);
				}
			}
		}
		return hashSet.Count == members.Count;
	}

	private static (int FromUid, int ToUid)[] BuildStarEdges(DangoBrawlBackpackItemData main, List<DangoBrawlBackpackItemData> members)
	{
		List<(int, int)> list = new List<(int, int)>(members.Count - 1);
		foreach (DangoBrawlBackpackItemData member in members)
		{
			if (member.MyUid != main.MyUid)
			{
				list.Add((main.MyUid, member.MyUid));
			}
		}
		return list.ToArray();
	}

	private static DangoBrawlBackpackItemData? PickMainItem(List<DangoBrawlBackpackItemData> members, int mainItemId)
	{
		if (mainItemId > 0)
		{
			foreach (DangoBrawlBackpackItemData member in members)
			{
				if (member.MyConfigId == mainItemId)
				{
					return member;
				}
			}
			return null;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = null;
		foreach (DangoBrawlBackpackItemData member2 in members)
		{
			if (dangoBrawlBackpackItemData == null || DangoBrawlCombineUtil.IsMoreTopLeft(member2.MyLeftTopPos, dangoBrawlBackpackItemData.MyLeftTopPos))
			{
				dangoBrawlBackpackItemData = member2;
			}
		}
		return dangoBrawlBackpackItemData;
	}

	private static List<PanelPos> GetItemAbsoluteCells(DangoBrawlBackpackItemData item)
	{
		List<PanelPos> list = new List<PanelPos>(item.MyPanelPosList.Length);
		PanelPos[] myPanelPosList = item.MyPanelPosList;
		for (int i = 0; i < myPanelPosList.Length; i++)
		{
			PanelPos panelPos = myPanelPosList[i];
			list.Add(new PanelPos(item.MyLeftTopPos.RowIndex + panelPos.RowIndex, item.MyLeftTopPos.ColIndex + panelPos.ColIndex));
		}
		return list;
	}

	private static bool AreItemsAdjacent(DangoBrawlBackpackItemData a, DangoBrawlBackpackItemData b)
	{
		List<PanelPos> itemAbsoluteCells = GetItemAbsoluteCells(a);
		List<PanelPos> itemAbsoluteCells2 = GetItemAbsoluteCells(b);
		foreach (PanelPos item in itemAbsoluteCells)
		{
			foreach (PanelPos item2 in itemAbsoluteCells2)
			{
				if (Math.Abs(item.RowIndex - item2.RowIndex) + Math.Abs(item.ColIndex - item2.ColIndex) == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static (int FromUid, int ToUid)[] BuildAllAdjacentEdges(List<DangoBrawlBackpackItemData> members)
	{
		List<(int, int)> list = new List<(int, int)>();
		for (int i = 0; i < members.Count; i++)
		{
			for (int j = i + 1; j < members.Count; j++)
			{
				if (AreItemsAdjacent(members[i], members[j]))
				{
					list.Add((members[i].MyUid, members[j].MyUid));
				}
			}
		}
		return list.ToArray();
	}
}
