using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecRiskHarvestEffect : ActionParams
{
	private IExecRiskHarvestEffect Instance;

	public virtual int Id => Instance.Id;

	public static ExecRiskHarvestEffect Create(IExecRiskHarvestEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecRiskHarvestEffect
		{
			Instance = instance.Value
		};
	}
}
