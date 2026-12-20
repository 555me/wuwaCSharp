using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView;

public class RoleVisionTabView : UiTabViewBase
{
	private enum EComponent
	{
		MainVisionItem,
		SubVisionItem1,
		SubVisionItem2,
		SubVisionItem3,
		SubVisionItem4,
		VisionInfoPanel,
		CalabashBtn,
		DragPanel,
		CurrentCostText,
		VisionGroupButton,
		VisionGroupRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoCeaseAnimationAndResetView_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0124;
					}
					roleVisionTabView.CeaseAnimationState = true;
					roleVisionTabView.SetIndexVisionMoveState(roleVisionTabView.CurrentAnimationSourceIndex, state: false);
					roleVisionTabView.SetIndexVisionMoveState(roleVisionTabView.CurrentAnimationTargetIndex, state: false);
					val2 = roleVisionTabView.PlayCeaseAnimation(roleVisionTabView.CurrentAnimationSourceIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoCeaseAnimationAndResetView_003Ed__58>(ref val, ref this);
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
				if (!roleVisionTabView.WaitToDestroy && !roleVisionTabView.IsDestroyOrDestroying)
				{
					roleVisionTabView.SetIndexVisionAnimateState(roleVisionTabView.CurrentAnimationSourceIndex, state: false);
					roleVisionTabView.SetIndexVisionAnimateState(roleVisionTabView.CurrentAnimationTargetIndex, state: false);
					val2 = roleVisionTabView.ResetVisionPosition(playBackToStartPositionAnimation: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoCeaseAnimationAndResetView_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				goto end_IL_000e;
				IL_0124:
				val.GetResult();
				if (!roleVisionTabView.WaitToDestroy && !roleVisionTabView.IsDestroyOrDestroying)
				{
					roleVisionTabView.RefreshPhantom();
					roleVisionTabView.CeaseAnimationState = false;
					UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: false);
					roleVisionTabView.CurrentDragIndex = 999;
				}
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoFailCeaseAnimation_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleVisionTabView.CurrentAnimationTargetIndex = index;
					roleVisionTabView.CeaseAnimationState = true;
					roleVisionTabView.SetIndexVisionMoveState(roleVisionTabView.CurrentAnimationSourceIndex, state: false);
					roleVisionTabView.SetIndexVisionMoveState(roleVisionTabView.CurrentAnimationTargetIndex, state: false);
					UniTask val = roleVisionTabView.PlayCeaseAnimation(index);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoFailCeaseAnimation_003Ed__59>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (roleVisionTabView.WaitToDestroy || roleVisionTabView.IsDestroyOrDestroying)
				{
					roleVisionTabView.FailAnimationPromise?.SetResult(true);
				}
				else
				{
					roleVisionTabView.SetIndexVisionAnimateState(roleVisionTabView.CurrentAnimationSourceIndex, state: false);
					roleVisionTabView.SetIndexVisionAnimateState(roleVisionTabView.CurrentAnimationTargetIndex, state: false);
					UniTaskExtensions.Forget(roleVisionTabView.ResetVisionPosition(playBackToStartPositionAnimation: false));
					roleVisionTabView.CeaseAnimationState = false;
					roleVisionTabView.FailAnimationPromise.SetResult(true);
					roleVisionTabView.CurrentDragIndex = 999;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitVisionHeadItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				List<RoleVisionCommonItem>.Enumerator enumerator;
				if (num != 0)
				{
					RoleDataBase roleData = roleVisionTabView.RoleViewAgent?.GetCurSelectRoleData();
					for (int i = 0; i <= 4; i++)
					{
						roleVisionTabView.RoleVisionItem.Add(new RoleVisionDragHeadItem(roleVisionTabView.GetItem(i), (EPhantomItemIndex)i, roleData, needRedDot: true, needShowOccupyDetail: true, roleVisionTabView.RoleViewAgent.Source));
					}
					List<UniTask> list = new List<UniTask>();
					enumerator = roleVisionTabView.RoleVisionItem.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoleVisionCommonItem current = enumerator.Current;
							list.Add(current.Init());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitVisionHeadItem_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				enumerator = roleVisionTabView.RoleVisionItem.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RoleVisionCommonItem current2 = enumerator.Current;
						VisionCommonDragItem visionCommonDragItem = new VisionCommonDragItem(current2.GetRootItem(), current2.GetDragComponent(), roleVisionTabView.GetItem(7), (EPhantomItemIndex)current2.GetCurrentIndex());
						roleVisionTabView.VisionDragItem.Add(visionCommonDragItem);
						visionCommonDragItem.SetOnDragAnimationStartFunction(current2.OnDragItemDragBegin);
						visionCommonDragItem.SetOnDragAnimationEndFunction(current2.OnDragItemDragEnd);
						visionCommonDragItem.SetOnOverlayCallBack(current2.OnOverlay);
						visionCommonDragItem.SetOnUnOverlayCallBack(current2.OnUnOverlay);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<VisionCommonDragItem>.Enumerator enumerator2 = roleVisionTabView.VisionDragItem.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						VisionCommonDragItem current3 = enumerator2.Current;
						current3.SetOnClickCallBack(roleVisionTabView.OnClickVision);
						current3.SetOnClickFailCallBack(roleVisionTabView.OnClickFailVision);
						current3.SetDragCheckItem(roleVisionTabView.VisionDragItem);
						current3.SetDragSuccessCallBack(roleVisionTabView.OnDragEndCallBack);
						current3.SetPointerDownCallBack(roleVisionTabView.OnPointerDownCallBack);
						current3.SetPointerUpCallBack(roleVisionTabView.OnPointerUpCallBack);
						current3.SetOnBeginDragCall(roleVisionTabView.OnBeginDrag);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				}
				roleVisionTabView.RoleViewAgent = roleVisionTabView.ExtraParams as RoleViewAgent;
				UniTask val2;
				if (roleVisionTabView.RoleViewAgent != null)
				{
					roleVisionTabView.RoleVisionInfoPanel = new RoleVisionInfoPanel(roleVisionTabView.GetItem(5));
					val2 = roleVisionTabView.RoleVisionInfoPanel.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleVisionTabView")));
				goto end_IL_000e;
				IL_012e:
				val.GetResult();
				goto end_IL_000e;
				IL_00d2:
				val.GetResult();
				val2 = roleVisionTabView.InitVisionHeadItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_012e;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenCalabashView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int curSelectRoleId = roleVisionTabView.RoleViewAgent.GetCurSelectRoleId();
					UniTask val = PhantomBattleController.Instance.OpenPhantomBattleFetterView(0, curSelectRoleId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenCalabashView_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roleVisionTabView.HideRole(isHide: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCeaseAnimation_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		public int index;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				roleVisionTabView.VisionDragItem[index].SetToTargetParentAndSetStretch(roleVisionTabView.RoleVisionItem[roleVisionTabView.CurrentAnimationTargetIndex].GetRootItem());
				roleVisionTabView.VisionDragItem[roleVisionTabView.CurrentAnimationTargetIndex].SetToTargetParentAndSetStretch(roleVisionTabView.RoleVisionItem[index].GetRootItem());
				roleVisionTabView.VisionDragItem[index].DoCeaseSequence();
				if (roleVisionTabView.CurrentAnimationTargetIndex != index && roleVisionTabView.VisionDragItem[roleVisionTabView.CurrentAnimationTargetIndex].GetCurrentData() != null)
				{
					roleVisionTabView.VisionDragItem[roleVisionTabView.CurrentAnimationTargetIndex].DoCeaseSequence();
				}
				CustomPromise<bool> ceaseAnimationPromise = roleVisionTabView.VisionDragItem[index].GetCeaseAnimationPromise();
				if (ceaseAnimationPromise != null)
				{
					val = ceaseAnimationPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayCeaseAnimation_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_012d;
				}
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetVisionPosition_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionTabView _003C_003E4__this;

		public bool playBackToStartPositionAnimation;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionTabView roleVisionTabView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					bool flag = roleVisionTabView.RoleViewAgent.GetCurSelectRoleData().IsTrialRole();
					if (!playBackToStartPositionAnimation || flag || roleVisionTabView.CurrentDragIndex == 999)
					{
						goto IL_013b;
					}
					UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: true);
					roleVisionTabView.IsFailAnimation = true;
					roleVisionTabView.CurrentRunningTime = 0f;
					roleVisionTabView.FailAnimationPromise = new CustomPromise<bool>();
					Vector2D animationTargetPos = roleVisionTabView.VisionDragItem[roleVisionTabView.CurrentDragIndex].GetAnimationTargetPos();
					roleVisionTabView.VisionDragItem[roleVisionTabView.CurrentDragIndex].SetDragComponentToTargetPositionParam(animationTargetPos);
					roleVisionTabView.SetIndexVisionMoveState(roleVisionTabView.CurrentDragIndex, state: true);
					val = roleVisionTabView.FailAnimationPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetVisionPosition_003Ed__61>(ref val, ref this);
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
				if (!roleVisionTabView.WaitToDestroy && !roleVisionTabView.IsDestroyOrDestroying)
				{
					UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: false);
					goto IL_013b;
				}
				goto end_IL_000e;
				IL_013b:
				roleVisionTabView.GetItem(7).SetRaycastTarget(false);
				List<VisionCommonDragItem>.Enumerator enumerator = roleVisionTabView.VisionDragItem.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.ResetPosition();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<RoleVisionCommonItem>.Enumerator enumerator2 = roleVisionTabView.RoleVisionItem.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						enumerator2.Current.ResetPosition();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				roleVisionTabView.CurrentAnimationSourceIndex = -1;
				roleVisionTabView.CurrentAnimationTargetIndex = -1;
				end_IL_000e:;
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

	private const int INVALIDINDEX = 999;

	private CustomPromise<bool>? FailAnimationPromise;

	private bool IsAnimationOn;

	private bool IsFailAnimation;

	private bool CeaseAnimationState;

	private int CurrentAnimationSourceIndex = -1;

	private int CurrentAnimationTargetIndex = -1;

	private int AnimationTime;

	private float CurrentRunningTime;

	private int CurrentDragIndex = 999;

	private RoleVisionInfoPanel? RoleVisionInfoPanel;

	private RoleViewAgent? RoleViewAgent;

	private readonly List<RoleVisionCommonItem> RoleVisionItem = new List<RoleVisionCommonItem>();

	private readonly List<VisionCommonDragItem> VisionDragItem = new List<VisionCommonDragItem>();

	private int CurrentSelectIndex;

	private bool IfHiddenRole;

	private bool HasUpdateRole;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnShowCalabash)),
			(9, new Action(OnVisionGroupButton))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnChangeRole);
		EventSystem.Instance.Add<int, int, bool>(EEventName.PhantomEquipWithSourceAndTargetPos, OnEquipEquipment);
		EventSystem.Instance.Add<int>(EEventName.PhantomPersonalSkillActive, OnPhantomPersonalSkillActive);
		EventSystem.Instance.Add(EEventName.PhantomEquipError, (Action)OnEquipError);
		EventSystem.Instance.Add(EEventName.ResetRoleFlag, (Action)ResetRoleFlag);
		EventSystem.Instance.Add(EEventName.HideVisionTabRole, (Action)HideVisionTabRole);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, OnChangeRole);
		EventSystem.Instance.Remove<int, int, bool>(EEventName.PhantomEquipWithSourceAndTargetPos, OnEquipEquipment);
		EventSystem.Instance.Remove<int>(EEventName.PhantomPersonalSkillActive, OnPhantomPersonalSkillActive);
		EventSystem.Instance.Remove(EEventName.PhantomEquipError, (Action)OnEquipError);
		EventSystem.Instance.Remove(EEventName.ResetRoleFlag, (Action)ResetRoleFlag);
		EventSystem.Instance.Remove(EEventName.HideVisionTabRole, (Action)HideVisionTabRole);
	}

	private void HideVisionTabRole()
	{
		HideRole(isHide: true);
	}

	private void ResetRoleFlag()
	{
		HasUpdateRole = false;
	}

	private void OnShowCalabash()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenCalabashView());
	}

	private void OnVisionGroupButton()
	{
		OnClickVisionGroupButton();
	}

	[AsyncStateMachine(typeof(_003COpenCalabashView_003Ed__24))]
	private UniTask OpenCalabashView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenCalabashView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenCalabashView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickVisionGroupButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		HideRole(isHide: true);
		UiManager.Instance.OpenView(EUiViewName.VisionAssembleView, curSelectRoleId);
	}

	protected override void OnStart()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(true);
		GetItem(7).SetRaycastTarget(false);
		RoleVisionInfoPanel.SetActive(visibility: true);
		RoleVisionInfoPanel.SetConfirmButtonCall(() =>
		{
			OnClickVision(CurrentSelectIndex);
		});
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
		AnimationTime = PhantomBattleConfig.Instance.GetVisionDragCurveTime();
		EventSystem.Instance.Emit(EEventName.OnVisionRefineSubNeedAck);
	}

	[AsyncStateMachine(typeof(_003CInitVisionHeadItem_003Ed__28))]
	private UniTask InitVisionHeadItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitVisionHeadItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitVisionHeadItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void PlayMontageStart(bool reLoop = false)
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Chip, reLoop);
	}

	protected override void OnBeforeShow()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel.Instance.ClearCurrentDragIndex();
		ShowRoleModel();
		if (HasUpdateRole)
		{
			PlayMontageStart(reLoop: true);
			HasUpdateRole = false;
		}
		else if (IfHiddenRole)
		{
			PlayMontageStart(reLoop: true);
			IfHiddenRole = false;
		}
		else
		{
			PlayMontageStart();
		}
		CurrentSelectIndex = 0;
		RefreshView();
		ResetClickState();
		RefreshPhantomClickState();
		CurrentDragIndex = 999;
		UniTaskExtensions.Forget(ResetVisionPosition());
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		RefreshGroupRedDot();
		RefreshGroupButtonShowState();
		EventSystem.Instance.Emit(EEventName.RefreshVisionEquipRedPoint, curSelectRoleId);
	}

	private void RefreshGroupRedDot()
	{
		bool visionGroupFirstOpenState = VisionEquipGroupModel.Instance.GetVisionGroupFirstOpenState();
		GetItem(10).SetUIActive(visionGroupFirstOpenState);
	}

	protected void OnChangeRole(int roleId)
	{
		RefreshView();
		HasUpdateRole = true;
		PlayMontageStart(reLoop: true);
		EventSystem.Instance.Emit(EEventName.RefreshVisionEquipRedPoint, roleId);
	}

	private void RefreshView()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		RefreshPhantom();
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		bool flag = curSelectRoleData.IsTrialRole();
		PhantomBattleController.Instance.ChangeRoleEvent(curSelectRoleData.GetDataId());
		RoleVisionInfoPanel.RefreshView(RoleViewAgent);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(!flag);
		RefreshCost();
	}

	private void RefreshCost()
	{
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		int num = 0;
		int num2 = 0;
		if (curSelectRoleData != null && curSelectRoleData.IsTrialRole())
		{
			num = PhantomBattleModel.Instance.GetRoleCurrentPhantomCost(curSelectRoleData.GetDataId());
			num2 = PhantomBattleConfig.Instance.GetVisionReachableCostMax();
		}
		else
		{
			num = PhantomBattleModel.Instance.GetRoleCurrentPhantomCost(curSelectRoleData.GetRoleId());
			num2 = GetCostMax();
		}
		GetText(8).SetText(StringUtils.Format("{0}/{1}", new string[2]
		{
			num.ToString(),
			num2.ToString()
		}), true);
		int roleId = curSelectRoleData.GetRoleId();
		EventSystem.Instance.Emit(EEventName.RefreshVisionEquipRedPoint, roleId);
	}

	private int GetCostMax()
	{
		return PhantomBattleModel.Instance.GetMaxCost();
	}

	private void OnPhantomPersonalSkillActive(int uniqueId)
	{
		RefreshPhantom();
	}

	protected void RefreshPhantom()
	{
		RoleDataBase roleDataBase = RoleViewAgent?.GetCurSelectRoleData();
		List<PhantomDataBase> currentViewShowPhantomList = PhantomBattleModel.Instance.GetCurrentViewShowPhantomList(roleDataBase);
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomDataBase data = ((currentViewShowPhantomList.Count > i) ? currentViewShowPhantomList[i] : null);
			RoleVisionItem[i].UpdateItem(data, roleDataBase);
			VisionDragItem[i].Refresh(data, roleDataBase.IsTrialRole());
		}
		RefreshCost();
	}

	protected void OnEquipError()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ResetVisionPosition());
	}

	protected override void OnBeforeHide()
	{
		CancelPendingDragAndAnimation();
		UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: false);
		UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: false);
	}

	private void CancelPendingDragAndAnimation()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		FailAnimationPromise?.SetResult(true);
		IsAnimationOn = false;
		IsFailAnimation = false;
		CeaseAnimationState = false;
		foreach (VisionCommonDragItem item in VisionDragItem)
		{
			item.CancelDrag();
		}
		PhantomBattleModel.Instance.ClearCurrentDragIndex();
		CurrentDragIndex = 999;
		UniTaskExtensions.Forget(ResetVisionPosition(playBackToStartPositionAnimation: false));
	}

	protected void OnClickFailVision(int index)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (IfCanClick())
		{
			UniTaskExtensions.Forget(ResetVisionPosition());
		}
	}

	protected void OnClickVision(int index)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (IfCanClick())
		{
			UniTaskExtensions.Forget(ResetVisionPosition());
			RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
			if (curSelectRoleData.IsTrialRole())
			{
				ScrollingTipsController.Instance.ShowTipsById("RolePhantomTrialTips");
				return;
			}
			CurrentSelectIndex = index;
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = index;
			int? num = PhantomBattleController.Instance.GetEquipByIndex(curSelectRoleData.GetRoleId(), index);
			PhantomBattleModel.Instance.CurrentSelectUniqueId = num.Value;
			HideRole(isHide: true);
			RefreshPhantomClickState();
			UniTaskExtensions.Forget(ResetVisionPosition());
			AudioSystem.Instance.PostEvent("ui_vision_item_click");
			PhantomUtil.OpenVisionEquipmentView(curSelectRoleData.GetRoleId(), -1, RoleViewAgent.Source);
			UiViewSequence.PlaySequencePurely("HideView");
		}
	}

	private void RefreshGroupButtonShowState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleViewAgent.GetCurSelectRoleData().IsTrialRole();
		bool flag2 = FunctionModel.Instance.IsOpen(10075);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(flag2 && !flag);
	}

	private void ResetClickState()
	{
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			RoleVisionItem[i].SetToggleState((EToggleState)2);
		}
	}

	private void RefreshPhantomClickState()
	{
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			RoleVisionItem[i].SetToggleState((EToggleState)0);
		}
	}

	protected void OnPointerDownCallBack(int index)
	{
		if (IfCanClick())
		{
			GetItem(7).SetRaycastTarget(true);
			int count = VisionDragItem.Count;
			for (int i = 0; i < count; i++)
			{
				VisionDragItem[i].StartClickCheckTimer();
			}
			CurrentDragIndex = 999;
		}
	}

	protected void OnPointerUpCallBack(int index)
	{
		GetItem(7).SetRaycastTarget(false);
	}

	protected void OnBeginDrag(int index)
	{
		CurrentDragIndex = index;
		if (RoleViewAgent.GetCurSelectRoleData().IsTrialRole())
		{
			return;
		}
		foreach (VisionCommonDragItem item in VisionDragItem)
		{
			item.StartDragState();
		}
		int count = VisionDragItem.Count;
		for (int i = 0; i < count; i++)
		{
			if (PhantomBattleModel.Instance.CheckIfCurrentDragIndex(VisionDragItem[i].GetCurrentIndex()))
			{
				VisionDragItem[i].SetDragItemHierarchyMax();
			}
		}
		VisionDragItem[index].SetItemToPointerPosition();
		AudioSystem.Instance.PostEvent("ui_vision_item_drag");
	}

	protected void OnDragEndCallBack(VisionCommonDragItem self, List<VisionCommonDragItem> targets, bool _)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (targets.Count >= 1)
		{
			int currentIndex = self.GetCurrentIndex();
			int overlapIndex = VisionCommonDragItem.GetOverlapIndex(self, targets);
			RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
			List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(curSelectRoleData.GetRoleId()).GetIncrIdList();
			SetIndexVisionMoveState(currentIndex, state: true);
			SetIndexVisionMoveState(overlapIndex, state: true);
			SetIndexVisionAnimateState(currentIndex, state: true);
			SetIndexVisionAnimateState(overlapIndex, state: true);
			PhantomBattleController.Instance.SendPhantomPutOnRequest(incrIdList[currentIndex], curSelectRoleData.GetRoleId(), overlapIndex, currentIndex, fromDrag: true);
		}
		else
		{
			UniTaskExtensions.Forget(ResetVisionPosition());
			AudioSystem.Instance.PostEvent("ui_vision_item_drop");
		}
	}

	private void OnEquipEquipment(int selfIndex, int targetIndex, bool fromDrag)
	{
		if (!fromDrag)
		{
			RefreshPhantom();
			return;
		}
		UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: true);
		IsAnimationOn = false;
		CurrentRunningTime = 0f;
		Vector2D animationTargetPos = VisionDragItem[targetIndex].GetAnimationTargetPos();
		VisionDragItem[selfIndex].SetDragComponentToTargetPositionParam(animationTargetPos);
		Vector2D animationTargetPos2 = VisionDragItem[selfIndex].GetAnimationTargetPos();
		VisionDragItem[targetIndex].SetDragComponentToTargetPositionParam(animationTargetPos2);
		CurrentAnimationSourceIndex = selfIndex;
		CurrentAnimationTargetIndex = targetIndex;
		SetIndexVisionMoveState(CurrentAnimationSourceIndex, state: true);
		SetIndexVisionMoveState(CurrentAnimationTargetIndex, state: true);
		SetIndexVisionAnimateState(CurrentAnimationSourceIndex, state: true);
		SetIndexVisionAnimateState(CurrentAnimationTargetIndex, state: true);
		IsAnimationOn = true;
		AudioSystem.Instance.PostEvent("ui_vision_equip_on");
	}

	private void SetIndexVisionMoveState(int index, bool state)
	{
		if (index >= 0)
		{
			VisionDragItem[index].SetMovingState(state);
		}
	}

	private void SetIndexVisionAnimateState(int index, bool state)
	{
		if (index >= 0)
		{
			RoleVisionItem[index].SetAnimationState(state);
		}
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		CheckPlayMoveFailAnimation(deltaTime);
		CheckPlayMoveSuccessAnimation(deltaTime);
	}

	private void CheckPlayMoveSuccessAnimation(float deltaTime)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (IsAnimationOn)
		{
			CurrentRunningTime += deltaTime;
			float num = CurrentRunningTime / (float)AnimationTime;
			if (num >= 1f)
			{
				num = 1f;
			}
			VisionDragItem[CurrentAnimationSourceIndex].TickDoCeaseAnimation(num);
			VisionDragItem[CurrentAnimationTargetIndex].TickDoCeaseAnimation(num);
			if (num >= 1f)
			{
				UniTaskExtensions.Forget(DoCeaseAnimationAndResetView());
				IsAnimationOn = false;
			}
		}
	}

	private void CheckPlayMoveFailAnimation(float deltaTime)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (IsFailAnimation)
		{
			CurrentRunningTime += deltaTime;
			float num = CurrentRunningTime / (float)AnimationTime;
			if (num >= 1f)
			{
				num = 1f;
			}
			VisionDragItem[CurrentDragIndex].TickDoCeaseAnimation(num);
			if (num >= 1f)
			{
				UniTaskExtensions.Forget(DoFailCeaseAnimation(CurrentDragIndex));
				IsFailAnimation = false;
			}
		}
	}

	private bool IfCanClick()
	{
		if (IsAnimationOn || IsFailAnimation || CeaseAnimationState)
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CDoCeaseAnimationAndResetView_003Ed__58))]
	private UniTask DoCeaseAnimationAndResetView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoCeaseAnimationAndResetView_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoCeaseAnimationAndResetView_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoFailCeaseAnimation_003Ed__59))]
	private UniTask DoFailCeaseAnimation(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDoFailCeaseAnimation_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoFailCeaseAnimation_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCeaseAnimation_003Ed__60))]
	private UniTask PlayCeaseAnimation(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCeaseAnimation_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCeaseAnimation_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetVisionPosition_003Ed__61))]
	private UniTask ResetVisionPosition(bool playBackToStartPositionAnimation = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetVisionPosition_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playBackToStartPositionAnimation = playBackToStartPositionAnimation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetVisionPosition_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideRole(bool isHide)
	{
		if (isHide)
		{
			UiSceneManager.Instance.HideRoleSystemRoleActor();
			IfHiddenRole = true;
		}
	}

	private void ShowRoleModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelBase model = roleSystemRoleActor.Model;
			UiModelUtil.Instance.StopFade(model);
			UiModelUtil.Instance.SetDitherEffect(model, 1f);
			UiModelUtil.Instance.SetVisible(model, visible: true);
		}
	}

	private UUIItem[]? GetRoleVisionGuideItem(int index)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!IfCanClick())
		{
			return null;
		}
		if (index >= 0)
		{
			RoleVisionCommonItem roleVisionCommonItem = RoleVisionItem[index];
			object obj;
			if (roleVisionCommonItem == null)
			{
				obj = null;
			}
			else
			{
				UUIDraggableComponent? dragComponent = roleVisionCommonItem.GetDragComponent();
				obj = ((dragComponent != null) ? ((ULGUIBehaviour)dragComponent).RootUIComp.Get() : null);
			}
			UUIItem val = (UUIItem)obj;
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 1)
		{
			if (configParams[0] == "Equipped")
			{
				RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
				List<PhantomDataBase> currentViewShowPhantomList = PhantomBattleModel.Instance.GetCurrentViewShowPhantomList(curSelectRoleData);
				int index = -1;
				for (int i = 0; i < currentViewShowPhantomList.Count; i++)
				{
					if (currentViewShowPhantomList[i] != null)
					{
						index = i;
						break;
					}
				}
				return GetRoleVisionGuideItem(index);
			}
			if (configParams[0] == "First")
			{
				return GetRoleVisionGuideItem(0);
			}
			UUIItem val = RoleVisionInfoPanel?.GetTxtItemByIndex(int.Parse(configParams[0]));
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}

	protected override void OnBeforeDestroy()
	{
		IsAnimationOn = false;
	}
}
