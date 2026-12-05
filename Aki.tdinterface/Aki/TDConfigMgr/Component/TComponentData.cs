using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TComponentData
{
	private Aki.TDConfigMgr.Component.Fb.TComponentData FbInstance;

	public virtual string Key => FbInstance.Key;

	public virtual IComponentBase Value => FbInstance.Value;

	public static TComponentData Create(Aki.TDConfigMgr.Component.Fb.TComponentData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TComponentData
		{
			FbInstance = instance
		};
	}
}
