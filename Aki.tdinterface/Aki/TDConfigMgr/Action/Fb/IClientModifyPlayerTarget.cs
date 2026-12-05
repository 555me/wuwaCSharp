using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientModifyPlayerTarget : IClientModifyTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientModifyPlayerTarget Instance;

	public override EClientModifyTargetType Type => (EClientModifyTargetType)Instance.Type;

	public static IClientModifyPlayerTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientModifyPlayerTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientModifyPlayerTarget
		{
			Instance = instance.Value
		};
	}
}
