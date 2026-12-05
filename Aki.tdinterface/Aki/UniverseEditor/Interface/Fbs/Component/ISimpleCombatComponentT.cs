namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISimpleCombatComponentT
{
	public bool Disabled { get; set; }

	public int Id { get; set; }

	public byte NullMask { get; set; }

	public ISimpleCombatComponentT()
	{
		Disabled = false;
		Id = 0;
		NullMask = 0;
	}
}
