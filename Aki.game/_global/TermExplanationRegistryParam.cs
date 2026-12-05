using System;
using UnrealEngine;

public class TermExplanationRegistryParam : ITermExplanationRegistryParam
{
	public UUIText UiText { get; set; }

	public ETermExplanationViewType ViewType { get; set; }

	public ETermExplanationReportType ReportType { get; set; }

	public ETermExplanationViewAttachDirection? AttachDirection { get; set; }

	public UUIItem? AttachItem { get; set; }

	public Action? OnDisableClick { get; set; }

	public (float, float)? CustomOffset { get; set; }

	public ETermExplanationGroup? Group { get; set; }

	public int? Priority { get; set; }

	public ETermExplanationViewStyle? Style { get; set; }
}
