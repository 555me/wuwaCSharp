using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

public class CharacterInteractivePerformComponent : EntityComponent
{
	public static readonly string[] animationList;

	protected CharacterActorComponent? ActorComp;

	protected CharacterAnimationComponent? AnimComp;

	protected BaseTagComponent? TagComp;

	protected Dictionary<int, IRequestPerformParams> RequestCacheList = new Dictionary<int, IRequestPerformParams>();

	protected HashSet<int> ResponseCacheList = new HashSet<int>();

	protected IRequestPerformParams? CurHandleRequest;

	protected Nullable CurHandleConfig;

	protected ECharacterActionType? ListenCharActionType;

	protected UAnimMontage? CurResponseMontage;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterInteractivePerformComponent()
	{
		animationList = new string[2] { "/Game/Aki/Character/Role/MaleM/BaseAnim/AM_Sit_1_Stand.AM_Sit_1_Stand", "/Game/Aki/Character/Role/FemaleM/BaseAnim/AM_Sit_1_Stand.AM_Sit_1_Stand" };
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		FinishRequest();
		return true;
	}

	protected void AddGlobalEvents()
	{
		EventSystem.Instance.Add(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotBegin));
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleBegin));
	}

	protected void AddEntityEvents(Entity entity)
	{
		EventSystem.Instance.AddWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChange));
	}

	protected void RemoveGlobalEvents()
	{
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotBegin));
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleBegin));
	}

	protected void RemoveEntityEvents(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChange));
	}

	protected void OnPlotBegin(PlotInfo plotInfo)
	{
		TryInterruptResponse("剧情开始");
	}

	protected void OnBattleBegin(bool isInBattleState)
	{
		if (isInBattleState)
		{
			TryInterruptResponse("战斗开始");
		}
	}

	protected void OnUseSkill(int entityId, int skillId, bool IsAutonomousProxy)
	{
		TryInterruptResponse("使用技能");
	}

	protected void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		TryInterruptResponse("实体移除");
	}

	protected void OnPositionStateChange(ECharPositionState oldMoveState, ECharPositionState newMoveState)
	{
		if (newMoveState != ECharPositionState.Ground)
		{
			TryInterruptResponse("位置模式改变");
		}
	}

	protected void OnMoveStateChange(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (newMoveState != ECharMoveState.Stand)
		{
			TryInterruptResponse("移动模式改变");
		}
	}

	public bool CanResponse()
	{
		if (TagComp == null)
		{
			return false;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.MoveComp?.HasMoveInput == true)
		{
			return false;
		}
		if (PlotModel.Instance.IsInPlot)
		{
			return false;
		}
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
		{
			return false;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			return false;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			return false;
		}
		return true;
	}

	protected void AddConditionEvents(Entity entity, string type)
	{
		if (type == "HandInSeat")
		{
			ListenCharActionType = ECharacterActionType.Sit;
			EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharActionStateChange, (Delegate)new Action<ECharacterActionType, bool>(OnCharActionStateChange));
			EventSystem.Instance.AddWithTarget<int, bool, EHoldingHandsRoleState, EHandType>(entity, EEventName.CharHoldingHandsChanged, OnCharHoldingHandsChange);
		}
	}

	protected void RemoveConditionEvents(Entity entity, string type)
	{
		if (type == "HandInSeat")
		{
			EventSystem.Instance.RemoveWithTarget<int, bool, EHoldingHandsRoleState, EHandType>(entity, EEventName.CharHoldingHandsChanged, OnCharHoldingHandsChange);
			EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharActionStateChange, (Delegate)new Action<ECharacterActionType, bool>(OnCharActionStateChange));
			ListenCharActionType = null;
		}
	}

	protected bool CanResponseForHandInSeat()
	{
		CharacterActionComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActionComponent>();
		if (component == null || !component.IsSitDown)
		{
			return false;
		}
		CharacterHoldingHandsComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterHoldingHandsComponent>();
		if (component2 == null || !component2.IsSitDownWithHoldingHands())
		{
			return false;
		}
		return true;
	}

	protected void OnCharHoldingHandsChange(int _1, bool _2, EHoldingHandsRoleState _3, EHandType _4)
	{
		TryInterruptResponse("牵手状态改变");
	}

	protected void OnCharActionStateChange(ECharacterActionType action, bool state)
	{
		if (ListenCharActionType == action && !state)
		{
			TryInterruptResponse("角色交互行为状态改变");
		}
	}

	public void AddRequestSignal(IRequestPerformParams request)
	{
		RequestCacheList[request.Signal] = request;
		TryResponse(request.Signal);
	}

	public void RemoveRequestSignal(int signal)
	{
		RequestCacheList.Remove(signal);
	}

	public void AddResponseSignal(int signal, string context = "")
	{
		ResponseCacheList.Add(signal);
		TryResponse(signal);
	}

	public void RemoveResponseSignal(int signal)
	{
		ResponseCacheList.Remove(signal);
	}

	protected bool TryResponse(int signal)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!CanResponse())
		{
			return false;
		}
		if (CurHandleRequest != null)
		{
			return false;
		}
		if (!ResponseCacheList.Contains(signal))
		{
			return false;
		}
		if (!RequestCacheList.TryGetValue(signal, out IRequestPerformParams value) || value == null)
		{
			return false;
		}
		Nullable configData = AnsPerformConfig.Instance.GetConfigData(value.Signal);
		if (!configData.HasValue || !RequestConditionCheck(value, configData.Value))
		{
			return false;
		}
		ResponseToRequest(value, configData.Value);
		return true;
	}

	protected bool RequestConditionCheck(IRequestPerformParams request, AnsPerform config)
	{
		if (config.Condition == "HandInSeat")
		{
			return CanResponseForHandInSeat();
		}
		return false;
	}

	protected void ResponseToRequest(IRequestPerformParams request, AnsPerform config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (ResponseActionStart(config))
		{
			CurHandleRequest = request;
			CurHandleConfig = config;
			RemoveRequestSignal(request.Signal);
			RemoveResponseSignal(request.Signal);
			AddGlobalEvents();
			AddEntityEvents(((EntityComponent)this).Entity);
			AddEntityEvents(request.Source);
			AddConditionEvents(((EntityComponent)this).Entity, config.Condition);
		}
	}

	protected bool ResponseActionStart(AnsPerform config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp == null)
		{
			return false;
		}
		string path = GetRoleMontagePathFromName(config.Action);
		if (path == "")
		{
			return false;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
		{
			if (montage == null || !((UnrealObject)montage).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				buffer[1] = ("Signal", config.Id);
				buffer[2] = ("Path", path);
				instance.Error((ELogModule)187, (ELogAuthor)51, "[InteractivePerform] 加载响应Montage失败", (ReadOnlySpan<(string, object)>)buffer);
				FinishRequest();
			}
			else
			{
				PlayResponseMontage(montage);
			}
		}), 100, "js_undefined");
		return true;
	}

	protected void ResponseActionAbort()
	{
		if (CurResponseMontage == null)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Stop(0f, CurResponseMontage);
			}
		}
	}

	protected bool TryInterruptResponse(string context)
	{
		if (CurHandleRequest == null)
		{
			return false;
		}
		ResponseActionAbort();
		FinishRequest();
		return true;
	}

	protected void FinishRequest()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (CurHandleRequest != null)
		{
			RemoveGlobalEvents();
			RemoveEntityEvents(((EntityComponent)this).Entity);
			RemoveEntityEvents(CurHandleRequest.Source);
			Entity entity = ((EntityComponent)this).Entity;
			AnsPerform value = CurHandleConfig.Value;
			RemoveConditionEvents(entity, value.Condition);
			CurHandleRequest = null;
			CurHandleConfig = null;
		}
	}

	protected void PlayResponseMontage(UAnimMontage montage)
	{
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Play(montage, 1f, (EMontagePlayReturnType)0, 0f, true);
			}
		}
		CharacterAnimationComponent? animComp2 = AnimComp;
		if (animComp2 != null)
		{
			UAnimInstance? mainAnimInstance2 = animComp2.MainAnimInstance;
			if (mainAnimInstance2 != null)
			{
				mainAnimInstance2.OnMontageEnded.Add((Action<UAnimMontage, bool>)OnResponseMontageEnd);
			}
		}
		TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.通用过程标识.强制更新源姿势"]);
		TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.通用过程标识.强制关闭IK"]);
		CurResponseMontage = montage;
	}

	protected void OnResponseMontageEnd(UAnimMontage? montage, bool bInterrupt)
	{
		if (montage != CurResponseMontage)
		{
			return;
		}
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.通用过程标识.强制关闭IK"]);
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.通用过程标识.强制更新源姿势"]);
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnResponseMontageEnd);
			}
		}
		CurResponseMontage = null;
		FinishRequest();
	}

	protected string GetRoleMontagePathFromName(string name)
	{
		CharacterActorComponent? actorComp = ActorComp;
		string text = ((actorComp != null) ? ((FSoftObjectPtr)actorComp.CreatureData.GetModelConfig().蓝图).ToAssetPathName() : null);
		switch (text)
		{
		case null:
		case "":
		case "None":
			return "";
		default:
		{
			int num = text.LastIndexOf('/');
			string text2 = text[..text.LastIndexOf('/', num - 1)];
			return text2 + "/BaseAnim/" + name + "." + name;
		}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterInteractivePerformComponent characterInteractivePerformComponent = (CharacterInteractivePerformComponent)(object)componentTemplate;
		if (characterInteractivePerformComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterInteractivePerformComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterInteractivePerformComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterInteractivePerformComponent.RequestCacheList == null)
		{
			RequestCacheList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RequestCacheList), "RequestCacheList"))
		{
			return false;
		}
		if (characterInteractivePerformComponent.ResponseCacheList == null)
		{
			ResponseCacheList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ResponseCacheList), "ResponseCacheList"))
		{
			return false;
		}
		if (characterInteractivePerformComponent.CurHandleRequest == null)
		{
			CurHandleRequest = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurHandleRequest), "CurHandleRequest"))
		{
			return false;
		}
		CurHandleConfig = characterInteractivePerformComponent.CurHandleConfig;
		ListenCharActionType = characterInteractivePerformComponent.ListenCharActionType;
		if (characterInteractivePerformComponent.CurResponseMontage == null)
		{
			CurResponseMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurResponseMontage), "CurResponseMontage"))
		{
			return false;
		}
		return true;
	}
}
