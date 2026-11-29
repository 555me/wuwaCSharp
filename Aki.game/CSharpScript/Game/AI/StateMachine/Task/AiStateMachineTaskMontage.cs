using System.Text;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskMontage : AiStateMachineTask, IAiTaskMontage
{
	private string MontageName = "";

	private bool HideOnLoading;

	private float BlendInTime;

	private bool ForcePush2Server;

	public int ConfigReplaceTagId;

	public string ConfigReplaceTagName = "";

	private IStateRepPerfBase? ReplaceConfig;

	private bool ForcePushRegistered;

	private int? DisableHandle;

	private int? MontageHandle;

	private bool Loading;

	private int MontageHash = -1;

	private float PredictEndDuration = -1f;

	public bool Playing { get; set; }

	public float RemainedTrigger { get; set; } = -1f;

	public bool HasResource
	{
		get
		{
			if (!MontageHandle.HasValue)
			{
				return Node.TaskFinished;
			}
			return true;
		}
	}

	public AiStateMachineTaskMontage(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task task)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		if (Node?.MontageComponent == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.StateMachineNew, Node?.Entity, "注册蒙太奇到ForcePushMontageSet失败，Node或Node的蒙太奇组件不存在", ("MontageName", (object)MontageName));
			return false;
		}
		if (task.TaskMontage != null)
		{
			MontageName = task.TaskMontage.MontageName;
			HideOnLoading = task.TaskMontage.HideOnLoading;
			BlendInTime = task.TaskMontage.BlendInTime * 0.001f;
			ForcePush2Server = task.TaskMontage.ForcePush2Server;
			ConfigReplaceTagId = task.TaskMontage.ConfigReplaceTagId;
			ConfigReplaceTagName = task.TaskMontage.ConfigReplaceTagName;
			ForcePushRegistered = false;
		}
		if (!string.IsNullOrEmpty(ConfigReplaceTagName) && ConfigReplaceTagName != "None")
		{
			ReplaceConfig = Node.FindStateRepPerfConfig(ConfigReplaceTagName);
			IStateRepPerfBase? replaceConfig = ReplaceConfig;
			if (replaceConfig != null && (int)replaceConfig.Type == 1)
			{
				IStateRepPerfBase? replaceConfig2 = ReplaceConfig;
				IStateRepPerfMontagePath val = (IStateRepPerfMontagePath)(object)((replaceConfig2 is IStateRepPerfMontagePath) ? replaceConfig2 : null);
				if (!string.IsNullOrEmpty((val != null) ? val.MontagePath : null))
				{
					string baseFilename = UBlueprintPathsLibrary.GetBaseFilename(val.MontagePath, true);
					if (!string.IsNullOrEmpty(baseFilename))
					{
						string montageName = MontageName;
						MontageName = baseFilename;
						CombatLog instance = CombatLog.Instance;
						Entity? entity = Node?.Entity;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("原MontageName", montageName);
						buffer[1] = ("新MontageName", baseFilename);
						buffer[2] = ("Path", val.MontagePath);
						instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "MontageTask蒙太奇替换成功", buffer);
					}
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
				instance2.Error(CombatLog.EDebugModule.StateMachineNew, entity2, "MontageTask替换配置错误，替换配置不生效", buffer2);
			}
		}
		string montagePathByName = Node.MontageComponent.GetMontagePathByName(MontageName);
		if (!string.IsNullOrEmpty(montagePathByName))
		{
			MontageHash = UGASBPLibrary.FnvHash(montagePathByName);
		}
		else
		{
			MontageHash = -1;
			CombatLog.Instance.Warn(CombatLog.EDebugModule.StateMachineNew, Node?.Entity, "MontageTask获取蒙太奇HashID失败", ("MontageName", (object)MontageName));
		}
		return true;
	}

	public override void OnEnter(long? contextId = null)
	{
		if (ForcePush2Server && !ForcePushRegistered)
		{
			Node.MontageComponent.AddForcePushMontage(MontageName);
			ForcePushRegistered = true;
			CombatLog.Instance.Info(CombatLog.EDebugModule.StateMachineNew, Node?.Entity, "注册蒙太奇到ForcePushMontageSet", ("MontageName", (object)MontageName));
		}
		if (Node?.TagComponent == null)
		{
			return;
		}
		if (Node.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			Node.TaskFinished = true;
			return;
		}
		Node.SkillComponent?.StopGroup1Skill("AiStateMachineTaskMontage.OnEnter");
		Node.TaskFinished = false;
		Loading = true;
		Playing = false;
		PredictEndDuration = -1f;
		if (MontageHash != -1)
		{
			AiStateMachineGroup owner = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner;
			if (owner.HasValidMontagePredictEndParams() && owner.GetMontagePredictEndHash() == MontageHash)
			{
				CombatLog instance = CombatLog.Instance;
				Entity? entity = Node?.Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("montage", MontageName);
				buffer[1] = ("MontageHash", MontageHash);
				instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "MontageTask OnEnter清除残留的先行结束参数", buffer);
				owner.ClearMontagePredictEndParams();
			}
		}
		if (Node.MontageComponent == null)
		{
			return;
		}
		CharacterMontageComponent montageComponent = Node.MontageComponent;
		if (!MontageHandle.HasValue)
		{
			if (HideOnLoading && !DisableHandle.HasValue)
			{
				DisableHandle = Node.ActorComponent.DisableActor("状态机加载动作");
			}
			MontageHandle = montageComponent.CreateTaskWithName(MontageName, OnLoadCompleted, OnMontageEnd, BlendInTime);
			if (MontageHandle.HasValue)
			{
				montageComponent.SetMontageTaskRemainCb(MontageHandle.Value, OnMontageRemain);
			}
		}
		if (MontageHandle.HasValue)
		{
			Playing = true;
			float num = (float)((double)Node.ElapseTime * TimeUtil.Instance.Millisecond);
			float montageTimeLength = montageComponent.GetMontageTimeLength(MontageHandle.Value);
			if (montageTimeLength > 0f && num > montageTimeLength)
			{
				num %= montageTimeLength;
			}
			montageComponent.PlayMontageTaskWhenReady(MontageHandle.Value, num, contextId.Value, RemainedTrigger);
		}
		else
		{
			Node.TaskFinished = true;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		if (Node != null)
		{
			if (Node.ActorComponent != null && HideOnLoading && Loading && DisableHandle.HasValue)
			{
				Node.ActorComponent.EnableActor(DisableHandle.Value);
				DisableHandle = null;
			}
			if (MontageHash != -1)
			{
				AiStateMachineGroup owner = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner;
				if (owner.HasValidMontagePredictEndParams() && owner.GetMontagePredictEndHash() == MontageHash)
				{
					CombatLog instance = CombatLog.Instance;
					Entity? entity = Node?.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("montage", MontageName);
					buffer[1] = ("MontageHash", MontageHash);
					instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "MontageTask OnExit清除残留的先行结束参数", buffer);
					owner.ClearMontagePredictEndParams();
				}
			}
			if (Node.MontageComponent != null && MontageHandle.HasValue)
			{
				Node.MontageComponent.EndMontageTask(MontageHandle.Value);
			}
		}
		MontageHandle = null;
		Node.TaskFinished = false;
		Playing = false;
	}

	protected override void OnTick(float deltaSeconds, long? contextId = null)
	{
		if (Node != null && Node.MontageComponent != null && MontageHandle.HasValue)
		{
			Node.MontageComponent.GetMontageTimeRemaining(MontageHandle.Value);
		}
		CheckPredictEnd(deltaSeconds);
	}

	protected override void OnClear()
	{
		if (Node != null && Node.MontageComponent != null && MontageHandle.HasValue)
		{
			Node.MontageComponent.EndMontageTask(MontageHandle.Value);
		}
		MontageHandle = null;
	}

	private void OnLoadCompleted()
	{
		Loading = false;
		if (Node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
		{
			if (Node.ActorComponent != null && HideOnLoading && DisableHandle.HasValue)
			{
				Node.ActorComponent.EnableActor(DisableHandle.Value);
				DisableHandle = null;
			}
			Node.MoveComponent?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		}
	}

	private void OnMontageEnd(bool isInterrupted)
	{
		Node.TaskFinished = true;
		MontageHandle = null;
	}

	private void OnMontageRemain(float remainTime)
	{
		CombatLog instance = CombatLog.Instance;
		Entity? entity = Node?.Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("montage", GetNameByCurrentHandle() ?? "");
		buffer[1] = ("remain time", remainTime);
		buffer[2] = ("remained trigger", RemainedTrigger);
		instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "Montage Task OnMontageRemain", buffer);
		EventSystem.Instance.EmitWithTarget(this, EEventName.OnMontageRemain, remainTime);
	}

	public double GetTimeRemaining()
	{
		if (Node == null || Node.MontageComponent == null)
		{
			return -1.0;
		}
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeRemaining(MontageHandle.Value) : (-1f);
	}

	public double GetTimeElapsing()
	{
		if (Node == null || Node.MontageComponent == null)
		{
			return -1.0;
		}
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeElapsing(MontageHandle.Value) : (-1f);
	}

	public double GetTimeLength()
	{
		if (Node == null || Node.MontageComponent == null)
		{
			return -1.0;
		}
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeLength(MontageHandle.Value) : (-1f);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}

	private string? GetNameByHandle(int handle)
	{
		if (Node == null || Node.MontageComponent == null)
		{
			return null;
		}
		return Node.MontageComponent.GetMontageTaskNameByHandle(handle);
	}

	public string? GetNameByCurrentHandle()
	{
		if (MontageHandle.HasValue)
		{
			return GetNameByHandle(MontageHandle.Value);
		}
		return null;
	}

	private void CheckPredictEnd(float deltaSeconds)
	{
		if (!Playing || Loading)
		{
			return;
		}
		if (PredictEndDuration == -1f && MontageHash != -1)
		{
			AiStateMachineGroup owner = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner;
			if (owner.HasValidMontagePredictEndParams() && owner.GetMontagePredictEndHash() == MontageHash)
			{
				PredictEndDuration = owner.GetMontagePredictEndDuration();
				CombatLog instance = CombatLog.Instance;
				Entity? entity = Node?.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("montage", MontageName);
				buffer[1] = ("MontageHash", MontageHash);
				buffer[2] = ("duration", PredictEndDuration);
				instance.Info(CombatLog.EDebugModule.StateMachineNew, entity, "MontageTask先行结束时间应用", buffer);
				owner.ClearMontagePredictEndParams();
			}
		}
		if (!(PredictEndDuration > 0f) || !(Node.ElapseTime >= PredictEndDuration))
		{
			return;
		}
		CombatLog instance2 = CombatLog.Instance;
		Entity? entity2 = Node?.Entity;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("montage", MontageName);
		buffer2[1] = ("MontageHash", MontageHash);
		buffer2[2] = ("elapsed", Node.ElapseTime);
		buffer2[3] = ("duration", PredictEndDuration);
		instance2.Info(CombatLog.EDebugModule.StateMachineNew, entity2, "MontageTask先行结束时间到，结束蒙太奇", buffer2);
		if (HideOnLoading && Loading && DisableHandle.HasValue)
		{
			if (Node != null && Node.ActorComponent != null)
			{
				Node.ActorComponent.EnableActor(DisableHandle.Value);
			}
			DisableHandle = null;
		}
		if (Node != null && Node.MontageComponent != null && MontageHandle.HasValue)
		{
			Node.MontageComponent.EndMontageTask(MontageHandle.Value);
		}
		OnMontageEnd(isInterrupted: true);
	}
}
