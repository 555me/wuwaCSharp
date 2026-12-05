using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPointGroupGenerateType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPointGroupGenerateType Instance;

	public virtual EPointGroupGenerateType Type => (EPointGroupGenerateType)Instance.Type;

	public static IPointGroupGenerateType Create(Aki.UniverseEditor.Interface.Fbs.Component.IPointGroupGenerateType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPointGroupGenerateType
		{
			Instance = instance.Value
		};
	}
}
