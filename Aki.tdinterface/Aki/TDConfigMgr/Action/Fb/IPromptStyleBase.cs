using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPromptStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBase Instance;

	public virtual EPromptStyle Type => (EPromptStyle)Instance.Type;

	public static IPromptStyleBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPromptStyleBase
		{
			Instance = instance.Value
		};
	}
}
