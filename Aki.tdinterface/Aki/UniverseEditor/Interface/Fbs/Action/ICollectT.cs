namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICollectT
{
	public int TargetEntity { get; set; }

	public byte NullMask { get; set; }

	public ICollectT()
	{
		TargetEntity = 0;
		NullMask = 0;
	}
}
