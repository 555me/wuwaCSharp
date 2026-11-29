using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeActionTipsView : UiViewBase
{
	public class EChildType
	{
		public const int ConfirmButton = 0;

		public const int CancelButton = 1;

		public const int OneRowItem = 2;

		public const int TwoRowItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChangeActionTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChangeActionTipsView changeActionTipsView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					changeActionTipsView.OneRowItem = new ChangeActionRowView();
					changeActionTipsView.TwoRowItem = new ChangeActionRowView();
					changeActionTipsView.OneRowItem.BindOnSelected(changeActionTipsView.OnSelected);
					changeActionTipsView.TwoRowItem.BindOnSelected(changeActionTipsView.OnSelected);
					UniTask val = changeActionTipsView.OneRowItem.CreateByActorAsync(((UActorComponent)changeActionTipsView.GetItem(2)).GetOwner());
					UniTask val2 = changeActionTipsView.TwoRowItem.CreateByActorAsync(((UActorComponent)changeActionTipsView.GetItem(3)).GetOwner());
					UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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

	private Action<bool>? OnConfirmCallback;

	private KeySettingRowData? KeySettingRowData;

	private ChangeActionRowView? OneRowItem;

	private ChangeActionRowView? TwoRowItem;

	private bool IsRevert;

	public ChangeActionTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnConfirmButtonClicked)),
			(1, new Action(OnCancelButtonClicked))
		};
	}

	private void OnConfirmButtonClicked()
	{
		if (OnConfirmCallback != null)
		{
			OnConfirmCallback(IsRevert);
		}
		CloseMe();
	}

	private void OnCancelButtonClicked()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		IChangeActionInfo changeActionInfo = OpenParam as IChangeActionInfo;
		EInputControllerType inputControllerType = changeActionInfo.InputControllerType;
		OnConfirmCallback = changeActionInfo.OnConfirmCallback;
		KeySettingRowData = changeActionInfo.KeySettingRowData;
		OneRowItem?.Refresh(KeySettingRowData, inputControllerType, bRevert: false);
		TwoRowItem?.Refresh(KeySettingRowData, inputControllerType, bRevert: true);
		OneRowItem?.SetSelected(bSelected: true);
		OneRowItem?.SetActive(visibility: true);
		TwoRowItem?.SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		OneRowItem = null;
		TwoRowItem = null;
		OnConfirmCallback = null;
	}

	private void OnSelected(ChangeActionRowView changeActionRowView, bool bRevert)
	{
		OneRowItem.SetSelected(OneRowItem.IsRevert == bRevert);
		TwoRowItem.SetSelected(TwoRowItem.IsRevert == bRevert);
		IsRevert = bRevert;
	}
}
