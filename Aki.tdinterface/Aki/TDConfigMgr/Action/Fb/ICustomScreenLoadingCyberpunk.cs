using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenLoadingCyberpunk : ICustomScreenLoadingTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoadingCyberpunk Instance;

	public override ECustomScreenLoading Type => (ECustomScreenLoading)Instance.Type;

	public static ICustomScreenLoadingCyberpunk Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoadingCyberpunk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenLoadingCyberpunk
		{
			Instance = instance.Value
		};
	}
}
