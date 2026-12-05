using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSendTagEventToControlCharacterT
{
	public EExecClientBattleActionType Type { get; set; }

	public List<string> EventTags { get; set; }

	public IClientSendTagEventToControlCharacterT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		EventTags = null;
	}
}
