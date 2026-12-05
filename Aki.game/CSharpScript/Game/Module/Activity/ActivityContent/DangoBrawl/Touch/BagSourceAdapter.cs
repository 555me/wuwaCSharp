using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class BagSourceAdapter : IDragSourceAdapter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommit_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BagSourceAdapter _003C_003E4__this;

		public IDragVisual visual;

		public DragTarget target;

		public DangoBrawlBagOpInfo[] extraOps;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BagSourceAdapter bagSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData;
				ActivityDangoBrawlController instance;
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					DangoBrawlBackpackData bagpackData = bagSourceAdapter.Data.BagpackData;
					DangoBrawlBenchData benchData = bagSourceAdapter.Data.BenchData;
					if (bagpackData == null || benchData == null)
					{
						result = false;
					}
					else
					{
						dangoBrawlBackpackItemData = bagpackData.GetItem(visual.SourceUid) ?? (visual.DraggableItem?.MyItemData as DangoBrawlBackpackItemData);
						if (dangoBrawlBackpackItemData == null)
						{
							result = false;
						}
						else
						{
							instance = ActivityDangoBrawlController.Instance;
							if (!instance.IsBagOperatePending)
							{
								switch (target.Kind)
								{
								case EDragTargetKind.Bag:
									break;
								case EDragTargetKind.Bench:
									goto IL_01b3;
								case EDragTargetKind.Shop:
									goto IL_022b;
								default:
									result = false;
									goto end_IL_000e;
								}
								val = bagSourceAdapter.CommitToBag(visual, target, dangoBrawlBackpackItemData, instance, extraOps).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__12>(ref val, ref this);
									return;
								}
								goto IL_01a6;
							}
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[协议闸门] 拦截落定 uid={visual.SourceUid} source=Bag target={target.Kind}（上一发背包操作未回包）", default(ReadOnlySpan<(string, object)>));
							result = false;
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022b:
					val = bagSourceAdapter.CommitToShop(visual, instance).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_01a6:
					result = val.GetResult();
					goto end_IL_000e;
					IL_01b3:
					val = bagSourceAdapter.CommitToBench(visual, target, dangoBrawlBackpackItemData, instance).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_021e;
					IL_021e:
					result = val.GetResult();
					goto end_IL_000e;
				}
				result = val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToBagBestEffort_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool Ok, List<DangoBrawlBackpackItemData> BenchedFollowers)> _003C_003Et__builder;

		public BagSourceAdapter _003C_003E4__this;

		public IDragVisual visual;

		public DragTarget target;

		public DangoBrawlBagOpInfo[] extraOps;

		private List<DangoBrawlBackpackItemData> _003CbenchedFollowers_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BagSourceAdapter bagSourceAdapter = _003C_003E4__this;
			(bool, List<DangoBrawlBackpackItemData>) result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				_003CbenchedFollowers_003E5__2 = new List<DangoBrawlBackpackItemData>();
				DangoBrawlBackpackData? bagpackData = bagSourceAdapter.Data.BagpackData;
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bagpackData?.GetItem(visual.SourceUid) ?? (visual.DraggableItem?.MyItemData as DangoBrawlBackpackItemData);
				if (bagpackData == null || dangoBrawlBackpackItemData == null)
				{
					result = (false, _003CbenchedFollowers_003E5__2);
				}
				else
				{
					ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
					if (!instance.IsBagOperatePending)
					{
						val = bagSourceAdapter.CommitToBagCore(visual, target, dangoBrawlBackpackItemData, instance, extraOps, bestEffort: true, _003CbenchedFollowers_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToBagBestEffort_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_0166;
					}
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[协议闸门] 拦截落定 uid={visual.SourceUid} source=Bag target=BestEffort（上一发背包操作未回包）", default(ReadOnlySpan<(string, object)>));
					result = (false, _003CbenchedFollowers_003E5__2);
				}
				goto end_IL_000e;
				IL_0166:
				result = (val.GetResult(), _003CbenchedFollowers_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbenchedFollowers_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbenchedFollowers_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToBagCore_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DragTarget target;

		public BagSourceAdapter _003C_003E4__this;

		public DangoBrawlBackpackItemData item;

		public DangoBrawlBagOpInfo[] extraOps;

		public IDragVisual visual;

		public bool bestEffort;

		public List<DangoBrawlBackpackItemData> benchedOut;

		public ActivityDangoBrawlController controller;

		private List<DangoBrawlBackpackItemData> _003CfollowerItems_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_076c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0771: Unknown result type (might be due to invalid IL or missing references)
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_072e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0733: Unknown result type (might be due to invalid IL or missing references)
			//IL_0737: Unknown result type (might be due to invalid IL or missing references)
			//IL_073c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0751: Unknown result type (might be due to invalid IL or missing references)
			//IL_0753: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BagSourceAdapter bagSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0788;
				}
				if (!target.Bag.HasValue)
				{
					result = false;
				}
				else
				{
					DangoBrawlBackpackData bagpackData = bagSourceAdapter.Data.BagpackData;
					if (bagpackData == null)
					{
						result = false;
					}
					else
					{
						bool num2 = this.item.MyLeftTopPos.RowIndex == target.Bag.Value.LeftTopPos.RowIndex && this.item.MyLeftTopPos.ColIndex == target.Bag.Value.LeftTopPos.ColIndex && this.item.MyRotation == target.Bag.Value.Rotate;
						int num3 = extraOps?.Length ?? 0;
						bool flag = bagpackData.GetItem(visual.SourceUid) != null;
						if ((num2 && num3 == 0) & flag)
						{
							bagSourceAdapter.EmitBagToBagForVisual(visual);
							result = true;
						}
						else
						{
							PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(this.item.MyLeftTopPos, this.item.MyRotation, target.Bag.Value.Rotate, this.item.MyConfigId);
							int deltaRow = target.Bag.Value.LeftTopPos.RowIndex - rotatedLeftTopPos.RowIndex;
							int deltaCol = target.Bag.Value.LeftTopPos.ColIndex - rotatedLeftTopPos.ColIndex;
							PanelPos myLeftTopPos = this.item.MyLeftTopPos;
							EDangoBrawlRotate myRotation = this.item.MyRotation;
							_003CfollowerItems_003E5__2 = bagSourceAdapter.GetFollowerItems(visual);
							OpSnapshotItem[] array = new OpSnapshotItem[1 + _003CfollowerItems_003E5__2.Count];
							array[0] = new OpSnapshotItem
							{
								Item = this.item,
								Pos = myLeftTopPos,
								Rot = myRotation
							};
							for (int i = 0; i < _003CfollowerItems_003E5__2.Count; i++)
							{
								DangoBrawlBackpackItemData dangoBrawlBackpackItemData = _003CfollowerItems_003E5__2[i];
								array[i + 1] = new OpSnapshotItem
								{
									Item = dangoBrawlBackpackItemData,
									Pos = dangoBrawlBackpackItemData.MyLeftTopPos,
									Rot = dangoBrawlBackpackItemData.MyRotation
								};
							}
							OpSnapshot snapshot = RollbackCtrl.TakeSnapshot(array);
							bagpackData.RemoveItemData(visual.SourceUid, emitEvent: false);
							List<DangoBrawlBackpackItemData>.Enumerator enumerator = _003CfollowerItems_003E5__2.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									DangoBrawlBackpackItemData current = enumerator.Current;
									bagpackData.RemoveItemData(current.MyUid, emitEvent: false);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							this.item.MyLeftTopPos = target.Bag.Value.LeftTopPos;
							this.item.MyRotation = target.Bag.Value.Rotate;
							if (bagpackData.AddItemData(this.item, emitEvent: false))
							{
								List<DangoBrawlBagOpInfo> list = new List<DangoBrawlBagOpInfo>();
								List<DangoBrawlBagOpInfo> list2 = (bestEffort ? new List<DangoBrawlBagOpInfo>() : null);
								int num4 = 0;
								while (true)
								{
									if (num4 >= _003CfollowerItems_003E5__2.Count)
									{
										bagSourceAdapter.EmitBagToBagForVisual(visual);
										DangoBrawlBagOpInfo[] array2 = ((bestEffort && list2.Count > 0) ? PrependOps(list2, extraOps) : extraOps);
										val = bagSourceAdapter.DispatchBagOp(controller, visual.SourceUid, EBagOpKind.BagToBag, target, list.ToArray(), array2).GetAwaiter();
										if (val.IsCompleted)
										{
											break;
										}
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToBagCore_003Ed__19>(ref val, ref this);
										return;
									}
									DangoBrawlBackpackItemData dangoBrawlBackpackItemData2 = _003CfollowerItems_003E5__2[num4];
									(PanelPos Pos, EDangoBrawlRotate Rotate) tuple = DangoBrawlUtil.RotateFollower(dangoBrawlBackpackItemData2, myLeftTopPos, visual.ConfigId, myRotation, target.Bag.Value.Rotate, deltaRow, deltaCol);
									PanelPos item = tuple.Pos;
									EDangoBrawlRotate item2 = tuple.Rotate;
									dangoBrawlBackpackItemData2.MyLeftTopPos = item;
									dangoBrawlBackpackItemData2.MyRotation = item2;
									if (bagpackData.AddItemData(dangoBrawlBackpackItemData2, emitEvent: false))
									{
										list.Add(MakeBagSlotOp(dangoBrawlBackpackItemData2.MyUid, item, item2));
										goto IL_06bf;
									}
									if (bestEffort)
									{
										Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[CommitToBagCore] follower uid={dangoBrawlBackpackItemData2.MyUid} 落定失败入席 new=[{item.RowIndex},{item.ColIndex}]r{(int)item2} cells={DescribeFollowerCells(bagpackData, item, dangoBrawlBackpackItemData2.MyPanelPosList)}", default(ReadOnlySpan<(string, object)>));
										dangoBrawlBackpackItemData2.MyLeftTopPos = array[num4 + 1].Pos;
										bagSourceAdapter.MoveToBenchDataAndEmit(dangoBrawlBackpackItemData2);
										list2.Add(MakeToBenchOp(dangoBrawlBackpackItemData2.MyUid));
										benchedOut?.Add(dangoBrawlBackpackItemData2);
										goto IL_06bf;
									}
									Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[CommitToBagCore] follower uid={dangoBrawlBackpackItemData2.MyUid} AddItemData 失败 new=[{item.RowIndex},{item.ColIndex}]r{(int)item2} cells={DescribeFollowerCells(bagpackData, item, dangoBrawlBackpackItemData2.MyPanelPosList)}，全量回滚", default(ReadOnlySpan<(string, object)>));
									RollbackCtrl.RestoreSnapshot(snapshot);
									result = false;
									goto end_IL_000e;
									IL_06bf:
									num4++;
								}
								goto IL_0788;
							}
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[CommitToBagCore] 主体 uid={visual.SourceUid} AddItemData 失败被回退 target=[{target.Bag.Value.LeftTopPos.RowIndex},{target.Bag.Value.LeftTopPos.ColIndex}]r{(int)target.Bag.Value.Rotate} type={this.item.MyTemplateType} cells={DescribeFollowerCells(bagpackData, target.Bag.Value.LeftTopPos, this.item.MyPanelPosList)} → 全量回滚", default(ReadOnlySpan<(string, object)>));
							RollbackCtrl.RestoreSnapshot(snapshot);
							result = false;
						}
					}
				}
				goto end_IL_000e;
				IL_0788:
				bool result2 = val.GetResult();
				if (!result2)
				{
					RollbackCtrl.RestoreToServerAnchor(CollectInvolvedUids(visual, _003CfollowerItems_003E5__2));
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[CommitToBagCore] 主体 uid={visual.SourceUid} 本地已落定但服务端拒绝(RPC 失败)，已回滚至服务器锚点 target=[{target.Bag.Value.LeftTopPos.RowIndex},{target.Bag.Value.LeftTopPos.ColIndex}]r{(int)target.Bag.Value.Rotate}", default(ReadOnlySpan<(string, object)>));
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfollowerItems_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfollowerItems_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToBench_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DragTarget target;

		public BagSourceAdapter _003C_003E4__this;

		public IDragVisual visual;

		public DangoBrawlBackpackItemData item;

		public ActivityDangoBrawlController controller;

		private List<DangoBrawlBackpackItemData> _003CfollowerItems_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BagSourceAdapter bagSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0208;
				}
				if (target.Bench.HasValue)
				{
					DangoBrawlBackpackData bagpackData = bagSourceAdapter.Data.BagpackData;
					DangoBrawlBenchData benchData = bagSourceAdapter.Data.BenchData;
					_003CfollowerItems_003E5__2 = bagSourceAdapter.GetFollowerItems(visual);
					DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(item.MyUid, item.MyConfigId);
					bagpackData.RemoveItemData(visual.SourceUid);
					benchData.AddItemDataToMap(serverData, target.Bench.Value.LguiPos, item.MyRotation);
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, visual.SourceUid);
					List<DangoBrawlBagOpInfo> list = new List<DangoBrawlBagOpInfo>();
					List<DangoBrawlBackpackItemData>.Enumerator enumerator = _003CfollowerItems_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBackpackItemData current = enumerator.Current;
							DangoBrawlBenchItemServerData serverData2 = DangoBrawlBenchServerData.MakeData(current.MyUid, current.MyConfigId);
							bagpackData.RemoveItemData(current.MyUid);
							benchData.AddItemDataToMap(serverData2, null, current.MyRotation);
							EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, current.MyUid);
							DangoBrawlBagOpInfo val2 = DangoBrawlBagOpInfo.Create();
							val2.FromUid = current.MyUid;
							val2.OpType = (DangoBrawlBagOpType)1;
							list.Add(val2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = bagSourceAdapter.DispatchBagOp(controller, visual.SourceUid, EBagOpKind.BagToBench, target, list.ToArray()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToBench_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0208;
				}
				result = false;
				goto end_IL_000e;
				IL_0208:
				bool result2 = val.GetResult();
				if (!result2)
				{
					RollbackCtrl.RestoreToServerAnchor(CollectInvolvedUids(visual, _003CfollowerItems_003E5__2));
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[BagSourceAdapter] Bag→Bench RPC 失败，已回滚至服务器锚点", default(ReadOnlySpan<(string, object)>));
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfollowerItems_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfollowerItems_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToShop_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDragVisual visual;

		public BagSourceAdapter _003C_003E4__this;

		public ActivityDangoBrawlController controller;

		private DangoBrawlBackpackData _003Cbag_003E5__2;

		private DangoBrawlBenchData _003Cbench_003E5__3;

		private List<DangoBrawlBackpackItemData> _003CfollowerItems_003E5__4;

		private DangoBrawlBackpackView _003CbackpackView_003E5__5;

		private bool _003CplayFly_003E5__6;

		private int _003Ctoken_003E5__7;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_041e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BagSourceAdapter bagSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				int[] array;
				bool deferSoldEvent;
				bool result2;
				switch (num)
				{
				default:
					if (DangoBrawlUtil.IsItemBlockSell(visual.ConfigId))
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlBattleUIText_055");
						result = false;
					}
					else
					{
						_003Cbag_003E5__2 = bagSourceAdapter.Data.BagpackData;
						_003Cbench_003E5__3 = bagSourceAdapter.Data.BenchData;
						if (_003Cbag_003E5__2 == null || _003Cbench_003E5__3 == null)
						{
							result = false;
						}
						else
						{
							_003CfollowerItems_003E5__4 = bagSourceAdapter.GetFollowerItems(visual);
							if (_003Cbench_003E5__3.HasCapacityFor(_003CfollowerItems_003E5__4.Count))
							{
								_003CbackpackView_003E5__5 = Registry?.GetBackpackView();
								if (_003CfollowerItems_003E5__4.Count > 0)
								{
									_003CbackpackView_003E5__5?.SetSellRaycastActive(active: false);
									val2 = ShowSellFollowerConfirmAsync().GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToShop_003Ed__21>(ref val2, ref this);
										return;
									}
									goto IL_01a1;
								}
								goto IL_01c3;
							}
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[BagSourceAdapter] Bag→Shop 取消：备战席容量不足以容纳 {_003CfollowerItems_003E5__4.Count} 个 followers", default(ReadOnlySpan<(string, object)>));
							result = false;
						}
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02af;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02af:
					if (val2.GetResult())
					{
						List<DangoBrawlBackpackItemData>.Enumerator enumerator = _003CfollowerItems_003E5__4.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DangoBrawlBackpackItemData current = enumerator.Current;
								DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(current.MyUid, current.MyConfigId);
								_003Cbag_003E5__2.RemoveItemData(current.MyUid);
								_003Cbench_003E5__3.AddItemDataToMap(serverData);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						enumerator = _003CfollowerItems_003E5__4.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DangoBrawlBackpackItemData current2 = enumerator.Current;
								EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, current2.MyUid);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val3 = DangoBrawlUtil.FinishSellAsync(visual.SourceUid, _003Ctoken_003E5__7, 0.5f, "ShopSell", _003CplayFly_003E5__6);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCommitToShop_003Ed__21>(ref val, ref this);
							return;
						}
						break;
					}
					_003CbackpackView_003E5__5?.CancelSell(_003Ctoken_003E5__7);
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[BagSourceAdapter] Bag → Shop 失败", default(ReadOnlySpan<(string, object)>));
					result = false;
					goto end_IL_000e;
					IL_01c3:
					array = new int[_003CfollowerItems_003E5__4.Count];
					for (int i = 0; i < _003CfollowerItems_003E5__4.Count; i++)
					{
						array[i] = _003CfollowerItems_003E5__4[i].MyUid;
					}
					deferSoldEvent = _003CbackpackView_003E5__5 != null;
					_003CplayFly_003E5__6 = DangoBrawlUtil.GetSellPrice(visual.ConfigId) > 0;
					_003Ctoken_003E5__7 = _003CbackpackView_003E5__5?.BeginSellCoinHold() ?? 0;
					val2 = controller.RequestShopSell(visual.SourceUid, fromBench: false, array, deferSoldEvent).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToShop_003Ed__21>(ref val2, ref this);
						return;
					}
					goto IL_02af;
					IL_01a1:
					result2 = val2.GetResult();
					_003CbackpackView_003E5__5?.SetSellRaycastActive(active: true);
					if (result2)
					{
						goto IL_01c3;
					}
					result = false;
					goto end_IL_000e;
				}
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbag_003E5__2 = null;
				_003Cbench_003E5__3 = null;
				_003CfollowerItems_003E5__4 = null;
				_003CbackpackView_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbag_003E5__2 = null;
			_003Cbench_003E5__3 = null;
			_003CfollowerItems_003E5__4 = null;
			_003CbackpackView_003E5__5 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDispatchBagOp_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int sourceUid;

		public EBagOpKind kind;

		public DragTarget target;

		public DangoBrawlBagOpInfo[] extraOps;

		public DangoBrawlBagOpInfo[] followerOps;

		public ActivityDangoBrawlController controller;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val3;
				if (num != 0)
				{
					DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
					val.FromUid = sourceUid;
					int num2;
					DangoBrawlBagOpInfo[] array;
					switch (kind)
					{
					case EBagOpKind.BagToBag:
						if (target.Bag.HasValue)
						{
							DangoBrawlBagSlotInfo val2 = DangoBrawlBagSlotInfo.Create();
							val2.X = target.Bag.Value.LeftTopPos.ColIndex;
							val2.Y = target.Bag.Value.LeftTopPos.RowIndex;
							val2.Rotation = (int)target.Bag.Value.Rotate;
							val.OpType = (DangoBrawlBagOpType)0;
							val.Slot = val2;
							goto IL_00d7;
						}
						result = false;
						goto end_IL_0007;
					case EBagOpKind.BagToBench:
						val.OpType = (DangoBrawlBagOpType)1;
						goto IL_00d7;
					default:
						{
							result = false;
							goto end_IL_0007;
						}
						IL_00d7:
						num2 = extraOps?.Length ?? 0;
						array = new DangoBrawlBagOpInfo[num2 + 1 + followerOps.Length];
						if (extraOps != null)
						{
							extraOps.CopyTo(array, 0);
						}
						array[num2] = val;
						followerOps.CopyTo(array, num2 + 1);
						val3 = controller.RequestBagOperate(array).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDispatchBagOp_003Ed__32>(ref val3, ref this);
							return;
						}
						break;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val3.GetResult();
				end_IL_0007:;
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

	private readonly ActivityDangoBrawlData Data;

	private readonly DragContext Context;

	private readonly DangoBrawlPlatformState PlatformState;

	public EDragSourceKind Kind => EDragSourceKind.Bag;

	private static DangoBrawlRollbackController RollbackCtrl => DangoBrawlModel.Instance.GetRollbackController();

	private static DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance.GetViewRegistry();

	public BagSourceAdapter(ActivityDangoBrawlData data, DragContext context, DangoBrawlPlatformState platformState)
	{
		Data = data;
		Context = context;
		PlatformState = platformState;
	}

	public UniTask<BuildResult?> Build(IDangoBrawlDraggableView sourceView)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		int myUid = sourceView.MyUid;
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = Data.BagpackData?.GetItem(myUid);
		if (dangoBrawlBackpackItemData == null)
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		IDangoBrawlDraggableView dangoBrawlDraggableView = Registry?.GetView(myUid);
		if (dangoBrawlDraggableView == null)
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		UUIItem dragLayer = Context.DragLayer;
		UUIItem draggableRootItem = dangoBrawlDraggableView.GetDraggableRootItem();
		if (dragLayer == null || !((UnrealObject)dragLayer).IsValid() || !((UnrealObject)draggableRootItem).IsValid())
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		List<DragPayloadFollower> list = new List<DragPayloadFollower>();
		bool valueOrDefault = DangoBrawlModel.Instance?.GetDataController()?.GetViewLayerMode() == true;
		if (dangoBrawlBackpackItemData.MyTemplateType == EDangoBrawlTemplateType.Bag && !valueOrDefault)
		{
			CollectBagFollowers(dangoBrawlBackpackItemData, dangoBrawlDraggableView, list);
		}
		DragPayloadFollower[] array = list.ToArray();
		FVector lGUISpaceAbsolutePosition = draggableRootItem.GetLGUISpaceAbsolutePosition();
		FVector2D value = new FVector2D(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y);
		DangoBrawlUtil.ReparentMoveKeepWorld(draggableRootItem, dragLayer);
		DragPayloadFollower[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			DangoBrawlUtil.ReparentMoveKeepWorld(array2[i].View.GetDraggableRootItem(), dragLayer);
		}
		return UniTask.FromResult<BuildResult>(new BuildResult(new RealVisual(EDragSourceKind.Bag, myUid, dangoBrawlBackpackItemData.MyConfigId, dangoBrawlBackpackItemData.MyTemplateType, dangoBrawlBackpackItemData.MyRotation, dangoBrawlDraggableView, array)
		{
			DragAnchorOffset = PlatformState.DragAnchorOffset(dangoBrawlBackpackItemData.MyTemplateType)
		}, value));
	}

	public void Cancel(IDragVisual visual, ItemSucAnchor? anchor)
	{
		EmitBagToBagForVisual(visual);
	}

	[AsyncStateMachine(typeof(_003CCommit_003Ed__12))]
	public UniTask<bool> Commit(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCommit_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommit_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public OpSnapshot? ApplyLocal(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null)
		{
			return null;
		}
		DangoBrawlBackpackItemData item = bagpackData.GetItem(visual.SourceUid);
		if (item == null)
		{
			return null;
		}
		return target.Kind switch
		{
			EDragTargetKind.Bag => ApplyLocalBagToBag(visual, target, item), 
			EDragTargetKind.Bench => ApplyLocalBagToBench(visual, target, item), 
			_ => null, 
		};
	}

	public DangoBrawlBagOpInfo[] BuildServerOpInfo(IDragVisual visual, DragTarget target)
	{
		switch (target.Kind)
		{
		case EDragTargetKind.Bag:
		{
			DangoBrawlBackpackData bagpackData = Data.BagpackData;
			if (bagpackData == null)
			{
				return Array.Empty<DangoBrawlBagOpInfo>();
			}
			DangoBrawlBackpackItemData item = bagpackData.GetItem(visual.SourceUid);
			if (item == null)
			{
				return Array.Empty<DangoBrawlBagOpInfo>();
			}
			List<DangoBrawlBagOpInfo> list2 = new List<DangoBrawlBagOpInfo>();
			list2.Add(MakeBagSlotOp(visual.SourceUid, item.MyLeftTopPos, item.MyRotation));
			DragPayloadFollower[] followers = visual.Followers;
			for (int i = 0; i < followers.Length; i++)
			{
				int? num2 = followers[i].View.MyItemData?.MyUid;
				if (num2.HasValue && num2.Value > 0)
				{
					DangoBrawlBackpackItemData item2 = bagpackData.GetItem(num2.Value);
					if (item2 != null)
					{
						list2.Add(MakeBagSlotOp(num2.Value, item2.MyLeftTopPos, item2.MyRotation));
					}
				}
			}
			return list2.ToArray();
		}
		case EDragTargetKind.Bench:
		{
			List<DangoBrawlBagOpInfo> list = new List<DangoBrawlBagOpInfo>();
			list.Add(MakeToBenchOp(visual.SourceUid));
			DragPayloadFollower[] followers = visual.Followers;
			for (int i = 0; i < followers.Length; i++)
			{
				int? num = followers[i].View.MyItemData?.MyUid;
				if (num.HasValue && num.Value > 0)
				{
					list.Add(MakeToBenchOp(num.Value));
				}
			}
			return list.ToArray();
		}
		default:
			return Array.Empty<DangoBrawlBagOpInfo>();
		}
	}

	private static DangoBrawlBagOpInfo MakeBagSlotOp(int uid, PanelPos leftTop, EDangoBrawlRotate rotate)
	{
		DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
		val.FromUid = uid;
		DangoBrawlBagSlotInfo val2 = DangoBrawlBagSlotInfo.Create();
		val2.X = leftTop.ColIndex;
		val2.Y = leftTop.RowIndex;
		val2.Rotation = (int)rotate;
		val.OpType = (DangoBrawlBagOpType)0;
		val.Slot = val2;
		return val;
	}

	private static DangoBrawlBagOpInfo MakeToBenchOp(int uid)
	{
		DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
		val.FromUid = uid;
		val.OpType = (DangoBrawlBagOpType)1;
		return val;
	}

	private UniTask<bool> CommitToBag(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item, ActivityDangoBrawlController controller, DangoBrawlBagOpInfo[]? extraOps)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return CommitToBagCore(visual, target, item, controller, extraOps, bestEffort: false);
	}

	[AsyncStateMachine(typeof(_003CCommitToBagBestEffort_003Ed__18))]
	public UniTask<(bool Ok, List<DangoBrawlBackpackItemData> BenchedFollowers)> CommitToBagBestEffort(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToBagBestEffort_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, List<DangoBrawlBackpackItemData>)>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToBagBestEffort_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCommitToBagCore_003Ed__19))]
	private UniTask<bool> CommitToBagCore(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item, ActivityDangoBrawlController controller, DangoBrawlBagOpInfo[]? extraOps, bool bestEffort, List<DangoBrawlBackpackItemData>? benchedOut = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToBagCore_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.item = item;
		obj.controller = controller;
		obj.extraOps = extraOps;
		obj.bestEffort = bestEffort;
		obj.benchedOut = benchedOut;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToBagCore_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCommitToBench_003Ed__20))]
	private UniTask<bool> CommitToBench(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item, ActivityDangoBrawlController controller)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToBench_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.item = item;
		obj.controller = controller;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToBench_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCommitToShop_003Ed__21))]
	private UniTask<bool> CommitToShop(IDragVisual visual, ActivityDangoBrawlController controller)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToShop_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.controller = controller;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToShop_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private OpSnapshot? ApplyLocalBagToBag(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item)
	{
		List<int> benchedUids;
		return ApplyLocalBagToBagCore(visual, target, item, bestEffort: false, out benchedUids);
	}

	public (OpSnapshot Snapshot, List<int> BenchedFollowerUids)? ApplyLocalBagToBagBestEffort(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		DangoBrawlBackpackData? bagpackData = Data.BagpackData;
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bagpackData?.GetItem(visual.SourceUid);
		if (bagpackData == null || dangoBrawlBackpackItemData == null)
		{
			return null;
		}
		OpSnapshot opSnapshot = ApplyLocalBagToBagCore(visual, target, dangoBrawlBackpackItemData, bestEffort: true, out List<int> benchedUids);
		if (opSnapshot == null)
		{
			return null;
		}
		return (opSnapshot, benchedUids);
	}

	private OpSnapshot? ApplyLocalBagToBagCore(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item, bool bestEffort, out List<int> benchedUids)
	{
		benchedUids = new List<int>();
		if (!target.Bag.HasValue)
		{
			return null;
		}
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (item.MyLeftTopPos.RowIndex == target.Bag.Value.LeftTopPos.RowIndex && item.MyLeftTopPos.ColIndex == target.Bag.Value.LeftTopPos.ColIndex && item.MyRotation == target.Bag.Value.Rotate)
		{
			EmitBagToBagForVisual(visual);
			return RollbackCtrl.TakeSnapshot(Array.Empty<OpSnapshotItem>());
		}
		PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(item.MyLeftTopPos, item.MyRotation, target.Bag.Value.Rotate, item.MyConfigId);
		int deltaRow = target.Bag.Value.LeftTopPos.RowIndex - rotatedLeftTopPos.RowIndex;
		int deltaCol = target.Bag.Value.LeftTopPos.ColIndex - rotatedLeftTopPos.ColIndex;
		PanelPos myLeftTopPos = item.MyLeftTopPos;
		EDangoBrawlRotate myRotation = item.MyRotation;
		List<DangoBrawlBackpackItemData> followerItems = GetFollowerItems(visual);
		OpSnapshotItem[] array = new OpSnapshotItem[1 + followerItems.Count];
		array[0] = new OpSnapshotItem
		{
			Item = item,
			Pos = myLeftTopPos,
			Rot = myRotation
		};
		for (int i = 0; i < followerItems.Count; i++)
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData = followerItems[i];
			array[i + 1] = new OpSnapshotItem
			{
				Item = dangoBrawlBackpackItemData,
				Pos = dangoBrawlBackpackItemData.MyLeftTopPos,
				Rot = dangoBrawlBackpackItemData.MyRotation
			};
		}
		OpSnapshot opSnapshot = RollbackCtrl.TakeSnapshot(array);
		bagpackData.RemoveItemData(visual.SourceUid, emitEvent: false);
		foreach (DangoBrawlBackpackItemData item4 in followerItems)
		{
			bagpackData.RemoveItemData(item4.MyUid, emitEvent: false);
		}
		item.MyLeftTopPos = target.Bag.Value.LeftTopPos;
		item.MyRotation = target.Bag.Value.Rotate;
		if (!bagpackData.AddItemData(item, emitEvent: false))
		{
			RollbackCtrl.RestoreSnapshot(opSnapshot);
			return null;
		}
		for (int j = 0; j < followerItems.Count; j++)
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData2 = followerItems[j];
			(PanelPos Pos, EDangoBrawlRotate Rotate) tuple = DangoBrawlUtil.RotateFollower(dangoBrawlBackpackItemData2, myLeftTopPos, visual.ConfigId, myRotation, target.Bag.Value.Rotate, deltaRow, deltaCol);
			PanelPos item2 = tuple.Pos;
			EDangoBrawlRotate item3 = tuple.Rotate;
			dangoBrawlBackpackItemData2.MyLeftTopPos = item2;
			dangoBrawlBackpackItemData2.MyRotation = item3;
			if (!bagpackData.AddItemData(dangoBrawlBackpackItemData2, emitEvent: false))
			{
				if (!bestEffort)
				{
					RollbackCtrl.RestoreSnapshot(opSnapshot);
					return null;
				}
				dangoBrawlBackpackItemData2.MyLeftTopPos = array[j + 1].Pos;
				dangoBrawlBackpackItemData2.MyRotation = array[j + 1].Rot;
				MoveToBenchDataAndEmit(dangoBrawlBackpackItemData2);
				benchedUids.Add(dangoBrawlBackpackItemData2.MyUid);
			}
		}
		EmitBagToBagForVisual(visual);
		return opSnapshot;
	}

	private OpSnapshot? ApplyLocalBagToBench(IDragVisual visual, DragTarget target, DangoBrawlBackpackItemData item)
	{
		if (!target.Bench.HasValue)
		{
			return null;
		}
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		List<DangoBrawlBackpackItemData> followerItems = GetFollowerItems(visual);
		OpSnapshotItem[] array = new OpSnapshotItem[1 + followerItems.Count];
		array[0] = new OpSnapshotItem
		{
			Item = item,
			Pos = item.MyLeftTopPos,
			Rot = item.MyRotation
		};
		for (int i = 0; i < followerItems.Count; i++)
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData = followerItems[i];
			array[i + 1] = new OpSnapshotItem
			{
				Item = dangoBrawlBackpackItemData,
				Pos = dangoBrawlBackpackItemData.MyLeftTopPos,
				Rot = dangoBrawlBackpackItemData.MyRotation
			};
		}
		OpSnapshot result = RollbackCtrl.TakeSnapshot(array);
		DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(item.MyUid, item.MyConfigId);
		bagpackData.RemoveItemData(visual.SourceUid);
		benchData.AddItemDataToMap(serverData, target.Bench.Value.LguiPos, item.MyRotation);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, visual.SourceUid);
		foreach (DangoBrawlBackpackItemData item2 in followerItems)
		{
			DangoBrawlBenchItemServerData serverData2 = DangoBrawlBenchServerData.MakeData(item2.MyUid, item2.MyConfigId);
			bagpackData.RemoveItemData(item2.MyUid);
			benchData.AddItemDataToMap(serverData2, null, item2.MyRotation);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, item2.MyUid);
		}
		return result;
	}

	private static UniTask<bool> ShowSellFollowerConfirmAsync()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlSellFollowerConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			tcs.TrySetResult(true);
		};
		confirmBoxDataNew.DestroyFunction = () =>
		{
			tcs.TrySetResult(false);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return tcs.Task;
	}

	private static List<int> CollectInvolvedUids(IDragVisual visual, List<DangoBrawlBackpackItemData> followerItems)
	{
		List<int> list = new List<int>(followerItems.Count + 1) { visual.SourceUid };
		foreach (DangoBrawlBackpackItemData followerItem in followerItems)
		{
			list.Add(followerItem.MyUid);
		}
		return list;
	}

	private static string DescribeFollowerCells(DangoBrawlBackpackData bag, PanelPos leftTop, PanelPos[] panelPosList)
	{
		List<string> list = new List<string>(panelPosList.Length);
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			PanelPos val = new PanelPos(leftTop.RowIndex + panelPos.RowIndex, leftTop.ColIndex + panelPos.ColIndex);
			int bagIdAt = bag.GetBagIdAt(val);
			int bagItemIdAt = bag.GetBagItemIdAt(val);
			string value = ((bagIdAt != -1) ? $"B={bagIdAt}" : "B=无");
			string value2 = ((bagItemIdAt != -1) ? $"I={bagItemIdAt}" : "I=空");
			list.Add($"[{val.RowIndex},{val.ColIndex}]{value},{value2}");
		}
		return string.Join(" ", list);
	}

	private void EmitBagToBagForVisual(IDragVisual visual)
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBag, visual.SourceUid);
		DragPayloadFollower[] followers = visual.Followers;
		for (int i = 0; i < followers.Length; i++)
		{
			int? num = followers[i].View.MyItemData?.MyUid;
			if (num.HasValue && num.Value > 0)
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBag, num.Value);
			}
		}
	}

	private void MoveToBenchDataAndEmit(DangoBrawlBackpackItemData fo)
	{
		DangoBrawlBenchData benchData = Data.BenchData;
		if (benchData != null)
		{
			DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(fo.MyUid, fo.MyConfigId);
			benchData.AddItemDataToMap(serverData);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, fo.MyUid);
		}
	}

	private static DangoBrawlBagOpInfo[]? PrependOps(List<DangoBrawlBagOpInfo> prepend, DangoBrawlBagOpInfo[]? existing)
	{
		if (prepend.Count == 0)
		{
			return existing;
		}
		int num = existing?.Length ?? 0;
		DangoBrawlBagOpInfo[] array = new DangoBrawlBagOpInfo[prepend.Count + num];
		for (int i = 0; i < prepend.Count; i++)
		{
			array[i] = prepend[i];
		}
		existing?.CopyTo(array, prepend.Count);
		return array;
	}

	[AsyncStateMachine(typeof(_003CDispatchBagOp_003Ed__32))]
	private UniTask<bool> DispatchBagOp(ActivityDangoBrawlController controller, int sourceUid, EBagOpKind kind, DragTarget target, DangoBrawlBagOpInfo[] followerOps, DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		_003CDispatchBagOp_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.controller = controller;
		obj.sourceUid = sourceUid;
		obj.kind = kind;
		obj.target = target;
		obj.followerOps = followerOps;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDispatchBagOp_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<DangoBrawlBackpackItemData> GetFollowerItems(IDragVisual visual)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (bagpackData == null)
		{
			return new List<DangoBrawlBackpackItemData>();
		}
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>();
		DragPayloadFollower[] followers = visual.Followers;
		foreach (DragPayloadFollower dragPayloadFollower in followers)
		{
			int? num = dragPayloadFollower.View.MyItemData?.MyUid;
			if (num.HasValue && num.Value > 0)
			{
				DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bagpackData.GetItem(num.Value) ?? (dragPayloadFollower.View.MyItemData as DangoBrawlBackpackItemData);
				if (dangoBrawlBackpackItemData != null)
				{
					list.Add(dangoBrawlBackpackItemData);
				}
			}
		}
		return list;
	}

	private void CollectBagFollowers(DangoBrawlBackpackItemData bag, IDangoBrawlDraggableView primaryView, List<DragPayloadFollower> out2)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (bagpackData == null || Registry == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		PanelPos[] myPanelPosList = bag.MyPanelPosList;
		for (int i = 0; i < myPanelPosList.Length; i++)
		{
			PanelPos panelPos = myPanelPosList[i];
			hashSet.Add($"{bag.MyLeftTopPos.RowIndex + panelPos.RowIndex},{bag.MyLeftTopPos.ColIndex + panelPos.ColIndex}");
		}
		UUIItem draggableRootItem = primaryView.GetDraggableRootItem();
		if (!((UnrealObject)draggableRootItem).IsValid())
		{
			return;
		}
		FVector lGUISpaceAbsolutePosition = draggableRootItem.GetLGUISpaceAbsolutePosition();
		foreach (DangoBrawlBackpackItemData item in bagpackData.GetItemList())
		{
			if (item.MyTemplateType != EDangoBrawlTemplateType.Item)
			{
				continue;
			}
			bool flag = false;
			myPanelPosList = item.MyPanelPosList;
			for (int i = 0; i < myPanelPosList.Length; i++)
			{
				PanelPos panelPos2 = myPanelPosList[i];
				if (hashSet.Contains($"{item.MyLeftTopPos.RowIndex + panelPos2.RowIndex},{item.MyLeftTopPos.ColIndex + panelPos2.ColIndex}"))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				IDangoBrawlDraggableView view = Registry.GetView(item.MyUid);
				UUIItem val = view?.GetDraggableRootItem();
				if (view != null && val != null && ((UnrealObject)val).IsValid())
				{
					FVector lGUISpaceAbsolutePosition2 = val.GetLGUISpaceAbsolutePosition();
					out2.Add(new DragPayloadFollower
					{
						View = view,
						OffsetToPrimary = new FVector2D(lGUISpaceAbsolutePosition2.X - lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition2.Y - lGUISpaceAbsolutePosition.Y)
					});
				}
			}
		}
	}
}
