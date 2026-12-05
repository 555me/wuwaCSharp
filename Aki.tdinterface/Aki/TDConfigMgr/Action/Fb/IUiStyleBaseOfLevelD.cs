using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUiStyleBaseOfLevelD
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUiStyleBaseOfLevelD Instance;

	public virtual EUiStyleTypeOfLevelD Type => (EUiStyleTypeOfLevelD)Instance.Type;

	public static IUiStyleBaseOfLevelD Create(Aki.UniverseEditor.Interface.Fbs.Action.IUiStyleBaseOfLevelD? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUiStyleBaseOfLevelD
		{
			Instance = instance.Value
		};
	}
}
