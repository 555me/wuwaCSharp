using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDaNpcModel : INpcModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDaNpcModel Instance;

	public override ENpcModelType Type => (ENpcModelType)Instance.Type;

	public virtual string Da => Instance.Da;

	public static IDaNpcModel Create(Aki.UniverseEditor.Interface.Fbs.Component.IDaNpcModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDaNpcModel
		{
			Instance = instance.Value
		};
	}
}
