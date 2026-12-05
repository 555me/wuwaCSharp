using System;

internal class CalabashAttributeData
{
	public ECalabashAttributeDataType Type = ECalabashAttributeDataType.Default;

	public string? Name;

	public TableTextArgNew? Value;

	public bool IsUp;

	public bool IsCost;

	public int CostCount;

	public bool CurrentSelect;

	public int CurrentSelectLevel;

	public Action<CalabashAttributeData>? ClickCallBack;

	public bool IsToggleRaycast;
}
