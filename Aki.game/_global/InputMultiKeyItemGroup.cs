using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InputMultiKeyItemGroup : UiPanelBase
{
	private class EChildType
	{
		public const int AddText = 0;

		public const int KeyItem1 = 1;

		public const int KeyItem2 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InputMultiKeyItemGroup _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InputMultiKeyItemGroup inputMultiKeyItemGroup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					inputMultiKeyItemGroup.OneInputMultiKeyItem = new InputMultiKeyItem(bListenPlatformChanged: false);
					inputMultiKeyItemGroup.TwoInputMultiKeyItem = new InputMultiKeyItem(bListenPlatformChanged: false);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						inputMultiKeyItemGroup.OneInputMultiKeyItem.CreateThenShowByActorAsync(((UActorComponent)inputMultiKeyItemGroup.GetItem(1)).GetOwner(), true),
						inputMultiKeyItemGroup.TwoInputMultiKeyItem.CreateThenShowByActorAsync(((UActorComponent)inputMultiKeyItemGroup.GetItem(2)).GetOwner(), true)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private InputMultiKeyItem? OneInputMultiKeyItem;

	private InputMultiKeyItem? TwoInputMultiKeyItem;

	private bool IsEnable;

	private InputActionOrAxisKeyItemGroup? InputActionOrAxisKeyItemGroup;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		OneInputMultiKeyItem = null;
		TwoInputMultiKeyItem = null;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		if (InputActionOrAxisKeyItemGroup != null)
		{
			RefreshInternal(InputActionOrAxisKeyItemGroup);
		}
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
	}

	private void InputControllerChange(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		if (InputActionOrAxisKeyItemGroup != null)
		{
			RefreshInternal(InputActionOrAxisKeyItemGroup);
		}
	}

	public void Refresh(InputActionOrAxisKeyItemGroup inputActionOrAxisKeyItemGroup)
	{
		InputActionOrAxisKeyItemGroup = inputActionOrAxisKeyItemGroup;
		RefreshInternal(inputActionOrAxisKeyItemGroup);
	}

	private void RefreshInternal(InputActionOrAxisKeyItemGroup inputActionOrAxisKeyItemGroup)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			InputActionOrAxisKeyItem singleActionOrAxisKeyItem = inputActionOrAxisKeyItemGroup.SingleActionOrAxisKeyItem;
			InputActionOrAxisKeyItem doubleActionOrAxisKeyItem = inputActionOrAxisKeyItemGroup.DoubleActionOrAxisKeyItem;
			string linkString = inputActionOrAxisKeyItemGroup.LinkString;
			UUIText text = GetText(0);
			OneInputMultiKeyItem?.RefreshByActionOrAxis(singleActionOrAxisKeyItem);
			OneInputMultiKeyItem?.SetActive(visibility: true);
			if (doubleActionOrAxisKeyItem != null)
			{
				TwoInputMultiKeyItem?.RefreshByActionOrAxis(doubleActionOrAxisKeyItem);
				TwoInputMultiKeyItem?.SetActive(visibility: true);
				text.SetText(linkString ?? "/", true);
				((UUIItem)text).SetUIActive(true);
			}
			else
			{
				TwoInputMultiKeyItem?.SetActive(visibility: false);
				((UUIItem)text).SetUIActive(false);
			}
		}
	}

	public void SetEnable(bool bEnable, bool bForce = false)
	{
		if (IsEnable != bEnable || bForce)
		{
			if (bEnable)
			{
				RootItem.SetAlpha(1f);
			}
			else
			{
				RootItem.SetAlpha(0.2f);
			}
			IsEnable = bEnable;
		}
	}
}
