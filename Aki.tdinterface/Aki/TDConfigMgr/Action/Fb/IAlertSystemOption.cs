using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAlertSystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAlertSystemOption Instance;

	public virtual EAlertSystemOption Type => (EAlertSystemOption)Instance.Type;

	public virtual int AreaId => Instance.AreaId;

	public static IAlertSystemOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IAlertSystemOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAlertSystemOption
		{
			Instance = instance.Value
		};
	}
}
