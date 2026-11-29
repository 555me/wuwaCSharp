using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrActivityInfrastructureStage : IInfrActivityBuildStageOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityInfrastructureStage Instance;

	public override EInfrActivityBuildStageType Type => (EInfrActivityBuildStageType)Instance.Type;

	public virtual int Stage => Instance.Stage;

	public static IInfrActivityInfrastructureStage Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityInfrastructureStage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrActivityInfrastructureStage
		{
			Instance = instance.Value
		};
	}
}
