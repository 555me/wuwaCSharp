using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISheriffStartTrack : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISheriffStartTrack Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual int AnomalyId => Instance.AnomalyId;

	public static ISheriffStartTrack Create(Aki.UniverseEditor.Interface.Fbs.Action.ISheriffStartTrack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffStartTrack
		{
			Instance = instance.Value
		};
	}
}
