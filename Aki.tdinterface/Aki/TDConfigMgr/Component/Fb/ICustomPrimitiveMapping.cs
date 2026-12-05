using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICustomPrimitiveMapping
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICustomPrimitiveMapping Instance;

	public virtual string KeyPrefix => Instance.KeyPrefix;

	public virtual int Index => Instance.Index;

	public static ICustomPrimitiveMapping Create(Aki.UniverseEditor.Interface.Fbs.Component.ICustomPrimitiveMapping? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomPrimitiveMapping
		{
			Instance = instance.Value
		};
	}
}
