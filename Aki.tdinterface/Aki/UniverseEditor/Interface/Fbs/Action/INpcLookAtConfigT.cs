namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtConfigT
{
	public TNpcLookAtTypeUnion Target { get; set; }

	public bool IsKeepOverAngle { get; set; }

	public float MaxDistance { get; set; }

	public float MaxAngle { get; set; }

	public byte NullMask { get; set; }

	public INpcLookAtConfigT()
	{
		Target = null;
		IsKeepOverAngle = false;
		MaxDistance = 0f;
		MaxAngle = 0f;
		NullMask = 0;
	}
}
