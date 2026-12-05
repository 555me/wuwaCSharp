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
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public sealed class RotateOperation : IInteractionOperation
{
	private readonly record struct RotatePlan(EDangoBrawlRotate ToRotate, PanelPos NewLeftTop, List<RotatedItemSnapshot> Snapshots, DragTarget Target);

	private sealed class RollbackOnCancelAdapter : IDragSourceAdapter
	{
		private readonly IDragSourceAdapter Inner;

		private readonly Action RollbackAction;

		public EDragSourceKind Kind => Inner.Kind;

		public RollbackOnCancelAdapter(IDragSourceAdapter inner, Action rollbackAction)
		{
			Inner = inner;
			RollbackAction = rollbackAction;
		}

		public UniTask<BuildResult?> Build(IDangoBrawlDraggableView view)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return Inner.Build(view);
		}

		public UniTask<bool> Commit(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Inner.Commit(visual, target, anchor, extraOps);
		}

		public void Cancel(IDragVisual visual, ItemSucAnchor? anchor)
		{
			RollbackAction();
			Inner.Cancel(visual, anchor);
		}

		public OpSnapshot? ApplyLocal(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
		{
			return Inner.ApplyLocal(visual, target, anchor);
		}

		public DangoBrawlBagOpInfo[] BuildServerOpInfo(IDragVisual visual, DragTarget target)
		{
			return Inner.BuildServerOpInfo(visual, target);
		}
	}

	private sealed class UidSourceViewStub : IDangoBrawlDraggableView
	{
		private readonly int Uid;

		private readonly int CfgId;

		public int MyUid => Uid;

		public EDangoBrawlTemplateType MyType => EDangoBrawlTemplateType.Item;

		public DangoBrawlItemBase? MyItemData => null;

		public int MyConfigId => CfgId;

		public UidSourceViewStub(int uid, int configId)
		{
			Uid = uid;
			CfgId = configId;
		}

		public UUIItem GetDraggableRootItem()
		{
			return null;
		}

		public void SetDraggableRotation(EDangoBrawlRotate rotate)
		{
		}

		public void SetDraggableActive(bool enabled)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitHoldingWithCommit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlTouchController touch;

		public InteractionPayload exitedEntry;

		public DragTarget target;

		public string tag;

		private Awaiter<EPlaceResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter<EPlaceResult> val;
				if (num != 0)
				{
					val = touch.TryCommit(exitedEntry.Adapter, exitedEntry.Visual, target, exitedEntry.LastSucAnchor).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CExitHoldingWithCommit_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EPlaceResult result = val.GetResult();
				bool flag = result == EPlaceResult.Success;
				if (!flag)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{tag} Commit 失败 uid={exitedEntry.Visual.SourceUid} result={result}", default(ReadOnlySpan<(string, object)>));
				}
				touch.ReleaseHoldingSourceView(exitedEntry.SourceView);
				result2 = flag;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CRotate_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int uid;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				bool result2;
				switch (num)
				{
				default:
					RotateSeq++;
					if (Touch == null)
					{
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[Rotate.Dispatch]#{RotateSeq} TouchController 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						AudioSystem.Instance.PostEvent("play_ui_tuanzi37_return");
						if (Touch.DraggingUid == uid)
						{
							val = RotateWhileDragging(uid, Touch).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotate_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_0130;
						}
						if (!Touch.GetInteractionFsm().IsSticky() || Touch.FsmSourceUid != uid)
						{
							if (Touch.IsFsmBlocking && Touch.FsmSourceUid == uid)
							{
								if (Touch.FsmPayLoadSource == EDragSourceKind.Bag)
								{
									val = RotateBagHolding(uid, Touch).GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotate_003Ed__9>(ref val, ref this);
										return;
									}
									goto IL_0240;
								}
								val = RotateNonBagHolding(Touch).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotate_003Ed__9>(ref val, ref this);
									return;
								}
								goto IL_02aa;
							}
							val = RotateInBag(uid, Touch).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotate_003Ed__9>(ref val, ref this);
								return;
							}
							break;
						}
						Touch.RotateSticky();
						result = true;
					}
					goto end_IL_0007;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0240;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02aa;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0130:
					result = val.GetResult();
					goto end_IL_0007;
					IL_02b3:
					result = result2;
					goto end_IL_0007;
					IL_02aa:
					result2 = val.GetResult();
					goto IL_02b3;
					IL_0240:
					result2 = val.GetResult();
					goto IL_02b3;
				}
				result = val.GetResult();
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
	private struct _003CRotateBagHolding_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlTouchController touch;

		public int uid;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_03bb;
				}
				string text = Tag(EDragSourceKind.Bag);
				InteractionStateMachine interactionFsm = touch.GetInteractionFsm();
				InteractionPayload payLoad = interactionFsm.GetPayLoad();
				if (payLoad == null)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} Holding GetHolding 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else if (!(payLoad.Visual.DraggableItem?.MyItemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData) || dangoBrawlBackpackItemData.MyUid != uid)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} Holding primary not found in visual uid={uid}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					DangoBrawlBackpackData bagpackData = touch.Data.BagpackData;
					if (bagpackData == null)
					{
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} Holding BagpackData 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						SyncDataToHoldingTarget(payLoad, bagpackData);
						RotatePlan rotatePlan = BuildRotatePlan(dangoBrawlBackpackItemData, payLoad.Visual, dangoBrawlBackpackItemData.MyRotation);
						ApplyRotationVisual(rotatePlan.ToRotate, rotatePlan.Snapshots, payLoad.Visual);
						UpdateFollowerOffsets(rotatePlan.Snapshots, payLoad.Visual);
						MoveVisualToPanelPos(payLoad.Visual, rotatePlan.NewLeftTop);
						if (DangoBrawlPlaceUtil.EvaluateMode(bagpackData, payLoad.Visual, rotatePlan.NewLeftTop, rotatePlan.ToRotate) == EDangoBrawlPlaceMode.Direct)
						{
							if (!RollbackItemsToLastAnchor(bagpackData, rotatePlan.Snapshots))
							{
								Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} Holding 回退 anchor 失败，保持悬浮 uid={uid}", default(ReadOnlySpan<(string, object)>));
								List<RotatedItemSnapshot>.Enumerator enumerator = rotatePlan.Snapshots.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										RotatedItemSnapshot current = enumerator.Current;
										bagpackData.RemoveItemData(current.Item.MyUid, emitEvent: false);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								result = false;
							}
							else
							{
								InteractionPayload interactionPayload = interactionFsm.ExitBlocking();
								if (interactionPayload != null)
								{
									val = ExitHoldingWithCommit(touch, interactionPayload, rotatePlan.Target, text).GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotateBagHolding_003Ed__12>(ref val, ref this);
										return;
									}
									goto IL_03bb;
								}
								Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} Holding ExitBlocking 失败 uid={uid}", default(ReadOnlySpan<(string, object)>));
								List<RotatedItemSnapshot>.Enumerator enumerator = rotatePlan.Snapshots.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										RotatedItemSnapshot current2 = enumerator.Current;
										bagpackData.RemoveItemData(current2.Item.MyUid, emitEvent: false);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								result = false;
							}
						}
						else
						{
							List<RotatedItemSnapshot>.Enumerator enumerator = rotatePlan.Snapshots.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									RotatedItemSnapshot current3 = enumerator.Current;
									current3.Item.MyRotation = current3.NewRotate;
									current3.Item.MyLeftTopPos = current3.NewPos;
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							payLoad.LastTarget = rotatePlan.Target;
							touch.GetHighlight().Update(payLoad.Visual, rotatePlan.Target);
							result = false;
						}
					}
				}
				goto end_IL_0007;
				IL_03bb:
				result = val.GetResult();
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
	private struct _003CRotateInBag_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlTouchController touch;

		public int uid;

		private string _003Ctag_003E5__2;

		private DangoBrawlBackpackData _003Cbag_003E5__3;

		private DangoBrawlBackpackItemData _003Citem_003E5__4;

		private IDragSourceAdapter _003Cadapter_003E5__5;

		private Awaiter<BuildResult?> _003C_003Eu__1;

		private Awaiter<EPlaceResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<BuildResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0204;
				}
				Awaiter<EPlaceResult> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0368;
				}
				_003Ctag_003E5__2 = Tag(EDragSourceKind.Bag);
				_003Cbag_003E5__3 = touch.Data.BagpackData;
				if (_003Cbag_003E5__3 == null)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{_003Ctag_003E5__2} BagpackData 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					_003Citem_003E5__4 = _003Cbag_003E5__3.GetItem(uid);
					if (_003Citem_003E5__4 == null)
					{
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{_003Ctag_003E5__2} bag.GetItem({uid}) → null", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						_003Cadapter_003E5__5 = touch.GetSourceAdapter(EDragSourceKind.Bag);
						if (_003Cadapter_003E5__5 != null)
						{
							val = _003Cadapter_003E5__5.Build(new UidSourceViewStub(uid, _003Citem_003E5__4.MyConfigId)).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BuildResult>, _003CRotateInBag_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_0204;
						}
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{_003Ctag_003E5__2} Bag adapter 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				goto end_IL_0007;
				IL_0204:
				BuildResult result2 = val.GetResult();
				if (result2 == null)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{_003Ctag_003E5__2} adapter.Build 失败 uid={uid}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					IDragVisual visual = result2.Visual;
					ItemSucAnchor myLastAnchor = _003Citem_003E5__4.MyLastAnchor;
					RotatePlan rotatePlan = BuildRotatePlan(_003Citem_003E5__4, visual, _003Citem_003E5__4.MyRotation);
					ApplyRotationVisual(rotatePlan.ToRotate, rotatePlan.Snapshots, visual);
					UpdateFollowerOffsets(rotatePlan.Snapshots, visual);
					MoveVisualToPanelPos(visual, rotatePlan.NewLeftTop);
					if (DangoBrawlPlaceUtil.EvaluateMode(_003Cbag_003E5__3, visual, rotatePlan.NewLeftTop, rotatePlan.ToRotate) == EDangoBrawlPlaceMode.Direct)
					{
						touch.GetHighlight().Clear();
						val2 = touch.TryCommit(_003Cadapter_003E5__5, visual, rotatePlan.Target, myLastAnchor).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CRotateInBag_003Ed__11>(ref val2, ref this);
							return;
						}
						goto IL_0368;
					}
					List<RotatedItemSnapshot>.Enumerator enumerator = rotatePlan.Snapshots.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RotatedItemSnapshot current = enumerator.Current;
							_003Cbag_003E5__3.RemoveItemData(current.Item.MyUid, emitEvent: false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					enumerator = rotatePlan.Snapshots.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RotatedItemSnapshot current2 = enumerator.Current;
							current2.Item.MyRotation = current2.NewRotate;
							current2.Item.MyLeftTopPos = current2.NewPos;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					IDragSourceAdapter adapter = WrapAdapterWithRollback(_003Cadapter_003E5__5, rotatePlan.Snapshots);
					touch.GetInteractionFsm().EnterHolding(adapter, visual, myLastAnchor, rotatePlan.Target, visual.DraggableItem);
					touch.GetHighlight().Update(visual, rotatePlan.Target);
					result = false;
				}
				goto end_IL_0007;
				IL_0368:
				EPlaceResult result3 = val2.GetResult();
				bool flag = result3 == EPlaceResult.Success;
				if (!flag)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{_003Ctag_003E5__2} Commit 失败 uid={uid} result={result3}", default(ReadOnlySpan<(string, object)>));
				}
				result = flag;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctag_003E5__2 = null;
				_003Cbag_003E5__3 = null;
				_003Citem_003E5__4 = null;
				_003Cadapter_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctag_003E5__2 = null;
			_003Cbag_003E5__3 = null;
			_003Citem_003E5__4 = null;
			_003Cadapter_003E5__5 = null;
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
	private struct _003CRotateNonBagHolding_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlTouchController touch;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_03aa;
				}
				InteractionStateMachine interactionFsm = touch.GetInteractionFsm();
				InteractionPayload payLoad = interactionFsm.GetPayLoad();
				if (payLoad == null)
				{
					goto IL_0042;
				}
				DragTarget? lastTarget = payLoad.LastTarget;
				if (lastTarget == null || !lastTarget.Bag.HasValue)
				{
					goto IL_0042;
				}
				string text = Tag(payLoad.Visual.Source);
				int configId = payLoad.Visual.ConfigId;
				if (configId <= 0)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} configId 无效，取消旋转 uid={payLoad.Visual.SourceUid}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					EDangoBrawlRotate rotate = payLoad.LastTarget.Bag.Value.Rotate;
					EDangoBrawlRotate eDangoBrawlRotate = DangoBrawlUtil.NextRotate(rotate);
					PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(payLoad.LastTarget.Bag.Value.LeftTopPos, rotate, eDangoBrawlRotate, configId);
					DragTargetBag value = payLoad.LastTarget.Bag.Value;
					value.Rotate = eDangoBrawlRotate;
					value.LeftTopPos = rotatedLeftTopPos;
					payLoad.LastTarget.Bag = value;
					payLoad.Visual.Rotate = eDangoBrawlRotate;
					if (payLoad.Visual.DraggableItem?.MyItemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData)
					{
						dangoBrawlBackpackItemData.MyRotation = eDangoBrawlRotate;
					}
					payLoad.Visual.DraggableItem?.SetDraggableRotation(eDangoBrawlRotate);
					MoveVisualToPanelPos(payLoad.Visual, rotatedLeftTopPos);
					DangoBrawlBackpackData bagpackData = touch.Data.BagpackData;
					if (bagpackData != null && DangoBrawlPlaceUtil.EvaluateMode(bagpackData, payLoad.Visual, rotatedLeftTopPos, eDangoBrawlRotate) == EDangoBrawlPlaceMode.Direct)
					{
						DragTarget lastTarget2 = payLoad.LastTarget;
						InteractionPayload interactionPayload = interactionFsm.ExitBlocking();
						if (interactionPayload != null)
						{
							val = ExitHoldingWithCommit(touch, interactionPayload, lastTarget2, text).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotateNonBagHolding_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_03aa;
						}
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{text} ExitBlocking 失败 uid={payLoad.Visual.SourceUid}", default(ReadOnlySpan<(string, object)>));
						touch.GetHighlight().Update(payLoad.Visual, payLoad.LastTarget);
						result = false;
					}
					else
					{
						touch.GetHighlight().Update(payLoad.Visual, payLoad.LastTarget);
						result = false;
					}
				}
				goto end_IL_0007;
				IL_03aa:
				result = val.GetResult();
				goto end_IL_0007;
				IL_0042:
				Log instance = Log.Instance;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 5);
				defaultInterpolatedStringHandler.AppendLiteral("[Rotate.NonBag]#");
				defaultInterpolatedStringHandler.AppendFormatted(RotateSeq);
				defaultInterpolatedStringHandler.AppendLiteral(" 早返回: entry=");
				defaultInterpolatedStringHandler.AppendFormatted(payLoad != null);
				defaultInterpolatedStringHandler.AppendLiteral(" lastTarget=");
				defaultInterpolatedStringHandler.AppendFormatted(payLoad?.LastTarget != null);
				defaultInterpolatedStringHandler.AppendLiteral(" bagNull=");
				int value2;
				if (payLoad == null)
				{
					value2 = 1;
				}
				else
				{
					DragTarget? lastTarget3 = payLoad.LastTarget;
					value2 = ((lastTarget3 == null || !lastTarget3.Bag.HasValue) ? 1 : 0);
				}
				defaultInterpolatedStringHandler.AppendFormatted((byte)value2 != 0);
				defaultInterpolatedStringHandler.AppendLiteral(" uid=");
				defaultInterpolatedStringHandler.AppendFormatted(payLoad?.Visual?.SourceUid);
				instance.Warn((ELogModule)345, (ELogAuthor)107, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
				result = false;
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
	private struct _003CRotateWhileDragging_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlTouchController touch;

		public int uid;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_02f7;
				}
				IDragVisual draggingVisual = touch.DraggingVisual;
				if (draggingVisual != null)
				{
					if (draggingVisual.DraggableItem?.MyItemData is DangoBrawlBackpackItemData { MyTemplateType: EDangoBrawlTemplateType.Bag } dangoBrawlBackpackItemData)
					{
						EDangoBrawlRotate rotate = draggingVisual.Rotate;
						EDangoBrawlRotate eDangoBrawlRotate = DangoBrawlUtil.NextRotate(rotate);
						PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(dangoBrawlBackpackItemData.MyLeftTopPos, dangoBrawlBackpackItemData.MyRotation, rotate, dangoBrawlBackpackItemData.MyConfigId);
						PanelPos rotatedLeftTopPos2 = DangoBrawlUtil.GetRotatedLeftTopPos(rotatedLeftTopPos, rotate, eDangoBrawlRotate, dangoBrawlBackpackItemData.MyConfigId);
						List<RotatedItemSnapshot> list = new List<RotatedItemSnapshot>
						{
							new RotatedItemSnapshot
							{
								Item = dangoBrawlBackpackItemData,
								Pos = rotatedLeftTopPos,
								Rot = rotate,
								NewPos = rotatedLeftTopPos2,
								NewRotate = eDangoBrawlRotate
							}
						};
						DangoBrawlBackpackData bagpackData = touch.Data.BagpackData;
						if (bagpackData != null)
						{
							int num2 = (eDangoBrawlRotate - rotate + 4) % 4;
							DragPayloadFollower[] followers = draggingVisual.Followers;
							foreach (DragPayloadFollower dragPayloadFollower in followers)
							{
								int? num3 = dragPayloadFollower.View.MyItemData?.MyUid;
								if (num3.HasValue && num3.Value > 0)
								{
									DangoBrawlBackpackItemData dangoBrawlBackpackItemData2 = bagpackData.GetItem(num3.Value) ?? (dragPayloadFollower.View.MyItemData as DangoBrawlBackpackItemData);
									if (dangoBrawlBackpackItemData2 != null)
									{
										(PanelPos Pos, EDangoBrawlRotate Rotate) tuple = DangoBrawlUtil.RotateFollower(dangoBrawlBackpackItemData2, dangoBrawlBackpackItemData.MyLeftTopPos, dangoBrawlBackpackItemData.MyConfigId, dangoBrawlBackpackItemData.MyRotation, rotate);
										PanelPos item = tuple.Pos;
										EDangoBrawlRotate item2 = tuple.Rotate;
										PanelPos newPos = DangoBrawlUtil.RotateChildLeftTopAroundParent(item, dangoBrawlBackpackItemData2.MyConfigId, item2, rotatedLeftTopPos, dangoBrawlBackpackItemData.MyConfigId, rotate, eDangoBrawlRotate);
										EDangoBrawlRotate newRotate = (EDangoBrawlRotate)((int)(item2 + num2 + 4) % 4);
										list.Add(new RotatedItemSnapshot
										{
											Item = dangoBrawlBackpackItemData2,
											Pos = item,
											Rot = item2,
											NewPos = newPos,
											NewRotate = newRotate
										});
									}
								}
							}
						}
						ApplyRotationVisual(eDangoBrawlRotate, list, draggingVisual);
						UpdateFollowerOffsets(list, draggingVisual);
					}
					else
					{
						EDangoBrawlRotate draggableRotation = (draggingVisual.Rotate = DangoBrawlUtil.NextRotate(draggingVisual.Rotate));
						draggingVisual.DraggableItem?.SetDraggableRotation(draggableRotation);
					}
					touch.RotateDrag();
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRotateWhileDragging_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_02f7;
				}
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{Tag(EDragSourceKind.Bag)} DraggingVisual 为空 uid={uid}", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_02f7:
				result = val.GetResult();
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

	[StaticVariableRuleIgnore]
	private static int RotateSeq;

	public EDangoBrawlOptionType Type => EDangoBrawlOptionType.Rotate;

	private static DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	public bool CanExecute(in OperationContext ctx)
	{
		return ctx.TargetUid != -1;
	}

	public UniTask<bool> Execute(in OperationContext ctx)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Rotate(ctx.TargetUid);
	}

	private static string Tag(EDragSourceKind source)
	{
		return $"[Rotate.{source}]#{RotateSeq}";
	}

	[AsyncStateMachine(typeof(_003CRotate_003Ed__9))]
	private static UniTask<bool> Rotate(int uid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRotate_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uid = uid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRotate_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRotateWhileDragging_003Ed__10))]
	private static UniTask<bool> RotateWhileDragging(int uid, DangoBrawlTouchController touch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRotateWhileDragging_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uid = uid;
		obj.touch = touch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRotateWhileDragging_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRotateInBag_003Ed__11))]
	private static UniTask<bool> RotateInBag(int uid, DangoBrawlTouchController touch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRotateInBag_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uid = uid;
		obj.touch = touch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRotateInBag_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRotateBagHolding_003Ed__12))]
	private static UniTask<bool> RotateBagHolding(int uid, DangoBrawlTouchController touch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRotateBagHolding_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uid = uid;
		obj.touch = touch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRotateBagHolding_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRotateNonBagHolding_003Ed__13))]
	private static UniTask<bool> RotateNonBagHolding(DangoBrawlTouchController touch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRotateNonBagHolding_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.touch = touch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRotateNonBagHolding_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExitHoldingWithCommit_003Ed__14))]
	private static UniTask<bool> ExitHoldingWithCommit(DangoBrawlTouchController touch, InteractionPayload exitedEntry, DragTarget target, string tag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CExitHoldingWithCommit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.touch = touch;
		obj.exitedEntry = exitedEntry;
		obj.target = target;
		obj.tag = tag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitHoldingWithCommit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static RotatePlan BuildRotatePlan(DangoBrawlBackpackItemData primary, IDragVisual visual, EDangoBrawlRotate fromRotate)
	{
		EDangoBrawlRotate eDangoBrawlRotate = DangoBrawlUtil.NextRotate(fromRotate);
		PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(primary.MyLeftTopPos, fromRotate, eDangoBrawlRotate, primary.MyConfigId);
		List<RotatedItemSnapshot> list = new List<RotatedItemSnapshot>
		{
			new RotatedItemSnapshot
			{
				Item = primary,
				Pos = primary.MyLeftTopPos,
				Rot = fromRotate,
				NewPos = rotatedLeftTopPos,
				NewRotate = eDangoBrawlRotate
			}
		};
		if (primary.MyTemplateType == EDangoBrawlTemplateType.Bag)
		{
			DangoBrawlBackpackData dangoBrawlBackpackData = Touch?.Data.BagpackData;
			if (dangoBrawlBackpackData != null)
			{
				DragPayloadFollower[] followers = visual.Followers;
				foreach (DragPayloadFollower dragPayloadFollower in followers)
				{
					int? num = dragPayloadFollower.View.MyItemData?.MyUid;
					if (num.HasValue && num.Value > 0)
					{
						DangoBrawlBackpackItemData dangoBrawlBackpackItemData = dangoBrawlBackpackData.GetItem(num.Value) ?? (dragPayloadFollower.View.MyItemData as DangoBrawlBackpackItemData);
						if (dangoBrawlBackpackItemData != null)
						{
							var (newPos, newRotate) = DangoBrawlUtil.RotateFollower(dangoBrawlBackpackItemData, primary.MyLeftTopPos, primary.MyConfigId, fromRotate, eDangoBrawlRotate);
							list.Add(new RotatedItemSnapshot
							{
								Item = dangoBrawlBackpackItemData,
								Pos = dangoBrawlBackpackItemData.MyLeftTopPos,
								Rot = dangoBrawlBackpackItemData.MyRotation,
								NewPos = newPos,
								NewRotate = newRotate
							});
						}
					}
				}
			}
		}
		DragTarget target = new DragTarget
		{
			Kind = EDragTargetKind.Bag,
			Bag = new DragTargetBag
			{
				LeftTopPos = rotatedLeftTopPos,
				Rotate = eDangoBrawlRotate
			}
		};
		return new RotatePlan(eDangoBrawlRotate, rotatedLeftTopPos, list, target);
	}

	private static void ApplyRotationVisual(EDangoBrawlRotate toRotate, List<RotatedItemSnapshot> snapshots, IDragVisual visual)
	{
		visual.Rotate = toRotate;
		visual.DraggableItem?.SetDraggableRotation(toRotate);
		for (int i = 1; i < snapshots.Count; i++)
		{
			RotatedItemSnapshot rotatedItemSnapshot = snapshots[i];
			DragPayloadFollower[] followers = visual.Followers;
			foreach (DragPayloadFollower dragPayloadFollower in followers)
			{
				if (dragPayloadFollower.View.MyItemData?.MyUid == rotatedItemSnapshot.Item.MyUid)
				{
					dragPayloadFollower.View.SetDraggableRotation(rotatedItemSnapshot.NewRotate);
					break;
				}
			}
		}
	}

	private static void UpdateFollowerOffsets(List<RotatedItemSnapshot> snapshots, IDragVisual visual)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (snapshots.Count <= 1)
		{
			return;
		}
		RotatedItemSnapshot rotatedItemSnapshot = snapshots[0];
		int num = 136;
		for (int i = 1; i < snapshots.Count; i++)
		{
			RotatedItemSnapshot rotatedItemSnapshot2 = snapshots[i];
			DragPayloadFollower[] followers = visual.Followers;
			foreach (DragPayloadFollower dragPayloadFollower in followers)
			{
				if (dragPayloadFollower.View.MyItemData?.MyUid == rotatedItemSnapshot2.Item.MyUid)
				{
					dragPayloadFollower.OffsetToPrimary = new FVector2D((float)((rotatedItemSnapshot2.NewPos.ColIndex - rotatedItemSnapshot.NewPos.ColIndex) * num), (float)(-(rotatedItemSnapshot2.NewPos.RowIndex - rotatedItemSnapshot.NewPos.RowIndex) * num));
					break;
				}
			}
		}
	}

	private static void MoveVisualToPanelPos(IDragVisual visual, PanelPos pos)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (Touch?.GetBagDropZoneExtra())?.GetGridContainer();
		UUIItem val2 = visual.DraggableItem?.GetDraggableRootItem();
		if (val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{Tag(visual.Source)} 视觉对齐失败 uid={visual.SourceUid} container={((val == null) ? "null" : "ok")} root={((val2 == null) ? "null" : "ok")}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			int gridSize = 136;
			FVector2D val3 = DangoBrawlUtil.PanelPosToLguiTopLeft(val, gridSize, pos);
			float width = val2.GetWidth();
			float height = val2.GetHeight();
			FVector2D dragAnchorOffset = visual.DragAnchorOffset;
			visual.MoveTo(new FVector2D(val3.X + width * 0.5f + dragAnchorOffset.X, val3.Y - height * 0.5f - dragAnchorOffset.Y));
		}
	}

	private static void SyncDataToHoldingTarget(InteractionPayload entry, DangoBrawlBackpackData bag)
	{
		DragTargetBag? dragTargetBag = entry.LastTarget?.Bag;
		if (!dragTargetBag.HasValue || !(entry.Visual.DraggableItem?.MyItemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData))
		{
			return;
		}
		DragPayloadFollower[] followers;
		if (bag.GetItem(dangoBrawlBackpackItemData.MyUid) == null)
		{
			int num = dragTargetBag.Value.LeftTopPos.RowIndex - dangoBrawlBackpackItemData.MyLeftTopPos.RowIndex;
			int num2 = dragTargetBag.Value.LeftTopPos.ColIndex - dangoBrawlBackpackItemData.MyLeftTopPos.ColIndex;
			if (num == 0 && num2 == 0)
			{
				return;
			}
			dangoBrawlBackpackItemData.MyLeftTopPos = dragTargetBag.Value.LeftTopPos;
			followers = entry.Visual.Followers;
			for (int i = 0; i < followers.Length; i++)
			{
				if (followers[i].View.MyItemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData2)
				{
					dangoBrawlBackpackItemData2.MyLeftTopPos = new PanelPos(dangoBrawlBackpackItemData2.MyLeftTopPos.RowIndex + num, dangoBrawlBackpackItemData2.MyLeftTopPos.ColIndex + num2);
				}
			}
			return;
		}
		int num3 = dragTargetBag.Value.LeftTopPos.RowIndex - dangoBrawlBackpackItemData.MyLeftTopPos.RowIndex;
		int num4 = dragTargetBag.Value.LeftTopPos.ColIndex - dangoBrawlBackpackItemData.MyLeftTopPos.ColIndex;
		List<RotatedItemSnapshot> list = new List<RotatedItemSnapshot>
		{
			new RotatedItemSnapshot
			{
				Item = dangoBrawlBackpackItemData,
				Pos = dangoBrawlBackpackItemData.MyLeftTopPos,
				Rot = dangoBrawlBackpackItemData.MyRotation,
				NewPos = dragTargetBag.Value.LeftTopPos,
				NewRotate = dragTargetBag.Value.Rotate
			}
		};
		bag.RemoveItemData(dangoBrawlBackpackItemData.MyUid, emitEvent: false);
		dangoBrawlBackpackItemData.MyLeftTopPos = dragTargetBag.Value.LeftTopPos;
		dangoBrawlBackpackItemData.MyRotation = dragTargetBag.Value.Rotate;
		followers = entry.Visual.Followers;
		for (int i = 0; i < followers.Length; i++)
		{
			int? num5 = followers[i].View.MyItemData?.MyUid;
			if (num5.HasValue && num5.Value > 0)
			{
				DangoBrawlBackpackItemData item = bag.GetItem(num5.Value);
				if (item != null)
				{
					PanelPos panelPos = new PanelPos(item.MyLeftTopPos.RowIndex + num3, item.MyLeftTopPos.ColIndex + num4);
					list.Add(new RotatedItemSnapshot
					{
						Item = item,
						Pos = item.MyLeftTopPos,
						Rot = item.MyRotation,
						NewPos = panelPos,
						NewRotate = item.MyRotation
					});
					bag.RemoveItemData(num5.Value, emitEvent: false);
					item.MyLeftTopPos = panelPos;
				}
			}
		}
		entry.Adapter = WrapAdapterWithRollback(entry.Adapter, list);
	}

	private static IDragSourceAdapter WrapAdapterWithRollback(IDragSourceAdapter inner, List<RotatedItemSnapshot> snapshots)
	{
		return new RollbackOnCancelAdapter(inner, () =>
		{
			DangoBrawlRollbackController rollbackController = DangoBrawlModel.Instance.GetRollbackController();
			if (rollbackController != null)
			{
				OpSnapshotItem[] array = new OpSnapshotItem[snapshots.Count];
				for (int i = 0; i < snapshots.Count; i++)
				{
					array[i] = snapshots[i];
				}
				rollbackController.RestoreSnapshot(rollbackController.TakeSnapshot(array));
			}
		});
	}

	private static bool RollbackItemsToLastAnchor(DangoBrawlBackpackData bag, List<RotatedItemSnapshot> snapshots)
	{
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>();
		foreach (RotatedItemSnapshot snapshot in snapshots)
		{
			DangoBrawlBackpackItemData item = snapshot.Item;
			(PanelPos, EDangoBrawlRotate)? tuple = item.MyLastAnchor?.BagPos;
			if (!tuple.HasValue)
			{
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{Tag(EDragSourceKind.Bag)} Rollback uid={item.MyUid} 无 BagPos anchor", default(ReadOnlySpan<(string, object)>));
				foreach (DangoBrawlBackpackItemData item2 in list)
				{
					bag.RemoveItemData(item2.MyUid, emitEvent: false);
				}
				return false;
			}
			item.MyLeftTopPos = tuple.Value.Item1;
			item.MyRotation = tuple.Value.Item2;
			if (!bag.AddItemData(item, emitEvent: false))
			{
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"{Tag(EDragSourceKind.Bag)} Rollback uid={item.MyUid} AddItemData 失败 at [{tuple.Value.Item1.RowIndex},{tuple.Value.Item1.ColIndex}]", default(ReadOnlySpan<(string, object)>));
				foreach (DangoBrawlBackpackItemData item3 in list)
				{
					bag.RemoveItemData(item3.MyUid, emitEvent: false);
				}
				return false;
			}
			list.Add(item);
		}
		return true;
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
