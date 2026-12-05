namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicSpawnMonsterPointComponentT
{
	public bool Disabled { get; set; }

	public int TagId { get; set; }

	public byte NullMask { get; set; }

	public IDynamicSpawnMonsterPointComponentT()
	{
		Disabled = false;
		TagId = 0;
		NullMask = 0;
	}
}
