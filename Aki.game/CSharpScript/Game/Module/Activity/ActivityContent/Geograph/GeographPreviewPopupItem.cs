using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public sealed class GeographPreviewPopupItem : UiPanelBase
{
	private readonly UUIItem? BlurHost;

	private TsUiBlur? UiBlur;

	public Action<bool>? OnVisibleChanged;

	public GeographPreviewPopupItem(UUIItem? blurHost)
	{
		SkipDestroyActor = true;
		BlurHost = blurHost;
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? blurHost = BlurHost;
		AActor val = ((blurHost != null) ? ((UActorComponent)blurHost).GetOwner() : null);
		UiBlur = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		if (UiBlur != null)
		{
			UiBlur.OverrideItem = val;
		}
	}

	protected override void OnAfterShow()
	{
		SetUiBlurEnabled(enabled: true);
		OnVisibleChanged?.Invoke(obj: true);
	}

	protected override void OnAfterHide()
	{
		SetUiBlurEnabled(enabled: false);
		OnVisibleChanged?.Invoke(obj: false);
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			UiBlurLogic.Instance.RefreshUiBlur();
		}
	}
}
