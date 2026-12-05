using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPromptStyleDefault : IPromptStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleDefault Instance;

	public override EPromptStyle Type => (EPromptStyle)Instance.Type;

	public static IPromptStyleDefault Create(Aki.UniverseEditor.Interface.Fbs.Action.IPromptStyleDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPromptStyleDefault
		{
			Instance = instance.Value
		};
	}
}
