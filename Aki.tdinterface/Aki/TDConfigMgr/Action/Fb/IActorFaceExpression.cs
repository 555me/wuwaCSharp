using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFaceExpression
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpression Instance;

	private Aki.TDConfigMgr.Action.IActorFaceExpressionType _FaceExpressionCache;

	private bool _FaceExpressionInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual Aki.TDConfigMgr.Action.IActorFaceExpressionType FaceExpression
	{
		get
		{
			if (_FaceExpressionInited)
			{
				return _FaceExpressionCache;
			}
			_FaceExpressionInited = true;
			_FaceExpressionCache = ActionReadHelper.ReadIActorFaceExpression_FaceExpression(Instance);
			return _FaceExpressionCache;
		}
	}

	public static IActorFaceExpression Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFaceExpression? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFaceExpression
		{
			Instance = instance.Value
		};
	}
}
