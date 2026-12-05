using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomPoolConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomPoolConfig Instance;

	public virtual int Id => Instance.Id;

	public virtual int Count => Instance.Count;

	public static IRandomPoolConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomPoolConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomPoolConfig
		{
			Instance = instance.Value
		};
	}
}
