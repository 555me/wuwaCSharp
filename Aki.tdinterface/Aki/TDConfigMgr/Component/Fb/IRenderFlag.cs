using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderFlag
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderFlag Instance;

	public virtual ERenderFlagType Type => (ERenderFlagType)Instance.Type;

	public virtual bool Enable => Instance.Enable;

	public static IRenderFlag Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderFlag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderFlag
		{
			Instance = instance.Value
		};
	}
}
