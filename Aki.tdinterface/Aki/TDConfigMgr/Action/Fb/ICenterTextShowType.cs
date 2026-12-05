using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICenterTextShowType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICenterTextShowType Instance;

	public virtual ECenterTextShowAnim Type => (ECenterTextShowAnim)Instance.Type;

	public static ICenterTextShowType Create(Aki.UniverseEditor.Interface.Fbs.Action.ICenterTextShowType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICenterTextShowType
		{
			Instance = instance.Value
		};
	}
}
