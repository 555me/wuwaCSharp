using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientTpRelativeEntityPos : IClientTeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientTpRelativeEntityPos Instance;

	public override EClientTeleportType Type => (EClientTeleportType)Instance.Type;

	public virtual int SourcePosEntityId => Instance.SourcePosEntityId;

	public virtual int TargetPosEntityId => Instance.TargetPosEntityId;

	public static IClientTpRelativeEntityPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientTpRelativeEntityPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientTpRelativeEntityPos
		{
			Instance = instance.Value
		};
	}
}
