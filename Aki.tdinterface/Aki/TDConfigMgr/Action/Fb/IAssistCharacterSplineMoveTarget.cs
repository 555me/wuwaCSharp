using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterSplineMoveTarget : ISplineMoveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterSplineMoveTarget Instance;

	public override ESplineMoveTargetType Type => (ESplineMoveTargetType)Instance.Type;

	public virtual int TrailRoleId => Instance.TrailRoleId;

	public static IAssistCharacterSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
