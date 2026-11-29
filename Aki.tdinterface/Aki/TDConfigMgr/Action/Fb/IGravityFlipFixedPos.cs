using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGravityFlipFixedPos : ITeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGravityFlipFixedPos Instance;

	public override ETeleportType Type => (ETeleportType)Instance.Type;

	public virtual int GravityAndPosEntityId => Instance.GravityAndPosEntityId;

	public static IGravityFlipFixedPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IGravityFlipFixedPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGravityFlipFixedPos
		{
			Instance = instance.Value
		};
	}
}
