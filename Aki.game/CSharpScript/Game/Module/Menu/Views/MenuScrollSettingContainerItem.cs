using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingContainerItem : UiPanelBase, IDynamicScrollItem<MenuScrollItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleCurrentItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingContainerItem _003C_003E4__this;

		public MenuScrollItemData itemData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingContainerItem menuScrollSettingContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					}
					if (menuScrollSettingContainerItem.CurrentItem == null)
					{
						goto IL_008e;
					}
					menuScrollSettingContainerItem.CurrentItem.Clear();
					val2 = menuScrollSettingContainerItem.CurrentItem.ClearAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleCurrentItem_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_008e;
				IL_0106:
				val.GetResult();
				menuScrollSettingContainerItem.RefreshItem(menuScrollSettingContainerItem.CurrentItem, itemData);
				goto end_IL_000e;
				IL_008e:
				menuScrollSettingContainerItem.CurrentItem = menuScrollSettingContainerItem.GetCreateScrollItem(itemData);
				if (menuScrollSettingContainerItem.CurrentItem != null)
				{
					val2 = menuScrollSettingContainerItem.CurrentItem.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleCurrentItem_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0106;
				}
				end_IL_000e:;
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
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingContainerItem _003C_003E4__this;

		public UUIItem actor;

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
			MenuScrollSettingContainerItem menuScrollSettingContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = menuScrollSettingContainerItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val2, ref this);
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

	public EMenuScrollItemType? Type;

	private MenuData? Data;

	public MenuScrollItemData? MenuScrollItemData;

	private Vector2D? VectorValue;

	private MenuScrollSettingBaseItem? CurrentItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private Action<MenuScrollSettingContainerItem, EToggleState>? OnToggleStateChangedCallback;

	private Action<MenuScrollSettingContainerItem>? OnDetailPopOpenCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshMenuSetting, (Delegate)new Action<EFunction>(OnRefreshMenuSetting));
		((FMulticastScriptDelegate)GetExtendToggle(0).OnUndeterminedClicked).Clear();
		((FMulticastScriptDelegate)GetExtendToggle(0).OnStateChange).Clear();
	}

	private void OnUndeterminedClicked()
	{
		if (Data != null && Data.CanClickWhenDisable && !Data.GetEnable())
		{
			if (!Data.GetIsDetailTextVisible())
			{
				SetDetailVisible(bVisible: true);
			}
			else
			{
				SetDetailVisible(bVisible: false);
			}
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		if (Data.GetDetailPopId() > 0)
		{
			OnDetailPopOpenCallback?.Invoke(this);
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			return;
		}
		if ((int)state == 1)
		{
			TryShowClickedTips();
		}
		if (OnToggleStateChangedCallback != null)
		{
			OnToggleStateChangedCallback(this, state);
		}
	}

	public void BindOnToggleStateChangedCallback(Action<MenuScrollSettingContainerItem, EToggleState> onToggleReleasedCallback)
	{
		OnToggleStateChangedCallback = onToggleReleasedCallback;
	}

	public void BindOnDetailPopOpenCallback(Action<MenuScrollSettingContainerItem> onDetailPopOpenCallback)
	{
		OnDetailPopOpenCallback = onDetailPopOpenCallback;
	}

	private void TryShowClickedTips()
	{
		if (Data == null)
		{
			return;
		}
		string clickedTips = Data.ClickedTips;
		if (string.IsNullOrEmpty(clickedTips))
		{
			return;
		}
		MenuModel instance = MenuModel.Instance;
		foreach (KeyValuePair<int, int> item in Data.ClickedTipsMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (instance.IsInMenuDataByFunctionId((EFunction)key) && GameSettingsManager.Instance.GetCurrentValueFloat((EFunction)key) == (float)value)
			{
				GenericPromptController.Instance.ShowPromptByCode(clickedTips);
				break;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		CurrentItem?.ClearItem();
		CurrentItem = null;
		OnToggleStateChangedCallback = null;
		OnDetailPopOpenCallback = null;
		ClearData();
	}

	public void ClearItem()
	{
		ClearData();
	}

	private void ClearData()
	{
		if (VectorValue != null)
		{
			VectorValue = null;
		}
		if (Type.HasValue)
		{
			Type = null;
		}
		if (Data != null)
		{
			Data = null;
		}
		MenuScrollItemData = null;
	}

	public AUIBaseActor? GetUsingItem(MenuScrollItemData itemData)
	{
		UUIItem val = null;
		if (itemData.Type == EMenuScrollItemType.TitleItem)
		{
			val = GetItem(1);
			if (val == null)
			{
				return null;
			}
			AActor owner = ((UActorComponent)val).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		switch (itemData.Data.SetType)
		{
		case ESetType.SLIDER:
		{
			MenuData? data4 = itemData.Data;
			val = ((data4 != null && data4.NeedScale) ? GetItem(9) : GetItem(4));
			break;
		}
		case ESetType.OPTIONS:
		{
			MenuData? data3 = itemData.Data;
			val = ((data3 != null && data3.NeedScale) ? GetItem(8) : GetItem(3));
			break;
		}
		case ESetType.KEYMAP:
		{
			MenuData? data2 = itemData.Data;
			val = ((data2 != null && data2.NeedScale) ? GetItem(7) : GetItem(2));
			break;
		}
		case ESetType.BUTTON:
		{
			MenuData? data5 = itemData.Data;
			val = ((data5 != null && data5.NeedScale) ? GetItem(7) : GetItem(2));
			break;
		}
		case ESetType.DROPDOWN:
		{
			MenuData? data = itemData.Data;
			val = ((data != null && data.NeedScale) ? GetItem(10) : GetItem(5));
			break;
		}
		}
		if (val == null)
		{
			return null;
		}
		AActor owner2 = ((UActorComponent)val).GetOwner();
		return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void Update(MenuScrollItemData itemData, int index)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Type = itemData.Type;
		Data = itemData.Data;
		MenuScrollItemData = itemData;
		ResetItemActive();
		UniTaskExtensions.Forget(HandleCurrentItem(itemData));
	}

	[AsyncStateMachine(typeof(_003CHandleCurrentItem_003Ed__23))]
	private UniTask HandleCurrentItem(MenuScrollItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleCurrentItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleCurrentItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshItem(MenuScrollSettingBaseItem item, MenuScrollItemData itemData)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			return;
		}
		MenuData data = itemData.Data;
		item.SetActive(visibility: true);
		item.ExecuteUpdate(data, bGameSettingsUpdate: false);
		if (itemData.Type != EMenuScrollItemType.TitleItem)
		{
			SetItemInteractionActive(data.GetEnable());
		}
		else
		{
			SetItemInteractionActive(isActive: false);
		}
		if ((data.HasDetailText() || data.GetDetailPopId() > 0) && data.GetEnable())
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)((data != null && data.GetIsDetailTextVisible()) ? 1 : 0), false, false, false);
			}
		}
	}

	private MenuScrollSettingBaseItem? GetCreateScrollItem(MenuScrollItemData itemData)
	{
		if (itemData.Type == EMenuScrollItemType.TitleItem)
		{
			return CreateScrollItem(1, () => new MenuScrollSettingTitleItem());
		}
		switch (itemData.Data.SetType)
		{
		case ESetType.SLIDER:
		{
			MenuData? data2 = itemData.Data;
			return CreateScrollItem((data2 != null && data2.NeedScale) ? 9 : 4, () => new MenuScrollSettingSliderItem());
		}
		case ESetType.OPTIONS:
		{
			MenuData? data3 = itemData.Data;
			return CreateScrollItem((data3 != null && data3.NeedScale) ? 8 : 3, () => new MenuScrollSettingSwitchItem());
		}
		case ESetType.BUTTON:
		{
			MenuData? data4 = itemData.Data;
			return CreateScrollItem((data4 != null && data4.NeedScale) ? 7 : 2, () => new MenuScrollSettingButtonItem());
		}
		case ESetType.DROPDOWN:
		{
			MenuData? data = itemData.Data;
			return CreateScrollItem((data != null && data.NeedScale) ? 10 : 5, () => new MenuScrollSettingDropDown());
		}
		default:
			return null;
		}
	}

	private TItem CreateScrollItem<TItem>(int name, Func<TItem> alloc) where TItem : MenuScrollSettingBaseItem
	{
		TItem val = alloc();
		val.Initialize(GetItem(name), FireSaveMenuChange, PlayLevelSequenceByName);
		return val;
	}

	private void RefreshData()
	{
		if (CurrentItem != null)
		{
			CurrentItem.ExecuteUpdate(Data, bGameSettingsUpdate: true);
			MenuScrollItemData? menuScrollItemData = MenuScrollItemData;
			if (menuScrollItemData == null || menuScrollItemData.Type != EMenuScrollItemType.TitleItem)
			{
				SetItemInteractionActive(Data.GetEnable());
			}
			else
			{
				SetItemInteractionActive(isActive: false);
			}
		}
	}

	private void ResetItemActive()
	{
		GetItem(1).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	private void OnRefreshMenuSetting(EFunction functionId)
	{
		if (Data != null && (Data.FunctionId == functionId || (Data.OptionsNameSourceFunctionId != 0 && Data.OptionsNameSourceFunctionId == (int)functionId)))
		{
			RefreshData();
		}
	}

	private void SetItemInteractionActive(bool isActive)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (isActive)
		{
			if ((int)extendToggle.GetToggleState() == 1)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			((UUISelectableComponent)extendToggle).SetSelfInteractive(true);
		}
		else
		{
			MenuScrollItemData? menuScrollItemData = MenuScrollItemData;
			bool selfInteractive = menuScrollItemData == null || menuScrollItemData.Type != EMenuScrollItemType.TitleItem;
			extendToggle.SetToggleState((EToggleState)2, false, false, false);
			((UUISelectableComponent)extendToggle).SetSelfInteractive(selfInteractive);
		}
		if (Type == EMenuScrollItemType.TitleItem || CurrentItem == null)
		{
			return;
		}
		CurrentItem.SetInteractionActive(isActive);
		if (!isActive)
		{
			MenuData? data = Data;
			if (data != null && data.CanClickWhenDisable)
			{
				SetDetailVisible(Data.GetIsDetailTextVisible());
				return;
			}
		}
		if (!isActive)
		{
			CurrentItem.SetDetailVisible(bVisible: false);
		}
	}

	private void PlayLevelSequenceByName(string val)
	{
		LevelSequencePlayer.PlayLevelSequenceByName(val);
	}

	private void FireSaveMenuChange(float val)
	{
		int targetValue = (int)val;
		if (Data.FunctionId == EFunction.RayTracing)
		{
			TryPlayConfirmBoxForRayTracing(targetValue);
		}
		else if (Data.FunctionId == EFunction.NVIDIADLSSFG)
		{
			TryPlayConfirmBoxForDlssFg(targetValue);
		}
		else if (Data.FunctionId == EFunction.Vulkan)
		{
			TryPlayConfirmBoxForVulkan(targetValue);
		}
		else if (Data.FunctionId == EFunction.HIGHESTFPS)
		{
			TryPlayConfirmBoxForHighestFps(targetValue);
		}
		else if (Data.FunctionId == EFunction.HDR)
		{
			TryPlayConfirmBoxForHdr(targetValue);
		}
		else if (Data.FunctionId == EFunction.AnisoLevel)
		{
			TryPlayConfirmBoxForAnisoLevel(targetValue);
		}
		else if (Data.FunctionId == EFunction.NIAGARAQUALITY)
		{
			TryPlayConfirmBoxForNiagaraQuality(targetValue);
		}
		else
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, val);
		}
	}

	private void BuildThenShowConfirmBoxForRayTracing(EConfirmBoxConfigId confirmBoxId)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(confirmBoxId);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
		});
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void TryPlayConfirmBoxForRayTracing(int targetValue)
	{
		if (GameSettingsDeviceRender.Instance.IsDxr1_1NotSupported() && targetValue > 0)
		{
			BuildThenShowConfirmBoxForRayTracing(EConfirmBoxConfigId.Dxr1_1NotSupported);
			return;
		}
		if (GameSettingsDeviceRender.Instance.IsDriverNeedUpdateForRayTracing() && targetValue > 0)
		{
			BuildThenShowConfirmBoxForRayTracing(EConfirmBoxConfigId.GpuDriverVersionLowForRayTracing);
			return;
		}
		int? dataCacheOrCurValue = MenuModel.Instance.GetDataCacheOrCurValue(Data.FunctionId);
		MenuModel.Instance.NeedRayTracingSubChange = dataCacheOrCurValue + targetValue == 1;
		if (dataCacheOrCurValue == 0 && targetValue == 1 && !MenuModel.Instance.IsRayTracingOpenChecked)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RayTracingOn);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				MenuModel.Instance.IsRayTracingOpenChecked = true;
				MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
		}
	}

	private void TryPlayConfirmBoxForDlssFg(int targetValue)
	{
		if (targetValue > 0 && GameSettingsDeviceRender.Instance.IsDlss3HardwareSchedulingDisabled())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DlssFrameGenerateInvalid);
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
			});
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
			});
			confirmBoxDataNew.SetCloseFunction(() =>
			{
				MenuController.Instance.HandleFireSaveMenuChange(Data, 0f);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
		}
	}

	private void TryPlayConfirmBoxForHdr(int targetValue)
	{
		MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
	}

	private void TryPlayConfirmBoxForAnisoLevel(int targetValue)
	{
		if (targetValue > 0 && !MenuModel.Instance.IsAnisoLevelOpenChecked)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RayTracingOn);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			MenuModel.Instance.IsAnisoLevelOpenChecked = true;
		}
		MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
	}

	private void TryPlayConfirmBoxForNiagaraQuality(int targetValue)
	{
		MenuData menuData = Data;
		if (MenuModel.Instance.GetDataCacheOrCurValue(menuData.FunctionId) == targetValue)
		{
			return;
		}
		if (UKismetSystemLibrary.GetConsoleVariableIntValue("fx.Niagara.RuntimeStripByQuality") != 1)
		{
			MenuController.Instance.HandleFireSaveMenuChange(menuData, targetValue);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RayTracingOn);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			MenuController.Instance.HandleFireSaveMenuChange(menuData, targetValue);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void TryPlayConfirmBoxForVulkan(int targetValue)
	{
		if (targetValue > 0 && !MenuModel.Instance.IsVulkanOpenChecked)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VulkanOn);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			MenuModel.Instance.IsVulkanOpenChecked = true;
		}
		MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
	}

	private void TryPlayConfirmBoxForHighestFps(int targetValue)
	{
		if (MenuController.Instance.NeedRedMagicFpsConfirmBox(targetValue))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RedMagic90Fps);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		MenuController.Instance.HandleFireSaveMenuChange(Data, targetValue);
	}

	public void SetDetailVisible(bool bVisible)
	{
		if (CurrentItem != null)
		{
			CurrentItem.SetDetailVisible(bVisible);
		}
	}

	public MenuData? GetMenuData()
	{
		return Data;
	}

	public void SetSelected(bool bSelected)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}
}
