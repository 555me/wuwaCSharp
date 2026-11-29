using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class GenericTabViewComponent
{
	private readonly EKeyMode KeyMode;

	private EUiTabViewName? SelectedKey;

	private readonly EUiTabViewName? Default;

	private readonly Dictionary<EUiTabViewName, UiTabViewBase> UiTabViewMap = new Dictionary<EUiTabViewName, UiTabViewBase>();

	private EUiTabViewName? HideTabViewKey;

	private readonly UUIItem RootViewItem;

	protected GenericTabViewComponent(UUIItem rootViewItem, EKeyMode keyMode = EKeyMode.Default)
	{
		RootViewItem = rootViewItem;
		KeyMode = keyMode;
		EventSystem.Instance.Add<GuideStepInfo, GuideFocusNew>(EEventName.GuideFocusNeedUiTabView, OnGuideFocusNeedUiTabView);
	}

	private void RegisterViewModule(CommonTabItemBase tabItem, UiTabViewBase tabView)
	{
		(tabItem as ITabViewRegister)?.RegisterViewModule(tabView);
	}

	private void ClearUiTabView()
	{
		foreach (UiTabViewBase value in UiTabViewMap.Values)
		{
			value.Destroy();
		}
		UiTabViewMap.Clear();
	}

	private void HideTabView(EUiTabViewName? selectKey)
	{
		if (!selectKey.HasValue)
		{
			return;
		}
		UiTabViewMap.TryGetValue(selectKey.Value, out UiTabViewBase value);
		if (value != null)
		{
			if (value.IsCreateOrCreating || value.IsStarting)
			{
				Log.Instance.Info((ELogModule)42, (ELogAuthor)10, "异步加载中,不执行页签隐藏", new ReadOnlySpan<(string, object)>(("TabViewName", (object)SelectedKey)));
			}
			else
			{
				value.HideUiTabView(fromToggle: true);
			}
		}
	}

	public void HideCurrentTabView()
	{
		if (!SelectedKey.HasValue)
		{
			return;
		}
		UiTabViewMap.TryGetValue(SelectedKey.Value, out UiTabViewBase value);
		if (value != null)
		{
			if (value.IsCreateOrCreating || value.IsStarting)
			{
				Log.Instance.Info((ELogModule)42, (ELogAuthor)10, "异步加载中,不执行页签隐藏", new ReadOnlySpan<(string, object)>(("TabViewName", (object)SelectedKey)));
				return;
			}
			value.HideUiTabView(fromToggle: true);
			SelectedKey = null;
		}
	}

	public void ToggleCallBackNew(object data, EUiTabViewName viewName, CommonTabItemBase? tabItem = null, object? extraParams = null, int? index = null)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName tabKey = GetTabKey(viewName, index);
		SelectedKey = tabKey;
		UiTabViewMap.TryGetValue(tabKey, out UiTabViewBase uiTabView);
		if (uiTabView == null)
		{
			IUiTabViewTsInfo uiTabViewBase = UiTabViewStorage.Instance.GetUiTabViewBase(viewName);
			if (uiTabViewBase == null)
			{
				return;
			}
			uiTabView = uiTabViewBase.CreateUiTabView();
			uiTabView.SetTabViewName(viewName);
			uiTabView.SetParams(data);
			uiTabView.SetExtraParams(extraParams);
			if (tabItem != null)
			{
				RegisterViewModule(tabItem, uiTabView);
			}
			UiTabViewMap[tabKey] = uiTabView;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(uiTabView.CreateByResourceIdAsync(uiTabViewBase.ResourceId, RootViewItem), (Action)(() =>
			{
				if (SelectedKey == tabKey)
				{
					if (HideTabViewKey.HasValue)
					{
						HideTabView(HideTabViewKey);
					}
					HideTabViewKey = tabKey;
					uiTabView?.ShowUiTabViewFromToggle();
				}
				else
				{
					uiTabView?.HideUiTabView(fromToggle: true);
				}
			})));
		}
		else
		{
			uiTabView.SetParams(data);
			uiTabView.SetExtraParams(extraParams);
		}
		if (!uiTabView.IsCreateOrCreating && !uiTabView.IsStarting)
		{
			if (HideTabViewKey.HasValue)
			{
				HideTabView(HideTabViewKey);
			}
			HideTabViewKey = tabKey;
			uiTabView.ShowUiTabViewFromToggle();
		}
	}

	public void ToggleCallBack(object data, EUiTabViewName viewName, CommonTabItemBase? tabItem = null, object? extraParams = null, int? index = null)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName tabKey = GetTabKey(viewName, index);
		if (SelectedKey.HasValue)
		{
			HideCurrentTabView();
		}
		SelectedKey = tabKey;
		UiTabViewMap.TryGetValue(tabKey, out UiTabViewBase uiTabView);
		if (uiTabView == null)
		{
			IUiTabViewTsInfo uiTabViewBase = UiTabViewStorage.Instance.GetUiTabViewBase(viewName);
			if (uiTabViewBase == null)
			{
				return;
			}
			uiTabView = uiTabViewBase.CreateUiTabView();
			uiTabView.SetTabViewName(viewName);
			uiTabView.SetParams(data);
			uiTabView.SetExtraParams(extraParams);
			if (tabItem != null)
			{
				RegisterViewModule(tabItem, uiTabView);
			}
			UiTabViewMap[tabKey] = uiTabView;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(uiTabView.CreateByResourceIdAsync(uiTabViewBase.ResourceId, RootViewItem), (Action)(() =>
			{
				if (SelectedKey == tabKey)
				{
					uiTabView?.ShowUiTabViewFromToggle();
				}
				else
				{
					uiTabView?.HideUiTabView(fromToggle: true);
				}
			})));
		}
		else
		{
			uiTabView.SetParams(data);
			uiTabView.SetExtraParams(extraParams);
		}
		if (!uiTabView.IsCreateOrCreating && !uiTabView.IsStarting)
		{
			uiTabView.ShowUiTabViewFromToggle();
		}
	}

	private EUiTabViewName GetTabKey(EUiTabViewName viewName, int? index = null)
	{
		if (KeyMode == EKeyMode.Index && !index.HasValue)
		{
			Log.Instance.Error((ELogModule)42, (ELogAuthor)28, "索引模式下必须传入索引", default(ReadOnlySpan<(string, object)>));
			return new EUiTabViewName("");
		}
		if (KeyMode == EKeyMode.Default)
		{
			return viewName;
		}
		return new EUiTabViewName(StringUtils.Format("{0}_{1}", new string[2]
		{
			viewName.ToString(),
			index.ToString()
		}));
	}

	public EUiTabViewName? GetCurrentTabViewName(int? index = null)
	{
		if (KeyMode == EKeyMode.Index && !index.HasValue)
		{
			Log.Instance.Error((ELogModule)42, (ELogAuthor)28, "索引模式下必须传入索引", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (KeyMode == EKeyMode.Index)
		{
			string[] array = SelectedKey?.ToString().Split('_');
			if (array == null || array.Length != 2)
			{
				Log.Instance.Error((ELogModule)42, (ELogAuthor)28, "索引模式下Key不符合规范", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (array[1] != index?.ToString())
			{
				Log.Instance.Error((ELogModule)42, (ELogAuthor)28, "索引模式下Key索引不一致", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return (EUiTabViewName)array[0];
		}
		return SelectedKey;
	}

	public UiTabViewBase? GetCurrentTabView()
	{
		if (!SelectedKey.HasValue)
		{
			return null;
		}
		UiTabViewMap.TryGetValue(SelectedKey.Value, out UiTabViewBase value);
		return value;
	}

	public UiTabViewBase? GetTabViewByTabKey(EUiTabViewName viewName, int? index = null)
	{
		UiTabViewMap.TryGetValue(GetTabKey(viewName, index), out UiTabViewBase value);
		return value;
	}

	public void SetCurrentTabViewState(bool bShow)
	{
		if (!SelectedKey.HasValue)
		{
			return;
		}
		UiTabViewMap.TryGetValue(SelectedKey.Value, out UiTabViewBase value);
		if (value != null)
		{
			if (bShow && value.IsHideOrHiding)
			{
				value.ShowUiTabViewFromView();
			}
			else if (!bShow && !value.IsHideOrHiding)
			{
				value.HideUiTabView(fromToggle: false);
			}
		}
	}

	public void DestroyTabViewComponent()
	{
		ClearUiTabView();
		EventSystem.Instance.Remove(EEventName.GuideFocusNeedUiTabView, (Delegate)new Action<GuideStepInfo, GuideFocusNew>(OnGuideFocusNeedUiTabView));
	}

	private void OnGuideFocusNeedUiTabView(GuideStepInfo stepInfo, GuideFocusNew focusConf)
	{
		EUiTabViewName? eUiTabViewName = SelectedKey ?? Default;
		string dynamicTabName = focusConf.DynamicTabName;
		EUiTabViewName? eUiTabViewName2 = eUiTabViewName;
		if (!(dynamicTabName != (eUiTabViewName2.HasValue ? ((string)eUiTabViewName2.GetValueOrDefault()) : null)))
		{
			UiTabViewMap.TryGetValue(eUiTabViewName.Value, out UiTabViewBase value);
			if (value != null)
			{
				stepInfo.ViewData?.SetAttachedView(value);
			}
		}
	}
}
