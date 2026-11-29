using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUpdateTrialCharacterT
{
	public List<ICharacterGroupNewT> CharacterGroupNew { get; set; }

	public bool AutoChange { get; set; }

	public bool CreateTempTeam { get; set; }

	public IActiveRangeT ActiveRange { get; set; }

	public List<int> EnterRangeEntities { get; set; }

	public bool EnableMapAndTeleport { get; set; }

	public List<int> DungeonList { get; set; }

	public bool IsRemoveTips { get; set; }

	public TVarRefUnion IsDisableRollBackRestoreCharacter { get; set; }

	public byte NullMask { get; set; }

	public IUpdateTrialCharacterT()
	{
		CharacterGroupNew = null;
		AutoChange = false;
		CreateTempTeam = false;
		ActiveRange = null;
		EnterRangeEntities = null;
		EnableMapAndTeleport = false;
		DungeonList = null;
		IsRemoveTips = false;
		IsDisableRollBackRestoreCharacter = null;
		NullMask = 0;
	}
}
