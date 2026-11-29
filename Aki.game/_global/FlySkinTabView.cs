using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FlySkinTabView : UiTabViewBase
{
	private enum EComponent
	{
		TopAndRightItem,
		GridLayout,
		GridItem,
		SwitchShowToggle,
		ConfirmBtnItem,
		ObtainLayout,
		ObtainItem,
		TitleText,
		SubTitleText,
		DescText,
		ApplyToAllToggle,
		ApplyToAllHelpBtn,
		ParaglidingTabItem,
		SoarWingTabItem,
		ConfirmBtnAndApplyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlySkinTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlySkinTabView flySkinTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					flySkinTabView.ConfirmBtnItem = new ButtonItem();
					flySkinTabView.ParaglidingTabItem = new FlySkinChildTabItem();
					flySkinTabView.SoarWingTabItem = new FlySkinChildTabItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						flySkinTabView.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)flySkinTabView.GetItem(4)).GetOwner()),
						flySkinTabView.ParaglidingTabItem.CreateThenShowByActorAsync(((UActorComponent)flySkinTabView.GetItem(12)).GetOwner()),
						flySkinTabView.SoarWingTabItem.CreateThenShowByActorAsync(((UActorComponent)flySkinTabView.GetItem(13)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				flySkinTabView.ConfirmBtnItem.SetFunction(flySkinTabView.OnConfirmBtnClick);
				flySkinTabView.ParaglidingTabItem.Update(EFlySkinType.Paragliding);
				flySkinTabView.SoarWingTabItem.Update(EFlySkinType.SoarWing);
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

	private FlySkinTabViewModel FlySkinTabViewModel;

	protected GenericLayout<FlySkinGridItem, FlySkinGridData> GridLayout;

	protected GenericLayout<FlySkinObtainItem, IFlySkinGetWayData> ObtainLayout;

	private ButtonItem ConfirmBtnItem;

	private FlySkinChildTabItem ParaglidingTabItem;

	private FlySkinChildTabItem SoarWingTabItem;

	private FlySkinChildTabItem SelectedTabItem;

	private double LastClickTimeStamp;

	private bool CanPushCamera;

	private string WaitCameraId;

	private bool CanLoadModel;

	public SkeletalObserverHandle GliderObserver;

	protected override void OnRegisterComponent()
	{
		RootViewModel = ExtraParams as SkinRootViewModel;
		FlySkinTabViewModel = new FlySkinTabViewModel();
		FlySkinTabViewModel.Init(RootViewModel.ViewData);
		int num = 15;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action(OnApplyToAllHelpBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ParaglidingTabItem.SetItemToggleState((EToggleState)0, false);
		SoarWingTabItem.SetItemToggleState((EToggleState)0, false);
		SelectedTabItem = null;
		FlySkinTabViewModel.ResetSelectedTab();
		ParaglidingTabItem.AddItemToggleStateChange(OnParaglidingTabToggleStateChange);
		SoarWingTabItem.AddItemToggleStateChange(OnSoarWingTabToggleStateChange);
		ParaglidingTabItem.SetCanItemToggleStateChange(CanTabToggleChange);
		SoarWingTabItem.SetCanItemToggleStateChange(CanTabToggleChange);
		GetExtendToggle(3).OnStateChange.Add((Action<EToggleState>)OnSwitchShowToggleStateChange);
		GetExtendToggle(10).OnStateChange.Add((Action<EToggleState>)OnApplyToAllToggleStateChange);
		UUILayoutBase? layoutBase = GetLayoutBase(1);
		Func<FlySkinGridItem> gridProxyCreateFunction = InitGridItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		GridLayout = new GenericLayout<FlySkinGridItem, FlySkinGridData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUILayoutBase? layoutBase2 = GetLayoutBase(5);
		Func<FlySkinObtainItem> gridProxyCreateFunction2 = InitObtainItem;
		AActor owner2 = ((UActorComponent)GetItem(6)).GetOwner();
		ObtainLayout = new GenericLayout<FlySkinObtainItem, IFlySkinGetWayData>(layoutBase2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		FlySkinTabViewModel.Bind(OnViewModelUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		FlySkinTabViewModel.UnBind(OnViewModelUpdate);
		DestroyGliderObserver();
	}

	protected override void OnBeforeShow()
	{
		InitGliderObserver();
		LastClickTimeStamp = 0.0;
		CanLoadModel = false;
		RootViewModel.SetModelState(EModelStateInSkinView.ShowGlider);
		int selectedFlySkinId = FlySkinTabViewModel.SelectedFlySkinId;
		int selectedSkinId = ((selectedFlySkinId == -1) ? FlySkinModel.Instance.GetRoleEquipParaglidingSkinId(FlySkinTabViewModel.RoleDataId) : selectedFlySkinId);
		EFlySkinTab valueOrDefault = FlySkinTabViewModel.GetSelectedTab().GetValueOrDefault();
		UpdateViewContext context = new UpdateViewContext
		{
			Tab = valueOrDefault,
			SelectedSkinId = selectedSkinId,
			UiShowState = true,
			IsApplyToAll = false
		};
		UpdateView(context);
	}

	protected override void OnAfterShow()
	{
		CanPushCamera = true;
		TryPushCamera();
		TryBindCameraInput();
	}

	private void HideModelWithEffect()
	{
		UiModelBase uiModelBase = GliderObserver?.Model;
		if (uiModelBase != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
			UiModelDataComponent? uiModelDataComponent = uiModelBase?.CheckGetComponent<UiModelDataComponent>();
			if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
			{
				EFlySkinType selectedFlySkinType = FlySkinTabViewModel.SelectedFlySkinType;
				string flySkinSpawnEffectId = SkinConfig.Instance.GetFlySkinSpawnEffectId(selectedFlySkinType);
				UiModelUtil.Instance.PlayEffectOnRoot(uiModelBase, flySkinSpawnEffectId);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		ResetAll();
	}

	private void OnSkinRootViewDestroy()
	{
		ResetAll();
	}

	private void ResetAll()
	{
		WaitCameraId = null;
		CanLoadModel = false;
		CanPushCamera = false;
		HideModelWithEffect();
		RootViewModel.UnbindCameraInput();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRoleFlySkinChange, (Delegate)new Action<int, EFlySkinType, int, int>(OnRoleFlySkinChange));
		EventSystem.Instance.Add(EEventName.OnFlySkinEquipResponse, (Delegate)new Action<int, int>(OnFlySkinEquipResponse));
		EventSystem.Instance.Add(EEventName.OnFlySkinUnLoadResponse, (Delegate)new Action<int, int>(OnFlySkinUnLoadResponse));
		EventSystem.Instance.Add(EEventName.OnFlySkinEquipToAllRoleResponse, (Delegate)new Action<IReadOnlyList<RoleFlySkinChange>>(OnFlySkinEquipToAllRoleResponse));
		EventSystem.Instance.Add(EEventName.OnFlySkinAllUnLoadResponse, (Delegate)new Action<EFlySkinType>(OnFlySkinAllUnLoadResponse));
		EventSystem.Instance.Add(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		EventSystem.Instance.Add(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleFlySkinChange, (Delegate)new Action<int, EFlySkinType, int, int>(OnRoleFlySkinChange));
		EventSystem.Instance.Remove(EEventName.OnFlySkinEquipResponse, (Delegate)new Action<int, int>(OnFlySkinEquipResponse));
		EventSystem.Instance.Remove(EEventName.OnFlySkinUnLoadResponse, (Delegate)new Action<int, int>(OnFlySkinUnLoadResponse));
		EventSystem.Instance.Remove(EEventName.OnFlySkinEquipToAllRoleResponse, (Delegate)new Action<IReadOnlyList<RoleFlySkinChange>>(OnFlySkinEquipToAllRoleResponse));
		EventSystem.Instance.Remove(EEventName.OnFlySkinAllUnLoadResponse, (Delegate)new Action<EFlySkinType>(OnFlySkinAllUnLoadResponse));
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		EventSystem.Instance.Remove(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
	}

	private void InitGliderObserver()
	{
		UiSceneManager.Instance.InitGliderSkeletalHandle();
		SkeletalObserverHandle gliderSkeletalHandle = UiSceneManager.Instance.GetGliderSkeletalHandle();
		gliderSkeletalHandle.Model.CheckGetComponent<UiModelActorComponent>().SetTransformByTag(FlySkinDefine.DEFAULT_FLY_SKIN_CASE);
		GliderObserver = gliderSkeletalHandle;
	}

	private void DestroyGliderObserver()
	{
		UiSceneManager.Instance.DestroyGliderSkeletalHandle();
		GliderObserver = null;
	}

	public void UpdateView(UpdateViewContext context)
	{
		UpdateIsApplyToAll(context.IsApplyToAll);
		UpdateUiShowState(context.UiShowState, resetCamera: false);
		SelectTab(context.Tab, context.SelectedSkinId);
	}

	public void SelectTab(EFlySkinTab tab, int skinId)
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		flySkinTabViewModel.SelectTab(tab);
		flySkinTabViewModel.SelectGridByIndex(FlySkinTabViewModel.GetGridIndexBySkinId(skinId).GetValueOrDefault());
	}

	public void SelectGridByIndex(int gridIndex)
	{
		FlySkinTabViewModel.SelectGridByIndex(gridIndex);
		GridLayout.SelectGridProxy(gridIndex);
		OnGridSelected();
	}

	public void OnGridSelected()
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		FlySkinGridData selectedGridData = flySkinTabViewModel.SelectedGridData;
		bool flag = selectedGridData?.GetIsLock() ?? true;
		ObtainLayout.SetActive(flag);
		if (flag)
		{
			ObtainLayout.RefreshByData(flySkinTabViewModel.GetWayDataList);
		}
		RefreshConfirmBtnState();
		LguiUtil.Instance.SetLocalTextNew(GetText(7), selectedGridData.GetName());
		LguiUtil.Instance.SetLocalTextNew(GetText(8), selectedGridData.GetTypeDescription());
		LguiUtil.Instance.SetLocalTextNew(GetText(9), selectedGridData.GetDescription());
		TryLoadModel();
	}

	public void TryLoadModel()
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		UiModelBase uiModelBase = GliderObserver?.Model;
		if (uiModelBase == null)
		{
			return;
		}
		if (!CanLoadModel)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
			uiModelBase.CheckGetComponent<UiModelActorComponent>().SetTransformByTag(flySkinTabViewModel.ModelCase);
			return;
		}
		SkinConfig instance = SkinConfig.Instance;
		EFlySkinType selectedFlySkinType = flySkinTabViewModel.SelectedFlySkinType;
		FlySkinGridData selectedGridData = flySkinTabViewModel.SelectedGridData;
		string standAnimPath = selectedGridData.GetStandAnimPath();
		string flySkinSpawnEffectId = instance.GetFlySkinSpawnEffectId(selectedFlySkinType);
		string flySkinSpawnMaterialController = instance.GetFlySkinSpawnMaterialController(selectedFlySkinType);
		string effectPath = EffectUtil.GetEffectPath(flySkinSpawnEffectId);
		string changeMaterialControllerPath = EffectUtil.GetEffectPath(flySkinSpawnMaterialController);
		List<string> extraResourceList = new List<string> { standAnimPath, effectPath, changeMaterialControllerPath };
		UiModelLoadComponent loadComponent = uiModelBase.CheckGetComponent<UiModelLoadComponent>();
		uiModelBase.CheckGetComponent<UiModelActorComponent>().SetTransformByTag(flySkinTabViewModel.ModelCase);
		Action loadFinishCallBack = () =>
		{
			UiModelBase uiModelBase2 = GliderObserver?.Model;
			if (uiModelBase2 != null)
			{
				UiModelUtil.Instance.SetVisible(uiModelBase2, visible: true);
				UObject? obj = loadComponent?.GetLoadedResource(standAnimPath);
				UAnimationAsset val = (UAnimationAsset)(object)((obj is UAnimationAsset) ? obj : null);
				if (val == null)
				{
					Log.Instance.Error((ELogModule)40, (ELogAuthor)44, "[FlySkin] 飞行皮肤待机动画预加载失败", default(ReadOnlySpan<(string, object)>));
				}
				uiModelBase2.CheckGetComponent<UiModelAnimationComponent>().PlayAnimation(val);
				UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = uiModelBase2.CheckGetComponent<UiModelRenderingMaterialComponent>();
				if (loadComponent.GetLoadedResource(changeMaterialControllerPath) is PD_CharacterControllerData_C data)
				{
					uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data);
				}
				UiModelUtil.Instance.PlayEffectOnRoot(uiModelBase2, "GliderEffect");
			}
		};
		loadComponent.LoadModelByModelId(selectedGridData.GetModelId(), waitMeshStreaming: true, loadFinishCallBack, extraResourceList);
	}

	public void UpdateUiShowState(bool state, bool resetCamera)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FlySkinTabViewModel.SetUiShowState(state);
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(3).SetToggleState(val, false, false, false);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		RootViewModel.SetCaptionItemActive(state);
		RootViewModel.NotifyGamePadKeyTipRefresh();
		if (state)
		{
			RootViewModel.UnbindCameraInput();
		}
		else
		{
			RootViewModel.BindCameraInput();
		}
		if (state & resetCamera)
		{
			TryPushCamera();
		}
	}

	public void UpdateIsApplyToAll(bool isApplyToAll)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FlySkinTabViewModel.SetIsApplyToAll(isApplyToAll);
		EToggleState val = (EToggleState)(isApplyToAll ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(10);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	public void RefreshConfirmBtnState()
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		bool flag = flySkinTabViewModel.SelectedGridData?.GetIsLock() ?? true;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (!flag)
		{
			int selectedFlySkinId = flySkinTabViewModel.SelectedFlySkinId;
			EFlySkinType selectedFlySkinType = flySkinTabViewModel.SelectedFlySkinType;
			int roleDataId = flySkinTabViewModel.RoleDataId;
			bool flag2 = flySkinTabViewModel.IsApplyToAll || !FlySkinModel.Instance.CheckRoleEquipFlySkin(roleDataId, selectedFlySkinId, selectedFlySkinType);
			ConfirmBtnItem.SetEnableClick(flag2);
			string flySkinEquipBtnTextId = SkinConfig.Instance.GetFlySkinEquipBtnTextId(selectedFlySkinType, flag2);
			ConfirmBtnItem.SetLocalTextNew(flySkinEquipBtnTextId);
		}
	}

	private void TryPushCamera()
	{
		if (CanPushCamera)
		{
			string handleName = (WaitCameraId = SkinConfig.Instance.GetFlySkinModelCameraId(FlySkinTabViewModel.SelectedFlySkinType));
			UiCameraModel.Instance.PushCameraHandleByHandleName(handleName, blend: true, playSequence: true, "10010");
		}
	}

	private void TryBindCameraInput()
	{
		if (GliderObserver?.Model != null)
		{
			UiCameraInputBindingData flySkinTabCameraInputData = FlySkinTabViewModel.GetFlySkinTabCameraInputData(RootViewModel.GetDragItem());
			RootViewModel.ConfigureCameraInput(flySkinTabCameraInputData);
			RootViewModel.BindCameraInput();
		}
	}

	public void ChangeSelectedTab(EFlySkinTab tab)
	{
		int roleEquipFlySkinId = FlySkinModel.Instance.GetRoleEquipFlySkinId(FlySkinTabViewModel.RoleDataId, FlySkinDefine.flySkinTabToType[tab]);
		SelectTab(tab, roleEquipFlySkinId);
	}

	protected bool CanTabToggleChange()
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (LastClickTimeStamp == 0.0 || Time.Instance.Now - LastClickTimeStamp >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private void OnParaglidingTabToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ChangeSelectedTab(EFlySkinTab.ParaglidingTab);
			LastClickTimeStamp = Time.Instance.Now;
		}
	}

	private void OnSoarWingTabToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ChangeSelectedTab(EFlySkinTab.SoarWingTab);
			LastClickTimeStamp = Time.Instance.Now;
		}
	}

	public FlySkinChildTabItem GetTabItem(EFlySkinTab type)
	{
		return type switch
		{
			EFlySkinTab.ParaglidingTab => ParaglidingTabItem, 
			EFlySkinTab.SoarWingTab => SoarWingTabItem, 
			_ => null, 
		};
	}

	private void OnSwitchShowToggleStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		UpdateUiShowState((int)state == 1, resetCamera: true);
	}

	private void OnApplyToAllToggleStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		UpdateIsApplyToAll((int)state == 1);
		RefreshConfirmBtnState();
	}

	private FlySkinGridItem InitGridItem()
	{
		FlySkinGridItem flySkinGridItem = new FlySkinGridItem();
		flySkinGridItem.BindOnExtendToggleStateChanged(GridItemClick);
		flySkinGridItem.BindOnCanExecuteChange(GridItemCanExecuteChange);
		return flySkinGridItem;
	}

	private void GridItemClick(MediumItemGridExtendCallback parameters)
	{
		int skinId = (parameters.Data as FlySkinGridData).SkinId;
		int? gridIndexBySkinId = FlySkinTabViewModel.GetGridIndexBySkinId(skinId);
		if (gridIndexBySkinId.HasValue)
		{
			SelectGridByIndex(gridIndexBySkinId.Value);
		}
	}

	private bool GridItemCanExecuteChange(object parameters, bool result, EToggleState state)
	{
		int skinId = (parameters as FlySkinGridData).SkinId;
		return FlySkinTabViewModel.SelectedFlySkinId != skinId;
	}

	private FlySkinObtainItem InitObtainItem()
	{
		return new FlySkinObtainItem();
	}

	private void OnApplyToAllHelpBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FlySkinApplyHelp);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnConfirmBtnClick(int state)
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		int skinId = flySkinTabViewModel.SelectedFlySkinId;
		EFlySkinType skinType = flySkinTabViewModel.SelectedFlySkinType;
		int roleDataId = flySkinTabViewModel.RoleDataId;
		if (flySkinTabViewModel.IsApplyToAll)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FlySkinApplyToAll);
			Action value = () =>
			{
				if (skinId == 0)
				{
					FlySkinController.Instance.FlySkinAllUnLoadRequest(skinType);
				}
				else
				{
					FlySkinController.Instance.FlySkinWearAllRoleRequest(skinId);
				}
				UpdateIsApplyToAll(isApplyToAll: false);
				RefreshConfirmBtnState();
			};
			confirmBoxDataNew.FunctionMap.Add(2, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (skinId == 0)
		{
			int roleEquipFlySkinId = FlySkinModel.Instance.GetRoleEquipFlySkinId(roleDataId, skinType);
			FlySkinController.Instance.FlySkinUnLoadRequest(roleDataId, roleEquipFlySkinId);
		}
		else
		{
			FlySkinController.Instance.FlySkinWearRequest(roleDataId, skinId);
		}
	}

	private void OnRoleFlySkinChange(int roleDataId, EFlySkinType skinType, int oldSkinId, int newSkinId)
	{
		FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
		if (skinType == flySkinTabViewModel.SelectedFlySkinType && roleDataId == flySkinTabViewModel.RoleDataId)
		{
			int? gridIndexBySkinId = flySkinTabViewModel.GetGridIndexBySkinId(oldSkinId);
			if (gridIndexBySkinId.HasValue)
			{
				GridLayout.GetLayoutItemByIndex(gridIndexBySkinId.Value)?.RefreshEquipState();
			}
			int? gridIndexBySkinId2 = flySkinTabViewModel.GetGridIndexBySkinId(newSkinId);
			if (gridIndexBySkinId2.HasValue)
			{
				GridLayout.GetLayoutItemByIndex(gridIndexBySkinId2.Value)?.RefreshEquipState();
			}
		}
	}

	private void OnEquipSuccess()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("FlySkinReplaceTip");
		UpdateIsApplyToAll(isApplyToAll: false);
		RefreshConfirmBtnState();
	}

	private void OnFlySkinEquipResponse(int roleDataId, int skinId)
	{
		OnEquipSuccess();
	}

	private void OnFlySkinUnLoadResponse(int roleDataId, int skinId)
	{
		OnEquipSuccess();
	}

	private void OnFlySkinEquipToAllRoleResponse(IReadOnlyList<RoleFlySkinChange> skinChanges)
	{
		OnEquipSuccess();
	}

	private void OnFlySkinAllUnLoadResponse(EFlySkinType skinType)
	{
		OnEquipSuccess();
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetHandleName() == WaitCameraId)
		{
			WaitCameraId = null;
			if (!CanLoadModel)
			{
				CanLoadModel = true;
				TryLoadModel();
			}
		}
	}

	private void OnViewModelUpdate(EFlySkinViewData data)
	{
		switch (data)
		{
		case EFlySkinViewData.SelectedGridIndex:
		{
			FlySkinTabViewModel flySkinTabViewModel = FlySkinTabViewModel;
			GridLayout.RefreshByData(flySkinTabViewModel.GetGridDataList(), () =>
			{
				GridLayout.SelectGridProxy(flySkinTabViewModel.GetSelectedGridIndex());
			});
			OnGridSelected();
			TryPushCamera();
			TryBindCameraInput();
			break;
		}
		case EFlySkinViewData.SelectedTab:
		{
			FlySkinChildTabItem tabItem = GetTabItem(FlySkinTabViewModel.GetSelectedTab().Value);
			SelectedTabItem?.SetItemToggleState((EToggleState)0, false);
			SelectedTabItem = tabItem;
			tabItem.SetItemToggleState((EToggleState)1, false);
			break;
		}
		}
	}
}
