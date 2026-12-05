using System;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Ui;

public class UiBlurLogic : Singleton
{
	private static UiBlurLogic? _instance;

	public static UiBlurLogic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiBlurLogic();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void SetGlobalBlurIndex(UUIItem? uiItem)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (uiItem != null)
		{
			TsUiBlur tsUiBlur = ((UActorComponent)uiItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) as TsUiBlur;
			UUIItem val = null;
			if (tsUiBlur != null)
			{
				val = ((tsUiBlur.OverrideItem == null) ? uiItem : ((UUIItem)tsUiBlur.OverrideItem.RootComponent));
				tsUiBlur.ApplyItem = uiItem;
			}
			if (val == null || !tsUiBlur.EnableUiBlur)
			{
				ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectExtensions.GetWorld((UObject)(object)uiItem));
			}
			else
			{
				ULGUIBPLibrary.SetGlobalBlurUIItem(val, UObjectExtensions.GetWorld((UObject)(object)uiItem));
			}
		}
	}

	private UUIItem GetRootItem(UiViewBase view)
	{
		if (view is IPopViewWithCustomUiBlurItem popViewWithCustomUiBlurItem)
		{
			return popViewWithCustomUiBlurItem.GetOverrideRootItem();
		}
		if (view.ChildPopView != null)
		{
			return view.ChildPopView.GetPopViewRootItem();
		}
		return view.GetBlurRootItem();
	}

	public void SetNormalUiRenderAfterBlur(UiViewBase view)
	{
		SetGlobalBlurIndex(GetRootItem(view));
	}

	public void ResumeTopUiRenderAfterBlur()
	{
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Pop);
		if (topView != null && topView.IsShowOrShowing)
		{
			SetNormalUiRenderAfterBlur(topView);
			return;
		}
		topView = UiModel.Instance.GetTopView(ELayerType.Plot);
		if (topView != null)
		{
			SetNormalUiRenderAfterBlur(topView);
			return;
		}
		topView = UiModel.Instance.GetTopView(ELayerType.Normal);
		if (topView != null)
		{
			SetNormalUiRenderAfterBlur(topView);
		}
		else
		{
			ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiBlurLogic? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiBlurLogic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
