using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISheriffCriminalArrested : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISheriffCriminalArrested Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ISheriffCriminalArrested Create(Aki.UniverseEditor.Interface.Fbs.Action.ISheriffCriminalArrested? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffCriminalArrested
		{
			Instance = instance.Value
		};
	}
}
