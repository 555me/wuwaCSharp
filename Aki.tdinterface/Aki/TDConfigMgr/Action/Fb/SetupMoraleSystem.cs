using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetupMoraleSystem : ActionParams
{
	private ISetupMoraleSystem Instance;

	public virtual int MoralePlayId => Instance.MoralePlayId;

	public virtual bool IsOn => Instance.IsOn;

	public static SetupMoraleSystem Create(ISetupMoraleSystem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetupMoraleSystem
		{
			Instance = instance.Value
		};
	}
}
