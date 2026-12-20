public class MechaDiyPresetRootData
{
	public EMechaDiyPresetViewMode Mode { get; }

	public MechaSuitData SuitData { get; }

	public MechaDiyPresetRootData(EMechaDiyPresetViewMode mode, MechaSuitData suitData)
	{
		Mode = mode;
		SuitData = suitData;
	}
}
