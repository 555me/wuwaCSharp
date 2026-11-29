using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPromptStyleBattle : IPromptStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBattle Instance;

	public override EPromptStyle Type => (EPromptStyle)Instance.Type;

	public static IPromptStyleBattle Create(Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBattle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPromptStyleBattle
		{
			Instance = instance.Value
		};
	}
}
