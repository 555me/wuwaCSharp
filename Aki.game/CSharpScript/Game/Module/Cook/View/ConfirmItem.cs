using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class ConfirmItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfirmItem _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConfirmItem confirmItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = confirmItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__2>(ref val2, ref this);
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

	private Action? OnConfirmCallback;

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__2))]
	public UniTask Initialize(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			OnConfirm();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetButton(0)).SetCanClickWhenDisable(true);
	}

	public void ShowConfirmItem(bool isShow)
	{
		SetActive(isShow);
	}

	public void SetEnable()
	{
		int cookerMaxLevel = CookModel.Instance.GetCookerMaxLevel();
		int cookingLevel = CookModel.Instance.GetCookerInfo().CookingLevel;
		int selectedCookerLevel = CookModel.Instance.SelectedCookerLevel;
		AActor owner = ((UActorComponent)GetButton(0)).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		if (cookingLevel >= cookerMaxLevel || selectedCookerLevel >= cookerMaxLevel || selectedCookerLevel < cookingLevel)
		{
			val.GetUIItem().SetUIActive(false);
			return;
		}
		val.GetUIItem().SetUIActive(true);
		int totalProficiencys = CookModel.Instance.GetCookerInfo().TotalProficiencys;
		int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(CookModel.Instance.SelectedCookerLevel);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(totalProficiencys >= sumExpByLevel);
		GetItem(2).SetUIActive(totalProficiencys >= sumExpByLevel);
	}

	public UUIItem? GetRedDot()
	{
		return GetItem(2);
	}

	public void BindOnClickedCallback(Action onConfirmCallback)
	{
		OnConfirmCallback = onConfirmCallback;
	}

	private void OnConfirm()
	{
		if (OnConfirmCallback != null)
		{
			if (((UUISelectableComponent)GetButton(0)).GetSelfInteractive())
			{
				OnConfirmCallback();
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("CookUpgrade");
			}
		}
	}
}
