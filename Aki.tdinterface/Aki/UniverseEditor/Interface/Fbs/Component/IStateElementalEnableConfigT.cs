namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateElementalEnableConfigT
{
	public string State { get; set; }

	public bool ElementalEnable { get; set; }

	public IStateElementalEnableConfigT()
	{
		State = null;
		ElementalEnable = false;
	}
}
