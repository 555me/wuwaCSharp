using System;
using Aki.Config;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Ui;

public class UiBehaviourUiBlur : IUiBehavior
{
	private ELayerType? CurrentLayer;

	protected UiViewBase? CurrentView;

	private bool IfNeedBlurEffect;

	UniTask IUiBehavior.OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	void IUiBehavior.OnUiStart()
	{
		if ((CurrentLayer.GetValueOrDefault() & (ELayerType.Normal | ELayerType.Plot | ELayerType.Pop)) != 0)
		{
			IfNeedBlurEffect = true;
			UiBlurLogic.Instance.RegisterBlurView(this);
			RefreshBlur();
		}
	}

	void IUiBehavior.OnUiShow()
	{
		RefreshBlur();
	}

	void IUiBehavior.OnUiHide()
	{
	}

	void IUiBehavior.OnDestroy()
	{
		UiBlurLogic.Instance.UnregisterBlurView(this);
		RefreshBlur();
	}

	public UiViewBase? GetBlurView()
	{
		if (!IfNeedBlurEffect)
		{
			return null;
		}
		return CurrentView;
	}

	public void RefreshBlur()
	{
		UiBlurLogic.Instance.RefreshUiBlur();
	}

	public void ChangeNeedBlurState(bool state)
	{
		if ((CurrentLayer.GetValueOrDefault() & (ELayerType.Normal | ELayerType.Plot | ELayerType.Pop)) != 0 && IfNeedBlurEffect != state)
		{
			IfNeedBlurEffect = state;
			RefreshBlur();
		}
	}

	public void SetCurrentLayer(ELayerType layerType)
	{
		CurrentLayer = layerType;
	}

	public void SetViewInfo(UiViewBase baseView)
	{
		CurrentView = baseView;
	}

	public bool IsCurrentViewPartialBlur()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (IfNeedBlurEffect)
		{
			UiViewBase? currentView = CurrentView;
			if (currentView != null)
			{
				_ = currentView.ViewInfo.Name;
				if (0 == 0)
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
		}
		return false;
	}

	public bool IsCurrentViewPartialBlurActive()
	{
		if (IsCurrentViewPartialBlur())
		{
			return UiBlurLogic.Instance.IsUiBlurActive(CurrentView);
		}
		return false;
	}
}
