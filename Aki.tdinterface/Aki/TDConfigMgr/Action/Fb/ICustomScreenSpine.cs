using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenSpine : ICustomScreenTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenSpine Instance;

	public override ECustomScreenType Type => (ECustomScreenType)Instance.Type;

	public virtual int SpineId => Instance.SpineId;

	public static ICustomScreenSpine Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenSpine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenSpine
		{
			Instance = instance.Value
		};
	}
}
