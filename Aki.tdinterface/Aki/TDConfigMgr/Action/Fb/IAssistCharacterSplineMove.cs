using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterSplineMove : IAssistCharacterMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterSplineMove Instance;

	public override EAssistCharacterMoveType Type => (EAssistCharacterMoveType)Instance.Type;

	public virtual int SplineId => Instance.SplineId;

	public static IAssistCharacterSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterSplineMove
		{
			Instance = instance.Value
		};
	}
}
