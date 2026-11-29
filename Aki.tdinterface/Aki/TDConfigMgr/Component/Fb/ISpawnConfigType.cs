using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnConfigType Instance;

	public virtual ESpawnConfigType Type => (ESpawnConfigType)Instance.Type;

	public static ISpawnConfigType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnConfigType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnConfigType
		{
			Instance = instance.Value
		};
	}
}
