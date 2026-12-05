namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveHeatParamT
{
	public ELiveParamType Type { get; set; }

	public int MinHeat { get; set; }

	public int MaxHeat { get; set; }

	public ILiveHeatParamT()
	{
		Type = ELiveParamType.Heat;
		MinHeat = 0;
		MaxHeat = 0;
	}
}
