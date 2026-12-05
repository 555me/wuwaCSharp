using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolCaptionItem : UiPanelBase
{
	private class EComponents
	{
		public const int SprTitleIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnBack = 2;

		public const int BtnHelpInfo = 3;

		public const int BtnSet = 4;

		public const int BtnSolarSchoolTipCost = 5;

		public const int BtnSolarSchoolBack = 6;

		public const int BtnOverview = 7;

		public const int BtnBackpack = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolCaptionItem _003C_003E4__this;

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
			SolarSchoolCaptionItem solarSchoolCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolCaptionItem.TipCost = new SolarSchoolTipCostItem();
					UniTask val = solarSchoolCaptionItem.TipCost.CreateThenShowByActorAsync(((UActorComponent)solarSchoolCaptionItem.GetItem(5)).GetOwner());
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

	private SolarSchoolTipCostItem? TipCost;

	private Action? BackCallback;

	private Action? CloseCallback;

	public void SetNavCallbacks(Action? onBack, Action? onClose)
	{
		BackCallback = onBack;
		CloseCallback = onClose;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnBackClick));
		num++;
		span2[num] = (4, new Action(OnBtnSetClick));
		num++;
		span2[num] = (6, new Action(OnBtnCloseClick));
		num++;
		span2[num] = (7, new Action(OnBtnOverviewClick));
		num++;
		span2[num] = (8, new Action(OnBtnBackpackClick));
		BtnBindInfo = list2;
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
		ResetToDefault();
	}

	protected override void OnBeforeDestroy()
	{
		BackCallback = null;
		CloseCallback = null;
		TipCost = null;
	}

	public void ResetToDefault()
	{
		SetBackVisible(visible: false);
		SetCloseVisible(visible: false);
		SetHelpGroupId(0);
		SetSetVisible(visible: false);
		SetTipCostVisible(visible: false);
		SetOverviewVisible(visible: false);
		SetBackpackVisible(visible: false);
	}

	public void SetTitle(string title)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(title, true);
		}
	}

	public void SetTitleIconVisible(bool visible)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}

	public void SetBackVisible(bool visible)
	{
		SetButtonVisible(2, visible);
	}

	public void SetCloseVisible(bool visible)
	{
		SetButtonVisible(6, visible);
	}

	public void SetSetVisible(bool visible)
	{
		SetButtonVisible(4, visible);
	}

	public void SetTipCostVisible(bool visible)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		if (visible)
		{
			TipCost?.Refresh();
		}
	}

	public void SetHelpGroupId(int helpGroupId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		bool flag = helpGroupId != 0;
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			object obj;
			if (item == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)item).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendButtonComponent.StaticClass())) : null);
			}
			UUIExtendButtonComponent val = (UUIExtendButtonComponent)((obj is UUIExtendButtonComponent) ? obj : null);
			if (val != null)
			{
				val.HelpGroupId = helpGroupId;
			}
		}
	}

	public void SetOverviewVisible(bool visible)
	{
		bool flag = SolarSchoolGamePlayModel.Instance.IsFunctionUnlocked(ESolarSchoolFunction.RoleInfo);
		SetButtonVisible(7, visible & flag);
	}

	public void SetBackpackVisible(bool visible)
	{
		SetButtonVisible(8, visible);
	}

	public void SetFatiguePreview(int fatigue)
	{
		TipCost?.SetFatiguePreview(fatigue);
	}

	public void ClearFatiguePreview()
	{
		TipCost?.ClearFatiguePreview();
	}

	public void HoldFatigueUntilSettled(int fatigue)
	{
		TipCost?.HoldFatigueUntilSettled(fatigue);
	}

	private void SetButtonVisible(int component, bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(component);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	private void OnBtnBackClick()
	{
		BackCallback?.Invoke();
	}

	private void OnBtnCloseClick()
	{
		CloseCallback?.Invoke();
	}

	private void OnBtnSetClick()
	{
		SolarSchoolModel.Instance.ShowSettingView();
	}

	private void OnBtnOverviewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolInfoOverviewView);
	}

	private void OnBtnBackpackClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolBagView);
	}
}
