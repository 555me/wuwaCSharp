using System;
using UnrealEngine;

public class TermTextRegistryHandle
{
	public int Id;

	private UUIText? UiTextInternal;

	private bool EnableInternal = true;

	private ETermExplanationViewType TypeInternal;

	public int ViewId;

	public ETermExplanationViewAttachDirection AttachDir;

	public UUIItem? AttachItem;

	public Action? OnDisableClick;

	public (float, float) Offset = (0f, 0f);

	public bool NeedHighlight = true;

	public string LastText = "";

	public bool LastHierarchyActive;

	public ETermExplanationGroup Group;

	public int Priority;

	public bool IsEnableStateDirty;

	public ETermExplanationViewStyle Style = ETermExplanationViewStyle.Default;

	public ETermExplanationReportType? ReportType;

	public UUIText? UiText => UiTextInternal;

	public bool Enable => EnableInternal;

	public ETermExplanationViewType Type => TypeInternal;

	public void SetEnable(bool enable)
	{
		EnableInternal = enable;
		IsEnableStateDirty = true;
	}

	public void SetUiText(UUIText? uiText)
	{
		UiTextInternal = uiText;
	}

	public void SetType(ETermExplanationViewType type)
	{
		TypeInternal = type;
	}

	public void Clear()
	{
		UUIText? uiText = UiText;
		AActor obj = ((uiText != null) ? ((UActorComponent)uiText).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			FUIBaseActorPreDestroyedSignature onPreDestroyed = ((AUIBaseActor)obj2).OnPreDestroyed;
			if (onPreDestroyed != null)
			{
				((FSparseDelegate)onPreDestroyed).Clear();
			}
		}
		UUIText? uiText2 = UiText;
		if (uiText2 != null && ((UnrealObject)uiText2).IsValid())
		{
			((FScriptDelegate)UiText.OnHyperLinkClickCallBack).Unbind();
		}
		SetEnable(enable: true);
		SetUiText(null);
		SetType(ETermExplanationViewType.Center);
		OnDisableClick = null;
		ViewId = 0;
		AttachDir = ETermExplanationViewAttachDirection.None;
		AttachItem = null;
		Offset = (0f, 0f);
		NeedHighlight = true;
		Group = ETermExplanationGroup.Default;
		Priority = 0;
		IsEnableStateDirty = false;
		Style = ETermExplanationViewStyle.Default;
		ReportType = null;
		Id = 0;
	}
}
