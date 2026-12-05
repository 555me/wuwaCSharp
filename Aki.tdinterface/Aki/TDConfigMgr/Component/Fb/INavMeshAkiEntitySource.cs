using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INavMeshAkiEntitySource : INavMeshSourceTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INavMeshAkiEntitySource Instance;

	public override ENavMeshSourceType Type => (ENavMeshSourceType)Instance.Type;

	public virtual int SourceId => Instance.SourceId;

	public static INavMeshAkiEntitySource Create(Aki.UniverseEditor.Interface.Fbs.Component.INavMeshAkiEntitySource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INavMeshAkiEntitySource
		{
			Instance = instance.Value
		};
	}
}
