using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMeshAnimalModel : IAnimalModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMeshAnimalModel Instance;

	public override EAnimalModelType Type => (EAnimalModelType)Instance.Type;

	public virtual string Mesh => Instance.Mesh;

	public static IMeshAnimalModel Create(Aki.UniverseEditor.Interface.Fbs.Component.IMeshAnimalModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMeshAnimalModel
		{
			Instance = instance.Value
		};
	}
}
