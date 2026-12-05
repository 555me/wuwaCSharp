using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithCharacterDisplay : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCharacterDisplay Instance;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual int StyleId => Instance.StyleId;

	public static ITeleportTransitionWithCharacterDisplay Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCharacterDisplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithCharacterDisplay
		{
			Instance = instance.Value
		};
	}
}
