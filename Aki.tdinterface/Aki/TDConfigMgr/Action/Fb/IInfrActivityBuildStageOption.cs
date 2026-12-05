using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrActivityBuildStageOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityBuildStageOption Instance;

	public virtual EInfrActivityBuildStageType Type => (EInfrActivityBuildStageType)Instance.Type;

	public static IInfrActivityBuildStageOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrActivityBuildStageOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrActivityBuildStageOption
		{
			Instance = instance.Value
		};
	}
}
