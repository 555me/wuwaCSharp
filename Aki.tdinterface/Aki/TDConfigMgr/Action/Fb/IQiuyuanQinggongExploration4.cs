using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanQinggongExploration4 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration4 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanQinggongExploration4 Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration4? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration4
		{
			Instance = instance.Value
		};
	}
}
