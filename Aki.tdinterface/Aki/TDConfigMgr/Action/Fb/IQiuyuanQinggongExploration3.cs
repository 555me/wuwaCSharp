using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanQinggongExploration3 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration3 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanQinggongExploration3 Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration3? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration3
		{
			Instance = instance.Value
		};
	}
}
