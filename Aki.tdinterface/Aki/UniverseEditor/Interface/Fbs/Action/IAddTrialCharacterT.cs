using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddTrialCharacterT
{
	public bool UseUpdateTrialCharacterLogic { get; set; }

	public int CharacterId { get; set; }

	public List<int> CharacterGroup { get; set; }

	public List<ICharacterGroupNewT> CharacterGroupNew { get; set; }

	public bool AutoChange { get; set; }

	public bool CreateTempTeam { get; set; }

	public bool CreateAiCharacter { get; set; }

	public IActiveRangeT ActiveRange { get; set; }

	public List<int> EnterRangeEntities { get; set; }

	public bool EnableMapAndTeleport { get; set; }

	public List<int> DungeonList { get; set; }

	public bool IsRemoveTips { get; set; }

	public TVarRefUnion IsDisableRollBackRestoreCharacter { get; set; }

	public bool EnableSeamlessTeamSwitch { get; set; }

	public bool OnlyLowMemoryDeviceExecute { get; set; }

	public ushort NullMask { get; set; }

	public IAddTrialCharacterT()
	{
		UseUpdateTrialCharacterLogic = false;
		CharacterId = 0;
		CharacterGroup = null;
		CharacterGroupNew = null;
		AutoChange = false;
		CreateTempTeam = false;
		CreateAiCharacter = false;
		ActiveRange = null;
		EnterRangeEntities = null;
		EnableMapAndTeleport = false;
		DungeonList = null;
		IsRemoveTips = false;
		IsDisableRollBackRestoreCharacter = null;
		EnableSeamlessTeamSwitch = false;
		OnlyLowMemoryDeviceExecute = false;
		NullMask = 0;
	}
}
