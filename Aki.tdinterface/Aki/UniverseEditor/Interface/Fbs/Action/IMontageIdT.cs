namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageIdT
{
	public int MontageId { get; set; }

	public bool IsAbp { get; set; }

	public byte NullMask { get; set; }

	public IMontageIdT()
	{
		MontageId = 0;
		IsAbp = false;
		NullMask = 0;
	}
}
