using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class ForgingIngredientsView : UiPanelBase
{
	public class EForgingIngredientsDefine
	{
		public const int TxtName = 0;

		public const int TxtHaveNum = 1;

		public const int PanelBuy = 2;

		public const int BtnConfirm = 3;

		public const int PanelVertical = 4;

		public const int TxtConfirm = 5;

		public const int PnlActivate = 6;

		public const int TxtActivate = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingIngredientsView _003C_003E4__this;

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
			ForgingIngredientsView forgingIngredientsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					forgingIngredientsView.VerticalTextView = new ForgingIngredientsVerticalView();
					UniTask val = forgingIngredientsView.VerticalTextView.CreateByActorAsync(((UActorComponent)forgingIngredientsView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				forgingIngredientsView.VerticalTextView.SetActive(visibility: true);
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

	private IWeaponForgingData? ForgingItemData;

	private ForgingIngredientsVerticalView? VerticalTextView;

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

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CloseHelpRole, (Action)RefreshHelpRole);
		EventSystem.Instance.Add(EEventName.ForgingSuccess, (Action)RefreshCurrentView);
		EventSystem.Instance.Add(EEventName.ForgingFail, (Action)RefreshCurrentView);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseHelpRole, (Action)RefreshHelpRole);
		EventSystem.Instance.Remove(EEventName.ForgingSuccess, (Action)RefreshCurrentView);
		EventSystem.Instance.Remove(EEventName.ForgingFail, (Action)RefreshCurrentView);
	}

	private void RefreshCurrentView()
	{
		RefreshTips(ForgingItemData);
	}

	private void RefreshHelpRole()
	{
		VerticalTextView.RefreshHelpRole();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddEventListener();
		VerticalTextView.BindChangeClickCall(OnClickChangeRole);
		((UUISelectableComponent)GetButton(3)).SetCanClickWhenDisable(true);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		VerticalTextView.Destroy();
	}

	private void OnClickConfirmButton()
	{
		if (((UUISelectableComponent)GetButton(3)).IsSelfInteractive)
		{
			if (ForgingItemData.IsUnlock == 0)
			{
				ForgingController.Instance.SendForgeFormulaUnlockRequest(ForgingItemData.ItemId);
			}
			else
			{
				CommonManager.Instance.SendManufacture(ForgingItemData.ItemId, VerticalTextView.GetManufactureCount());
			}
		}
		else
		{
			ForgingController.Instance.PlayForgingFailDisplay(() =>
			{
				ForgingController.Instance.PlayForgingLoopDisplay();
			});
		}
	}

	private void OnClickChangeRole()
	{
		EventSystem.Instance.Emit(EEventName.OpenHelpRole, ForgingItemData.ItemId);
	}

	public void OnSecondTimerRefresh()
	{
		if (ForgingItemData != null)
		{
			VerticalTextView?.OnSecondTimerRefresh();
		}
	}

	public void RefreshTips(IWeaponForgingData data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		ForgingItemData = data;
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(data.ItemId);
		WeaponConfig instance = WeaponConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable weaponConfigByItemId = instance.GetWeaponConfigByItemId(value.ItemId);
		UUIText? text = GetText(0);
		object obj;
		if (!weaponConfigByItemId.HasValue)
		{
			obj = null;
		}
		else
		{
			WeaponConf valueOrDefault = weaponConfigByItemId.GetValueOrDefault();
			obj = valueOrDefault.WeaponName;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		InventoryModel instance2 = InventoryModel.Instance;
		value = forgeFormulaById.Value;
		int itemCountByConfigId = instance2.GetItemCountByConfigId(value.ItemId);
		LguiUtil.Instance.SetLocalText(GetText(1), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCountByConfigId));
		VerticalTextView.RefreshForging(ForgingItemData);
		CheckCanInteractConfirm();
	}

	private void CheckCanInteractConfirm()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		ForgingModel instance = ForgingModel.Instance;
		bool flag2 = instance.CheckUnlock(ForgingItemData);
		bool isCoinEnough = instance.CheckCoinEnough(ForgingItemData.ItemId);
		bool flag3 = instance.CheckLimitCount(ForgingItemData);
		string text = "";
		if (flag2)
		{
			text = TextConfig.Instance.GetTextById("WeaponMaking");
			flag = instance.CheckMaterialEnough(ForgingItemData.ItemId);
			GetItem(2).SetUIActive(true);
		}
		else
		{
			text = TextConfig.Instance.GetTextById("UnlockWeapon");
			GetItem(2).SetUIActive(false);
		}
		GetText(5).SetText(text, true);
		GetText(7).SetText(GetDisableText(flag2, flag, isCoinEnough, flag3), true);
		GetItem(6).SetUIActive(!(flag2 & flag & flag3));
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(flag2 & flag & flag3);
	}

	private string GetDisableText(bool isUnlock, bool isMatEnough, bool isCoinEnough, bool isMakeCountEnough)
	{
		if (!isUnlock)
		{
			return ConfigMultiTextLang.GetLocalTextNew("GenericPrompt_Unlocked_TipsText", (string)null);
		}
		if (!isMatEnough)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("LackMakeMaterial", (string)null);
			if (!isCoinEnough)
			{
				return StringUtils.Format(localTextNew, new string[1] { ItemConfig.Instance.GetItemName(ForgingController.Instance.ForgingCostId) });
			}
			return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew("Material_Text", (string)null) });
		}
		if (!isMakeCountEnough)
		{
			string refreshLimitTime = ForgingModel.Instance.GetRefreshLimitTime();
			if (refreshLimitTime != null)
			{
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LackMakeCount", (string)null), new string[1] { refreshLimitTime });
			}
			return ConfigMultiTextLang.GetLocalTextNew("LackMakeCountWithoutTime", (string)null);
		}
		return "";
	}
}
