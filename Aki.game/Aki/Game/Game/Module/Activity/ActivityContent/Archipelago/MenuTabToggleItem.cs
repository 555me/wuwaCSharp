using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class MenuTabToggleItem : GridProxyAbstract<ArchipelagoMotorChallengePlayData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuTabToggleItem _003C_003E4__this;

		private void MoveNext()
		{
			MenuTabToggleItem menuTabToggleItem = _003C_003E4__this;
			try
			{
				menuTabToggleItem.GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)menuTabToggleItem.CanExecuteChange);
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

	public Action<ArchipelagoMotorChallengePlayData, MenuTabToggleItem>? OnChildToggleCallback;

	private ArchipelagoMotorChallengePlayData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnExtendToggleClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanExecuteChange()
	{
		return true;
	}

	public override void Refresh(ArchipelagoMotorChallengePlayData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.NameTextId);
		}
		GetItem(2).SetUIActive(data.IsFinished);
		GetItem(3).SetUIActive(!data.IsUnlock);
		GetItem(4).SetUIActive(data.HasRedDot);
		GetItem(5).SetUIActive(data.IsUnlock && data.IsNew && !data.HasRedDot);
		SetIsSelect(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetIsSelect(isSelect: true, fireEvent);
	}

	public void SetItemNewVisible(bool bVisible)
	{
		GetItem(5).SetUIActive(bVisible);
	}

	private void OnExtendToggleClick(EToggleState state)
	{
		OnChildToggleCallback?.Invoke(Data, this);
	}

	public void SetIsSelect(bool isSelect, bool fireEvent = false)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
		if (fireEvent)
		{
			OnChildToggleCallback?.Invoke(Data, this);
		}
	}
}
