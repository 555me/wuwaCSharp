using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IModelId : IModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IModelId Instance;

	public override EModelType Type => (EModelType)Instance.Type;

	public virtual int ModelId => Instance.ModelId;

	public static IModelId Create(Aki.UniverseEditor.Interface.Fbs.Component.IModelId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModelId
		{
			Instance = instance.Value
		};
	}
}
