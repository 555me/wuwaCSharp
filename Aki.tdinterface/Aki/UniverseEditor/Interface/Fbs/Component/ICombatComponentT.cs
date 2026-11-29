namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICombatComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public ICombatComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
