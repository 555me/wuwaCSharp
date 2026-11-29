using System;
using System.Text;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskSkill(AiStateMachineBase StateMachineNode, CombatStateMachineDefine.Fsm.Task State) : AiStateMachineTask(StateMachineNode, State)
{
	public string SkillName = "";

	public int SkillId;

	public int ConfigReplaceTagId;

	public string ConfigReplaceTagName = "";

	private IStateRepPerfBase? ReplaceConfig;

	public int Timeout;

	public bool Done;

	public bool Entered;

	private bool WaitingBeginSkill;

	public bool PreExecution;

	public override bool IsAsyncTask { get; set; } = true;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task state)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Invalid comparison between Unknown and I4
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		if (Node.SkillId != 0L)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.PushErrorMessage("状态节点配置错误，重复配置技能，节点[" + Node.Name + "]]");
			return false;
		}
		if (state.TaskSkillByName != null)
		{
			SkillName = state.TaskSkillByName.SkillName;
			ConfigReplaceTagId = state.TaskSkillByName.ConfigReplaceTagId;
			ConfigReplaceTagName = state.TaskSkillByName.ConfigReplaceTagName;
			SkillId = Node.Entity.GetComponent<CharacterSkillComponent>().GetSkillIdByName(SkillName).GetValueOrDefault();
			Node.SkillId = SkillId;
		}
		else if (state.TaskSkill != null)
		{
			SkillId = state.TaskSkill.SkillId;
			ConfigReplaceTagId = state.TaskSkill.ConfigReplaceTagId;
			ConfigReplaceTagName = state.TaskSkill.ConfigReplaceTagName;
			Node.SkillId = state.TaskSkill.SkillId;
		}
		else
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.PushErrorMessage("状态节点配置错误，技能为空，节点[" + Node.Name + "]]");
		}
		if (!string.IsNullOrEmpty(ConfigReplaceTagName) && ConfigReplaceTagName != "None")
		{
			ReplaceConfig = Node.FindStateRepPerfConfig(ConfigReplaceTagName);
			IStateRepPerfBase? replaceConfig = ReplaceConfig;
			if (replaceConfig != null && (int)replaceConfig.Type == 0)
			{
				IStateRepPerfBase? replaceConfig2 = ReplaceConfig;
				IStateRepPerfSkillId val = (IStateRepPerfSkillId)(object)((replaceConfig2 is IStateRepPerfSkillId) ? replaceConfig2 : null);
				if (val == null || val.SkillId != 0)
				{
					int skillId = SkillId;
					SkillId = (int)val.SkillId;
					Node.SkillId = val.SkillId;
					CombatLog instance = CombatLog.Instance;
					Entity? entity = Node?.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("原SkillId", skillId);
					buffer[1] = ("新SkillId", val.SkillId);
					instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "SkillTask技能替换成功", buffer);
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
				instance2.Error(CombatLog.EDebugModule.StateMachineNew, entity2, "SkillTask替换配置错误，替换配置不生效", buffer2);
			}
		}
		return true;
	}

	public override void OnEnter(long? contextId = null)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (SkillId == 0)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.StateMachineNew, Node.Entity, $"状态节点执行技能失败，技能查询失败，节点[{Node.Name}]，技能名[{SkillName}]", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PreExecution = Node.RootNode.WaitSwitchState;
		Done = false;
		if (SkillId != 0 && (Node.ActorComponent.IsAutonomousProxy || PreExecution))
		{
			Node.SkillComponent.StopAllSkills("AiStateMachineTaskSkill.OnEnter");
			EntityHandle currentTarget = Node.AiController.AiHateList.GetCurrentTarget();
			Entered = true;
			UniTaskExtensions.ContinueWith<bool>(Node.SkillComponent.BeginSkillAsync(SkillId, new SkillParam
			{
				Target = (Entity?)(object)currentTarget?.Entity,
				ContextId = contextId,
				Reason = "AiStateMachineTaskSkill.OnEnter"
			}), (Action<bool>)((bool result) =>
			{
				WaitingBeginSkill = false;
				Done = result;
				CombatNet.Instance.RemovePendingCall(contextId.GetValueOrDefault());
			}));
			WaitingBeginSkill = true;
		}
	}

	protected override void OnTick(float deltaSeconds, long? contextId = null)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!Entered || WaitingBeginSkill || Done || (!Node.ActorComponent.IsAutonomousProxy && !PreExecution))
		{
			return;
		}
		if (Node.ElapseTime < (float)Timeout)
		{
			UniTaskExtensions.ContinueWith<bool>(Node.SkillComponent.BeginSkillAsync(SkillId, new SkillParam
			{
				ContextId = contextId,
				Reason = "AiStateMachineTaskSkill.OnTick"
			}), (Action<bool>)((bool result) =>
			{
				Done = result;
			}));
			return;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.StateMachineNew, Node.Entity, $"状态机技能释放失败 节点[{Node.Name}]，技能名[{SkillName}]", default(ReadOnlySpan<(string, object)>));
		UseSkillFailPush val = UseSkillFailPush.Create();
		val.SkillId = SkillId;
		CombatNet.Instance.Send((EPushMessageId)24421, Node.Entity, (IMessage)(object)val, contextId);
		Node.TaskFinished = true;
		Done = true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
