namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHackManagementComponentT
{
	public bool Disabled { get; set; }

	public int MaxHackingCount { get; set; }

	public float ValidDistance { get; set; }

	public byte NullMask { get; set; }

	public IHackManagementComponentT()
	{
		Disabled = false;
		MaxHackingCount = 0;
		ValidDistance = 0f;
		NullMask = 0;
	}
}
