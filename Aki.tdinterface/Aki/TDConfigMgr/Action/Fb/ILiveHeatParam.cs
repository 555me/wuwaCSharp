using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveHeatParam : ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveHeatParam Instance;

	public override ELiveParamType Type => (ELiveParamType)Instance.Type;

	public virtual int MinHeat => Instance.MinHeat;

	public virtual int MaxHeat => Instance.MaxHeat;

	public static ILiveHeatParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveHeatParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveHeatParam
		{
			Instance = instance.Value
		};
	}
}
