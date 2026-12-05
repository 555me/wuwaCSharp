using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPromptStyleBattle2 : IPromptStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBattle2 Instance;

	public override EPromptStyle Type => (EPromptStyle)Instance.Type;

	public static IPromptStyleBattle2 Create(Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleBattle2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPromptStyleBattle2
		{
			Instance = instance.Value
		};
	}
}
