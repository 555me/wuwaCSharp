using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionInDigitalScreen : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionInDigitalScreen Instance;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual int ConfigId => Instance.ConfigId;

	public static ITeleportTransitionInDigitalScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionInDigitalScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionInDigitalScreen
		{
			Instance = instance.Value
		};
	}
}
