using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextTypeBase Instance;

	public virtual ESceneTextType Type => (ESceneTextType)Instance.Type;

	public static ISceneTextTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextTypeBase
		{
			Instance = instance.Value
		};
	}
}
