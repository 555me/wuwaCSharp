namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDungeonEntryComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IDungeonEntryComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
