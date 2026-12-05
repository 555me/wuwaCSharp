using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanQinggongEnd : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongEnd Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanQinggongEnd Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanQinggongEnd
		{
			Instance = instance.Value
		};
	}
}
