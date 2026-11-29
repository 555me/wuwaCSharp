using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelAIBehaviourSpline : ILevelAIBehaviourBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelAIBehaviourSpline Instance;

	public override ELevelAIBehaviourType Type => (ELevelAIBehaviourType)Instance.Type;

	public virtual int? SplineEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SplineEntityId;
		}
	}

	public static ILevelAIBehaviourSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelAIBehaviourSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelAIBehaviourSpline
		{
			Instance = instance.Value
		};
	}
}
