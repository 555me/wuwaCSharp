using System.Collections.Generic;
using System.Text;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionCue(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action) : AiStateMachineAction(stateMachineNode, action)
{
	private List<long>? CueIds;

	public int ConfigReplaceTagId;

	public string ConfigReplaceTagName = "";

	private IStateRepPerfBase? ReplaceConfig;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		CueIds = new List<long>();
		foreach (long cueId in action.ActionCue.CueIds)
		{
			CueIds.Add(cueId);
		}
		ConfigReplaceTagId = action.ActionCue.ConfigReplaceTagId;
		ConfigReplaceTagName = action.ActionCue.ConfigReplaceTagName;
		if (!string.IsNullOrEmpty(ConfigReplaceTagName) && ConfigReplaceTagName != "None")
		{
			ReplaceConfig = Node.FindStateRepPerfConfig(ConfigReplaceTagName);
			IStateRepPerfBase? replaceConfig = ReplaceConfig;
			if (replaceConfig != null && (int)replaceConfig.Type == 2)
			{
				IStateRepPerfBase? replaceConfig2 = ReplaceConfig;
				IStateRepPerfEffects val = (IStateRepPerfEffects)(object)((replaceConfig2 is IStateRepPerfEffects) ? replaceConfig2 : null);
				if (((val != null) ? val.GamePlayCues : null) != null)
				{
					List<long> cueIds = CueIds;
					CueIds = new List<long>();
					foreach (int gamePlayCue in val.GamePlayCues)
					{
						CueIds.Add(gamePlayCue);
					}
					CombatLog instance = CombatLog.Instance;
					Entity? entity = Node?.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("原CueIds", cueIds);
					buffer[1] = ("新CueIds", CueIds);
					instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "ActionCue特效替换成功", buffer);
				}
			}
			else if (ReplaceConfig != null)
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity? entity2 = Node?.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("节点", Node.Name);
				buffer2[1] = ("ConfigReplaceTagName", ConfigReplaceTagName);
				buffer2[2] = ("配置覆盖Type", ReplaceConfig.Type);
				instance2.Error(CombatLog.EDebugModule.StateMachineNew, entity2, "ActionCue替换配置错误，替换配置不生效", buffer2);
			}
		}
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		foreach (long cueId in CueIds)
		{
			Node.GameplayCueComponent.AddCue(cueId, new GameplayCueParam
			{
				Instant = true
			});
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
