using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionBase
{
	public EGuaranteeAction Type;

	protected GuaranteeActionInfo? ActionInfo;

	protected GuaranteeContext? Context;

	public void Execute(GuaranteeActionInfo actionInfo, GuaranteeContext context)
	{
		ActionInfo = actionInfo;
		Context = context;
		OnExecute(actionInfo.Params);
	}

	public void Unregister(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
		OnUnregister(@params, instigatorContext);
	}

	protected virtual void OnExecute(ActionParams? @params = null)
	{
	}

	protected virtual void OnUnregister(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
	}
}
