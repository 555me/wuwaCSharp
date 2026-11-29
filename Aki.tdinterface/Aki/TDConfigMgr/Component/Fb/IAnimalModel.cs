using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAnimalModel : IModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAnimalModel Instance;

	private IMeshAnimalModel? _AnimalModelCache;

	private bool _AnimalModelInited;

	public override EModelType Type => (EModelType)Instance.Type;

	public virtual string BlueprintPath => Instance.BlueprintPath;

	public virtual IMeshAnimalModel? AnimalModel
	{
		get
		{
			if (_AnimalModelInited)
			{
				return _AnimalModelCache;
			}
			_AnimalModelInited = true;
			_AnimalModelCache = IMeshAnimalModel.Create(Instance.AnimalModel);
			return _AnimalModelCache;
		}
	}

	public virtual string Abp => Instance.Abp;

	public static IAnimalModel Create(Aki.UniverseEditor.Interface.Fbs.Component.IAnimalModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAnimalModel
		{
			Instance = instance.Value
		};
	}
}
