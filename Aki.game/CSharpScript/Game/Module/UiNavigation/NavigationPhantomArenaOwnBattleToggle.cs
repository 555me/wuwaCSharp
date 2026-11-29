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

public class NavigationPhantomArenaOwnBattleToggle : NavigationButton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTriggerSelectCard_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NavigationPhantomArenaOwnBattleToggle _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NavigationPhantomArenaOwnBattleToggle navigationPhantomArenaOwnBattleToggle = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				int index = int.Parse(navigationPhantomArenaOwnBattleToggle.ParamList[0]);
				if (navigationPhantomArenaOwnBattleToggle.Proxy != null)
				{
					val = navigationPhantomArenaOwnBattleToggle.Proxy.GamepadLogic.SelectBattleCard(index).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTriggerSelectCard_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				result = false;
				goto end_IL_000e;
				IL_008e:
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

	public bool IsInSkillInteract
	{
		get
		{
			if (Proxy != null)
			{
				int index = int.Parse(ParamList[0]);
				return Proxy.GamepadLogic.IsInSkillInteractByOwnIndex(index);
			}
			return false;
		}
	}

	public NavigationPhantomArenaOwnBattleToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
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
		if (Proxy.SkillTriggerMask.IsInSkillInteract)
		{
			return IsInSkillInteract;
		}
		return true;
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int index = int.Parse(ParamList[0]);
		if (Proxy != null && !isSameListener)
		{
			Proxy.GamepadLogic.HideCardTips();
			if (Proxy.GamepadLogic.IsInHandCardSelectState)
			{
				Proxy.GamepadLogic.MoveHandCardToFunctional(index);
			}
			else if (Proxy.GamepadLogic.IsInBattleCardSelectState)
			{
				Proxy.GamepadLogic.MoveBattleCardToFunctional(index);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTriggerSelectCard_003Ed__7))]
	public UniTask<bool> TriggerSelectCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTriggerSelectCard_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTriggerSelectCard_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchBattleCardTips()
	{
		if (Proxy != null)
		{
			int index = int.Parse(ParamList[0]);
			Proxy.GamepadLogic.SwitchOwnBattleCardTips(index);
		}
	}
}
