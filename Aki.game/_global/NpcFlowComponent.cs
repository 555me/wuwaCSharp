using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.Interaction;
using UnrealEngine;

public class NpcFlowComponent : CharacterFlowComponent
{
	private const float STOP_MONTAGE_BLEND_OUT_TIME = 0.3f;

	private PawnSensoryInfoComponent? SensoryComp;

	private int MontageId = -1;

	private int ActionId = -1;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		SensoryComp = ((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>();
		base.OnStart();
		return true;
	}

	protected override void InitFlowLogic(BubbleComponent? flowData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (flowData != null)
		{
			FlowLogic = new NpcFlowLogic(ActorComp, flowData);
			FlowRange.Init(ActorComp.ActorTransform);
			BubbleComponent? flowData2 = FlowData;
			float? enterRange = ((flowData2 != null) ? new float?(flowData2.EnterRange) : ((float?)null));
			BubbleComponent? flowData3 = FlowData;
			float? leaveRange = ((flowData3 != null) ? new float?(flowData3.LeaveRange) : ((float?)null));
			BubbleComponent? flowData4 = FlowData;
			InitFlowLogicRange(enterRange, leaveRange, (flowData4 != null) ? flowData4.TriggerCylinderConfig : null);
			IsEnter = false;
			IsInit = true;
		}
	}

	protected override bool InitFlowLogicRange(float? enterRange, float? leaveRange, IBubbleRangeCylinderConfig? config)
	{
		if (!base.InitFlowLogicRange(enterRange, leaveRange, config))
		{
			return false;
		}
		SensoryComp?.SetLogicRange(leaveRange ?? 1500f);
		return true;
	}

	protected override bool CheckCondition()
	{
		if (!base.CheckCondition())
		{
			return false;
		}
		if (SensoryComp == null)
		{
			return false;
		}
		if (!SensoryComp.IsInLogicRange)
		{
			ForceStopFlow();
			return false;
		}
		if (InteractionModel.Instance.CurrentInteractEntityId == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			ForceStopFlow();
			return false;
		}
		return true;
	}

	public bool TryPlayMontage(string? montagePath)
	{
		ActionId = -1;
		MontageId = -1;
		BasePerformComponent component = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
		if (component != null && montagePath != null && montagePath.Contains('/'))
		{
			IPlayMontageParam param = new IPlayMontageParam
			{
				MontagePath = montagePath,
				OnStartCallback = (int id, EPerformGroup group) =>
				{
					MontageId = id;
				},
				OnEndCallback = (UAnimMontage? _, bool _) =>
				{
					MontageId = -1;
				}
			};
			ActionId = component.PlayPerformMontage(EPerformMode.Ecology, param);
		}
		return false;
	}

	private void StopMontage()
	{
		if (ActorComp != null && ActorComp.SkeletalMesh != null)
		{
			BasePerformComponent component = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
			if (component != null)
			{
				component.EnableAction(ActionId, bEnable: false);
				IStopMontageParam param = new IStopMontageParam
				{
					Method = EStopMethod.BlendOut,
					BlendOutTime = 0.3f,
					HandleId = MontageId
				};
				component.StopPerformMontage(EPerformMode.Ecology, param);
			}
		}
	}

	public override void RemoveFlowActions()
	{
		NpcFlowLogic obj = FlowLogic as NpcFlowLogic;
		obj?.HideDialogueText();
		obj?.ClearAudio();
		StopMontage();
	}

	public int? GetTimberId()
	{
		BubbleComponent? flowData = FlowData;
		if (flowData == null)
		{
			return null;
		}
		return flowData.TimberId;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcFlowComponent npcFlowComponent = (NpcFlowComponent)(object)componentTemplate;
		if (npcFlowComponent.SensoryComp == null)
		{
			SensoryComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SensoryComp), "SensoryComp"))
		{
			return false;
		}
		MontageId = npcFlowComponent.MontageId;
		ActionId = npcFlowComponent.ActionId;
		return true;
	}
}
