using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssRoleInfoItem : UiPanelBase
{
	private class EInfoPanelComponent
	{
		public const int NameText = 0;

		public const int PluginToggle = 1;

		public const int AttributeToggle = 2;

		public const int AttributePanel = 3;

		public const int PluginPanel = 4;

		public const int CostItem = 5;

		public const int EquipItem = 6;

		public const int InActiveRedItem = 7;

		public const int LevelUpItem = 8;

		public const int LevelText = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRoleInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRoleInfoItem dangoAbyssRoleInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssRoleInfoItem.GetItem(5).SetUIActive(false);
					List<UniTask> list = new List<UniTask>();
					dangoAbyssRoleInfoItem.AttributePanelInstance = new AttributePanel();
					dangoAbyssRoleInfoItem.AttributePanelInstance.ViewModel = dangoAbyssRoleInfoItem.ViewModel;
					list.Add(dangoAbyssRoleInfoItem.AttributePanelInstance.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRoleInfoItem.GetItem(3)).GetOwner()));
					dangoAbyssRoleInfoItem.PluginPanelInstance = new AttributePanel.DangoRolePluginPanel();
					dangoAbyssRoleInfoItem.PluginPanelInstance.ViewModel = dangoAbyssRoleInfoItem.ViewModel;
					list.Add(dangoAbyssRoleInfoItem.PluginPanelInstance.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRoleInfoItem.GetItem(4)).GetOwner()));
					dangoAbyssRoleInfoItem.LevelUpItem = new ButtonItem();
					ButtonItem? levelUpItem = dangoAbyssRoleInfoItem.LevelUpItem;
					AActor owner = ((UActorComponent)dangoAbyssRoleInfoItem.GetItem(8)).GetOwner();
					list.Add(levelUpItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null));
					dangoAbyssRoleInfoItem.LevelUpItem.SetFunction(dangoAbyssRoleInfoItem.OnClickLevelUp);
					dangoAbyssRoleInfoItem.EquipItem = new ButtonItem();
					list.Add(dangoAbyssRoleInfoItem.EquipItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRoleInfoItem.GetItem(6)).GetOwner()));
					dangoAbyssRoleInfoItem.EquipItem.SetFunction(dangoAbyssRoleInfoItem.OnClickEquip);
					dangoAbyssRoleInfoItem.InActiveRedItem = new InActiveRedItem();
					list.Add(dangoAbyssRoleInfoItem.InActiveRedItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRoleInfoItem.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private EViewType CurrentViewType;

	public PluginEquipViewModel? ViewModel;

	private AttributePanel? AttributePanelInstance;

	private AttributePanel.DangoRolePluginPanel? PluginPanelInstance;

	private ButtonItem? LevelUpItem;

	private ButtonItem? EquipItem;

	private InActiveRedItem? InActiveRedItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnPluginToggleClick));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnAttributeToggleClick));
		BtnBindInfo = list2;
	}

	private void OnDataUpdate(EPluginEquipViewData key)
	{
		switch (key)
		{
		case EPluginEquipViewData.DangoId:
			OnDangoIdUpdate();
			break;
		case EPluginEquipViewData.SlotIndex:
		case EPluginEquipViewData.PluginItem:
			break;
		}
	}

	protected override void OnAfterDestroy()
	{
		ViewModel.UnBind(OnDataUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ViewModel.Bind(OnDataUpdate);
		RefreshView();
	}

	private void OnAttributeToggleClick(EToggleState toggleState)
	{
		CurrentViewType = EViewType.Attribute;
		RefreshView();
	}

	private void OnPluginToggleClick(EToggleState toggleState)
	{
		CurrentViewType = EViewType.Plugin;
		RefreshView();
	}

	private void RefreshToggleStateByCurrentViewType()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(CurrentViewType == EViewType.Plugin);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
		EToggleState val2 = (EToggleState)(CurrentViewType == EViewType.Attribute);
		GetExtendToggle(2).SetToggleState(val2, false, false, false);
	}

	public void OnDangoInfoUpdate()
	{
		RefreshView();
	}

	private void OnDangoIdUpdate()
	{
		if (ViewModel.GetDangoId() != 0)
		{
			RefreshView();
		}
	}

	public void RefreshView()
	{
		int dangoId = ViewModel.GetDangoId();
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
		RefreshName(dangoAbyssRoleData);
		RefreshEquipItem(dangoAbyssRoleData);
		RefreshInActiveRedItem(dangoAbyssRoleData);
		RefreshLevelUpItem(dangoAbyssRoleData);
		RefreshToggleStateByCurrentViewType();
		RefreshViewByViewType();
	}

	private void RefreshName(AbyssDangoRoleData? data)
	{
		if (data != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.GetName());
			LguiUtil.Instance.TrySetLocalTextNew(GetText(9), "Text_DangoLevel_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				data.GetLevel().ToString(),
				data.GetMaxLevel().ToString()
			}));
			((UUIItem)GetText(9)).SetUIActive(!data.GetIfLock());
		}
	}

	private void RefreshViewByViewType()
	{
		switch (CurrentViewType)
		{
		case EViewType.Plugin:
			RefreshPluginView();
			break;
		case EViewType.Attribute:
			RefreshAttributeView();
			break;
		}
	}

	private void RefreshPluginView()
	{
		GetItem(4).SetUIActive(true);
		GetItem(3).SetUIActive(false);
		PluginPanelInstance.Refresh();
	}

	private void RefreshAttributeView()
	{
		GetItem(4).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		AttributePanelInstance.Refresh();
	}

	private void RefreshEquipItem(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			EquipItem?.SetActive(visibility: false);
			return;
		}
		bool ifLock = data.GetIfLock();
		EquipItem.SetActive(!ifLock);
		EquipItem?.SetRedDotVisible(bVisible: false);
	}

	private void RefreshInActiveRedItem(AbyssDangoRoleData? data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			InActiveRedItem?.SetActive(visibility: false);
			return;
		}
		AbyssLittleRole value = data.GetConfig().Value;
		bool ifLock = data.GetIfLock();
		InActiveRedItem?.SetActive(ifLock);
		InActiveRedItem?.SetDetailButtonVisible(visible: false);
		InActiveRedItem?.SetText(value.UnlockDesc);
	}

	private void RefreshLevelUpItem(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			LevelUpItem?.SetActive(visibility: false);
			return;
		}
		bool ifCanLevelUp = data.GetIfCanLevelUp();
		bool ifLock = data.GetIfLock();
		LevelUpItem?.SetActive(!ifLock);
		bool dangoLevelUpRedDotById = DangoAbyssModel.Instance.GetDangoLevelUpRedDotById(data.GetId(), false);
		LevelUpItem?.SetRedDotVisible(ifCanLevelUp & dangoLevelUpRedDotById);
	}

	private void OnClickLevelUp(int _)
	{
		int dangoId = ViewModel.GetDangoId();
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssLevelUpView, dangoId);
	}

	private void OnClickEquip(int _)
	{
		ViewModel.SetSlotIndex(1);
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssPluginEquipView, ViewModel);
	}
}
