using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrActivityRoadProcess : IInfrActivityBuildStageOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityRoadProcess Instance;

	public override EInfrActivityBuildStageType Type => (EInfrActivityBuildStageType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IInfrActivityRoadProcess Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityRoadProcess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrActivityRoadProcess
		{
			Instance = instance.Value
		};
	}
}
