using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFillType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFillType Instance;

	public virtual EFillType Type => (EFillType)Instance.Type;

	public static IFillType Create(Aki.UniverseEditor.Interface.Fbs.Component.IFillType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFillType
		{
			Instance = instance.Value
		};
	}
}
