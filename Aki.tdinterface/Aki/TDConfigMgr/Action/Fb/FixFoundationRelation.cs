using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FixFoundationRelation : ActionParams
{
	private IFixFoundationRelation Instance;

	public static FixFoundationRelation Create(IFixFoundationRelation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FixFoundationRelation
		{
			Instance = instance.Value
		};
	}
}
