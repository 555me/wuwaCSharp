using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTopHudHook : IBattleTopPanelHook
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnInitAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel topPanel;

		public RoverlikeTopHudHook _003C_003E4__this;

		private RoverlikeBattleTopPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTopHudHook roverlikeTopHudHook = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new RoverlikeBattleTopPanel();
					UniTask val = _003Cpanel_003E5__2.CreateThenShowByResourceIdAsync("UiItem_RoverRogueCaption", topPanel.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnInitAsync_003Ed__2>(ref val2, ref this);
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
				_003Cpanel_003E5__2.SetCurrencyEnableClick(bEnable: false);
				_003Cpanel_003E5__2.SetRefreshEnabled(bEnable: true);
				roverlikeTopHudHook.HudPanel = _003Cpanel_003E5__2;
				roverlikeTopHudHook.ApplyHide(hide: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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

	private RoverlikeBattleTopPanel? HudPanel;

	private readonly List<EBattleUiChild> HideChildren;

	[AsyncStateMachine(typeof(_003COnInitAsync_003Ed__2))]
	public UniTask OnInitAsync(TopPanel topPanel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnInitAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.topPanel = topPanel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInitAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnShow(TopPanel topPanel)
	{
		if (HudPanel != null)
		{
			ApplyHide(hide: true);
			HudPanel.StartShow();
		}
	}

	public void OnHide(TopPanel topPanel)
	{
		HudPanel?.EndShow();
	}

	public void OnAddEventListener(TopPanel topPanel)
	{
	}

	public void OnRemoveEventListener(TopPanel topPanel)
	{
	}

	public void OnRefresh(TopPanel topPanel)
	{
		ApplyHide(hide: true);
	}

	public void OnReset(TopPanel topPanel)
	{
		ApplyHide(hide: false);
		HudPanel = null;
	}

	private void ApplyHide(bool hide)
	{
		BattleUiChildViewData childViewData = BattleUiModel.Instance.ChildViewData;
		if (childViewData == null)
		{
			return;
		}
		foreach (EBattleUiChild hideChild in HideChildren)
		{
			childViewData.SetChildVisible(EBattleUiVisibleReason.Custom, hideChild, !hide);
		}
	}

	public RoverlikeTopHudHook()
	{
		int num = 7;
		List<EBattleUiChild> list = new List<EBattleUiChild>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<EBattleUiChild> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = EBattleUiChild.MiniMap;
		num2++;
		span[num2] = EBattleUiChild.TopButton;
		num2++;
		span[num2] = EBattleUiChild.HomeButton;
		num2++;
		span[num2] = EBattleUiChild.ExitButton;
		num2++;
		span[num2] = EBattleUiChild.Formation;
		num2++;
		span[num2] = EBattleUiChild.GamepadFormation;
		span[num2 + 1] = EBattleUiChild.Chat;
		HideChildren = list;
		base._002Ector();
	}
}
