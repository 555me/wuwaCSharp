namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicLevelPlayComponentT
{
	public bool Disabled { get; set; }

	public int DynamicLevelPlayId { get; set; }

	public byte NullMask { get; set; }

	public IDynamicLevelPlayComponentT()
	{
		Disabled = false;
		DynamicLevelPlayId = 0;
		NullMask = 0;
	}
}
