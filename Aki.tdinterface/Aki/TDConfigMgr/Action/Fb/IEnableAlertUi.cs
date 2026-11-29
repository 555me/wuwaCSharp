using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableAlertUi : IAlertSystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableAlertUi Instance;

	public override EAlertSystemOption Type => (EAlertSystemOption)Instance.Type;

	public override int AreaId => Instance.AreaId;

	public virtual bool IsEnable => Instance.IsEnable;

	public static IEnableAlertUi Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableAlertUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableAlertUi
		{
			Instance = instance.Value
		};
	}
}
