using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;

[Controller(0)]
public class AdvanceNoticeController : ActivityControllerBase
{
	private static AdvanceNoticeController? _Instance;

	public static AdvanceNoticeController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityPreviewGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new AdvanceNoticeSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new AdvanceNoticeData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public void OpenAdvanceNoticeView(int advertisingPageInfoId, int selectedTabId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AdvanceNoticeViewModel advanceNoticeViewModel = new AdvanceNoticeViewModel();
		advanceNoticeViewModel.DefaultSelectedTabId = selectedTabId;
		AdvertisingPageInfo advertisingPageInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoById(advertisingPageInfoId);
		advanceNoticeViewModel.TabList = new List<int>(advertisingPageInfoById.GetTabIdArrayArray());
		advanceNoticeViewModel.ActivityId = advertisingPageInfoById.ActivityId;
		UiManager.Instance.OpenView(EUiViewName.AdvanceNoticeRootView, advanceNoticeViewModel);
	}

	public static AdvanceNoticeController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AdvanceNoticeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdvanceNoticeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
