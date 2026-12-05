using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class LanguageSettingViewBase : IStaticVariableResetter
{
	public static EUiViewName? BackToPrevLangSettingViewName;

	public static Action<int, float>? ApplyValueFunc;

	static LanguageSettingViewBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		BackToPrevLangSettingViewName = null;
		ApplyValueFunc = null;
	}

	public static void ResetStaticDefaultValue()
	{
		BackToPrevLangSettingViewName = null;
		ApplyValueFunc = null;
	}
}
public class LanguageSettingViewBase<T> : UiViewBase where T : LanguageToggleBase
{
	protected MenuData? MenuDataIns;

	protected ButtonItem? CancelButton;

	protected ButtonItem? ConfirmButton;

	protected GenericScrollView<UiPanelBase>? ScrollView;

	protected T? SelectedToggle;

	private IReadOnlyList<object?>? MenuChangeParam;

	protected bool IsConfirm;

	protected UUIExtendToggle CoverRoleLangToggle;

	protected UUIText CoverRoleTxt;

	protected UUIItem RoleLangDeleteHint;

	protected UUIText RoleLangDeleteHintTxt;

	public LanguageSettingViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		CoverRoleLangToggle = GetExtendToggle(6);
		CoverRoleTxt = GetText(7);
		RoleLangDeleteHint = GetItem(4);
		RoleLangDeleteHintTxt = GetText(5);
		MenuChangeParam = OpenParam as IReadOnlyList<object>;
		MenuDataIns = ((MenuChangeParam != null && MenuChangeParam.Count > 0) ? (MenuChangeParam[0] as MenuData) : null);
		if (MenuChangeParam != null && MenuChangeParam.Count > 1 && MenuChangeParam[1] is Action<int, float> applyValueFunc)
		{
			LanguageSettingViewBase.ApplyValueFunc = applyValueFunc;
		}
		CancelButton = new ButtonItem(GetItem(1));
		ConfirmButton = new ButtonItem(GetItem(2));
		CancelButton.SetFunction(DoClose);
		ConfirmButton.SetFunction(DoConfirm);
		ScrollView = new GenericScrollView<UiPanelBase>(GetScrollViewWithScrollbar(3), DoRefreshScrollView);
		InitScrollViewData();
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, MenuDataIns.FunctionName ?? "");
		ChildPopView?.PopItem.OverrideBackBtnCallBack(() =>
		{
			DoClose(0);
		});
	}

	protected virtual void InitScrollViewData()
	{
		List<int> list = new List<int>();
		foreach (LanguageDefine languageDefineDatum in MenuTool.GetLanguageDefineData())
		{
			list.Add(languageDefineDatum.LanguageType);
		}
		list.Sort((int a, int b) => a - b);
		ScrollView.RefreshByData(list);
	}

	private void DoClose(int _)
	{
		CloseMe();
	}

	private void DoConfirm(int _)
	{
		IsConfirm = true;
		DoClose(0);
	}

	protected override void OnAfterHide()
	{
		int targetConfig = MenuController.Instance.GetTargetConfig(MenuDataIns.FunctionId);
		if (IsConfirm && SelectedToggle.GetIndex() != targetConfig && MenuChangeParam != null && MenuDataIns != null && LanguageSettingViewBase.ApplyValueFunc != null)
		{
			LanguageSettingViewBase.ApplyValueFunc((int)MenuDataIns.FunctionId, SelectedToggle.GetIndex());
		}
		IsConfirm = false;
	}

	protected override void OnBeforeDestroyImplement()
	{
		if (ScrollView != null)
		{
			ScrollView.ClearChildren();
			ScrollView = null;
		}
	}

	protected void DoSelected(LanguageToggleBase newToggle, EToggleState newToggleState)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (SelectedToggle != newToggle && (int)newToggleState == 1)
		{
			SelectedToggle?.UnSelect();
		}
		SelectedToggle = newToggle as T;
		OnSelected(SelectedToggle, newToggleState);
	}

	protected virtual ILayoutItem<UiPanelBase>? DoRefreshScrollView(object index, UUIItem uiItem, int _)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		string audioCodeById = GameSettingsManager.Instance.GetAudioCodeById((int)index);
		LanguageUpdater updater = LanguageUpdateManager.Instance.GetUpdater(audioCodeById);
		if (updater != null)
		{
			updater.CalculateDownloadStatus("LanguageSettingViewBase DoRefreshScrollView");
		}
		int targetConfig = MenuController.Instance.GetTargetConfig(EFunction.VOICELANGUAGE);
		bool flag = (int)index == targetConfig && updater != null && (int)updater.Status == 2;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("index", (int)index);
		buffer[1] = ("targetIndex", targetConfig);
		buffer[2] = ("languageCode", audioCodeById);
		buffer[3] = ("updaterStatus", updater?.Status);
		buffer[4] = ("isToggled", flag);
		instance.Info((ELogModule)247, (ELogAuthor)96, "[语音下载] DoRefreshScrollView", (ReadOnlySpan<(string, object)>)buffer);
		T val = CreateToggle(uiItem, (int)index, flag);
		if (val == null)
		{
			return null;
		}
		if (flag)
		{
			SelectedToggle = val;
		}
		else
		{
			val.UnSelect();
		}
		val.SetSelectedCallBack(DoSelected);
		OnRefreshView(val);
		return null;
	}

	protected virtual T? CreateToggle(UUIItem uiItem, int index, bool isToggled)
	{
		Log.Instance.Error((ELogModule)126, (ELogAuthor)65, "必须重写CreateToggle", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	protected virtual void OnRefreshView(T newToggle)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, MenuDataIns.FunctionName ?? "");
	}

	protected virtual void OnSelected(T newToggle, EToggleState newToggleState)
	{
	}
}
