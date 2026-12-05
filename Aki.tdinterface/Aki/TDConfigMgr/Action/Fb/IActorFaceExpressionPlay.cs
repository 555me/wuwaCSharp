using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFaceExpressionPlay : IActorFaceExpressionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionPlay Instance;

	public override EActorFaceExpressionType Type => (EActorFaceExpressionType)Instance.Type;

	public virtual int FaceExpressionId => Instance.FaceExpressionId;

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

	public static IActorFaceExpressionPlay Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpressionPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFaceExpressionPlay
		{
			Instance = instance.Value
		};
	}
}
