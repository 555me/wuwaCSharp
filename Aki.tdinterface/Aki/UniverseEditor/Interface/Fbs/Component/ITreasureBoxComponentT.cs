namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITreasureBoxComponentT
{
	public bool Disabled { get; set; }

	public int TypeId { get; set; }

	public bool IsSupportDiscoverDevice { get; set; }

	public byte NullMask { get; set; }

	public ITreasureBoxComponentT()
	{
		Disabled = false;
		TypeId = 0;
		IsSupportDiscoverDevice = false;
		NullMask = 0;
	}
}
