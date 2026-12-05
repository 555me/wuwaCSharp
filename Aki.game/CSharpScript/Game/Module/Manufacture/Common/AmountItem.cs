using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class AmountItem : UiPanelBase
{
	private class EAmountItemDefine
	{
		public const int AddButton = 0;

		public const int DelButton = 1;

		public const int ShowButton = 2;

		public const int SumText = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCommonItemCountPanel_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AmountItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AmountItem amountItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					amountItem.CommonItemCountPanel = new CommonItemCountPanel();
					UniTask val = amountItem.CommonItemCountPanel.CreateThenShowByResourceIdAsync("UiItem_ShopCountPanel_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Normal));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCommonItemCountPanel_003Ed__7>(ref val2, ref this);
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
				amountItem.CommonItemCountPanel.SetConfirmFunction(amountItem.SetSumText);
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
	private struct _003COnShowCommonItemCountPanel_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AmountItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AmountItem amountItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (amountItem.CommonItemCountPanel != null)
					{
						goto IL_0075;
					}
					UniTask val = amountItem.InitCommonItemCountPanel();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowCommonItemCountPanel_003Ed__18>(ref val2, ref this);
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
				goto IL_0075;
				IL_0075:
				amountItem.CommonItemCountPanel.PlayStartSequence(amountItem.Sum);
				string textById = TextConfig.Instance.GetTextById("CookInputCount");
				amountItem.CommonItemCountPanel.SetTitleText(textById);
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

	private int Sum = 1;

	private Func<int>? OnGetMaxCallback;

	private Action<int>? OnSetSumCallback;

	private CommonItemCountPanel? CommonItemCountPanel;

	public AmountItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnAdd));
		num++;
		span2[num] = (1, new Action(OnDel));
		num++;
		span2[num] = (2, new Action(OnShowButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CInitCommonItemCountPanel_003Ed__7))]
	private UniTask InitCommonItemCountPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCommonItemCountPanel_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCommonItemCountPanel_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetSumText(int sum)
	{
		int maxCallback = GetMaxCallback();
		Sum = ((maxCallback < sum) ? maxCallback : sum);
		if (Sum < 1)
		{
			Sum = 1;
		}
		if (OnSetSumCallback != null)
		{
			OnSetSumCallback(Sum);
		}
		GetText(3).SetText(Sum.ToString(), true);
		RefreshAddAndDelButton();
	}

	protected override void OnStart()
	{
		GetText(3).SetText(Sum.ToString(), true);
	}

	public void ResetSum()
	{
		Sum = 1;
		GetText(3).SetText(Sum.ToString(), true);
	}

	public void RefreshAddAndDelButton()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(1)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		((UUIInteractionGroup)((componentByClass is UUIInteractionGroup) ? componentByClass : null)).SetInteractable(Sum != 1);
		AActor owner2 = ((UActorComponent)GetButton(0)).GetOwner();
		UActorComponent componentByClass2 = ((owner2 is AUIBaseActor) ? owner2 : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		((UUIInteractionGroup)((componentByClass2 is UUIInteractionGroup) ? componentByClass2 : null)).SetInteractable(Sum < GetMaxCallback());
	}

	public void BindGetMaxCallback(Func<int> onGetMaxCallback)
	{
		OnGetMaxCallback = onGetMaxCallback;
	}

	public void BindSetSumCallback(Action<int> onSetSumCallback)
	{
		OnSetSumCallback = onSetSumCallback;
	}

	private int GetMaxCallback()
	{
		if (OnGetMaxCallback != null)
		{
			int num = OnGetMaxCallback();
			if (num != 0)
			{
				return num;
			}
		}
		return 1;
	}

	private void OnAdd()
	{
		Sum++;
		if (OnSetSumCallback != null)
		{
			OnSetSumCallback(Sum);
		}
		RefreshAddAndDelButton();
		GetText(3).SetText(Sum.ToString(), true);
	}

	private void OnDel()
	{
		Sum--;
		if (OnSetSumCallback != null)
		{
			OnSetSumCallback(Sum);
		}
		RefreshAddAndDelButton();
		GetText(3).SetText(Sum.ToString(), true);
	}

	private void OnShowButtonClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnShowCommonItemCountPanel();
	}

	[AsyncStateMachine(typeof(_003COnShowCommonItemCountPanel_003Ed__18))]
	private UniTask OnShowCommonItemCountPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowCommonItemCountPanel_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowCommonItemCountPanel_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
