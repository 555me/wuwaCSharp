using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.FilterSetting;

public class FilterSettingView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	public class EComponent
	{
		public const int FilterTexture = 0;

		public const int UpLeftItem = 1;

		public const int UpRightItem = 2;

		public const int DownLeftItem = 3;

		public const int DownRightItem = 4;

		public const int CoordinatesText = 5;

		public const int FilterNameText = 6;

		public const int PointSelectionTexture = 7;

		public const int SliderRootItem = 8;

		public const int ResetFilterParamButton = 9;

		public const int ApplyButton = 10;

		public const int MiddleTextureItem = 11;

		public const int RightArrowButton = 12;

		public const int LeftArrowButton = 13;

		public const int CaptionItem = 14;

		public const int HideToggle = 15;

		public const int DraggingHideRootItem = 16;

		public const int ScreenDrag = 17;

		public const int PointRootItem = 18;

		public const int PixListRootItem = 19;

		public const int LayoutTab = 20;

		public const int ToggleColorPalette = 21;

		public const int ToggleSeniorParam = 22;

		public const int ItemSeniorParamPanel = 23;

		public const int LayoutSeniorParam = 24;

		public const int ItemSeniorParamSlider = 25;

		public const int BtnDefaultFilter = 26;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCurveResource_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat[]> _003C_003Et__builder;

		public FilterSettingView _003C_003E4__this;

		private Awaiter<UCurveFloat[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingView filterSettingView = _003C_003E4__this;
			UCurveFloat[] result;
			try
			{
				Awaiter<UCurveFloat[]> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("Ani_FilterSetting_Offset");
					filterSettingView.OffsetHandle = new LoadAsyncPromise<UCurveFloat>(resourcePath, (EResourceLoadPriority)100);
					string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("Ani_FilterSetting_Scale");
					filterSettingView.ScaleHandle = new LoadAsyncPromise<UCurveFloat>(resourcePath2, (EResourceLoadPriority)100);
					string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("Ani_FilterSetting_Alpha");
					filterSettingView.AlphaHandle = new LoadAsyncPromise<UCurveFloat>(resourcePath3, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<UCurveFloat>(new UniTask<UCurveFloat>[3]
					{
						filterSettingView.OffsetHandle.Promise,
						filterSettingView.ScaleHandle.Promise,
						filterSettingView.AlphaHandle.Promise
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat[]>, _003CLoadCurveResource_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FilterSettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UCurveFloat[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingView filterSettingView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<UCurveFloat[]> val2;
				UCurveFloat[] result;
				AActor owner;
				CircleAttachView<FilterSetting, FilterSettingPixListItem>? circleItem;
				FilterSetting[] filterList;
				UUIItem? item4;
				List<FilterSeniorSetting> list;
				switch (num)
				{
				default:
					if (filterSettingView.VmCache != null)
					{
						filterSettingView.VmCache.OnViewBeforeStart?.Invoke();
						FilterSettingViewModel? vmCache = filterSettingView.VmCache;
						UUIItem? item = filterSettingView.GetItem(1);
						vmCache.UpLeftPos = ((item != null) ? new Nullable(((USceneComponent)item).K2_GetComponentLocation()) : ((Nullable)null));
						FilterSettingViewModel? vmCache2 = filterSettingView.VmCache;
						UUIItem? item2 = filterSettingView.GetItem(2);
						vmCache2.UpRightPos = ((item2 != null) ? new Nullable(((USceneComponent)item2).K2_GetComponentLocation()) : ((Nullable)null));
						FilterSettingViewModel? vmCache3 = filterSettingView.VmCache;
						UUIItem? item3 = filterSettingView.GetItem(3);
						vmCache3.DownLeftPos = ((item3 != null) ? new Nullable(((USceneComponent)item3).K2_GetComponentLocation()) : ((Nullable)null));
						UUITexture? texture = filterSettingView.GetTexture(0);
						if (texture != null)
						{
							((UUIItem)texture).SetRaycastTarget(true);
						}
						filterSettingView.CaptionItem = new PopupCaptionItem(filterSettingView.GetItem(14));
						filterSettingView.CaptionItem.SetHelpCallBack(filterSettingView.OpenHelpView);
						filterSettingView.CaptionItem.SetCloseCallBack(filterSettingView.OnCloseClick);
						filterSettingView.CaptionItem.SetTitleLocalText("PrefabTextItem_3846974633_Text");
						val3 = filterSettingView.CaptionItem.SetTitleIconByResourceId("TexFilterIcon");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_0194;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0231;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0293;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0293:
					result = val2.GetResult();
					filterSettingView.CurvesCache = result;
					owner = ((UActorComponent)filterSettingView.GetItem(19)).GetOwner();
					filterSettingView.CircleItem = new CircleAttachView<FilterSetting, FilterSettingPixListItem>((owner is AUIBaseActor) ? owner : null);
					circleItem = filterSettingView.CircleItem;
					if (circleItem != null)
					{
						AActor owner2 = ((UActorComponent)filterSettingView.GetItem(11)).GetOwner();
						circleItem.CreateItems((owner2 is AUIBaseActor) ? owner2 : null, 0f, filterSettingView.CreateCircleItem);
					}
					filterList = filterSettingView.VmCache.FilterList;
					filterSettingView.CircleItem?.ReloadView(filterList.Length, filterList, filterSettingView.VmCache.InitFilterIndex);
					item4 = filterSettingView.GetItem(11);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					filterSettingView.SeniorParamLayout = new GenericLayout<FilterSeniorParamSliderItem, FilterSeniorSetting>((UUILayoutBase)(object)filterSettingView.GetVerticalLayout(24), filterSettingView.CreateFilterSeniorParamSliderItem);
					list = new List<FilterSeniorSetting>(ConfigFilterSeniorSettingAll.GetConfigList(true));
					list.Sort((FilterSeniorSetting a, FilterSeniorSetting b) => a.SortId - b.SortId);
					val3 = filterSettingView.SeniorParamLayout.RefreshByDataAsync(list, playGridAnim: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_0231:
					val.GetResult();
					val2 = filterSettingView.LoadCurveResource().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat[]>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_0293;
					IL_0194:
					val.GetResult();
					filterSettingView.CaptionItem.SetCurrencyItemVisible(bVisible: false);
					filterSettingView.SliderItem = new FilterSettingSliderItem();
					filterSettingView.SliderItem.OpenParam = filterSettingView.OpenParam;
					val3 = filterSettingView.SliderItem.CreateThenShowByActorAsync(((UActorComponent)filterSettingView.GetItem(8)).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0231;
				}
				val.GetResult();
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

	public FilterSettingViewModel? VmCache;

	public bool IsColorPalette = true;

	private FilterSettingSliderItem? SliderItem;

	private PopupCaptionItem? CaptionItem;

	private CircleAttachView<FilterSetting, FilterSettingPixListItem>? CircleItem;

	private GenericLayout<FilterSeniorParamSliderItem, FilterSeniorSetting>? SeniorParamLayout;

	private LoadAsyncPromise<UCurveFloat>? OffsetHandle;

	private LoadAsyncPromise<UCurveFloat>? ScaleHandle;

	private LoadAsyncPromise<UCurveFloat>? AlphaHandle;

	private UCurveFloat[]? CurvesCache;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(15, typeof(UUIExtendToggle)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIDraggableComponent)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(21, typeof(UUIExtendToggle)),
			(22, typeof(UUIExtendToggle)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIVerticalLayout)),
			(26, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnResetClick)),
			(10, new Action(OnConfirmClick)),
			(13, new Action(OnLeftArrowClick)),
			(12, new Action(OnRightArrowClick)),
			(15, new Action<EToggleState>(OnHideClick)),
			(21, new Action<EToggleState>(OnColorPaletteToggleClick)),
			(22, new Action<EToggleState>(OnSeniorParamToggleClick)),
			(26, new Action(OnDefaultFilterClick))
		};
	}

	protected override void OnBeforeCreate()
	{
		VmCache = OpenParam as FilterSettingViewModel;
		VmCache.OnViewBeforeCreate?.Invoke();
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 1", (APlayerController)null);
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeShow()
	{
		VmCache?.OnViewBeforeShow?.Invoke(ViewInfo.Name);
	}

	protected override void OnAfterHide()
	{
		VmCache?.OnViewAfterHide?.Invoke(ViewInfo.Name);
	}

	protected override void OnAfterDestroy()
	{
		UiLayer.Instance.SetLayerActive(ELayerType.HUD, show: true);
		FilterSettingController.Instance?.CameraComponent?.ClosePhotograph();
		FilterSettingController.Instance?.SwitchFilter(isOn: true);
		FilterSettingController.Instance?.ApplyFilterSetting();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		CircleItem?.Clear();
		CircleItem = null;
		SeniorParamLayout?.ClearChildren();
		SeniorParamLayout = null;
		VmCache?.OnViewDestroy?.Invoke();
		VmCache = null;
		OffsetHandle?.CancelAsyncLoad();
		ScaleHandle?.CancelAsyncLoad();
		AlphaHandle?.CancelAsyncLoad();
		if (CurvesCache != null)
		{
			CurvesCache = new UCurveFloat[0];
			CurvesCache = null;
		}
	}

	protected override void OnAddEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(17);
		if (draggable != null)
		{
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
		}
		if (draggable != null)
		{
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		}
		if (draggable != null)
		{
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		if (draggable != null)
		{
			draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		}
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		InputDistributeController.Instance.BindAxis("UiMoveForward", OnInputUiMoveForward);
		InputDistributeController.Instance.BindAxis("UiMoveRight", OnInputUiMoveRight);
		InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
	}

	protected override void OnRemoveEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(17);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		}
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnInputUiMoveForward);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnInputUiMoveRight);
		InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
	}

	protected override void OnTick(float delta)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		if (VmCache == null)
		{
			return;
		}
		if (!VmCache.IsHideByClick)
		{
			VmCache.OnPadChangeStop?.Invoke();
		}
		VmCache.PadLock = CircleItem?.MovingState() ?? false;
		if (!VmCache.CameraRotationLock && !VmCache.PadLock && LguiEventSystemManager.Instance.GetNowHitComponentName() == "TexFilter")
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData != null)
			{
				FVector worldPointInPlane = pointerEventData.GetWorldPointInPlane();
				EPointerEventType eventType = ((ULGUIBaseEventData)pointerEventData).eventType;
				if ((int)eventType != 3)
				{
					if (eventType - 5 <= 1)
					{
						VmCache.HorizontalReal = worldPointInPlane.X;
						VmCache.VerticalReal = worldPointInPlane.Z;
						VmCache.OnPadChanged?.Invoke();
					}
				}
				else
				{
					VmCache.HorizontalReal = worldPointInPlane.X;
					VmCache.VerticalReal = worldPointInPlane.Z;
					VmCache.OnPadChanged?.Invoke();
				}
			}
		}
		if (VmCache.IsDirty)
		{
			if (VmCache.IsPropertyDirty(4) || VmCache.IsPropertyDirty(8))
			{
				UUITexture? texture = GetTexture(7);
				if (texture != null)
				{
					FVector val = new FVector(MathUtils.Instance.Lerp(VmCache.UpLeftPos?.X ?? 0f, VmCache.UpRightPos?.X ?? 0f, VmCache.HorizontalNormalized), 0f, MathUtils.Instance.Lerp(VmCache.DownLeftPos?.Z ?? 0f, VmCache.UpLeftPos?.Z ?? 0f, VmCache.VerticalNormalized));
					((UUIItem)texture).SetUIWorldLocation(ref val);
				}
				LguiUtil.Instance.TrySetLocalTextNew(GetText(5), VmCache.CoordinateTextId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { VmCache.HorizontalString, VmCache.VerticalString }));
			}
			if (VmCache.IsPropertyDirty(2))
			{
				SliderItem?.SetTitleText(VmCache.IntensityString);
				SliderItem?.SetSliderValue(VmCache.IntensityNormalized);
			}
			if (VmCache.IsPropertyDirty(16))
			{
				LguiUtil.Instance.TrySetLocalTextNew(GetText(6), VmCache.FilterNameTextId);
			}
			if (VmCache.IsPropertyDirty(32))
			{
				TrySetTextureByPath(VmCache.FilterPadTexturePath, GetTexture(0));
			}
			if (VmCache.IsPropertyDirty(64))
			{
				if (!VmCache.IsHideByPad)
				{
					AudioSystem.Instance.PostEvent("play_ui_ia_com_click_small");
				}
				UUIItem? item = GetItem(14);
				if (item != null)
				{
					item.SetUIActive(!VmCache.IsHideByPad);
				}
				UUIItem? item2 = GetItem(16);
				if (item2 != null)
				{
					item2.SetUIActive(!VmCache.IsHideByPad);
				}
				UUIButtonComponent? button = GetButton(26);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!VmCache.IsHideByPad);
				}
				UUIExtendToggle? extendToggle = GetExtendToggle(15);
				if (extendToggle != null)
				{
					UUIItem val2 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
					if (val2 != null)
					{
						val2.SetUIActive(!VmCache.IsHideByPad);
					}
				}
			}
			if (VmCache.IsPropertyDirty(128))
			{
				if (VmCache.IsHideByClick)
				{
					UUIItem? item3 = GetItem(18);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					UUIItem? item4 = GetItem(23);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
				}
				else
				{
					RefreshOption(IsColorPalette);
				}
				UUIItem? item5 = GetItem(14);
				if (item5 != null)
				{
					item5.SetUIActive(!VmCache.IsHideByClick);
				}
				UUIItem? item6 = GetItem(16);
				if (item6 != null)
				{
					item6.SetUIActive(!VmCache.IsHideByClick);
				}
				UUIButtonComponent? button2 = GetButton(26);
				if (button2 != null)
				{
					((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!VmCache.IsHideByClick);
				}
				UUIExtendToggle? extendToggle2 = GetExtendToggle(15);
				if (extendToggle2 != null)
				{
					extendToggle2.SetToggleStateForce((EToggleState)(VmCache.IsHideByClick ? 1 : 0), false, false, false);
				}
			}
			if (VmCache.IsPropertyDirty(256))
			{
				UUIItem? item7 = GetItem(8);
				if (item7 != null)
				{
					item7.SetUIActive(VmCache.IsSliderActive);
				}
			}
			if (VmCache.IsPropertyDirty(512))
			{
				SeniorParamLayout?.RefreshWithoutDataSync();
			}
			VmCache.CleanDirty();
		}
		((UUISelectableComponent)GetButton(10)).SetSelfInteractive(VmCache.IsFilterChanged && !VmCache.IsApplyClicked);
	}

	[AsyncStateMachine(typeof(_003CLoadCurveResource_003Ed__23))]
	private UniTask<UCurveFloat[]> LoadCurveResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveResource_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat[]>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveResource_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FilterSeniorParamSliderItem CreateFilterSeniorParamSliderItem()
	{
		return new FilterSeniorParamSliderItem
		{
			ParentViewModel = VmCache
		};
	}

	protected override void OnDestroy()
	{
	}

	private void OnResetClick()
	{
		VmCache?.OnResetClick?.Invoke();
	}

	private void OnDefaultFilterClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GameSettingDefaultFilter);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			CircleItem?.AttachToIndex(0);
			VmCache?.OnIndexChanged?.Invoke(0);
			OnResetClick();
			DefaultFilterLogEvent logData = new DefaultFilterLogEvent();
			LogReportController.Instance.LogReport(logData);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnConfirmClick()
	{
		VmCache?.OnConfirmClick?.Invoke();
		((UUISelectableComponent)GetButton(10)).SetSelfInteractive(false);
		CircleItem?.RefreshItems();
	}

	private void OnLeftArrowClick()
	{
		CircleItem?.AttachToNextItem(-1);
		VmCache?.OnLeftArrowClick?.Invoke();
	}

	private void OnRightArrowClick()
	{
		CircleItem?.AttachToNextItem(1);
		VmCache?.OnRightArrowClick?.Invoke();
	}

	private void OnHideClick(EToggleState state)
	{
		VmCache?.OnHideClick?.Invoke();
	}

	private void OnCloseClick()
	{
		VmCache?.OnCloseClick?.Invoke();
	}

	private void OpenHelpView()
	{
		HelpController.Instance.OpenHelpById(323);
	}

	private void OnColorPaletteToggleClick(EToggleState state)
	{
		RefreshOption(isColorPalette: true);
	}

	private void OnSeniorParamToggleClick(EToggleState state)
	{
		RefreshOption(isColorPalette: false);
	}

	private void RefreshOption(bool isColorPalette)
	{
		IsColorPalette = isColorPalette;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(isColorPalette);
		}
		UUIItem? item2 = GetItem(23);
		if (item2 != null)
		{
			item2.SetUIActive(!isColorPalette);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(21);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isColorPalette ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(22);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(!isColorPalette), false, false, false);
		}
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		VmCache?.OnDragMoved?.Invoke(eventData);
	}

	private void OnDragBegin(ULGUIPointerEventData _)
	{
		VmCache?.OnDragBegin?.Invoke();
	}

	private void OnDragEnded(ULGUIPointerEventData _)
	{
		VmCache?.OnDragEnded?.Invoke();
	}

	private void OnInputUiMoveForward(string axisName, float value, InputIdentification _)
	{
		if (value > 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("axisName", axisName);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)34, (ELogAuthor)65, "OnInputUiMoveForward", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (IsColorPalette)
		{
			VmCache?.OnInputUiMoveForward?.Invoke(axisName, value);
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification _)
	{
		if (value > 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("axisName", axisName);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)34, (ELogAuthor)65, "OnInputUiMoveRight", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (IsColorPalette)
		{
			VmCache?.OnInputUiMoveRight?.Invoke(axisName, value);
		}
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification _)
	{
		VmCache?.OnInputUiLookUp?.Invoke(axisName, value);
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification _)
	{
		VmCache?.OnInputUiTurn?.Invoke(axisName, value);
	}

	private FilterSettingPixListItem CreateCircleItem(AActor actor, int index, int showNum)
	{
		FilterSettingPixListItem filterSettingPixListItem = new FilterSettingPixListItem(actor)
		{
			ParentViewModel = VmCache
		};
		UCurveFloat[]? curvesCache = CurvesCache;
		filterSettingPixListItem.OffsetCurve = ((curvesCache != null) ? curvesCache[0] : null);
		UCurveFloat[]? curvesCache2 = CurvesCache;
		filterSettingPixListItem.ScaleCurve = ((curvesCache2 != null) ? curvesCache2[1] : null);
		UCurveFloat[]? curvesCache3 = CurvesCache;
		filterSettingPixListItem.AlphaCurve = ((curvesCache3 != null) ? curvesCache3[2] : null);
		return filterSettingPixListItem;
	}
}
