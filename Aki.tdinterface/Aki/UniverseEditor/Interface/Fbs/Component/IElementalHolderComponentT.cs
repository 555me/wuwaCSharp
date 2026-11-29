namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalHolderComponentT
{
	public bool Disabled { get; set; }

	public IElementalAbilityConfigT AbilityConfig { get; set; }

	public byte NullMask { get; set; }

	public IElementalHolderComponentT()
	{
		Disabled = false;
		AbilityConfig = null;
		NullMask = 0;
	}
}
