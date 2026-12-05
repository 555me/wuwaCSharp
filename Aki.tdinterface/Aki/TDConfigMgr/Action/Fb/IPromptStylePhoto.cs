using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPromptStylePhoto : IPromptStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPromptStylePhoto Instance;

	public override EPromptStyle Type => (EPromptStyle)Instance.Type;

	public static IPromptStylePhoto Create(Aki.UniverseEditor.Interface.Fbs.Action.IPromptStylePhoto? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPromptStylePhoto
		{
			Instance = instance.Value
		};
	}
}
