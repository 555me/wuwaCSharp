namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionWorldAxisT
{
	public EGravityDirectionType Type { get; set; }

	public EWorldAxisType WorldAxis { get; set; }

	public IGravityDirectionWorldAxisT()
	{
		Type = EGravityDirectionType.SelfRotation;
		WorldAxis = EWorldAxisType.PositiveX;
	}
}
