using System;

public class MotorcycleDiyEditOverviewOpenParam : IMotorcycleDiyEditOverviewOpenParam
{
	public int PartId { get; set; }

	public MotorcycleDiyPresetData? LocalPresetData { get; set; }

	public Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }
}
