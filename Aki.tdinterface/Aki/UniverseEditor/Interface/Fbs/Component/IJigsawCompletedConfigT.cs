namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawCompletedConfigT
{
	public bool IsSilentPiece { get; set; }

	public bool IsSilentFoundation { get; set; }

	public byte NullMask { get; set; }

	public IJigsawCompletedConfigT()
	{
		IsSilentPiece = false;
		IsSilentFoundation = false;
		NullMask = 0;
	}
}
