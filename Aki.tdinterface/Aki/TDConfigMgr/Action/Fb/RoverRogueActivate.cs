using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RoverRogueActivate : ActionParams
{
	private IRoverRogueActivate Instance;

	public virtual ERoverRogueActivateType InteractType => (ERoverRogueActivateType)Instance.InteractType;

	public static RoverRogueActivate Create(IRoverRogueActivate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoverRogueActivate
		{
			Instance = instance.Value
		};
	}
}
