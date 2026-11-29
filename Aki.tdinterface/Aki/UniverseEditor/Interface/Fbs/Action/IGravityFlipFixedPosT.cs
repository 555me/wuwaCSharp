namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGravityFlipFixedPosT
{
	public ETeleportType Type { get; set; }

	public int GravityAndPosEntityId { get; set; }

	public IGravityFlipFixedPosT()
	{
		Type = ETeleportType.FixedPos;
		GravityAndPosEntityId = 0;
	}
}
