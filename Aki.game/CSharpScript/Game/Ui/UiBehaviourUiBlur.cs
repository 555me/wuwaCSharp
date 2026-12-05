using System;
using System.Collections.Generic;
using Aki.Config;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiBehaviourUiBlur : IUiBehavior, IStaticVariableResetter
{
	private ELayerType? CurrentLayer;

	protected UiViewBase? CurrentView;

	private bool IfNeedBlurEffect;

	private static List<int>? _blurViewSet;

	private static List<int> BlurViewSet => _blurViewSet;

	static UiBehaviourUiBlur()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void OnUiStart()
	{
		if ((CurrentLayer.GetValueOrDefault() & (ELayerType.Normal | ELayerType.Plot | ELayerType.Pop)) == 0)
		{
			return;
		}
		IfNeedBlurEffect = true;
		if (CurrentView != null)
		{
			UiBlurLogic.Instance.SetNormalUiRenderAfterBlur(CurrentView);
			int viewId = CurrentView.GetViewId();
			if (!BlurViewSet.Contains(viewId))
			{
				BlurViewSet.Add(viewId);
			}
		}
		RefreshViewBlurMode();
	}

	public void OnUiShow()
	{
		if (IfNeedBlurEffect && !HasExitingPartialBlurView())
		{
			SetSaveModeByCurrentView();
			if (CurrentView != null)
			{
				UiBlurLogic.Instance.SetNormalUiRenderAfterBlur(CurrentView);
			}
		}
	}

	public void OnUiHide()
	{
	}

	private bool HasExitingPartialBlurView()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		int? num = CurrentView?.GetViewId();
		foreach (int item in BlurViewSet)
		{
			if (item == num)
			{
				continue;
			}
			UiViewBase view = UiManager.Instance.GetView(item);
			if (view == null || (!view.IsStartOrStarting && !view.IsShowOrShowing && !view.IsHiding))
			{
				continue;
			}
			Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(view.ViewInfo.Name);
			if (uiShowConfig.HasValue)
			{
				UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
				if (valueOrDefault.PartialBlur)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetSaveModeByCurrentView()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(CurrentView.ViewInfo.Name);
		if (uiShowConfig.HasValue)
		{
			UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
			if (valueOrDefault.PartialBlur)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.LGUIBlurTexture.save 1", (APlayerController)null);
				return;
			}
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.LGUIBlurTexture.save 0", (APlayerController)null);
	}

	private void RefreshViewBlurMode()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (!IfNeedBlurEffect)
		{
			return;
		}
		int? num = ((BlurViewSet.Count > 0) ? new int?(BlurViewSet[BlurViewSet.Count - 1]) : ((int?)null));
		if (!num.HasValue)
		{
			return;
		}
		UiViewBase view = UiManager.Instance.GetView(num.Value);
		if (view != null)
		{
			Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(view.ViewInfo.Name);
			bool? flag;
			if (!uiShowConfig.HasValue)
			{
				flag = null;
			}
			else
			{
				UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
				flag = valueOrDefault.PartialBlur;
			}
			bool? flag2 = flag;
			if (flag2.HasValue && flag2.Value)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.LGUIBlurTexture.save 1", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.LGUIBlurTexture.save 0", (APlayerController)null);
			}
		}
	}

	public void RefreshBlur()
	{
		if (IfNeedBlurEffect)
		{
			UiBlurLogic.Instance.SetNormalUiRenderAfterBlur(CurrentView);
		}
	}

	public void ChangeNeedBlurState(bool state)
	{
		IfNeedBlurEffect = state;
	}

	public void SetCurrentLayer(ELayerType layerType)
	{
		CurrentLayer = layerType;
	}

	public void SetViewInfo(UiViewBase baseView)
	{
		CurrentView = baseView;
	}

	public void OnDestroy()
	{
		if (CurrentView != null)
		{
			BlurViewSet.Remove(CurrentView.GetViewId());
		}
		RefreshViewBlurMode();
		if (IfNeedBlurEffect && (CurrentLayer == ELayerType.Pop || IsCurrentViewPartialBlur()))
		{
			UiBlurLogic.Instance.ResumeTopUiRenderAfterBlur();
		}
	}

	public bool IsCurrentViewPartialBlur()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (IfNeedBlurEffect)
		{
			UiViewBase? currentView = CurrentView;
			if (currentView != null && (currentView.ViewInfo?.Name).HasValue)
			{
				Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(CurrentView.ViewInfo.Name);
				if (!uiShowConfig.HasValue)
				{
					return false;
				}
				UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
				return valueOrDefault.PartialBlur;
			}
		}
		return false;
	}

	public UniTask OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public static void CreateStaticDefaultValue()
	{
		_blurViewSet = new List<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		_blurViewSet = null;
	}
}
