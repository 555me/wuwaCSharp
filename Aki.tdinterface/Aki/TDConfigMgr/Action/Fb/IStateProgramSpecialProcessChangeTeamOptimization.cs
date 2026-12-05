using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStateProgramSpecialProcessChangeTeamOptimization : IStateProgramSpecialProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStateProgramSpecialProcessChangeTeamOptimization Instance;

	public override ELogicProgramSpecialProcess Type => (ELogicProgramSpecialProcess)Instance.Type;

	public virtual bool? IsOpenBlackScreen
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOpenBlackScreen;
		}
	}

	public static IStateProgramSpecialProcessChangeTeamOptimization Create(Aki.UniverseEditor.Interface.Fbs.Action.IStateProgramSpecialProcessChangeTeamOptimization? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateProgramSpecialProcessChangeTeamOptimization
		{
			Instance = instance.Value
		};
	}
}
