using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IICenterTextShowAll : ICenterTextShowType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextShowAll Instance;

	public override ECenterTextShowAnim Type => (ECenterTextShowAnim)Instance.Type;

	public static IICenterTextShowAll Create(Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextShowAll? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IICenterTextShowAll
		{
			Instance = instance.Value
		};
	}
}
