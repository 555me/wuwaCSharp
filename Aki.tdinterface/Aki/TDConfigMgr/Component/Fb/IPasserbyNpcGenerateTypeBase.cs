using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcGenerateTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcGenerateTypeBase Instance;

	public virtual EPasserbyNpcGenerateType Type => (EPasserbyNpcGenerateType)Instance.Type;

	public static IPasserbyNpcGenerateTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcGenerateTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcGenerateTypeBase
		{
			Instance = instance.Value
		};
	}
}
