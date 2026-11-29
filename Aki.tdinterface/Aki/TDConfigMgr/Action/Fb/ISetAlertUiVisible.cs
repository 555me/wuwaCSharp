using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAlertUiVisible : IAlertSystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAlertUiVisible Instance;

	public override EAlertSystemOption Type => (EAlertSystemOption)Instance.Type;

	public override int AreaId => Instance.AreaId;

	public virtual bool IsVisible => Instance.IsVisible;

	public static ISetAlertUiVisible Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAlertUiVisible? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAlertUiVisible
		{
			Instance = instance.Value
		};
	}
}
