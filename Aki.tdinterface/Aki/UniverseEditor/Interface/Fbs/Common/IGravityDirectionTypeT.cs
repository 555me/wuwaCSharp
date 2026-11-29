namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionTypeT
{
	public EGravityDirectionType Type { get; set; }

	public IGravityDirectionTypeT()
	{
		Type = EGravityDirectionType.SelfRotation;
	}
}
