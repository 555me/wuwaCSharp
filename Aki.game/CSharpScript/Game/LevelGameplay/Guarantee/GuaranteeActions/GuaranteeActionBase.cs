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

	public void Clear(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
		OnClear(@params, instigatorContext);
	}

	protected virtual void OnExecute(ActionParams? @params = null)
	{
	}

	protected virtual void OnClear(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
	}
}
