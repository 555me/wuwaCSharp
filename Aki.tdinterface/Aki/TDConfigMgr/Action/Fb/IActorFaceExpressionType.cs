using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFaceExpressionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionType Instance;

	public virtual EActorFaceExpressionType Type => (EActorFaceExpressionType)Instance.Type;

	public static IActorFaceExpressionType Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFaceExpressionType
		{
			Instance = instance.Value
		};
	}
}
