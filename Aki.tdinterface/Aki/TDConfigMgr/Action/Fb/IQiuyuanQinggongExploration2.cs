using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanQinggongExploration2 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration2 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanQinggongExploration2 Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongExploration2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration2
		{
			Instance = instance.Value
		};
	}
}
