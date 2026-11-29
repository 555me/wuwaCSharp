using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveTrialCharacterT
{
	public int CharacterId { get; set; }

	public List<int> CharacterGroup { get; set; }

	public bool IsRemoveTips { get; set; }

	public bool EnableSeamlessTeamSwitch { get; set; }

	public bool OnlyLowMemoryDeviceExecute { get; set; }

	public byte NullMask { get; set; }

	public IRemoveTrialCharacterT()
	{
		CharacterId = 0;
		CharacterGroup = null;
		IsRemoveTips = false;
		EnableSeamlessTeamSwitch = false;
		OnlyLowMemoryDeviceExecute = false;
		NullMask = 0;
	}
}
