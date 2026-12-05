using System;

public class VisionRefineRefineTabData
{
	public bool IsChosen;

	public EVisionRefineRefineType RefineType;

	public string? TabTextId;

	public Action? OnClick;

	public Func<EVisionRefineRefineType, bool>? CanChangeExecute;
}
