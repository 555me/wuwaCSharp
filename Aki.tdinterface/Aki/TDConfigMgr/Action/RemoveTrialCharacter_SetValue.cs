using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class RemoveTrialCharacter_SetValue
{
	public int CharacterId;

	public List<int> CharacterGroup;

	public bool? IsRemoveTips;

	public bool? EnableSeamlessTeamSwitch;

	public bool? OnlyLowMemoryDeviceExecute;
}
