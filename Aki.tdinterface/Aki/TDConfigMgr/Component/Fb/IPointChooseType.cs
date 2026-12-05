using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPointChooseType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPointChooseType Instance;

	public virtual EPointChooseType Type => (EPointChooseType)Instance.Type;

	public static IPointChooseType Create(Aki.UniverseEditor.Interface.Fbs.Component.IPointChooseType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPointChooseType
		{
			Instance = instance.Value
		};
	}
}
