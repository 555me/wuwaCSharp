using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFaceExpressionStop : IActorFaceExpressionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionStop Instance;

	public override EActorFaceExpressionType Type => (EActorFaceExpressionType)Instance.Type;

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static IActorFaceExpressionStop Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionStop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFaceExpressionStop
		{
			Instance = instance.Value
		};
	}
}
