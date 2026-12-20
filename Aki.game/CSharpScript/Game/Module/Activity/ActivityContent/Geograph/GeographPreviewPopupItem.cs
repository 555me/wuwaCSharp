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
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? blurHost = BlurHost;
		object obj;
		if (blurHost == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)blurHost).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null);
		}
		UiBlur = obj as TsUiBlur;
		if (UiBlur != null)
		{
			UiBlur.ApplyItem = BlurHost;
		}
	}

	protected override void OnAfterShow()
	{
		UiBlur?.SetEnableUiBlur(value: true);
		OnVisibleChanged?.Invoke(obj: true);
	}

	protected override void OnAfterHide()
	{
		UiBlur?.SetEnableUiBlur(value: false);
		OnVisibleChanged?.Invoke(obj: false);
	}
}
