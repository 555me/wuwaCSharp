using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookingIngredientsView : UiPanelBase
{
	private enum ECookIngredientsDefine
	{
		TxtName,
		TxtHaveNum,
		PanelBuy,
		BtnConfirm,
		PanelVertical,
		TxtConfirm,
		PnlActivate,
		TxtActivate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CookingIngredientsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookingIngredientsView cookingIngredientsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cookingIngredientsView.VerticalTextView = new CookingIngredientsVerticalView();
					UniTask val = cookingIngredientsView.VerticalTextView.CreateByActorAsync(((UActorComponent)cookingIngredientsView.GetItem(4)).GetOwner());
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
				cookingIngredientsView.VerticalTextView.SetActive(visibility: true);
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

	private ICookingData? CookingItemData;

	private IMachiningData? MachiningItemData;

	private CookingIngredientsVerticalView? VerticalTextView;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	private void OnClickConfirmButton()
	{
		if (((UUISelectableComponent)GetButton(3)).GetSelfInteractive())
		{
			if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
			{
				CookModel.Instance.CleanAddExp();
				CookController.Instance.SendCookFoodRequest(CookingItemData.ItemId, CookModel.Instance.CurrentCookRoleId.Value, VerticalTextView.CurrentSetCount);
			}
			else
			{
				CookController.Instance.SendFoodProcessRequest(MachiningItemData.ItemId, CookModel.Instance.GetTmpMachiningItemList(), VerticalTextView.CurrentSetCount);
			}
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
		}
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
		VerticalTextView.OnChangeMaterialSelectionDelegate = OnChangeMaterialSelection;
		((UUISelectableComponent)GetButton(3)).SetCanClickWhenDisable(true);
	}

	public void RefreshTips(ICookingData itemData)
	{
		CookingItemData = itemData;
		MachiningItemData = null;
		RefreshCommon();
		RefreshCooking();
	}

	public void RefreshTips(IMachiningData itemData)
	{
		MachiningItemData = itemData;
		CookingItemData = null;
		RefreshCommon();
		RefreshMachining();
	}

	public void OnSecondTimerRefresh()
	{
		if (CookingItemData != null || MachiningItemData != null)
		{
			VerticalTextView?.OnSecondTimerRefresh();
		}
	}

	public void RefreshTipsWithSavedData()
	{
		if (CookingItemData != null)
		{
			RefreshTips(CookingItemData);
		}
		else if (MachiningItemData != null)
		{
			RefreshTips(MachiningItemData);
		}
	}

	private void RefreshCommon()
	{
		RefreshName();
	}

	private void RefreshName()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (CookingItemData != null)
		{
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(CookingItemData.ItemId);
			string text = ItemConfig.Instance.GetItemName(cookFormulaById.FoodItemId) ?? "";
			GetText(0).SetText(text, true);
		}
		else if (MachiningItemData != null)
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(MachiningItemData.ItemId);
			string text2 = ItemConfig.Instance.GetItemName(cookProcessedById.FinalItemId) ?? "";
			GetText(0).SetText(text2, true);
		}
	}

	private void OnChangeMaterialSelection()
	{
		CheckCanInteractConfirm();
	}

	private void RefreshMachining()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(MachiningItemData.ItemId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(cookProcessedById.FinalItemId);
		LguiUtil.Instance.SetLocalText(GetText(1), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(commonItemCount));
		VerticalTextView.RefreshMachining(MachiningItemData);
		CheckCanInteractConfirm();
		if (MachiningItemData.IsUnLock)
		{
			LguiUtil.Instance.SetLocalText(GetText(5), "CookButtonText");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(5), "Research");
		}
	}

	public void RefreshCooking()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(CookingItemData.ItemId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(cookFormulaById.FoodItemId);
		LguiUtil.Instance.SetLocalText(GetText(1), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(commonItemCount));
		VerticalTextView.RefreshCooking(CookingItemData);
		CheckCanInteractConfirm();
		LguiUtil.Instance.SetLocalText(GetText(5), "CookButtonText");
	}

	private void CheckCanInteractConfirm()
	{
		bool flag = CookingItemData?.IsUnLock ?? MachiningItemData?.IsUnLock ?? false;
		bool flag2 = false;
		bool isCoinEnough = true;
		bool flag3 = true;
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			flag2 = CookModel.Instance.CheckMaterialEnough(CookingItemData.ItemId);
			isCoinEnough = CookModel.Instance.CheckCoinEnough(CookingItemData.ItemId);
			flag3 = CookModel.Instance.CheckLimitCount(CookingItemData.ItemId);
		}
		else
		{
			bool flag4 = true;
			foreach (ISingleItemInfo tmpMachiningItem in CookModel.Instance.GetTmpMachiningItemList())
			{
				if (!tmpMachiningItem.Proto_IsUnlock)
				{
					flag4 = false;
				}
			}
			flag2 = CookModel.Instance.CheckCanProcessedNew(MachiningItemData.ItemId) & flag4;
		}
		GetText(7).SetText(GetDisableText(flag, flag2, isCoinEnough, flag3), true);
		GetItem(6).SetUIActive(!(flag2 & flag3 & flag));
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(flag2 & flag3 & flag);
	}

	private string GetDisableText(bool isUnlock, bool isEnable, bool isCoinEnough, bool isCookCountEnough)
	{
		if (!isUnlock)
		{
			return ConfigMultiTextLang.GetLocalTextNew("GenericPrompt_Unlocked_TipsText", (string)null);
		}
		if (!isEnable)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("LackMakeMaterial", (string)null);
			if (!isCoinEnough)
			{
				return StringUtils.Format(localTextNew, new string[1] { ItemConfig.Instance.GetItemName(CookController.Instance.CookCoinId) });
			}
			return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew("Material_Text", (string)null) });
		}
		if (!isCookCountEnough)
		{
			string refreshLimitTime = CookModel.Instance.GetRefreshLimitTime();
			if (refreshLimitTime != null)
			{
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LackMakeCount", (string)null), new string[1] { refreshLimitTime });
			}
			return ConfigMultiTextLang.GetLocalTextNew("LackMakeCountWithoutTime", (string)null);
		}
		return "";
	}
}
