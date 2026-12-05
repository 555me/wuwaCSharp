using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientModifySelfTarget : IClientModifyTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientModifySelfTarget Instance;

	public override EClientModifyTargetType Type => (EClientModifyTargetType)Instance.Type;

	public static IClientModifySelfTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientModifySelfTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientModifySelfTarget
		{
			Instance = instance.Value
		};
	}
}
