using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomArenaOwnHandToggle : NavigationButton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTriggerSelectCard_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NavigationPhantomArenaOwnHandToggle _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NavigationPhantomArenaOwnHandToggle navigationPhantomArenaOwnHandToggle = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (navigationPhantomArenaOwnHandToggle.Proxy != null)
				{
					int handListenerIndex = navigationPhantomArenaOwnHandToggle.GetHandListenerIndex();
					val = navigationPhantomArenaOwnHandToggle.Proxy.GamepadLogic.SelectHandCard(handListenerIndex).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTriggerSelectCard_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				result = false;
				goto end_IL_000e;
				IL_0083:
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

	protected PhantomArenaBattleProxy ProxyInternal;

	protected PhantomArenaBattleProxy Proxy
	{
		get
		{
			if (ProxyInternal == null)
			{
				ProxyInternal = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView)?.OpenParam as PhantomArenaBattleProxy;
			}
			return ProxyInternal;
		}
	}

	public NavigationPhantomArenaOwnHandToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
	}

	protected override bool OnCheckFindOpposite()
	{
		if (Proxy == null)
		{
			return true;
		}
		if (Proxy.GamepadLogic.IsInCardSelectState)
		{
			return false;
		}
		return true;
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		if (Proxy != null && !isSameListener)
		{
			Proxy.GamepadLogic.HideCardTips();
		}
	}

	private int GetHandListenerIndex()
	{
		return (PanelHandle as PhantomArenaBattlePanelHandle).GetNavigationListenerListByType(ENavigationSelectableDefine.PhantomArenaOwnHandToggle).IndexOf(Listener);
	}

	[AsyncStateMachine(typeof(_003CTriggerSelectCard_003Ed__8))]
	public UniTask<bool> TriggerSelectCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTriggerSelectCard_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTriggerSelectCard_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchHandCardTips()
	{
		if (Proxy != null)
		{
			int handListenerIndex = GetHandListenerIndex();
			Proxy.GamepadLogic.SwitchHandCardTips(handListenerIndex);
		}
	}
}
