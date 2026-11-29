using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicAttachTarget : IAttachTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicAttachTarget Instance;

	public override EAttachType Type => (EAttachType)Instance.Type;

	public static IDynamicAttachTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicAttachTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicAttachTarget
		{
			Instance = instance.Value
		};
	}
}
