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

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeIngredientsView : UiPanelBase
{
	private class EComposeIngredientsDefine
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeIngredientsView _003C_003E4__this;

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
			ComposeIngredientsView composeIngredientsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					composeIngredientsView.VerticalTextView = new ComposeIngredientsVerticalView();
					UniTask val = composeIngredientsView.VerticalTextView.CreateByActorAsync(((UActorComponent)composeIngredientsView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				composeIngredientsView.VerticalTextView.SetActive(visibility: true);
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

	private IBaseItemData? ComposeItemData;

	private ComposeIngredientsVerticalView? VerticalTextView;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickConfirmButton()
	{
		if (((UUISelectableComponent)GetButton(3)).IsSelfInteractive)
		{
			CommonManager.Instance.SendManufacture(ComposeItemData.ConfigId, VerticalTextView.GetManufactureCount());
			return;
		}
		ComposeController.Instance.PlayCompositeFailDisplay(() =>
		{
			ComposeController.Instance.PlayCompositeLoopDisplay();
		});
	}

	protected override void OnStart()
	{
		VerticalTextView.BindChangeClickCall(OnClickChangeRole);
		AddEventListener();
		LguiUtil.Instance.SetLocalText(GetText(5), "ComposeButtonText");
		((UUISelectableComponent)GetButton(3)).SetCanClickWhenDisable(true);
	}

	private void OnClickChangeRole()
	{
		EventSystem.Instance.Emit(EEventName.OpenHelpRole, ComposeItemData.ConfigId);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CloseHelpRole, (Action)RefreshProficiencyAndHelpRoleWithCurrent);
		EventSystem.Instance.Add(EEventName.UpgradeComposeLevel, (Action)RefreshProficiencyAndHelpRoleWithCurrent);
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)RefreshCurrentView);
		EventSystem.Instance.Add(EEventName.ComposeFail, (Action)RefreshCurrentView);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseHelpRole, (Action)RefreshProficiencyAndHelpRoleWithCurrent);
		EventSystem.Instance.Remove(EEventName.UpgradeComposeLevel, (Action)RefreshProficiencyAndHelpRoleWithCurrent);
		EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)RefreshCurrentView);
		EventSystem.Instance.Remove(EEventName.ComposeFail, (Action)RefreshCurrentView);
	}

	private void RefreshProficiencyAndHelpRoleWithCurrent()
	{
		if (ComposeItemData.MainType == EComposeListType.ReagentProduction)
		{
			VerticalTextView.RefreshProficiencyAndHelpRole((IReagentProductionData)ComposeItemData);
		}
		else
		{
			VerticalTextView.RefreshHelpRole();
		}
	}

	private void RefreshCurrentView()
	{
		RefreshTips(ComposeItemData);
	}

	public void OnSecondTimerRefresh()
	{
		if (ComposeItemData != null)
		{
			VerticalTextView?.OnSecondTimerRefresh();
		}
	}

	public void RefreshTips(IBaseItemData data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ComposeItemData = data;
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
		ItemConfig instance = ItemConfig.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		string itemName = instance.GetItemName(value.ItemId);
		GetText(0).SetText(itemName, true);
		InventoryModel instance2 = InventoryModel.Instance;
		value = synthesisFormulaById.Value;
		int commonItemCount = instance2.GetCommonItemCount(value.ItemId);
		LguiUtil.Instance.SetLocalText(GetText(1), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(commonItemCount));
		CheckCanInteractConfirm();
		switch (ComposeItemData.MainType)
		{
		case EComposeListType.ReagentProduction:
			RefreshReagentProduction();
			break;
		case EComposeListType.Structure:
			RefreshStructure();
			break;
		case EComposeListType.Purification:
			RefreshPurification();
			break;
		}
	}

	private void CheckCanInteractConfirm()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		ComposeModel instance = ComposeModel.Instance;
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		flag = instance.CheckComposeMaterialEnough(ComposeItemData.ConfigId);
		flag2 = instance.CheckUnlock(ComposeItemData);
		flag3 = instance.CheckCoinEnough(ComposeItemData.ConfigId);
		flag4 = instance.CheckLimitCount(ComposeItemData);
		GetText(7).SetText(GetDisableText(flag2, flag, flag3, flag4), true);
		GetItem(6).SetUIActive(!(flag2 & flag & flag4));
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(flag2 & flag & flag4);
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
				return StringUtils.Format(localTextNew, new string[1] { ItemConfig.Instance.GetItemName(ComposeController.Instance.ComposeCoinId) });
			}
			return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew("Material_Text", (string)null) });
		}
		if (!isMakeCountEnough)
		{
			string refreshLimitTime = ComposeModel.Instance.GetRefreshLimitTime();
			if (refreshLimitTime != null)
			{
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LackMakeCount", (string)null), new string[1] { refreshLimitTime });
			}
			return ConfigMultiTextLang.GetLocalTextNew("LackMakeCountWithoutTime", (string)null);
		}
		return "";
	}

	private void RefreshReagentProduction()
	{
		VerticalTextView.RefreshReagentProduction((IReagentProductionData)ComposeItemData);
	}

	private void RefreshStructure()
	{
		VerticalTextView.RefreshStructure((IStructureData)ComposeItemData);
	}

	private void RefreshPurification()
	{
		VerticalTextView.RefreshPurification((IPurificationData)ComposeItemData);
	}
}
