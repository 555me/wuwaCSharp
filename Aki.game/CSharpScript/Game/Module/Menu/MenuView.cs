using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Menu.KeySettingsView;
using CSharpScript.Game.Module.Menu.Views;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu;

public class MenuView : UiViewBase
{
	private enum EMenuViewComponent
	{
		ScrollView,
		TabComponent,
		SettingItem,
		PnlLoad,
		KeySettingPanelItem,
		CommonSettingPanelItem,
		MobileSwitchTouchBtn,
		ProgressBar,
		ProgressText,
		ApplyBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMySelf_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuView _003C_003E4__this;

		private int _003CallTime_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuView menuView = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0112;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				}
				_003CallTime_003E5__2 = 500;
				MenuModel instance = MenuModel.Instance;
				if (instance != null && instance.HasDataCache())
				{
					UUIItem? item = menuView.GetItem(7);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					menuView.TabComponent?.SetCloseBtnShowState(state: false);
					UUIButtonComponent? button = menuView.GetButton(6);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					menuView.ProgressSequencePlayer?.PlaySequence("Progressing");
					if (!menuView.IsClosing)
					{
						menuView.IsClosing = true;
						val = MenuModel.Instance.ApplyDataCache().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCloseMySelf_003Ed__67>(ref val, ref this);
							return;
						}
						goto IL_0112;
					}
				}
				else
				{
					menuView.RefreshLoginCacheIfNeed();
					MenuController.Instance.BeforeViewClose();
					menuView.CloseMe();
				}
				goto end_IL_000e;
				IL_0112:
				int result = val.GetResult();
				if (result < _003CallTime_003E5__2)
				{
					UniTask val3 = TimerSystem.GameplayTimeInstance.Wait((float)(_003CallTime_003E5__2 - result), (Stat)null);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseMySelf_003Ed__67>(ref val2, ref this);
						return;
					}
					goto IL_018f;
				}
				goto IL_0196;
				IL_018f:
				val2.GetResult();
				goto IL_0196;
				IL_0196:
				menuView.RefreshLoginCacheIfNeed();
				MenuController.Instance.BeforeViewClose();
				menuView.CloseMe();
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
	private struct _003CInitTabScroll_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuView menuView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					menuView.MainTypeList = MenuController.Instance.GetMainTypeList(menuView.ItemFilter);
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(menuView.ProxyCreate, menuView.OnClickedItem, menuView.GetCommonData);
					menuView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(menuView.GetItem(1), data, menuView.OnCloseView);
					UniTask val = menuView.TabComponent.RefreshTabItemAsync(menuView.CreateTabItemData());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabScroll_003Ed__50>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuView menuView = _003C_003E4__this;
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
						goto IL_019d;
					}
					menuView.ItemFilter = menuView.GetItemFilterByOpenScene((menuView.OpenParam as IMenuViewOpenParam)?.OpenScene);
					MenuModel instance = MenuModel.Instance;
					instance.CreateConfigByBaseConfig();
					instance.InitDataCache();
					menuView.ProgressSequencePlayer = new UiSequencePlayer(menuView.GetItem(7));
					LguiUtil.Instance.TrySetLocalTextNew(menuView.GetText(8), "Settings_Applied_Tips");
					GameSettingsController.Instance.OnUEGameUserSettingsUpdate();
					menuView.MenuScrollSettingContainerDynItem = new MenuScrollSettingContainerDynItem();
					menuView.ScrollView = new DynamicScrollView<MenuScrollSettingContainerItem, MenuScrollSettingContainerDynItem, MenuScrollItemData>(menuView.GetUIDynScrollViewComponent(0), menuView.GetItem(2), menuView.MenuScrollSettingContainerDynItem, menuView.OnSettingItemCreate);
					val2 = menuView.ScrollView.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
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
				menuView.ScrollItemPool = new Pool<MenuScrollItemData>(20, (Func<MenuScrollItemData>)menuView.Creator, (Action<MenuScrollItemData>)null);
				val2 = menuView.InitTabScroll();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_019d;
				IL_019d:
				val.GetResult();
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

	private const int CAPACITY = 20;

	private List<int> MainTypeList = new List<int>();

	private List<MenuScrollItemData> MenuInfoDataArray = new List<MenuScrollItemData>();

	private MenuScrollSettingContainerDynItem? MenuScrollSettingContainerDynItem;

	private readonly MenuViewData MenuViewData = new MenuViewData();

	private MenuScrollSettingContainerItem? SelectedItem;

	private MenuData? SelectedDetailMenuData;

	private TimerHandle? NextScrollToButtonTimerHandle;

	private UiSequencePlayer? ProgressSequencePlayer;

	private bool IsClosing;

	private ButtonItem? ApplyBtnItem;

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private DynamicScrollView<MenuScrollSettingContainerItem, MenuScrollSettingContainerDynItem, MenuScrollItemData>? ScrollView;

	private Pool<MenuScrollItemData>? ScrollItemPool;

	private PcAndGamepadKeySettingPanel? KeySettingPanel;

	private TMenuItemFilter? ItemFilter;

	private bool IsLateUpdateDone;

	private bool? IsScrolling;

	private Dictionary<string, TGuideItemBuilder> GuideUiItemBuildersInternal;

	public MenuViewData MenuViewDataExternal => MenuViewData;

	private Dictionary<string, TGuideItemBuilder> GuideUiItemBuilders
	{
		get
		{
			if (GuideUiItemBuildersInternal == null || GuideUiItemBuildersInternal.Count == 0)
			{
				GuideUiItemBuildersInternal = new Dictionary<string, TGuideItemBuilder>
				{
					{ "TabType", BuilderForTabType },
					{ "KeySetting", BuilderForKeySetting },
					{ "MenuConfig", BuilderForMenuConfig }
				};
			}
			return GuideUiItemBuildersInternal;
		}
	}

	public MenuView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDynScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(MobileSwitchTouch)) };
	}

	protected override void OnStart()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManager.Instance.IsCloudGame || Info.Instance.IsHomeConsolePlatform())
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			ApplyBtnItem = new ButtonItem(GetItem(9));
			ApplyBtnItem.SetFunction(OnClickApplyBtn);
			RefreshApplyBtn();
		}
		TabComponent.SelectToggleByIndex(0, bIgnored: true);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad() && GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading);
		}
		MenuModel.Instance.HasApplyRecommendData = false;
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (ScrollItemPool != null)
		{
			ScrollItemPool.Clear();
		}
		if (MenuInfoDataArray != null)
		{
			MenuInfoDataArray.Clear();
		}
		if (ScrollView != null)
		{
			ScrollView.ClearChildren();
			ScrollView = null;
		}
		if (MenuScrollSettingContainerDynItem != null)
		{
			MenuScrollSettingContainerDynItem = null;
		}
		MenuModel instance = MenuModel.Instance;
		if (instance.IsEdited)
		{
			MenuController.Instance.ReportSettingMenuLogEvent();
			instance.IsEdited = false;
		}
		instance.IsImageQualityCustomNullable = null;
		RemoveNextScrollToButtonTimerHandle();
		instance.ClearMenuDataMap();
		instance.HasApplyRecommendData = false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TMenuItemFilter? GetItemFilterByOpenScene(EMenuViewOpenScene? openScene)
	{
		EMenuViewOpenScene valueOrDefault = openScene.GetValueOrDefault();
		if (valueOrDefault != EMenuViewOpenScene.Default && valueOrDefault == EMenuViewOpenScene.Login)
		{
			return (MenuData data) => data.CanShowInLogin;
		}
		return null;
	}

	private MenuScrollItemData Creator()
	{
		return new MenuScrollItemData();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnDropDownListVisibleChanged, OnDropDownListVisibleChanged);
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, RefreshTextLanguage);
		EventSystem.Instance.Add<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting);
		if (Platform.Instance.IsMobilePlatform() || Platform.Instance.IsPcPlatform())
		{
			EventSystem.Instance.Add<bool>(EEventName.ConfigLoadChange, RefreshGameQualityLoad);
		}
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings != null)
		{
			gameUserSettings.OnGameUserSettingsUINeedsUpdate.Add((Action)GameSettingsController.Instance.OnGameUserSettingsUINeedsUpdate);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDropDownListVisibleChanged, (Delegate)new Action<bool>(OnDropDownListVisibleChanged));
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(RefreshTextLanguage));
		EventSystem.Instance.Remove(EEventName.RefreshMenuSetting, (Delegate)new Action<EFunction>(OnRefreshMenuSetting));
		if (Platform.Instance.IsMobilePlatform() || Platform.Instance.IsPcPlatform())
		{
			EventSystem.Instance.Remove<bool>(EEventName.ConfigLoadChange, RefreshGameQualityLoad);
		}
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings != null)
		{
			gameUserSettings.OnGameUserSettingsUINeedsUpdate.Remove((Action)GameSettingsController.Instance.OnGameUserSettingsUINeedsUpdate);
		}
	}

	private void RefreshTextLanguage(string s, string s1)
	{
		RefreshConfig();
	}

	private void OnRefreshMenuSetting(EFunction functionId)
	{
		if (functionId == EFunction.IMAGEQUALITY)
		{
			RefreshApplyBtn();
		}
	}

	private void OnDropDownListVisibleChanged(bool bVisible)
	{
		if (bVisible)
		{
			((UUIScrollViewComponent)GetUIDynScrollViewComponent(0)).StopMovement();
		}
	}

	private void RefreshGameQualityLoad(bool needLoadConfirmBox = true)
	{
		if (!Platform.Instance.IsMobilePlatform() && !Platform.Instance.IsPcPlatform())
		{
			return;
		}
		MenuModel instance = MenuModel.Instance;
		GameQualityLoadInfo gameQualityLoadInfo = instance.GetGameQualityLoadInfo();
		int percentage = gameQualityLoadInfo.Percentage;
		if (((percentage > 80) & needLoadConfirmBox) && (!instance.IsOpenedImageOverloadConfirmBox || instance.QualityInfoPercentage < 80f))
		{
			if (Platform.Instance.IsIOSPlatform())
			{
				MenuController.Instance.OpenImageQualityOverloadConfirmBox();
			}
			else
			{
				MenuController.Instance.OpenImageOverloadConfirmBox();
			}
			instance.IsOpenedImageOverloadConfirmBox = true;
		}
		instance.QualityInfoPercentage = percentage;
		SetLoadPercentage(gameQualityLoadInfo.Percentage, gameQualityLoadInfo.BarColor);
		SetLoadDesc(gameQualityLoadInfo.Desc);
	}

	private void MobileSwitchTouch()
	{
		if (Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad())
		{
			MobileSwitchInputController.Instance.SwitchToTouch();
		}
	}

	private void OnClickApplyBtn(int _)
	{
		EGameQualitySettingLevel? recommendLevel = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		if (recommendLevel.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ApplyImageQualityConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				MenuModel.Instance.HasApplyRecommendData = true;
				MenuController.Instance.HandleFireSaveMenuChange(MenuModel.Instance.GetMenuDataByFunctionId(10), (float)recommendLevel.Value);
				RefreshApplyBtn();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void RefreshApplyBtn()
	{
		EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		if (recommendQualityLv.HasValue && MenuModel.Instance.GetDataCacheOrCurValue(EFunction.IMAGEQUALITY) == (int?)recommendQualityLv.Value && !MenuModel.Instance.IsImageQualityCustom)
		{
			SetEnableApplyButton(enable: false);
		}
		else
		{
			SetEnableApplyButton(enable: true);
		}
	}

	private void SetEnableApplyButton(bool enable)
	{
		if (ApplyBtnItem != null)
		{
			ApplyBtnItem.SetEnableClick(enable);
			ApplyBtnItem.SetLocalTextNew(enable ? "ImageSetting_ApplyRec" : "ImageSetting_AppledRec");
		}
	}

	private UUIItem[]? BuilderForTabType(string[] configParams)
	{
		if (configParams.Length < 2)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时参数不足", new ReadOnlySpan<(string, object)>(("ForTabType应有2个参数，但是实际只有", (object)configParams.Length)));
			return null;
		}
		int num = int.Parse(configParams[1]);
		int num2 = 0;
		for (int i = 0; i < MainTypeList.Count; i++)
		{
			if (MainTypeList[i] == num)
			{
				num2 = i;
				break;
			}
		}
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(num2);
		if (tabItemByIndex == null)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时，未找到指定页签", new ReadOnlySpan<(string, object)>(("targetIndex", (object)num2)));
			return null;
		}
		TabComponent.ScrollToToggleByIndex(num2);
		UUIItem rootItem = tabItemByIndex.GetRootItem();
		return new UUIItem[2] { rootItem, rootItem };
	}

	private UUIItem[]? BuilderForKeySetting(string[] configParams)
	{
		if (configParams.Length < 2)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时参数不足", new ReadOnlySpan<(string, object)>(("ForKeySetting应有2个参数，但是实际只有", (object)configParams.Length)));
			return null;
		}
		int num = int.Parse(configParams[1]);
		Nullable config = ConfigKeySettingById.GetConfig(num, true);
		UUIItem guideItemByKeySettingId = KeySettingPanel.GetGuideItemByKeySettingId(num, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时找不到key setting", new ReadOnlySpan<(string, object)>(("key setting id", (object)num)));
			return null;
		}
		if (guideItemByKeySettingId == null)
		{
			return null;
		}
		return new UUIItem[2] { guideItemByKeySettingId, guideItemByKeySettingId };
	}

	private UUIItem[]? BuilderForMenuConfig(string[] configParams)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length < 2)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时参数不足", new ReadOnlySpan<(string, object)>(("ForMenuConfig应有2个参数，但是实际只有", (object)configParams.Length)));
			return null;
		}
		int num = int.Parse(configParams[1]);
		int num2 = -1;
		for (int i = 0; i < MenuInfoDataArray.Count; i++)
		{
			MenuScrollItemData menuScrollItemData = MenuInfoDataArray[i];
			if ((menuScrollItemData.Data?.FunctionId).Value == (EFunction)num && menuScrollItemData.Type == EMenuScrollItemType.SubItem)
			{
				num2 = i;
				break;
			}
		}
		if (num2 < 0)
		{
			return null;
		}
		if (!IsLateUpdateDone)
		{
			return null;
		}
		if (!IsScrolling.HasValue)
		{
			IsScrolling = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(ScrollView.ScrollToItemIndex(num2, playGridAnim: false), (Action)(() =>
			{
				IsScrolling = false;
			})));
		}
		if (IsScrolling == true)
		{
			return null;
		}
		int displayGridStartIndex = ScrollView.GetDisplayGridStartIndex();
		int displayGridEndIndex = ScrollView.GetDisplayGridEndIndex();
		if (num2 < displayGridStartIndex || num2 > displayGridEndIndex)
		{
			return null;
		}
		UUIItem grid = ScrollView.GetGrid(num2);
		if (grid != null)
		{
			ScrollView.AddListenerOnItemClear(num2, () =>
			{
				EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
			});
			return new UUIItem[2] { grid, grid };
		}
		return null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView时，必须要有Extra参数", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (GuideUiItemBuilders.TryGetValue(configParams[0], out TGuideItemBuilder value))
		{
			return value(configParams);
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)65, "引导配置MenuView，Extra键值与代码不匹配", new ReadOnlySpan<(string, object)>(("配置中的值", (object)configParams[0])));
		return null;
	}

	private MenuScrollSettingContainerItem OnSettingItemCreate(MenuScrollItemData data, UUIItem uiItem, int index)
	{
		MenuScrollSettingContainerItem menuScrollSettingContainerItem = new MenuScrollSettingContainerItem();
		menuScrollSettingContainerItem.BindOnToggleStateChangedCallback(OnMenuScrollSettingContainerItemToggleReleased);
		menuScrollSettingContainerItem.BindOnDetailPopOpenCallback(OnDetailPopOpenCallback);
		return menuScrollSettingContainerItem;
	}

	private void OnMenuScrollSettingContainerItemToggleReleased(MenuScrollSettingContainerItem item, EToggleState state)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (item.Type == EMenuScrollItemType.TitleItem)
		{
			return;
		}
		MenuData menuData = item.GetMenuData();
		if (menuData == null)
		{
			return;
		}
		if ((int)state == 0)
		{
			ClearSelectedDisplay(item);
			return;
		}
		RemoveNextScrollToButtonTimerHandle();
		MenuScrollSettingContainerItem? selectedItem = SelectedItem;
		if (selectedItem != null && selectedItem.GetMenuData()?.GetEnable() == true)
		{
			SelectedItem?.SetSelected(bSelected: false);
		}
		SelectedItem?.SetDetailVisible(bVisible: false);
		item.SetDetailVisible(!menuData.GetIsDetailTextVisible());
		item.SetSelected(bSelected: true);
		SelectedItem = item;
		SelectedDetailMenuData = menuData;
		MenuScrollItemData menuScrollItemData = item.MenuScrollItemData;
		if (menuData.HasDetailText() && menuScrollItemData != null && MenuInfoDataArray.IndexOf(menuScrollItemData) >= MenuInfoDataArray.Count - 1)
		{
			NextScrollToButtonTimerHandle = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				ScrollView.ScrollToBottom(item.GetRootItem());
			}), (Stat)null, (string)null);
		}
	}

	private void OnDetailPopOpenCallback(MenuScrollSettingContainerItem item)
	{
		MenuData menuData = item.GetMenuData();
		if (menuData != null)
		{
			int detailPopId = menuData.GetDetailPopId();
			if (detailPopId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.MenuDetailPopView, detailPopId);
			}
		}
	}

	private void RemoveNextScrollToButtonTimerHandle()
	{
		if (NextScrollToButtonTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(NextScrollToButtonTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(NextScrollToButtonTimerHandle);
		}
		NextScrollToButtonTimerHandle = null;
	}

	private void ClearSelectedDisplay(MenuScrollSettingContainerItem? selectedItem)
	{
		if (selectedItem != SelectedItem)
		{
			selectedItem?.SetDetailVisible(bVisible: false);
			selectedItem?.SetSelected(bSelected: false);
		}
		else
		{
			SelectedItem?.SetDetailVisible(bVisible: false);
			SelectedItem?.SetSelected(bSelected: false);
		}
		SelectedDetailMenuData?.SetDetailTextVisible(bVisible: false);
		SelectedItem = null;
		SelectedDetailMenuData = null;
	}

	[AsyncStateMachine(typeof(_003CInitTabScroll_003Ed__50))]
	private UniTask InitTabScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabScroll_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabScroll_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private List<CommonTabItemData> CreateTabItemData()
	{
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < MainTypeList.Count; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			commonTabItemData.Data = GetCommonData(i);
			if (MainTypeList[i] == 5)
			{
				commonTabItemData.RedDotName = ERedDotName.RedDotVersionCheck;
			}
			list.Add(commonTabItemData);
		}
		return list;
	}

	private void OnClickedItem(int index)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		int num = MainTypeList[index];
		MenuViewData.MenuViewDataCurMainType = num;
		Nullable mainTypeConfigById = MenuBaseConfig.Instance.GetMainTypeConfigById(num);
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(4);
		if (!mainTypeConfigById.HasValue)
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		MainType value = mainTypeConfigById.Value;
		int num2 = value.TabPanelType;
		if (Info.Instance.IsPcPlatform() && !Info.Instance.IsWinGDKPlatform())
		{
			if (CloudGameManager.Instance.IsCloudGame)
			{
				if (Info.Instance.IsInGamepad())
				{
					value = mainTypeConfigById.Value;
					num2 = value.PsTabPanelType;
				}
				else if (Info.Instance.IsMobileInputModel())
				{
					value = mainTypeConfigById.Value;
					num2 = value.TabPanelType;
				}
				else if (Info.Instance.IsPcInputModel())
				{
					value = mainTypeConfigById.Value;
					num2 = value.PcTabPanelType;
				}
			}
			else
			{
				value = mainTypeConfigById.Value;
				num2 = value.PcTabPanelType;
			}
		}
		else if (Info.Instance.IsPs5Platform())
		{
			value = mainTypeConfigById.Value;
			num2 = value.PsTabPanelType;
		}
		else if (Info.Instance.IsXboxPlatform())
		{
			value = mainTypeConfigById.Value;
			num2 = value.XboxTabPanelType;
		}
		else if (Info.Instance.IsMobilePlatform() && Info.Instance.IsInGamepad())
		{
			value = mainTypeConfigById.Value;
			num2 = value.PsTabPanelType;
		}
		if (num == 2)
		{
			ApplyBtnItem?.SetUiActive(visibility: true);
		}
		else
		{
			ApplyBtnItem?.SetUiActive(visibility: false);
		}
		switch ((ESettingTabPanelType)num2)
		{
		case ESettingTabPanelType.CommonSetting:
			RefreshCommonSetting();
			item.SetUIActive(true);
			item2.SetUIActive(false);
			break;
		case ESettingTabPanelType.KeySetting:
			RefreshKeySetting();
			item.SetUIActive(false);
			item2.SetUIActive(true);
			break;
		default:
			item.SetUIActive(false);
			item2.SetUIActive(false);
			break;
		}
		ClearSelectedDisplay(SelectedItem);
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int typeId = MainTypeList[index];
		MainType targetMainInfo = MenuController.Instance.GetTargetMainInfo(typeId);
		return new CommonTabData(targetMainInfo.MainIcon, new CommonTabTitleData(targetMainInfo.MainName));
	}

	private void RefreshCommonSetting()
	{
		RefreshConfig();
	}

	private void RefreshKeySetting()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		EInputControllerType inputControllerType = EInputControllerType.None;
		if (Info.Instance.IsInKeyBoard())
		{
			inputControllerType = EInputControllerType.Keyboard;
		}
		else if (Info.Instance.IsInGamepad())
		{
			inputControllerType = EInputControllerType.Gamepad;
		}
		if (KeySettingPanel == null)
		{
			KeySettingPanel = new PcAndGamepadKeySettingPanel();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(KeySettingPanel.CreateThenShowByResourceIdAsync("UiItem_HandleSet", GetItem(4)), (Action)(() =>
			{
				KeySettingPanel.Refresh(inputControllerType);
			})));
		}
		else
		{
			KeySettingPanel.Refresh(inputControllerType);
		}
	}

	private void RefreshConfig()
	{
		List<MenuData> targetBaseConfigData = MenuController.Instance.GetTargetBaseConfigData(MenuViewData.MenuViewDataCurMainType, ItemFilter);
		if (MenuViewData.MenuViewDataCurMainType == 2)
		{
			RestoreUnavailableTestImageSettings();
		}
		if (MenuViewData.MenuViewDataCurMainType == 2 && (Platform.Instance.IsMobilePlatform() || Platform.Instance.IsPcPlatform()))
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			RefreshGameQualityLoad();
		}
		else
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		MenuViewData.MenuViewDataLastSubType = 0;
		RecycleInfoDataArray();
		RefreshMenuInfoDataArray(targetBaseConfigData);
	}

	private void RestoreUnavailableTestImageSettings()
	{
	}

	private void SetLoadDesc(string desc)
	{
		UUIItem? item = GetItem(3);
		UUIItem obj = ((item != null) ? item.GetAttachUIChildren().Get(1) : null);
		UUIText uiText = (UUIText)(object)((obj is UUIText) ? obj : null);
		LguiUtil.Instance.SetLocalTextNew(uiText, desc);
	}

	private void SetLoadPercentage(float val, string color)
	{
		UUIItem item = GetItem(3);
		UUIItem val2 = ((item != null) ? item.GetAttachUIChildren().Get(3) : null);
		if (val2 == null)
		{
			return;
		}
		TArray<UUIItem> attachUIChildren = val2.GetAttachUIChildren();
		UUIItem val3 = ((item != null) ? item.GetAttachUIChildren().Get(4) : null);
		if (val3 == null)
		{
			return;
		}
		float width = val3.Width;
		float[] array = new float[5];
		if (val >= 100f)
		{
			for (int i = 0; i < attachUIChildren.Num(); i++)
			{
				array[i] = width;
			}
		}
		else if (val >= 80f)
		{
			for (int j = 0; j < attachUIChildren.Num() - 1; j++)
			{
				array[j] = width;
			}
			float num = (val - 80f) * 5f;
			array[4] = width * (num / 100f);
		}
		else if (val >= 60f)
		{
			for (int k = 0; k < attachUIChildren.Num() - 2; k++)
			{
				array[k] = width;
			}
			float num2 = (val - 60f) * 5f;
			array[3] = width * (num2 / 100f);
		}
		else if (val >= 40f)
		{
			for (int l = 0; l < attachUIChildren.Num() - 3; l++)
			{
				array[l] = width;
			}
			float num3 = (val - 40f) * 5f;
			array[2] = width * (num3 / 100f);
		}
		else if (val >= 20f)
		{
			for (int m = 0; m < attachUIChildren.Num() - 4; m++)
			{
				array[m] = width;
			}
			float num4 = (val - 20f) * 5f;
			array[1] = width * (num4 / 100f);
		}
		else
		{
			float num5 = val * 5f;
			array[0] = width * (num5 / 100f);
		}
		for (int n = 0; n < attachUIChildren.Num(); n++)
		{
			UUIItem val4 = attachUIChildren.Get(n);
			UUISprite val5 = (UUISprite)(object)((val4 is UUISprite) ? val4 : null);
			((UUIItem)val5).SetWidth(array[n]);
			SetSpriteByPath(color, val5, setSize: false);
		}
	}

	private void RecycleInfoDataArray()
	{
		foreach (MenuScrollItemData item in MenuInfoDataArray)
		{
			ScrollItemPool.Put(item);
		}
		MenuInfoDataArray.Clear();
	}

	private void GetMenuScrollItemData(MenuData data, EMenuScrollItemType itemType)
	{
		MenuScrollItemData menuScrollItemData = ScrollItemPool.Get();
		if (menuScrollItemData == null)
		{
			menuScrollItemData = ScrollItemPool.Create();
		}
		menuScrollItemData.Type = itemType;
		menuScrollItemData.Data = data;
		MenuInfoDataArray.Add(menuScrollItemData);
	}

	private void RefreshMenuInfoDataArray(List<MenuData> menuDataArray)
	{
		foreach (MenuData item in menuDataArray)
		{
			if (item.SubType != MenuViewData.MenuViewDataLastSubType)
			{
				MenuViewData.MenuViewDataLastSubType = item.SubType;
				GetMenuScrollItemData(item, EMenuScrollItemType.TitleItem);
			}
			GetMenuScrollItemData(item, EMenuScrollItemType.SubItem);
		}
		IsLateUpdateDone = false;
		ScrollView.RefreshByData(MenuInfoDataArray.ToArray(), keepContentPosition: false, skipGridAnim: true);
		ScrollView.BindLateUpdate(OnLateUpdate);
	}

	private void OnLateUpdate(float _)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ScrollView.ScrollToItemIndex(0, playGridAnim: true, resetAlpha: true));
		ScrollView.UnBindLateUpdate();
		IsLateUpdateDone = true;
	}

	private void OnCloseView()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if ((MenuModel.Instance?.GetGameQualityLoadInfo())?.Desc == "Text_SettingLoadOver_text")
		{
			MenuModel instance = MenuModel.Instance;
			if (instance != null && instance.HasDataCache())
			{
				OpenConfirmBox();
				return;
			}
		}
		UniTaskExtensions.Forget(CloseMySelf());
	}

	public void OpenConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GameQualityLoadOver);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(CloseMySelf());
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			TabComponent.SelectToggleByIndex(1);
		});
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CCloseMySelf_003Ed__67))]
	private UniTask CloseMySelf()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMySelf_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMySelf_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLoginCacheIfNeed()
	{
		if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			GameSettingsManager.Instance.RefreshLoginOverrideCache();
		}
	}
}
