namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographPlayerPerformT
{
	public int MontageId { get; set; }

	public int FaceId { get; set; }

	public byte NullMask { get; set; }

	public IPhotographPlayerPerformT()
	{
		MontageId = 0;
		FaceId = 0;
		NullMask = 0;
	}
}
