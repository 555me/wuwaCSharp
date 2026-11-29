using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMeshNpcModel : INpcModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMeshNpcModel Instance;

	public override ENpcModelType Type => (ENpcModelType)Instance.Type;

	public virtual string Mesh => Instance.Mesh;

	public static IMeshNpcModel Create(Aki.UniverseEditor.Interface.Fbs.Component.IMeshNpcModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMeshNpcModel
		{
			Instance = instance.Value
		};
	}
}
