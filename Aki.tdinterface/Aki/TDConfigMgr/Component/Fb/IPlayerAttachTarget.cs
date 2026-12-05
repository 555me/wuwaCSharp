using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPlayerAttachTarget : IAttachTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPlayerAttachTarget Instance;

	public override EAttachType Type => (EAttachType)Instance.Type;

	public static IPlayerAttachTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.IPlayerAttachTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerAttachTarget
		{
			Instance = instance.Value
		};
	}
}
