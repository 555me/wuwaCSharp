using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGreatSwordChallenge : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGreatSwordChallenge Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string MainText => Instance.MainText;

	public virtual string SubText => Instance.SubText;

	public static IGreatSwordChallenge Create(Aki.UniverseEditor.Interface.Fbs.Action.IGreatSwordChallenge? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGreatSwordChallenge
		{
			Instance = instance.Value
		};
	}
}
