using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IQteType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IQteType Instance;

	public virtual EQteType Type => (EQteType)Instance.Type;

	public virtual int QteId => Instance.QteId;

	public static IQteType Create(Aki.UniverseEditor.Interface.Fbs.Component.IQteType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQteType
		{
			Instance = instance.Value
		};
	}
}
