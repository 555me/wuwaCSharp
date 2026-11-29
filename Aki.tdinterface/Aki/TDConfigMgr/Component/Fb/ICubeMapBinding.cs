using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICubeMapBinding
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICubeMapBinding Instance;

	public virtual string CubeMapActorKey => Instance.CubeMapActorKey;

	public virtual string CubeMapPath => Instance.CubeMapPath;

	public static ICubeMapBinding Create(Aki.UniverseEditor.Interface.Fbs.Component.ICubeMapBinding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICubeMapBinding
		{
			Instance = instance.Value
		};
	}
}
