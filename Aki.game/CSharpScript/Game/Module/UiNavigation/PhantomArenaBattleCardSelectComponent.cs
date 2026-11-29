using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleCardSelectComponent : PhantomArenaBattleComponentBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPutDownCardToFunctional_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleCardSelectComponent _003C_003E4__this;

		private int _003ClastIndex_003E5__2;

		private int _003ChandIndex_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleCardSelectComponent phantomArenaBattleCardSelectComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003ClastIndex_003E5__2 = phantomArenaBattleCardSelectComponent.Proxy.GamepadLogic.SelectedCard.Data.Index;
					_003ChandIndex_003E5__3 = phantomArenaBattleCardSelectComponent.Proxy.GamepadLogic.HandIndex;
					val = phantomArenaBattleCardSelectComponent.Proxy.GamepadLogic.PutDownCardToFunctional().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPutDownCardToFunctional_003Ed__2>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				UiNavigationViewManager.Instance.RefreshCurrentHotKey();
				if (!result)
				{
					if (_003ClastIndex_003E5__2 != -1)
					{
						TsUiNavigationBehaviorListener ownBattleSlotListenerByIndex = phantomArenaBattleCardSelectComponent.GetOwnBattleSlotListenerByIndex(_003ClastIndex_003E5__2);
						UiNavigationNewController.Instance.SwitchNavigationFocus(ownBattleSlotListenerByIndex);
					}
					else if (_003ChandIndex_003E5__3 != -1)
					{
						TsUiNavigationBehaviorListener ownHandCardListenerByIndex = phantomArenaBattleCardSelectComponent.GetOwnHandCardListenerByIndex(_003ChandIndex_003E5__3);
						UiNavigationNewController.Instance.SwitchNavigationFocus(ownHandCardListenerByIndex);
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
	private struct _003CSelectBattleCard_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NavigationSelectableBase navigationComponent;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				UiNavigationModel.Instance.RepeatMove();
				if (navigationComponent is NavigationPhantomArenaOwnBattleToggle navigationPhantomArenaOwnBattleToggle)
				{
					val = navigationPhantomArenaOwnBattleToggle.TriggerSelectCard().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSelectBattleCard_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				goto end_IL_0007;
				IL_007c:
				val.GetResult();
				UiNavigationViewManager.Instance.RefreshCurrentHotKey();
				end_IL_0007:;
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
	private struct _003CSelectHandCard_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NavigationSelectableBase navigationComponent;

		public PhantomArenaBattleCardSelectComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleCardSelectComponent phantomArenaBattleCardSelectComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				UiNavigationModel.Instance.RepeatMove();
				if (navigationComponent is NavigationPhantomArenaOwnHandToggle navigationPhantomArenaOwnHandToggle)
				{
					val = navigationPhantomArenaOwnHandToggle.TriggerSelectCard().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSelectHandCard_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
				if (val.GetResult())
				{
					TsUiNavigationBehaviorListener ownBattleSlotListenerByIndex = phantomArenaBattleCardSelectComponent.GetOwnBattleSlotListenerByIndex(0);
					UiNavigationNewController.Instance.SwitchNavigationFocus(ownBattleSlotListenerByIndex);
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

	public PhantomArenaBattleCardSelectComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap _)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		if (Proxy.GamepadLogic.IsInCardSelectState)
		{
			UniTaskExtensions.Forget(PutDownCardToFunctional());
			return;
		}
		NavigationSelectableBase navigationSelectableBase = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationComponent();
		if (navigationSelectableBase != null)
		{
			if (navigationSelectableBase.GetType() == ENavigationSelectableDefine.PhantomArenaOwnHandToggle)
			{
				UniTaskExtensions.Forget(SelectHandCard(navigationSelectableBase));
			}
			else if (navigationSelectableBase.GetType() == ENavigationSelectableDefine.PhantomArenaOwnBattleToggle)
			{
				UniTaskExtensions.Forget(SelectBattleCard(navigationSelectableBase));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPutDownCardToFunctional_003Ed__2))]
	private UniTask PutDownCardToFunctional()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPutDownCardToFunctional_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPutDownCardToFunctional_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSelectHandCard_003Ed__3))]
	private UniTask SelectHandCard(NavigationSelectableBase navigationComponent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectHandCard_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.navigationComponent = navigationComponent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectHandCard_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSelectBattleCard_003Ed__4))]
	private UniTask SelectBattleCard(NavigationSelectableBase navigationComponent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectBattleCard_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.navigationComponent = navigationComponent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectBattleCard_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TsUiNavigationBehaviorListener? GetOwnBattleSlotListenerByIndex(int index)
	{
		NavigationGroup navigationGroup = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.GetNavigationComponent().GetType() == ENavigationSelectableDefine.PhantomArenaOwnBattleToggle)
			{
				list.Add(listener);
			}
		}
		if (index >= list.Count)
		{
			return null;
		}
		return list[index];
	}

	private TsUiNavigationBehaviorListener? GetOwnHandCardListenerByIndex(int index)
	{
		NavigationGroup navigationGroup = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.GetNavigationComponent().GetType() == ENavigationSelectableDefine.PhantomArenaOwnHandToggle)
			{
				list.Add(listener);
			}
		}
		if (index >= list.Count)
		{
			return null;
		}
		return list[index];
	}
}
