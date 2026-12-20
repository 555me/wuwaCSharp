using System.Collections.Generic;
using CSharpScript.Game.Utils.CombatStateMachine;

public class AiStateMachineGraphCache
{
	public CombatStateMachineDefine.Fsm.StateMachineGroup JsonObject;

	public Dictionary<int, CombatStateMachineDefine.Fsm.Node> NodeDataMap;

	public Dictionary<int, int> NodeReferenceMap;

	public Dictionary<int, int> NodeOverrideMap;
}
