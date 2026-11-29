namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionSelfRotationT
{
	public EGravityDirectionType Type { get; set; }

	public IGravityDirectionSelfRotationT()
	{
		Type = EGravityDirectionType.SelfRotation;
	}
}
