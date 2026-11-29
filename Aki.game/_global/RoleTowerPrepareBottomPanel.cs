using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Common.Proxy;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerPrepareBottomPanel : UiPanelBase, IStaticVariableResetter
{
	private static class EChildType
	{
		public const int UiItemRoleAvatar1 = 0;

		public const int UiItemRoleAvatar2 = 1;

		public const int UiItemRoleAvatar3 = 2;

		public const int TxtBuffTitle = 3;

		public const int UiItemBuffItem = 4;

		public const int TxtNum = 5;

		public const int BtnConfirmStar = 6;

		public const int PnlCannotStartActivate = 7;

		public const int PnlCannotStartLock = 8;

		public const int BtnMultiModule = 9;

		public const int BtnConfirmText = 10;

		public const int BtnConfirmCostPnl = 11;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public ERoleTowerSlotType slot;

		internal void _003CCreateAvatar_003Eb__0()
		{
			RoleTowerModel.Instance.OpenFormationView(slot);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAdvancePrepareAndClose_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareBottomPanel _003C_003E4__this;

		public bool isCheckPoint;

		private bool _003Cok_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareBottomPanel roleTowerPrepareBottomPanel = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					roleTowerPrepareBottomPanel.IsStartingChallenge = true;
					UUIInteractionGroup? startBtnInteraction = roleTowerPrepareBottomPanel.StartBtnInteraction;
					if (startBtnInteraction != null)
					{
						startBtnInteraction.SetInteractable(false);
					}
					_003Cok_003E5__2 = false;
				}
				try
				{
					Awaiter<bool> val;
					bool result;
					if (num != 0)
					{
						if (num != 1)
						{
							if (isCheckPoint)
							{
								val = RoleTowerModel.Instance.RetryStageFromCheckPoint().GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAdvancePrepareAndClose_003Ed__40>(ref val, ref this);
									return;
								}
								goto IL_00a1;
							}
							val = RoleTowerController.Instance.StepAdvancePrepare().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAdvancePrepareAndClose_003Ed__40>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						result = val.GetResult();
						goto IL_010f;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
					IL_00a1:
					result = val.GetResult();
					goto IL_010f;
					IL_010f:
					_003Cok_003E5__2 = result;
					if (_003Cok_003E5__2 && !roleTowerPrepareBottomPanel.IsDestroyOrDestroying)
					{
						UiManager.Instance.CloseView(EUiViewName.RoleTowerPrepareView);
					}
				}
				finally
				{
					if (num < 0)
					{
						roleTowerPrepareBottomPanel.IsStartingChallenge = false;
						if (!_003Cok_003E5__2 && !roleTowerPrepareBottomPanel.IsDestroyOrDestroying)
						{
							roleTowerPrepareBottomPanel.RefreshStartBtn(roleTowerPrepareBottomPanel.CurStageId, roleTowerPrepareBottomPanel.GetChallengeFatigueCost());
						}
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
	private struct _003CCreateAvatar_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RoleTowerRoleAvatarItem> _003C_003Et__builder;

		public ERoleTowerSlotType slot;

		public RoleTowerPrepareBottomPanel _003C_003E4__this;

		public int childIdx;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		private RoleTowerRoleAvatarItem _003Cavatar_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareBottomPanel roleTowerPrepareBottomPanel = _003C_003E4__this;
			RoleTowerRoleAvatarItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass21_0();
				_003C_003E8__1.slot = slot;
				UUIItem? item = roleTowerPrepareBottomPanel.GetItem(childIdx);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					_003Cavatar_003E5__2 = new RoleTowerRoleAvatarItem();
					roleTowerPrepareBottomPanel.AddChild(_003Cavatar_003E5__2);
					UniTask val3 = _003Cavatar_003E5__2.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAvatar_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				result = null;
				goto end_IL_000e;
				IL_00cd:
				val.GetResult();
				_003Cavatar_003E5__2.SetClickCallback(() =>
				{
					RoleTowerModel.Instance.OpenFormationView(_003C_003E8__1.slot);
				});
				result = _003Cavatar_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cavatar_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cavatar_003E5__2 = null;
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
	private struct _003CCreateCannotStartLockPanel_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareBottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			RoleTowerPrepareBottomPanel roleTowerPrepareBottomPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				UUIItem? item = roleTowerPrepareBottomPanel.GetItem(8);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					roleTowerPrepareBottomPanel.CannotStartLockPanel = new FunctionalPanelConditionLock();
					roleTowerPrepareBottomPanel.AddChild(roleTowerPrepareBottomPanel.CannotStartLockPanel);
					UniTask val3 = roleTowerPrepareBottomPanel.CannotStartLockPanel.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCannotStartLockPanel_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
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
	private struct _003CCreateTokenItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareBottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			RoleTowerPrepareBottomPanel roleTowerPrepareBottomPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				UUIItem? item = roleTowerPrepareBottomPanel.GetItem(4);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					roleTowerPrepareBottomPanel.TokenItem = new RoleTowerPrepareTokenItem();
					roleTowerPrepareBottomPanel.AddChild(roleTowerPrepareBottomPanel.TokenItem);
					UniTask val3 = roleTowerPrepareBottomPanel.TokenItem.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTokenItem_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
				roleTowerPrepareBottomPanel.TokenItem.SetClickCallback(roleTowerPrepareBottomPanel.OnClickToken);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareBottomPanel _003C_003E4__this;

		private Awaiter<RoleTowerRoleAvatarItem?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareBottomPanel roleTowerPrepareBottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<RoleTowerRoleAvatarItem> val2;
				Awaiter val;
				UniTask val3;
				RoleTowerRoleAvatarItem result;
				switch (num)
				{
				default:
					val2 = roleTowerPrepareBottomPanel.CreateAvatar(0, ERoleTowerSlotType.Main).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleTowerRoleAvatarItem>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_0085;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015d;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c7;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c7:
					val.GetResult();
					val3 = roleTowerPrepareBottomPanel.CreateCannotStartLockPanel();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_0085:
					result = val2.GetResult();
					roleTowerPrepareBottomPanel.MainAvatar = result;
					val2 = roleTowerPrepareBottomPanel.CreateAvatar(1, ERoleTowerSlotType.Assist1).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleTowerRoleAvatarItem>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_00f1;
					IL_015d:
					result = val2.GetResult();
					roleTowerPrepareBottomPanel.Assist2Avatar = result;
					val3 = roleTowerPrepareBottomPanel.CreateTokenItem();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01c7;
					IL_00f1:
					result = val2.GetResult();
					roleTowerPrepareBottomPanel.Assist1Avatar = result;
					val2 = roleTowerPrepareBottomPanel.CreateAvatar(2, ERoleTowerSlotType.Assist2).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleTowerRoleAvatarItem>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_015d;
				}
				val.GetResult();
				UUIButtonComponent? button = roleTowerPrepareBottomPanel.GetButton(6);
				object obj;
				if (button == null)
				{
					obj = null;
				}
				else
				{
					UUIItem val4 = ((ULGUIBehaviour)button).RootUIComp.Get();
					obj = ((val4 != null) ? ((UActorComponent)val4).GetOwner() : null);
				}
				AActor val5 = (AActor)obj;
				UActorComponent obj2 = ((val5 != null) ? val5.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass())) : null);
				roleTowerPrepareBottomPanel.StartBtnInteraction = (UUIInteractionGroup?)(object)((obj2 is UUIInteractionGroup) ? obj2 : null);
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

	private static bool _tokenConfirmSkippedThisLogin;

	private int CurStageId;

	private bool CurInPrepare;

	private bool CurIsCheckPoint;

	private bool IsStartingChallenge;

	private RoleTowerRoleAvatarItem? MainAvatar;

	private RoleTowerRoleAvatarItem? Assist1Avatar;

	private RoleTowerRoleAvatarItem? Assist2Avatar;

	private RoleTowerPrepareTokenItem? TokenItem;

	private UUIInteractionGroup? StartBtnInteraction;

	private FunctionalPanelConditionLock? CannotStartLockPanel;

	static RoleTowerPrepareBottomPanel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_tokenConfirmSkippedThisLogin = false;
	}

	public static void ResetStaticDefaultValue()
	{
		_tokenConfirmSkippedThisLogin = false;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickStart)),
			(9, new Action(OnClickMultiModule))
		};
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTokenItem_003Ed__19))]
	private UniTask CreateTokenItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTokenItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTokenItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCannotStartLockPanel_003Ed__20))]
	private UniTask CreateCannotStartLockPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCannotStartLockPanel_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCannotStartLockPanel_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAvatar_003Ed__21))]
	private UniTask<RoleTowerRoleAvatarItem?> CreateAvatar(int childIdx, ERoleTowerSlotType slot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAvatar_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RoleTowerRoleAvatarItem>.Create();
		obj._003C_003E4__this = this;
		obj.childIdx = childIdx;
		obj.slot = slot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAvatar_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int stageId, bool isInPrepare = false, bool isCheckPoint = false)
	{
		CurStageId = stageId;
		CurInPrepare = isInPrepare;
		CurIsCheckPoint = isCheckPoint;
		int challengeFatigueCost = GetChallengeFatigueCost();
		RefreshAvatars(challengeFatigueCost);
		RefreshToken(stageId);
		RefreshStartBtn(stageId, challengeFatigueCost);
		RefreshMultiModuleBtn();
	}

	private List<int> GetTeamRoleIdList()
	{
		List<int> list = new List<int>();
		ERoleTowerSlotType[] array = new ERoleTowerSlotType[3]
		{
			ERoleTowerSlotType.Main,
			ERoleTowerSlotType.Assist1,
			ERoleTowerSlotType.Assist2
		};
		foreach (ERoleTowerSlotType slot in array)
		{
			int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
			if (slotRoleId > 0)
			{
				list.Add(slotRoleId);
			}
		}
		return list;
	}

	private void RefreshMultiModuleBtn()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = GetTeamRoleIdList().Exists((int roleId) => RoleModel.Instance.IsRoleHasBranch(roleId));
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void OnClickMultiModule()
	{
		List<int> teamRoleIdList = GetTeamRoleIdList();
		if (teamRoleIdList.Count != 0)
		{
			RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Mowing);
			RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = new RoleSkillBranchPopViewParams();
			roleSkillBranchPopViewParams.Load(new int[1][] { teamRoleIdList.ToArray() });
			UiManager.Instance.OpenView(EUiViewName.RoleSkillBranchPopView, roleSkillBranchPopViewParams);
		}
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		RefreshAvatars(GetChallengeFatigueCost());
	}

	private void RefreshAvatars(int fatigueCost)
	{
		RoleTowerSaveData curChallengeSave = RoleTowerModel.Instance.GetCurChallengeSave();
		bool hasSave = curChallengeSave != null;
		MainAvatar?.Refresh(BuildMainData(curChallengeSave, hasSave, fatigueCost));
		Assist1Avatar?.Refresh(BuildAssistData(ERoleTowerSlotType.Assist1, curChallengeSave, hasSave, fatigueCost));
		Assist2Avatar?.Refresh(BuildAssistData(ERoleTowerSlotType.Assist2, curChallengeSave, hasSave, fatigueCost));
	}

	private RoleTowerRoleAvatarData BuildMainData(RoleTowerSaveData? save, bool hasSave, int fatigueCost)
	{
		int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Main);
		bool slotIsTrial = RoleTowerModel.Instance.GetSlotIsTrial(ERoleTowerSlotType.Main);
		return new RoleTowerRoleAvatarData
		{
			Slot = ERoleTowerSlotType.Main,
			RoleId = slotRoleId,
			IsTrial = slotIsTrial,
			Fatigue = 0,
			FatigueCost = fatigueCost,
			IsEquipLocked = (!slotIsTrial && RoleTowerModel.Instance.IsRoleEquipLocked(slotRoleId))
		};
	}

	private RoleTowerRoleAvatarData BuildAssistData(ERoleTowerSlotType slot, RoleTowerSaveData? save, bool hasSave, int fatigueCost)
	{
		int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
		bool slotIsTrial = RoleTowerModel.Instance.GetSlotIsTrial(slot);
		int fatigue = ((slotRoleId > 0) ? RoleTowerModel.Instance.GetRoleFatigue(slotRoleId) : 0);
		if ((slotRoleId == 0) & hasSave)
		{
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.Bottom 协战取存档(TODO 存档协战字段未定)", new ReadOnlySpan<(string, object)>(("slot", (object)slot)));
		}
		return new RoleTowerRoleAvatarData
		{
			Slot = slot,
			RoleId = slotRoleId,
			IsTrial = slotIsTrial,
			Fatigue = fatigue,
			FatigueCost = fatigueCost,
			IsEquipLocked = (!slotIsTrial && RoleTowerModel.Instance.IsRoleEquipLocked(slotRoleId))
		};
	}

	private void RefreshToken(int stageId)
	{
		int num = RoleTowerModel.Instance.GetEquipTokenId();
		if (CurInPrepare && num > 0 && RoleTowerModel.Instance.GetTokenCount(num) <= 0)
		{
			RoleTowerModel.Instance.SetEquipToken(0);
			num = 0;
		}
		TokenItem?.Refresh(num);
	}

	private void RefreshStartBtn(int stageId, int fatigueCost)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ERoleTowerStartBtnState eRoleTowerStartBtnState = CalcStartBtnState(stageId);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(fatigueCost.ToString(), true);
		}
		bool flag = eRoleTowerStartBtnState == ERoleTowerStartBtnState.Challenge || eRoleTowerStartBtnState == ERoleTowerStartBtnState.SelectEnemy;
		bool uIActive = eRoleTowerStartBtnState == ERoleTowerStartBtnState.Finished;
		bool flag2 = eRoleTowerStartBtnState == ERoleTowerStartBtnState.NeedPrevious;
		bool flag3 = flag && RoleTowerModel.Instance.IsTeamEquipLocked();
		bool flag4 = (flag && !flag3) | flag2;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag4);
			}
		}
		UUIInteractionGroup? startBtnInteraction = StartBtnInteraction;
		if (startBtnInteraction != null)
		{
			startBtnInteraction.SetInteractable(flag && !IsStartingChallenge);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		if (flag3)
		{
			CannotStartLockPanel?.SetTextByTextId("RoleTowerWeaponEchoLockTips");
		}
		if (flag4)
		{
			SetStartBtnText(eRoleTowerStartBtnState, stageId);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(flag4 && fatigueCost > 0);
		}
	}

	private ERoleTowerStartBtnState CalcStartBtnState(int stageId)
	{
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int challengeableStageId = RoleTowerModel.Instance.GetChallengeableStageId(curSelectLevel);
		if (stageId == challengeableStageId)
		{
			if (!HasBranchWave(stageId))
			{
				return ERoleTowerStartBtnState.Challenge;
			}
			return ERoleTowerStartBtnState.SelectEnemy;
		}
		int stageSeqById = RoleTowerModel.Instance.GetStageSeqById(stageId);
		int stageSeqById2 = RoleTowerModel.Instance.GetStageSeqById(challengeableStageId);
		if (stageSeqById >= stageSeqById2)
		{
			return ERoleTowerStartBtnState.NeedPrevious;
		}
		return ERoleTowerStartBtnState.Finished;
	}

	private void SetStartBtnText(ERoleTowerStartBtnState state, int stageId)
	{
		UUIText text = GetText(10);
		if (text == null)
		{
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.Bottom 开始按钮文本节点未找到(idx10 BtnConfirmText 未绑定，检查预制体)", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return;
		}
		switch (state)
		{
		case ERoleTowerStartBtnState.Challenge:
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerLevelMain_01", new _003C_003Ez__ReadOnlySingleElementList<object>(GetStageName(stageId)));
			break;
		case ERoleTowerStartBtnState.SelectEnemy:
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerLevelMain_02");
			break;
		case ERoleTowerStartBtnState.NeedPrevious:
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerNeedPreviousFloor");
			break;
		case ERoleTowerStartBtnState.Finished:
			break;
		}
	}

	private void OnClickToken()
	{
		RoleTowerModel.Instance.OpenTokenEquipView(GetStageEntryFloorId(CurStageId));
	}

	private void OnClickStart()
	{
		if (!IsStartingChallenge && !IsDestroyOrDestroying)
		{
			int curStageId = CurStageId;
			ERoleTowerStartBtnState eRoleTowerStartBtnState = CalcStartBtnState(curStageId);
			switch (eRoleTowerStartBtnState)
			{
			case ERoleTowerStartBtnState.Finished:
				break;
			case ERoleTowerStartBtnState.NeedPrevious:
				ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerNeedPreviousFloor");
				break;
			case ERoleTowerStartBtnState.Challenge:
			case ERoleTowerStartBtnState.SelectEnemy:
				TryStartChallenge(curStageId, eRoleTowerStartBtnState);
				break;
			}
		}
	}

	private void TryStartChallenge(int stageId, ERoleTowerStartBtnState state)
	{
		if (!IsTeamFull())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerTeamNotFull");
		}
		else if (!IsFatigueEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerFatigueNotEnough");
		}
		else if (RoleTowerModel.Instance.IsTeamEquipLocked())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerEquipLocked");
		}
		else if (!HasCarriedToken() && HasAvailableToken() && !_tokenConfirmSkippedThisLogin)
		{
			ShowNoTokenConfirm(stageId, state);
		}
		else
		{
			DoStartChallenge(stageId, state);
		}
	}

	private void ShowNoTokenConfirm(int stageId, ERoleTowerStartBtnState state)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTowerNoTokenConfirm);
		bool notRemind = false;
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.SetToggleFunction((bool isOn) =>
		{
			notRemind = isOn;
		});
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			_tokenConfirmSkippedThisLogin = notRemind;
			DoStartChallenge(stageId, state);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void DoStartChallenge(int stageId, ERoleTowerStartBtnState state)
	{
		int levelId = RoleTowerModel.Instance.CurSelectLevel;
		bool isContinue = RoleTowerModel.Instance.GetCurChallengeSave() != null;
		if (state == ERoleTowerStartBtnState.SelectEnemy)
		{
			RoleTowerModel.Instance.OpenMonsterSelectView(stageId, (int branchId) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("stageId", stageId);
				buffer[1] = ("branchId", branchId);
				buffer[2] = ("inPrepare", CurInPrepare);
				instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.Bottom 强敌已选→开始阶段", (ReadOnlySpan<(string, object)>)buffer);
				StartOrAdvance(levelId, isContinue);
			});
		}
		else
		{
			StartOrAdvance(levelId, isContinue);
		}
	}

	private void StartOrAdvance(int levelId, bool isContinue)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStartingChallenge && !IsDestroyOrDestroying)
		{
			if (CurIsCheckPoint)
			{
				UniTaskExtensions.Forget(AdvancePrepareAndClose(isCheckPoint: true));
			}
			else if (CurInPrepare)
			{
				UniTaskExtensions.Forget(AdvancePrepareAndClose());
			}
			else
			{
				RoleTowerModel.Instance.EnterDungeon(levelId, isContinue);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAdvancePrepareAndClose_003Ed__40))]
	private UniTask AdvancePrepareAndClose(bool isCheckPoint = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAdvancePrepareAndClose_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isCheckPoint = isCheckPoint;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAdvancePrepareAndClose_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsTeamFull()
	{
		if (RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Main) > 0 && RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Assist1) > 0)
		{
			return RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Assist2) > 0;
		}
		return false;
	}

	private bool IsFatigueEnough()
	{
		int challengeFatigueCost = GetChallengeFatigueCost();
		if (challengeFatigueCost <= 0)
		{
			return true;
		}
		ERoleTowerSlotType[] array = new ERoleTowerSlotType[2]
		{
			ERoleTowerSlotType.Assist1,
			ERoleTowerSlotType.Assist2
		};
		foreach (ERoleTowerSlotType slot in array)
		{
			int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
			if (slotRoleId > 0 && RoleTowerModel.Instance.GetRoleFatigue(slotRoleId) < challengeFatigueCost)
			{
				return false;
			}
		}
		return true;
	}

	private bool HasCarriedToken()
	{
		return RoleTowerModel.Instance.GetEquipTokenId() > 0;
	}

	private bool HasAvailableToken()
	{
		return RoleTowerModel.Instance.HasAnyEquippableToken();
	}

	private int GetStageFatigueCost(int stageId)
	{
		return RoleTowerModel.Instance.GetStageFatigueCost(stageId);
	}

	private int GetChallengeFatigueCost()
	{
		int challengeableStageId = RoleTowerModel.Instance.GetChallengeableStageId(RoleTowerModel.Instance.CurSelectLevel);
		return GetStageFatigueCost(challengeableStageId);
	}

	private bool HasBranchWave(int stageId)
	{
		if (CurIsCheckPoint)
		{
			return RoleTowerModel.Instance.NeedBranchSelectForRetry();
		}
		if (CurInPrepare)
		{
			return RoleTowerModel.Instance.NeedBranchSelectInPrepare();
		}
		if (RoleTowerModel.Instance.GetCurChallengeSave() != null)
		{
			return RoleTowerModel.Instance.GetStageBranchOptionsByCfg(RoleTowerModel.Instance.CurSelectLevel, stageId).Count > 0;
		}
		return false;
	}

	private string GetStageName(int stageId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable stageCfg = RoleTowerModel.Instance.GetStageCfg(stageId);
		if (!stageCfg.HasValue)
		{
			return "";
		}
		RoleTowerStage value = stageCfg.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.RoleTowerStageName, (string)null) ?? "";
	}

	private int GetStageEntryFloorId(int stageId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int stageSeqById = RoleTowerModel.Instance.GetStageSeqById(stageId);
		IReadOnlyList<RoleTowerFloor> floorCfgListByStage = RoleTowerModel.Instance.GetFloorCfgListByStage(curSelectLevel, stageSeqById);
		if (floorCfgListByStage.Count == 0)
		{
			return 0;
		}
		foreach (RoleTowerFloor item in floorCfgListByStage)
		{
			RoleTowerFloor current = item;
			RoleTowerFloorData floorState = RoleTowerModel.Instance.GetFloorState(current.Id);
			if (floorState != null && floorState.IsCurrent)
			{
				return current.Id;
			}
		}
		RoleTowerFloor val = floorCfgListByStage[0];
		return val.Id;
	}
}
