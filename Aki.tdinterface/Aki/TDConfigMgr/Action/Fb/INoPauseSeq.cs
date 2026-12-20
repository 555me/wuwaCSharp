using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INoPauseSeq : IProgramSpecialConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INoPauseSeq Instance;

	public override EPlayMovieProgramSpecialConfigType Type => (EPlayMovieProgramSpecialConfigType)Instance.Type;

	public static INoPauseSeq Create(Aki.UniverseEditor.Interface.Fbs.Action.INoPauseSeq? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INoPauseSeq
		{
			Instance = instance.Value
		};
	}
}
