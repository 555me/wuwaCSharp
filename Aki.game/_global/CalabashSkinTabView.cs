using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Skin.Skip;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashSkinTabView : UiTabViewBase
{
	private enum EComponentDefine
	{
		TopAndRightItem,
		GridLayout,
		GridItem,
		HideUiToggle,
		ConfirmBtn,
		ObtainLayout,
		ObtainItem,
		CalabashName,
		CalabashDesc,
		Draggable
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashSkinTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashSkinTabView calabashSkinTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = calabashSkinTabView.GridLayout.RefreshByDataAsync(calabashSkinTabView.ViewModel.GetSkinDataList());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCalabashConfirmClick_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashSkinTabView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashSkinTabView calabashSkinTabView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				if (calabashSkinTabView.TimeHandler == null)
				{
					if (SkinController.Instance.CheckCanWearSkinAndShowTip())
					{
						val = CalabashSkinController.Instance.RequestCalabashSkinTakeOn(calabashSkinTabView.ViewModel.GetSelectedSkinId()).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnCalabashConfirmClick_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_0098;
					}
					calabashSkinTabView.CreateTimeHandler();
				}
				goto end_IL_000e;
				IL_0098:
				if (val.GetResult())
				{
					calabashSkinTabView.ViewModel.SetEquipSkinId(calabashSkinTabView.ViewModel.GetSelectedSkinId());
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

	private SkinRootViewModel RootViewModel;

	private CalabashSkinViewProxy ViewModel;

	protected GenericLayout<CalabashSkinGridItem, CalabashSkinData> GridLayout;

	protected GenericLayout<SkinObtainItem, ISkinSkipData> ObtainLayout;

	protected SkeletalObserverHandle? HuluObserver;

	protected TsUiSceneRoleActor? TsUiSceneRoleActor;

	protected UUIDraggableComponent Draggable;

	protected TimerHandle? TimeHandler;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIDraggableComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnCalabashHideUiClick));
		num++;
		span2[num] = (4, new Action(OnCalabashConfirmBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		RootViewModel = ExtraParams as SkinRootViewModel;
		ViewModel = new CalabashSkinViewProxy();
		ViewModel.Init(RootViewModel.ViewData);
		ViewModel.SetGetDragItemFunc(GetDragItem);
		ViewModel.Bind(OnViewModelUpdate);
		Draggable = GetDraggable(9);
		((ULGUIBehaviour)Draggable).RootUIComp.Get().SetUIActive(false);
		InitGrid();
		InitHuluObserver();
		TsUiSceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		UUILayoutBase? layoutBase = GetLayoutBase(5);
		Func<SkinObtainItem> gridProxyCreateFunction = InitObtainItem;
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		ObtainLayout = new GenericLayout<SkinObtainItem, ISkinSkipData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	protected override void OnBeforeShow()
	{
		RootViewModel.SetModelState(EModelStateInSkinView.ShowCalabash);
		UpdateSelectedGrid();
		TryPushCamera();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__12))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	protected override void OnBeforeHide()
	{
		HideHuluObserver();
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
		ReleaseHuluObserver();
		RemoveTimeHandler();
	}

	private void InitGrid()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(1);
		Func<CalabashSkinGridItem> gridProxyCreateFunction = InitGridItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		GridLayout = new GenericLayout<CalabashSkinGridItem, CalabashSkinData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private CalabashSkinGridItem InitGridItem()
	{
		CalabashSkinGridItem calabashSkinGridItem = new CalabashSkinGridItem();
		calabashSkinGridItem.BindOnExtendToggleStateChanged(OnCalabashGridItemClick);
		calabashSkinGridItem.BindOnCanExecuteChange(ViewModel.CalabashGridItemCanExecuteChange);
		return calabashSkinGridItem;
	}

	private SkinObtainItem InitObtainItem()
	{
		return new SkinObtainItem();
	}

	private void InitHuluObserver()
	{
		HuluObserver = UiSceneManager.Instance.InitHuluObserver();
		UiModelBase? model = HuluObserver.Model;
		model.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag("TerminalCase");
		model.CheckGetComponent<UiModelDataComponent>()?.SetLoadingIconFollowState(state: false);
	}

	private void HideHuluObserver()
	{
		if (HuluObserver != null)
		{
			UiSceneManager.Instance.HideObserver(HuluObserver, "ShowHideWeaponEffect");
		}
	}

	private void ShowHuluObserver(int skinId)
	{
		CalabashSkinController.Instance.SelectedCalabashSkinChange(skinId, RootViewModel.RoleId, HuluObserver?.Model);
	}

	public void SwitchHuluRotate(bool needStop)
	{
		UiModelRotateComponent uiModelRotateComponent = HuluObserver?.Model?.CheckGetComponent<UiModelRotateComponent>();
		if (needStop)
		{
			uiModelRotateComponent?.StopRotate();
		}
		else
		{
			uiModelRotateComponent?.StartRotate();
		}
	}

	public void ReleaseHuluObserver()
	{
		if (HuluObserver != null)
		{
			UiSceneManager.Instance.HideObserverWithCallback(HuluObserver, "ShowHideWeaponEffect", (SkeletalObserverHandle observer) =>
			{
				UiSceneManager.Instance.DestroyHuluObserver();
			});
		}
	}

	public void HideView()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)Draggable).RootUIComp.Get().SetUIActive(true);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RootViewModel.SetRootUiVisible(visible: false);
		RootViewModel.SetMoveGamepadKeyTipActive(isMoveGamepadKeyTipActive: true);
	}

	public void ShowView()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		RootViewModel.SetMoveGamepadKeyTipActive(isMoveGamepadKeyTipActive: false);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RootViewModel.SetRootUiVisible(visible: true);
		((ULGUIBehaviour)Draggable).RootUIComp.Get().SetUIActive(false);
	}

	public void SelectedGrid(int index)
	{
		GridLayout.DeselectCurrentGridProxy();
		GridLayout.SelectGridProxy(index, fireEvent: true);
	}

	public void RefreshText(string name, string bgDescription)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(7), name);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), bgDescription);
	}

	public void RefreshConfirmBox(bool isSame)
	{
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!isSame);
		}
	}

	public void RefreshGridSelect(int lastIndex, int nowIndex)
	{
		GridLayout.GetLayoutItemByIndex(lastIndex)?.RefreshVisible();
		GridLayout.GetLayoutItemByIndex(nowIndex)?.RefreshVisible();
	}

	public void RefreshBottom(CalabashSkinData data, bool isSame)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		bool isLock = data.GetIsLock();
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isLock);
		}
		ObtainLayout.SetActive(isLock);
		if (isLock)
		{
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(data.SkinId);
			List<ISkinSkipData> skinSkipDataList = RootViewModel.GetSkinSkipDataList(data.SkinId, calabashSkinConfig.ItemAccess());
			ObtainLayout.SetActive(skinSkipDataList.Count != 0);
			if (skinSkipDataList.Count > 0)
			{
				ObtainLayout.RefreshByData(skinSkipDataList);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(4);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(!isSame);
			}
		}
	}

	public void ShowEquipTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("TerminalSkin_Change_Success");
	}

	public void SwitchHuluObserver(int skinId)
	{
		CalabashSkinController.Instance.SelectedCalabashSkinChange(skinId, RootViewModel.RoleId, HuluObserver?.Model);
	}

	public void RefreshMainRoleHulu()
	{
		(TsUiSceneRoleActor.Model?.GetComponent<UiRoleHuluComponent>())?.Refresh();
	}

	private void OnViewModelUpdate(ECalabashSkinViewData data)
	{
		switch (data)
		{
		case ECalabashSkinViewData.EquipSkinId:
		{
			int dataIndexBySkinId = ViewModel.GetDataIndexBySkinId(ViewModel.PrevEquipSkinId);
			int dataIndexBySkinId2 = ViewModel.GetDataIndexBySkinId(ViewModel.GetSelectedSkinId());
			RefreshGridSelect(dataIndexBySkinId, dataIndexBySkinId2);
			RefreshConfirmBox(isSame: true);
			ShowEquipTips();
			RefreshMainRoleHulu();
			break;
		}
		case ECalabashSkinViewData.SelectedSkinId:
		{
			int selectedSkinId = ViewModel.GetSelectedSkinId();
			UpdateSelectedGrid();
			SwitchHuluObserver(selectedSkinId);
			break;
		}
		}
	}

	private UUIDraggableComponent GetDragItem()
	{
		return GetDraggable(9);
	}

	private void UpdateSelectedGrid()
	{
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		int dataIndexBySkinId = ViewModel.GetDataIndexBySkinId(selectedSkinId);
		CalabashSkinData skinDataByIndex = ViewModel.GetSkinDataByIndex(dataIndexBySkinId);
		RefreshBottom(skinDataByIndex, ViewModel.GetEquipSkinId() == selectedSkinId);
		RefreshText(skinDataByIndex.Name, skinDataByIndex.Description);
		SelectedGrid(dataIndexBySkinId);
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetViewName() == EUiTabViewName.CalabashSkinTabView && ViewModel.NeedLoadModel)
		{
			ViewModel.NeedLoadModel = false;
			ShowHuluObserver(ViewModel.GetSelectedSkinId());
		}
	}

	private void OnCalabashHideUiClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ShowView();
			RootViewModel.SetRootUiVisible(visible: true);
			SwitchHuluRotate(needStop: false);
			UnbindCameraInput();
			ResetCamera();
		}
		else
		{
			HideView();
			RootViewModel.SetRootUiVisible(visible: false);
			SwitchHuluRotate(ViewModel.NeedStopRotate);
			BindCameraInput();
		}
	}

	private void OnCalabashConfirmBtnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnCalabashConfirmClick());
	}

	[AsyncStateMachine(typeof(_003COnCalabashConfirmClick_003Ed__41))]
	private UniTask OnCalabashConfirmClick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCalabashConfirmClick_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCalabashConfirmClick_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCalabashGridItemClick(MediumItemGridExtendCallback parameters)
	{
		int skinId = (parameters.Data as CalabashSkinData).SkinId;
		ViewModel.SetSelectedSkinId(skinId);
	}

	private void CreateTimeHandler()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (TimeHandler == null)
		{
			TimeHandler = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				TimeHandler = null;
			}), (float)ViewModel.FailRequestCd, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RemoveTimeHandler()
	{
		if (TimeHandler != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeHandler);
			TimeHandler = null;
		}
	}

	private void BindCameraInput()
	{
		UiCameraInputBindingData calabashSkinTabCameraInputData = ViewModel.GetCalabashSkinTabCameraInputData();
		RootViewModel.ConfigureCameraInput(calabashSkinTabCameraInputData);
		RootViewModel.BindCameraInput();
	}

	private void UnbindCameraInput()
	{
		RootViewModel.UnbindCameraInput();
	}

	public void ResetCamera()
	{
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleDataByView(EUiTabViewName.CalabashSkinTabView);
		UiCameraModel.Instance.PushCameraHandle(handleData, blend: true, playSequence: true, "1001");
	}

	public void TryPushCamera()
	{
		ViewModel.NeedLoadModel = true;
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleDataByView(EUiTabViewName.CalabashSkinTabView);
		UiCameraModel.Instance.PushCameraHandle(handleData, blend: true, playSequence: true, "10010");
	}
}
