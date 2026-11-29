namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelPlayComponentT
{
	public bool Disabled { get; set; }

	public int LevelPlayId { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayComponentT()
	{
		Disabled = false;
		LevelPlayId = 0;
		NullMask = 0;
	}
}
