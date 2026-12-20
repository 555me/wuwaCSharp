using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SwitchTargetAssistCharacter : ActionParams
{
	private ISwitchTargetAssistCharacter Instance;

	public virtual int Id => Instance.Id;

	public static SwitchTargetAssistCharacter Create(ISwitchTargetAssistCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SwitchTargetAssistCharacter
		{
			Instance = instance.Value
		};
	}
}
