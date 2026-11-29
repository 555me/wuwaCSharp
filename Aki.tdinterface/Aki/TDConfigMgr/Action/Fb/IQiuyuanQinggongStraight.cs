using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanQinggongStraight : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongStraight Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanQinggongStraight Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanQinggongStraight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanQinggongStraight
		{
			Instance = instance.Value
		};
	}
}
