using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IThreeStageSplineMoveMontage : ISplineMoveMontageType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IThreeStageSplineMoveMontage Instance;

	public override ESplineMoveMontageType Type => (ESplineMoveMontageType)Instance.Type;

	public virtual string MontagePath => Instance.MontagePath;

	public static IThreeStageSplineMoveMontage Create(Aki.UniverseEditor.Interface.Fbs.Action.IThreeStageSplineMoveMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThreeStageSplineMoveMontage
		{
			Instance = instance.Value
		};
	}
}
