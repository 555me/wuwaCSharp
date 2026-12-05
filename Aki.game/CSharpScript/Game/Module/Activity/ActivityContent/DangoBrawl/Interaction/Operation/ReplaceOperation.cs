using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public sealed class ReplaceOperation : IInteractionOperation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019b;
				}
				DangoBrawlTouchController touch = Touch;
				DragContext context = Context;
				InteractionStateMachine fsm = Fsm;
				if (touch == null || context == null || fsm == null)
				{
					result = false;
				}
				else
				{
					InteractionPayload payLoad = fsm.GetPayLoad();
					if (payLoad == null || !IsBagTarget(payLoad))
					{
						touch.CancelBlockingInAny();
						result = false;
					}
					else
					{
						DangoBrawlBackpackData bagpackData = touch.Data.BagpackData;
						DangoBrawlBenchData benchData = touch.Data.BenchData;
						if (bagpackData == null || benchData == null)
						{
							touch.CancelBlockingInAny();
							result = false;
						}
						else
						{
							ReplacePlan replacePlan = TryBuildPlan(payLoad, bagpackData, benchData, interactive: true);
							if (replacePlan != null)
							{
								if (touch.IsLayerMode)
								{
									val = ReplaceLayered(fsm, payLoad, bagpackData, replacePlan).GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteAsync_003Ed__12>(ref val, ref this);
										return;
									}
									goto IL_0116;
								}
								val = ExecuteReplacement(touch, fsm, payLoad, bagpackData, replacePlan).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteAsync_003Ed__12>(ref val, ref this);
									return;
								}
								goto IL_019b;
							}
							touch.CancelBlockingInAny();
							result = false;
						}
					}
				}
				goto end_IL_0007;
				IL_019b:
				bool result2 = val.GetResult();
				if (!result2)
				{
					Rollback?.Audit("replace-failed");
				}
				result = result2;
				goto end_IL_0007;
				IL_0116:
				bool result3 = val.GetResult();
				if (!result3)
				{
					Rollback?.Audit("replace-layered-failed");
				}
				result = result3;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteReplacement_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InteractionPayload entry;

		public ReplacePlan plan;

		public DangoBrawlBackpackData bag;

		public DangoBrawlTouchController touch;

		public InteractionStateMachine fsm;

		private DragContext _003Ccontext_003E5__2;

		private DangoBrawlRollbackController _003Crollback_003E5__3;

		private List<int> _003CinvolvedUids_003E5__4;

		private List<DangoBrawlBackpackItemData> _003CbenchedFollowers_003E5__5;

		private Awaiter<(bool Ok, List<DangoBrawlBackpackItemData> BenchedFollowers)> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<(bool, List<DangoBrawlBackpackItemData>)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0410;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0493;
				}
				IDragSourceAdapter adapter = entry.Adapter;
				IDragVisual visual = entry.Visual;
				ItemSucAnchor lastSucAnchor = entry.LastSucAnchor;
				DragTarget lastTarget = entry.LastTarget;
				List<OpSnapshotItem> list = new List<OpSnapshotItem>();
				List<DangoBrawlBackpackItemData>.Enumerator enumerator = plan.AllItemsToMove.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DangoBrawlBackpackItemData current = enumerator.Current;
						list.Add(new OpSnapshotItem
						{
							Item = current,
							Pos = current.MyLeftTopPos,
							Rot = current.MyRotation
						});
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (visual.Source == EDragSourceKind.Bag)
				{
					DangoBrawlBackpackItemData item = bag.GetItem(visual.SourceUid);
					if (item != null)
					{
						list.Add(new OpSnapshotItem
						{
							Item = item,
							Pos = item.MyLeftTopPos,
							Rot = item.MyRotation
						});
					}
					DragPayloadFollower[] followers = visual.Followers;
					for (int i = 0; i < followers.Length; i++)
					{
						int? num2 = followers[i].View.MyItemData?.MyUid;
						if (num2.HasValue && num2.Value > 0)
						{
							DangoBrawlBackpackItemData item2 = bag.GetItem(num2.Value);
							if (item2 != null)
							{
								list.Add(new OpSnapshotItem
								{
									Item = item2,
									Pos = item2.MyLeftTopPos,
									Rot = item2.MyRotation
								});
							}
						}
					}
				}
				_003Ccontext_003E5__2 = Context;
				_003Crollback_003E5__3 = Rollback;
				OpSnapshot snapshot = _003Crollback_003E5__3.TakeSnapshot(list.ToArray());
				DangoBrawlMigrateUtil.MoveItemsToBenchDataOnly(plan.AllItemsToMove);
				if (!bag.CanPlaceItem(plan.LeftTopPos, plan.DraggingPos, visual.TemplateType, plan.PrimaryExclude))
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Replace] CanPlaceItem 二次校验失败，还原快照", default(ReadOnlySpan<(string, object)>));
					_003Crollback_003E5__3.RestoreSnapshot(snapshot);
					touch.CancelBlockingInAny();
					result = false;
				}
				else
				{
					fsm.ExitBlocking();
					DangoBrawlBagOpInfo[] extraOps = BuildReplacedToBenchOps(plan.AllItemsToMove);
					_003CinvolvedUids_003E5__4 = new List<int> { visual.SourceUid };
					DragPayloadFollower[] followers = visual.Followers;
					for (int i = 0; i < followers.Length; i++)
					{
						int? num3 = followers[i].View.MyItemData?.MyUid;
						if (num3.HasValue && num3.Value > 0)
						{
							_003CinvolvedUids_003E5__4.Add(num3.Value);
						}
					}
					enumerator = plan.AllItemsToMove.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBackpackItemData current2 = enumerator.Current;
							_003CinvolvedUids_003E5__4.Add(current2.MyUid);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003CbenchedFollowers_003E5__5 = new List<DangoBrawlBackpackItemData>();
					if (visual.Source != EDragSourceKind.Bag)
					{
						val2 = adapter.Commit(visual, lastTarget, lastSucAnchor, extraOps).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteReplacement_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0493;
					}
					BagSourceAdapter bagSourceAdapter = touch.GetBagSourceAdapter();
					if (bagSourceAdapter != null)
					{
						val = bagSourceAdapter.CommitToBagBestEffort(visual, lastTarget, lastSucAnchor, extraOps).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<DangoBrawlBackpackItemData>)>, _003CExecuteReplacement_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0410;
					}
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Replace] GetBagSourceAdapter 返回 null，还原快照", default(ReadOnlySpan<(string, object)>));
					_003Crollback_003E5__3.RestoreSnapshot(snapshot);
					touch.CancelBlockingInAny();
					result = false;
				}
				goto end_IL_0007;
				IL_049c:
				bool flag;
				if (!flag)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Replace] Commit 失败，涉事道具还原至服务器锚点", default(ReadOnlySpan<(string, object)>));
					_003Crollback_003E5__3.RestoreToServerAnchorWithVisualCancel(_003CinvolvedUids_003E5__4, entry);
					_003Ccontext_003E5__2.ClearSelection();
					result = false;
				}
				else
				{
					DangoBrawlMigrateUtil.EmitBagToBenchForItems(plan.AllItemsToMove);
					_003Ccontext_003E5__2.ClearSelection();
					touch.ReleaseHoldingSourceView(entry.SourceView);
					touch.TryEnterReplaceSticky(_003CbenchedFollowers_003E5__5, plan.AllItemsToMove);
					result = true;
				}
				goto end_IL_0007;
				IL_0410:
				(flag, _003CbenchedFollowers_003E5__5) = val.GetResult();
				goto IL_049c;
				IL_0493:
				flag = val2.GetResult();
				goto IL_049c;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003Crollback_003E5__3 = null;
				_003CinvolvedUids_003E5__4 = null;
				_003CbenchedFollowers_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003Crollback_003E5__3 = null;
			_003CinvolvedUids_003E5__4 = null;
			_003CbenchedFollowers_003E5__5 = null;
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
	private struct _003CReplaceLayered_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ReplacePlan plan;

		public DangoBrawlBackpackData bag;

		public InteractionPayload entry;

		public InteractionStateMachine fsm;

		private DangoBrawlRollbackController _003Crollback_003E5__2;

		private List<(DangoBrawlBackpackItemData Item, OpSnapshot Snapshot)> _003CbSnapshots_003E5__3;

		private InteractionPayload _003CexitedEntry_003E5__4;

		private Awaiter<EPlaceResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<EPlaceResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d0;
				}
				if (Touch == null)
				{
					result = false;
				}
				else
				{
					DangoBrawlBenchData dangoBrawlBenchData = Touch?.Data.BenchData;
					_003Crollback_003E5__2 = Rollback;
					if (Context == null || dangoBrawlBenchData == null || _003Crollback_003E5__2 == null)
					{
						Touch.CancelBlockingInAny();
						result = false;
					}
					else
					{
						_003CbSnapshots_003E5__3 = new List<(DangoBrawlBackpackItemData, OpSnapshot)>();
						List<DangoBrawlBackpackItemData>.Enumerator enumerator = plan.AllItemsToMove.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DangoBrawlBackpackItemData current = enumerator.Current;
								OpSnapshot item = _003Crollback_003E5__2.TakeSnapshot(new OpSnapshotItem[1]
								{
									new OpSnapshotItem
									{
										Item = current,
										Pos = current.MyLeftTopPos,
										Rot = current.MyRotation
									}
								});
								_003CbSnapshots_003E5__3.Add((current, item));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						DangoBrawlMigrateUtil.MoveItemsToBenchDataOnly(plan.AllItemsToMove);
						if (!bag.CanPlaceItem(plan.LeftTopPos, plan.DraggingPos, entry.Visual.TemplateType, plan.PrimaryExclude))
						{
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[ReplaceLayered] CanPlaceItem 二次校验失败，还原快照", default(ReadOnlySpan<(string, object)>));
							List<(DangoBrawlBackpackItemData, OpSnapshot)>.Enumerator enumerator2 = _003CbSnapshots_003E5__3.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									OpSnapshot item2 = enumerator2.Current.Item2;
									_003Crollback_003E5__2.RestoreSnapshot(item2);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							Touch.CancelBlockingInAny();
							result = false;
						}
						else
						{
							_003CexitedEntry_003E5__4 = fsm.ExitBlocking();
							if (_003CexitedEntry_003E5__4 != null)
							{
								val = Touch.TryCommit(_003CexitedEntry_003E5__4.Adapter, _003CexitedEntry_003E5__4.Visual, entry.LastTarget, _003CexitedEntry_003E5__4.LastSucAnchor).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CReplaceLayered_003Ed__15>(ref val, ref this);
									return;
								}
								goto IL_02d0;
							}
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[ReplaceLayered] ExitBlocking 返回 null，还原快照", default(ReadOnlySpan<(string, object)>));
							List<(DangoBrawlBackpackItemData, OpSnapshot)>.Enumerator enumerator2 = _003CbSnapshots_003E5__3.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									OpSnapshot item3 = enumerator2.Current.Item2;
									_003Crollback_003E5__2.RestoreSnapshot(item3);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							result = false;
						}
					}
				}
				goto end_IL_0007;
				IL_02d0:
				EPlaceResult result2 = val.GetResult();
				if (result2 != EPlaceResult.Success)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ReplaceLayered] TryCommit 失败(result={result2})，还原快照", default(ReadOnlySpan<(string, object)>));
					List<OpSnapshot> list = new List<OpSnapshot>(_003CbSnapshots_003E5__3.Count);
					List<(DangoBrawlBackpackItemData, OpSnapshot)>.Enumerator enumerator2 = _003CbSnapshots_003E5__3.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							OpSnapshot item4 = enumerator2.Current.Item2;
							list.Add(item4);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003Crollback_003E5__2.RestoreWithVisualCancel(list, _003CexitedEntry_003E5__4);
					result = false;
				}
				else
				{
					List<(DangoBrawlBackpackItemData, OpSnapshot)>.Enumerator enumerator2 = _003CbSnapshots_003E5__3.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							DangoBrawlBackpackItemData item5 = enumerator2.Current.Item1;
							Touch.EnqueueLayerBagToBench(item5.MyUid);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					DangoBrawlMigrateUtil.EmitBagToBenchForItems(plan.AllItemsToMove);
					Context.ClearSelection();
					Touch.ReleaseHoldingSourceView(entry.SourceView);
					Touch.TryEnterReplaceSticky(null, plan.AllItemsToMove);
					result = true;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crollback_003E5__2 = null;
				_003CbSnapshots_003E5__3 = null;
				_003CexitedEntry_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crollback_003E5__2 = null;
			_003CbSnapshots_003E5__3 = null;
			_003CexitedEntry_003E5__4 = null;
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

	public EDangoBrawlOptionType Type => EDangoBrawlOptionType.Confim;

	private static DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private static DragContext? Context => DangoBrawlModel.Instance.GetTouchController()?.GetContext();

	private static InteractionStateMachine? Fsm => DangoBrawlModel.Instance.GetTouchController()?.GetInteractionFsm();

	private static DangoBrawlRollbackController? Rollback => DangoBrawlModel.Instance.GetRollbackController();

	public UniTask<bool> Execute(in OperationContext ctx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteAsync();
	}

	public bool CanExecute(in OperationContext ctx)
	{
		DragContext? context = Context;
		InteractionStateMachine fsm = Fsm;
		if (context == null || fsm == null)
		{
			return false;
		}
		InteractionPayload payLoad = fsm.GetPayLoad();
		if (payLoad == null || !IsBagTarget(payLoad))
		{
			return false;
		}
		DangoBrawlBackpackData dangoBrawlBackpackData = Touch?.Data.BagpackData;
		DangoBrawlBenchData dangoBrawlBenchData = Touch?.Data.BenchData;
		if (dangoBrawlBackpackData == null || dangoBrawlBenchData == null)
		{
			return false;
		}
		DragTargetBag value = payLoad.LastTarget.Bag.Value;
		return DangoBrawlPlaceUtil.EvaluatePrimaryMode(dangoBrawlBackpackData, payLoad.Visual, value.LeftTopPos, value.Rotate) != EDangoBrawlPlaceMode.Cannot;
	}

	[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__12))]
	private static UniTask<bool> ExecuteAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsBagTarget(InteractionPayload entry)
	{
		DragTarget lastTarget = entry.LastTarget;
		if (lastTarget != null && lastTarget.Kind == EDragTargetKind.Bag)
		{
			return lastTarget.Bag.HasValue;
		}
		return false;
	}

	private static ReplacePlan? TryBuildPlan(InteractionPayload entry, DangoBrawlBackpackData bag, DangoBrawlBenchData bench, bool interactive)
	{
		DragTargetBag value = entry.LastTarget.Bag.Value;
		IDragVisual visual = entry.Visual;
		DangoBrawlPlacementResult dangoBrawlPlacementResult = DangoBrawlPlaceUtil.EvaluatePlan(bag, visual, value.LeftTopPos, value.Rotate, followerBestEffort: false, skipFollowers: true);
		if (dangoBrawlPlacementResult.Mode == EDangoBrawlPlaceMode.Cannot)
		{
			if (interactive)
			{
				ScrollingTipsController.Instance.ShowTipsByText("越界，无法替换");
			}
			return null;
		}
		bool flag = Touch?.IsLayerMode ?? false;
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>(dangoBrawlPlacementResult.ItemsToReplace.Length);
		DangoBrawlReplacedItem[] itemsToReplace = dangoBrawlPlacementResult.ItemsToReplace;
		for (int i = 0; i < itemsToReplace.Length; i++)
		{
			DangoBrawlReplacedItem dangoBrawlReplacedItem = itemsToReplace[i];
			if (!flag || dangoBrawlReplacedItem.Item.MyTemplateType == EDangoBrawlTemplateType.Bag)
			{
				list.Add(dangoBrawlReplacedItem.Item);
			}
		}
		if (interactive && !bench.HasCapacityFor(list.Count + visual.Followers.Length))
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[Replace] 备战席容量预估不足（主物品驱逐 {list.Count} + follower 最坏 {visual.Followers.Length} 个），将由 Sticky 手持兜底", default(ReadOnlySpan<(string, object)>));
		}
		return new ReplacePlan
		{
			AllItemsToMove = list,
			DraggingPos = dangoBrawlPlacementResult.PrimaryDraggingPos,
			LeftTopPos = value.LeftTopPos,
			PrimaryExclude = ((visual.Source == EDragSourceKind.Bag || visual.Source == EDragSourceKind.Bench) ? visual.SourceUid : (-1))
		};
	}

	[AsyncStateMachine(typeof(_003CReplaceLayered_003Ed__15))]
	private static UniTask<bool> ReplaceLayered(InteractionStateMachine fsm, InteractionPayload entry, DangoBrawlBackpackData bag, ReplacePlan plan)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CReplaceLayered_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.fsm = fsm;
		obj.entry = entry;
		obj.bag = bag;
		obj.plan = plan;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReplaceLayered_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteReplacement_003Ed__16))]
	private static UniTask<bool> ExecuteReplacement(DangoBrawlTouchController touch, InteractionStateMachine fsm, InteractionPayload entry, DangoBrawlBackpackData bag, ReplacePlan plan)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteReplacement_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.touch = touch;
		obj.fsm = fsm;
		obj.entry = entry;
		obj.bag = bag;
		obj.plan = plan;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteReplacement_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DangoBrawlBagOpInfo[] BuildReplacedToBenchOps(List<DangoBrawlBackpackItemData> items)
	{
		List<DangoBrawlBagOpInfo> list = new List<DangoBrawlBagOpInfo>(items.Count);
		foreach (DangoBrawlBackpackItemData item in items)
		{
			DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
			val.FromUid = item.MyUid;
			val.OpType = (DangoBrawlBagOpType)1;
			list.Add(val);
		}
		return list.ToArray();
	}

	bool IInteractionOperation.CanExecute(in OperationContext ctx)
	{
		return CanExecute(in ctx);
	}

	UniTask<bool> IInteractionOperation.Execute(in OperationContext ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Execute(in ctx);
	}
}
