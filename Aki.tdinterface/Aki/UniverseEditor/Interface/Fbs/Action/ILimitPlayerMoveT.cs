namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerMoveT
{
	public ELimitPlayOperation Type { get; set; }

	public bool IsOnlyForward { get; set; }

	public byte NullMask { get; set; }

	public ILimitPlayerMoveT()
	{
		Type = ELimitPlayOperation.AllowCamera;
		IsOnlyForward = false;
		NullMask = 0;
	}
}
