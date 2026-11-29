using System;
using UnrealEngine;

public interface ITermExplanationRegistryParam
{
	UUIText UiText { get; set; }

	ETermExplanationViewType ViewType { get; set; }

	ETermExplanationReportType ReportType { get; set; }

	ETermExplanationViewAttachDirection? AttachDirection { get; set; }

	UUIItem? AttachItem { get; set; }

	Action? OnDisableClick { get; set; }

	(float, float)? CustomOffset { get; set; }

	ETermExplanationGroup? Group { get; set; }

	int? Priority { get; set; }

	ETermExplanationViewStyle? Style { get; set; }
}
