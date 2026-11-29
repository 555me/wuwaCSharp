using System;

public interface IMotorcycleDiyEditOverviewOpenParam
{
	int PartId { get; set; }

	MotorcycleDiyPresetData? LocalPresetData { get; set; }

	Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }
}
