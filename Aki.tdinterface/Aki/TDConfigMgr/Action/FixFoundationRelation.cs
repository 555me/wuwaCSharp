using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FixFoundationRelation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FixFoundationRelation? FbInstance;

	public static FixFoundationRelation Create(Aki.TDConfigMgr.Action.Fb.FixFoundationRelation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FixFoundationRelation
		{
			FbInstance = instance
		};
	}
}
