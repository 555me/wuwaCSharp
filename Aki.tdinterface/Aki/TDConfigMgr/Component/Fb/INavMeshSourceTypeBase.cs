using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INavMeshSourceTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INavMeshSourceTypeBase Instance;

	public virtual ENavMeshSourceType Type => (ENavMeshSourceType)Instance.Type;

	public static INavMeshSourceTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.INavMeshSourceTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INavMeshSourceTypeBase
		{
			Instance = instance.Value
		};
	}
}
