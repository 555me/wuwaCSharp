using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EWeaponRootViewDefine
	{
		CaptionList,
		ViewItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponRootView weaponRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<WeaponTabItem> data = new CommonTabComponentData<WeaponTabItem>(weaponRootView.ProxyCreate, weaponRootView.ToggleCallBack, weaponRootView.GetCommonData);
					weaponRootView.TabComponent = new TabComponentWithCaptionItem<WeaponTabItem>(weaponRootView.GetItem(0), data, weaponRootView.BackClick);
					UniTask val = weaponRootView.TabComponent.SetCurrencyItemList(new _003C_003Ez__ReadOnlySingleElementList<int>(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				weaponRootView.TabViewComponent = new TabViewComponent<UiDynamicTab>(weaponRootView.GetItem(1));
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

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected TabComponentWithCaptionItem<WeaponTabItem>? TabComponent;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private bool IsFirstShowWeapon = true;

	private int WeaponIncId;

	private int WeaponSkinId = -1;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		if (!(OpenParam is IWeaponRootViewParam weaponRootViewParam))
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)44, "进入武器培养界面未传参", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!weaponRootViewParam.IsFromRoleRootView)
		{
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
		}
		WeaponIncId = weaponRootViewParam.WeaponIncId;
		WeaponSkinId = weaponRootViewParam.WeaponSkinId;
		WeaponObserver = UiSceneManager.Instance.InitWeaponObserver();
		WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		if (WeaponObserver == null)
		{
			WeaponObserver = UiSceneManager.Instance.InitWeaponObserver();
		}
		if (WeaponScabbardObserver == null)
		{
			WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
		}
	}

	protected override void OnBeforeShow()
	{
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.WeaponRootView, show: true);
		UpdateDynamicTabComponent();
		if (!UiCameraModel.Instance.IsPlayingAnimation())
		{
			if (IsFirstShowWeapon)
			{
				WeaponController.Instance.OnSelectedWeaponChange(WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId), WeaponObserver, WeaponScabbardObserver, WeaponSkinId);
				IsFirstShowWeapon = false;
			}
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.WeaponRootView, show: false);
		}
	}

	protected override void OnAfterShow()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
	}

	private WeaponTabItem ProxyCreate(UUIItem? uiItem, int? _)
	{
		return new WeaponTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		WeaponTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, viewName, tabItemByIndex, WeaponIncId);
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WeaponCanGoBreach, (Action)WeaponCanGoBreachEvent);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnCameraFinish);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WeaponCanGoBreach, (Action)WeaponCanGoBreachEvent);
		EventSystem.Instance.Remove<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnCameraFinish);
	}

	private void WeaponCanGoBreachEvent()
	{
		UpdateDynamicTabComponent();
	}

	private void OnCameraFinish(UiCameraHandleData handleData)
	{
		if (!(handleData.GetViewName() != EUiViewName.WeaponRootView))
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.WeaponRootView, show: false);
			if (WeaponObserver != null && WeaponScabbardObserver != null && IsFirstShowWeapon)
			{
				WeaponController.Instance.OnSelectedWeaponChange(WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId), WeaponObserver, WeaponScabbardObserver, WeaponSkinId);
				IsFirstShowWeapon = false;
			}
		}
	}

	protected override void OnBeforePlayCloseSequence()
	{
		ReleaseWeaponObserver();
	}

	protected override void OnHandleReleaseScene()
	{
		ReleaseWeaponObserver();
	}

	private void ReleaseWeaponObserver()
	{
		if (WeaponObserver != null)
		{
			UiSceneManager.Instance.HideObserver(WeaponObserver, "ShowHideWeaponEffect");
			UiSceneManager.Instance.DestroyWeaponObserver(WeaponObserver);
			WeaponObserver = null;
		}
		if (WeaponScabbardObserver != null)
		{
			UiSceneManager.Instance.HideObserver(WeaponScabbardObserver, "ShowHideWeaponEffect");
			UiSceneManager.Instance.DestroyWeaponScabbardObserver(WeaponScabbardObserver);
			WeaponScabbardObserver = null;
		}
		IsFirstShowWeapon = true;
	}

	protected override void OnBeforeDestroy()
	{
		ReleaseWeaponObserver();
		UnBindRedDot();
		if (OpenParam is IWeaponRootViewParam { IsFromRoleRootView: not false } && UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			WeaponController.Instance.RoleFadeOut(UiSceneManager.Instance.GetRoleSystemRoleActor());
		}
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		TabDataList.Clear();
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}

	private void BackClick()
	{
		CloseMe();
	}

	protected void UpdateDynamicTabComponent()
	{
		TabDataList = GetWeaponTabList();
		int lastIndex = TabComponent.GetSelectedIndex();
		TabComponent.RefreshTabItemByLength(TabDataList.Count, () =>
		{
			int index = ((lastIndex > 0) ? lastIndex : 0);
			TabComponent.SelectToggleByIndex(index);
			BindRedDot();
		});
	}

	public List<UiDynamicTab> GetWeaponTabList()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.WeaponRootView);
		bool flag = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId).CanGoBreach();
		foreach (UiDynamicTab item in viewTabList)
		{
			UiDynamicTab current = item;
			if ((!(current.ChildViewName == EUiTabViewName.WeaponBreachView) || flag) && !((current.ChildViewName == EUiTabViewName.WeaponLevelUpView) & flag))
			{
				list.Add(current);
			}
		}
		return list;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 1)
		{
			if (TabComponent == null)
			{
				return null;
			}
			if (TabComponent.GetTabComponent().GetLayout() == null)
			{
				Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "角色界面聚焦引导的额外参数配置有误, 找不到Layout", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
				return null;
			}
			int tabId = int.Parse(configParams[0]);
			UUIItem rootItem = TabComponent.GetTabItemByIndex(TabDataList.FindIndex((UiDynamicTab data) => data.Id == tabId)).GetRootItem();
			if (rootItem != null)
			{
				return new UUIItem[2] { rootItem, rootItem };
			}
		}
		return null;
	}

	private void BindRedDot()
	{
		int num = TabDataList.FindIndex((UiDynamicTab config) => config.ChildViewName == EUiTabViewName.WeaponResonanceView);
		if (num >= 0)
		{
			TabComponent.GetTabItemByIndex(num)?.BindRedDot(ERedDotName.RedDotWeaponResonanceTab, WeaponIncId);
		}
	}

	private void UnBindRedDot()
	{
		int num = TabDataList.FindIndex((UiDynamicTab config) => config.ChildViewName == EUiTabViewName.WeaponResonanceView);
		if (num >= 0)
		{
			WeaponTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(num);
			if (tabItemByIndex != null)
			{
				tabItemByIndex.UnBindRedDot();
				RedDotController.Instance.UnBindRedDotAndClearData(ERedDotName.RedDotWeaponResonanceTab);
			}
		}
	}
}
