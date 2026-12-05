using System.Collections.Generic;
using System.Text;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateCue(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	private List<long>? CueIds;

	private bool HideOnLoading;

	public int ConfigReplaceTagId;

	public string ConfigReplaceTagName = "";

	private IStateRepPerfBase? ReplaceConfig;

	private List<int>? CueList;

	private int LoadFinishCount;

	private bool Loading;

	private int? DisableHandle;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		HideOnLoading = state.BindCue.HideOnLoading;
		CueIds = state.BindCue.CueIds;
		ConfigReplaceTagId = state.BindCue.ConfigReplaceTagId;
		ConfigReplaceTagName = state.BindCue.ConfigReplaceTagName;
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
					instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "StateCue特效替换成功", buffer);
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
				instance2.Error(CombatLog.EDebugModule.StateMachineNew, entity2, "StateCue替换配置错误，替换配置不生效", buffer2);
			}
		}
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		CueList = new List<int>();
		LoadFinishCount = 0;
		Loading = true;
		if (HideOnLoading && !DisableHandle.HasValue)
		{
			DisableHandle = Node.ActorComponent.DisableActor("状态机加载特效或材质");
		}
		foreach (long cueConfigId in CueIds)
		{
			int num = Node.GameplayCueComponent.AddCue(cueConfigId, new GameplayCueParam
			{
				BeginCallback = () =>
				{
					OnLoadCompleted(cueConfigId);
				}
			});
			if (num != 0)
			{
				CueList.Add(num);
			}
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		if (HideOnLoading && Loading)
		{
			Node.ActorComponent.EnableActor(DisableHandle.Value);
			DisableHandle = null;
		}
		foreach (int cue in CueList)
		{
			Node.GameplayCueComponent.RemoveCueByHandle(cue);
		}
		CueList = new List<int>();
	}

	private void OnLoadCompleted(long cueConfigId)
	{
		if (((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
		{
			LoadFinishCount++;
			if (HideOnLoading && LoadFinishCount >= CueIds.Count)
			{
				Node.ActorComponent.EnableActor(DisableHandle.Value);
				DisableHandle = null;
				Loading = false;
			}
		}
	}

	protected override void OnClear()
	{
		if (CueList == null || CueList.Count <= 0)
		{
			return;
		}
		foreach (int cue in CueList)
		{
			Node.GameplayCueComponent.RemoveCueByHandle(cue);
		}
		CueList = new List<int>();
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
