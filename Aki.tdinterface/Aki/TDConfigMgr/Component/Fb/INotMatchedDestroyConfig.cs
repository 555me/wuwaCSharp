using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INotMatchedDestroyConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INotMatchedDestroyConfig Instance;

	public virtual bool? SetGiverVisible
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SetGiverVisible;
		}
	}

	public static INotMatchedDestroyConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.INotMatchedDestroyConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INotMatchedDestroyConfig
		{
			Instance = instance.Value
		};
	}
}
