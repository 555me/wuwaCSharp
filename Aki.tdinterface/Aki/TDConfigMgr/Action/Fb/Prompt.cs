using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Prompt : ActionParams
{
	private IPrompt Instance;

	public virtual int GeneralTextId => Instance.GeneralTextId;

	public static Prompt Create(IPrompt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Prompt
		{
			Instance = instance.Value
		};
	}
}
