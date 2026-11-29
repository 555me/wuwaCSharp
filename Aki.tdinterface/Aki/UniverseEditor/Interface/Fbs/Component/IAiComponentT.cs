using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiComponentT
{
	public bool Disabled { get; set; }

	public int AiId { get; set; }

	public IPatrolT Patrol { get; set; }

	public TInitStateUnion InitState { get; set; }

	public int CenterPoint { get; set; }

	public List<TBlackBoardUnion> InitBlackBoard { get; set; }

	public string WeaponId { get; set; }

	public int AiTeamLevelId { get; set; }

	public List<IStateRepPerfItemT> StateRepPerfList { get; set; }

	public IAiAlertSystemConfigT AlertSystemConfig { get; set; }

	public byte NullMask { get; set; }

	public IAiComponentT()
	{
		Disabled = false;
		AiId = 0;
		Patrol = null;
		InitState = null;
		CenterPoint = 0;
		InitBlackBoard = null;
		WeaponId = null;
		AiTeamLevelId = 0;
		StateRepPerfList = null;
		AlertSystemConfig = null;
		NullMask = 0;
	}
}
