using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class BaseExploreComponent : EntityComponent
{
	public BaseActorComponent? ActorComponent;

	protected BaseSkillComponent? SkillComponent;

	public BaseTagComponent? TagComponent;

	protected HighlightExploreSkillLogic? HighlightLogic;

	protected int? CurrentIconTagId;

	protected int? CurrentIconHighlightTagId;

	protected bool LevelEventLightingSkill;

	private GrapplingHookPointComponent? InteractingTargetInternal;

	protected int? InteractingTargetEntityId;

	protected GrapplingHookPointComponent? FocusTargetInternal;

	public bool FocusTargetLegalExceptSkill;

	protected bool FocusTargetLegalInternal;

	public GrapplingHookPointComponent? SimulateInteractingTarget;

	public Vector? SimulateInteractingTargetLocation;

	public bool SyncEnabled = true;

	protected bool IsHookEndByInterrupt;

	public string LogKey = "";

	protected bool ExploreComponentEnabled;

	protected Action? PendingHighlightSkill;

	public bool IsLockingTarget;

	public GrapplingHookPointComponent? InteractingTarget
	{
		get
		{
			if (InteractingTargetInternal != null && !((EntityComponent)InteractingTargetInternal).Valid)
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)80, LogKey + "获取InteractingTarget时钩锁点实体已失效, 重置为undefined", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				InteractingTargetInternal = null;
			}
			return InteractingTargetInternal;
		}
		set
		{
			GrapplingHookPointComponent? interactingTargetInternal = InteractingTargetInternal;
			if (interactingTargetInternal != null && ((EntityComponent)interactingTargetInternal).Valid && value != InteractingTargetInternal)
			{
				InteractingTargetInternal.ChangeHookPointState(EHookPointState.Normal);
			}
			InteractingTargetInternal = value;
			InteractingTargetEntityId = ((value != null) ? new int?(((ObjectBase)((EntityComponent)value).Entity).Id) : ((int?)null));
		}
	}

	public GrapplingHookPointComponent? FocusTarget
	{
		get
		{
			if (FocusTargetInternal != null && !((EntityComponent)FocusTargetInternal).Valid)
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)80, LogKey + "获取FocusTarget时钩锁点实体已失效, 重置为undefined", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				FocusTargetInternal = null;
			}
			return FocusTargetInternal;
		}
		set
		{
			FocusTargetInternal = value;
		}
	}

	public bool FocusTargetLegal
	{
		get
		{
			return FocusTargetLegalInternal;
		}
		set
		{
			FocusTargetLegalInternal = value;
		}
	}

	public override Type[] Dependencies => new Type[3]
	{
		typeof(BaseActorComponent),
		typeof(BaseSkillComponent),
		typeof(BaseTagComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (CheckDisableComponent())
		{
			((EntityComponent)this).Disable("CheckDisableComponent");
			return true;
		}
		Log instance = Log.Instance;
		string text = LogKey + "OnExploreComponentStart";
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ClientEntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("PendingHighlightSkill", PendingHighlightSkill != null);
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	protected virtual bool CheckDisableComponent()
	{
		return false;
	}

	protected override bool OnEnd()
	{
		if (CheckDisableComponent())
		{
			return true;
		}
		HighlightLogic?.Dispose();
		HighlightLogic = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (ExploreComponentEnabled)
		{
			OnExploreComponentTick(delta);
		}
	}

	protected virtual bool OnExploreComponentEnable(string reason)
	{
		Log instance = Log.Instance;
		string text = LogKey + "OnExploreComponentEnable";
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("ExploreComponentEnabled", ExploreComponentEnabled);
		buffer[2] = ("Reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		if (ExploreComponentEnabled)
		{
			return false;
		}
		CharacterExploreModel.Instance.RegisterExploreComponent(this);
		ExploreComponentEnabled = true;
		InitHighlightHandle();
		return true;
	}

	protected virtual bool OnExploreComponentDisable(string reason)
	{
		Log instance = Log.Instance;
		string text = LogKey + "OnExploreComponentDisable";
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("ExploreComponentEnabled", ExploreComponentEnabled);
		buffer[2] = ("Reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		if (!ExploreComponentEnabled)
		{
			return false;
		}
		InteractingTarget?.ChangeHookPointState(EHookPointState.Normal);
		ICompositeSkillSession activeCompositeSession = CharacterExploreModel.Instance.CompositeExploreSkillSession.ActiveCompositeSession;
		if (activeCompositeSession != null && activeCompositeSession.EnterSent && !IsHookEndByInterrupt)
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)80, LogKey + "OnExploreComponentDisable: 复合技能流程中, 跳过SendHookEndRequest, 等待终止技能发送", new ReadOnlySpan<(string, object)>(("CompositeName", (object)activeCompositeSession.Config.Name)));
		}
		else
		{
			SendHookEndRequest(InteractingTarget);
		}
		InteractingTarget = null;
		CancelLockTarget("OnExploreComponentDisable", resetFocusTarget: true);
		ExploreComponentEnabled = false;
		return true;
	}

	protected virtual void OnExploreComponentTick(float delta)
	{
	}

	protected virtual void OnDetectedTargetChanged(GrapplingHookPointComponent? prevTarget)
	{
	}

	public virtual void ClearDetectedTarget(string reason)
	{
	}

	public bool ForceLockTarget(GrapplingHookPointComponent? target, string reason)
	{
		if (target == null || !((EntityComponent)target).Valid)
		{
			Log instance = Log.Instance;
			string text = LogKey + "锁定目标失败, 钩锁点实体不合法";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", target?.EntityConfigId);
			buffer[1] = ("Reason", reason);
			instance.Warn((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (target == InteractingTarget)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)80, LogKey + "锁定目标失败, 锁定目标和当前正在交互的目标相同", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		Log instance2 = Log.Instance;
		string text2 = LogKey + "锁定目标";
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityConfigId", target.EntityConfigId);
		buffer2[1] = ("Reason", reason);
		instance2.Info((ELogModule)29, (ELogAuthor)80, text2, (ReadOnlySpan<(string, object)>)buffer2);
		IsLockingTarget = true;
		FocusTargetLegalExceptSkill = true;
		SetFocusTarget(target);
		return true;
	}

	public void CancelLockTarget(string reason, bool resetFocusTarget)
	{
		Log.Instance.Info((ELogModule)29, (ELogAuthor)80, LogKey + "取消目标锁定", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		IsLockingTarget = false;
		if (resetFocusTarget)
		{
			SetFocusTarget(null);
		}
	}

	public void SetFocusTarget(GrapplingHookPointComponent? target, bool targetLegal = true)
	{
		GrapplingHookPointComponent focusTarget = FocusTarget;
		FocusTargetLegal = (target != null && ((EntityComponent)target).Valid) & targetLegal;
		FocusTargetInternal = target;
		Log instance = Log.Instance;
		string text = LogKey + "设置当前焦距目标";
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityConfigId", target?.EntityConfigId);
		buffer[1] = ("TargetLegal", (target != null && ((EntityComponent)target).Valid) & targetLegal);
		buffer[2] = ("Type", (target != null && ((EntityComponent)target).Valid) ? ((object)target.GetHookInteractType()) : "None");
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Emit(EEventName.ExploreComponentTargetChanged);
		OnDetectedTargetChanged(focusTarget);
	}

	public Vector? GetInteractingTargetLocation()
	{
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null || !actorComponent.IsAutonomousProxy)
		{
			return SimulateInteractingTarget?.HookLocation ?? SimulateInteractingTargetLocation;
		}
		return InteractingTarget?.HookLocation;
	}

	public void InitHighlightHandle()
	{
		if (HighlightLogic != null)
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)80, LogKey + "高亮模块已经完成初始化", new ReadOnlySpan<(string, object)>(("ClientEntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return;
		}
		HighlightLogic = new HighlightExploreSkillLogic();
		HighlightLogic.Init(this);
		PendingHighlightSkill?.Invoke();
		PendingHighlightSkill = null;
	}

	public void ShowHighlightExploreSkill(int exploreToolId, float duration, bool? needRevertSkill, string? tagName = null, int? itemId = null, bool? needTips = null, bool? autoHideAfterUseExploreSkill = null)
	{
		if (HighlightLogic == null)
		{
			Log instance = Log.Instance;
			string text = LogKey + "尝试高亮探索技能时, 组件还未初始化完成, 缓存高亮操作, 考虑修改配置";
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ClientEntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("ExploreToolId", exploreToolId);
			buffer[2] = ("Duration", duration);
			instance.Warn((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			PendingHighlightSkill = () =>
			{
				Log instance2 = Log.Instance;
				string text2 = LogKey + "执行缓存的高亮操作";
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("ClientEntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("ExploreToolId", exploreToolId);
				buffer2[2] = ("Duration", duration);
				instance2.Info((ELogModule)29, (ELogAuthor)80, text2, (ReadOnlySpan<(string, object)>)buffer2);
				ShowHighlightExploreSkill(exploreToolId, duration, needRevertSkill, tagName, itemId, needTips, autoHideAfterUseExploreSkill);
			};
		}
		else
		{
			HighlightLogic.ShowHighlightExploreSkill(exploreToolId, duration, needRevertSkill == true, tagName, itemId, needTips == true, autoHideAfterUseExploreSkill);
		}
	}

	public void HideHighlightExploreSkill()
	{
		if (HighlightLogic == null)
		{
			Log instance = Log.Instance;
			string text = LogKey + "尝试取消探索技能高亮时, 组件还未初始化完成, 考虑修改配置";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ClientEntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PendingHighlightSkill", PendingHighlightSkill != null);
			instance.Warn((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			PendingHighlightSkill = null;
		}
		else
		{
			HighlightLogic.HideHighlightExploreSkill();
		}
	}

	public int? GetHighlightSkillId()
	{
		return HighlightLogic?.GetHighlightSkillId();
	}

	public int? GetHighlightExploreToolId()
	{
		return HighlightLogic?.GetHighlightExploreToolId();
	}

	public void HandleSkillIconLogic(bool isAdd, string reason)
	{
		int? num = FocusTarget?.GetTagId();
		int? num2 = FocusTarget?.GetHighlightTagId();
		if (LevelEventLightingSkill)
		{
			CurrentIconTagId = num;
			CurrentIconHighlightTagId = num2;
		}
		else
		{
			UpdateHookIconTag(isAdd, num, reason);
			UpdateHookIconHighlightTag(isAdd, num2);
		}
	}

	public virtual bool CheckAllowLevelEventHighlightSkill()
	{
		return true;
	}

	public virtual void OnLevelEventHighlightSkillUpdate(bool enabled)
	{
	}

	public void UpdateHookIconTag(bool add, int? tagId, string reason)
	{
		int? currentIconTagId = CurrentIconTagId;
		if (add)
		{
			if (currentIconTagId.HasValue && currentIconTagId != 0 && tagId != currentIconTagId && TagComponent.HasTag(currentIconTagId.Value))
			{
				TagComponent.RemoveTag(currentIconTagId.Value);
				Log instance = Log.Instance;
				string text = LogKey + "添加定点钩索可用标签时删除旧的定点钩索标签";
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Reason", reason);
				buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[2] = ("OldTag", GameplayTagUtils.GetNameByTagId(currentIconTagId.Value));
				instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			}
			if (tagId.HasValue && tagId != 0 && !TagComponent.HasTag(tagId.Value))
			{
				TagComponent.AddTag(tagId.Value);
				CurrentIconTagId = tagId;
				Log instance2 = Log.Instance;
				string text2 = LogKey + "添加定点钩索可用标签";
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Reason", reason);
				buffer2[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[2] = ("Tag", GameplayTagUtils.GetNameByTagId(tagId.Value));
				instance2.Info((ELogModule)29, (ELogAuthor)80, text2, (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		else if (CurrentIconTagId.HasValue && CurrentIconTagId != 0 && TagComponent.HasTag(CurrentIconTagId.Value))
		{
			TagComponent.RemoveTag(CurrentIconTagId.Value);
			int value = CurrentIconTagId.Value;
			CurrentIconTagId = null;
			Log instance3 = Log.Instance;
			string text3 = LogKey + "删除定点钩索可用标签";
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("Reason", reason);
			buffer3[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[2] = ("OldTag", GameplayTagUtils.GetNameByTagId(value));
			instance3.Info((ELogModule)29, (ELogAuthor)80, text3, (ReadOnlySpan<(string, object)>)buffer3);
		}
	}

	public void UpdateHookIconHighlightTag(bool add, int? tagId)
	{
		int? currentIconHighlightTagId = CurrentIconHighlightTagId;
		Log instance = Log.Instance;
		string text = LogKey + "更新按钮高亮Tag";
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Add", add);
		buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[2] = ("CurrentIconHighlightTagId", CurrentIconHighlightTagId);
		buffer[3] = ("TryAddTagId", tagId);
		buffer[4] = ("HasTag", tagId.HasValue && TagComponent.HasTag(tagId.Value));
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		if (currentIconHighlightTagId.HasValue && currentIconHighlightTagId.GetValueOrDefault() == 0)
		{
			return;
		}
		if (add)
		{
			if (currentIconHighlightTagId.HasValue && currentIconHighlightTagId.GetValueOrDefault() != 0 && tagId != currentIconHighlightTagId && TagComponent.HasTag(currentIconHighlightTagId.Value))
			{
				TagComponent.RemoveTag(currentIconHighlightTagId.Value);
			}
			if (tagId.HasValue && tagId.GetValueOrDefault() != 0 && !TagComponent.HasTag(tagId.Value))
			{
				TagComponent.AddTag(tagId.Value);
				CurrentIconHighlightTagId = tagId;
			}
		}
		else
		{
			int? currentIconHighlightTagId2 = CurrentIconHighlightTagId;
			if (currentIconHighlightTagId2.HasValue && currentIconHighlightTagId2.GetValueOrDefault() != 0 && TagComponent.HasTag(CurrentIconHighlightTagId.Value))
			{
				TagComponent.RemoveTag(CurrentIconHighlightTagId.Value);
				CurrentIconHighlightTagId = null;
			}
		}
	}

	protected void SendHookMovePush()
	{
		GrapplingHookPointComponent interactingTarget = InteractingTarget;
		if (interactingTarget != null && ((EntityComponent)interactingTarget).Valid)
		{
			BaseActorComponent? actorComponent = ActorComponent;
			if (actorComponent != null && actorComponent.IsAutonomousProxy)
			{
				RoleSceneInteractController.SendHookMovePush(((EntityComponent)this).Entity, interactingTarget);
			}
		}
	}

	protected void SendHookTargetRequest(GrapplingHookPointComponent? target, Action onFailure, string? compositeSessionName = null)
	{
		GrapplingHookPointComponent? grapplingHookPointComponent = target;
		if (grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			return;
		}
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null || !actorComponent.IsAutonomousProxy)
		{
			return;
		}
		HookLockPointRequest val = HookLockPointRequest.Create();
		val.EntityId = ((EntityComponent)target).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		Log instance = Log.Instance;
		string text = LogKey + "SendHookTargetRequest";
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", target.EntityConfigId);
		buffer[1] = ("CompositeSession", compositeSessionName ?? "None");
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientHook, target);
		Net.Instance.Call((ERequestMessageId)16301, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Invalid comparison between Unknown and I4
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Invalid comparison between Unknown and I4
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Invalid comparison between Unknown and I4
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Invalid comparison between Unknown and I4
			HookLockPointResponse val2 = (HookLockPointResponse)msg;
			Nullable val3 = ((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
			if (!val3.HasValue)
			{
				goto IL_00e5;
			}
			ErrorCode valueOrDefault = val3.GetValueOrDefault();
			if ((int)valueOrDefault <= 700056)
			{
				if ((int)valueOrDefault != 0)
				{
					if ((int)valueOrDefault != 700056)
					{
						goto IL_00e5;
					}
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("EntityConfigId", target.EntityConfigId);
					buffer2[1] = ("ServerEntityId", target.ServerEntityId);
					instance2.Error((ELogModule)29, (ELogAuthor)80, "SendHookTargetRequest错误, 钩锁点不存在", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
			else if ((int)valueOrDefault != 2200066 && (int)valueOrDefault != 2200071)
			{
				goto IL_00e5;
			}
			goto IL_018c;
			IL_00e5:
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityConfigId", target.EntityConfigId);
			buffer3[1] = ("ServerEntityId", target.ServerEntityId);
			buffer3[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
			instance3.Error((ELogModule)29, (ELogAuthor)80, "SendHookTargetRequest错误", (ReadOnlySpan<(string, object)>)buffer3);
			goto IL_018c;
			IL_018c:
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				onFailure?.Invoke();
			}
		}), 0);
	}

	protected void SendHookEndRequest(GrapplingHookPointComponent? target, string? compositeSessionName = null)
	{
		if (target == null || !((EntityComponent)target).Valid)
		{
			return;
		}
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.IsAutonomousProxy)
		{
			Log instance = Log.Instance;
			string text = LogKey + "SendHookEndRequest";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", target.EntityConfigId);
			buffer[1] = ("CompositeSession", compositeSessionName ?? "None");
			instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			long creatureDataId = ((EntityComponent)target).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			HookLockPointExitRequest val = HookLockPointExitRequest.Create();
			val.EntityId = creatureDataId;
			val.HookLockPointExitWay = (HookLockPointExitWay)(!IsHookEndByInterrupt);
			FixHookClientLevelEventExecutor.ExecuteHookActions(IsHookEndByInterrupt ? FixHookClientLevelEventExecutor.EHookPointStage.ClientMidway : FixHookClientLevelEventExecutor.EHookPointStage.ClientEndpoint, target);
			Net.Instance.Call((ERequestMessageId)15425, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
			if (target.WillBeDestroyedAfterHook)
			{
				HookLockPointFinishRequest val2 = HookLockPointFinishRequest.Create();
				val2.EntityId = creatureDataId;
				Net.Instance.Call((ERequestMessageId)15520, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)null, 0);
			}
			else if (target.WillBeHideAfterHook)
			{
				CreatureController.Instance.SetEntityEnable(((EntityComponent)target).Entity, enable: false, LogKey + "SendHookEndRequest", sync: true);
			}
		}
	}

	public void SetIsHookEndByInterruptProxy(bool isHookEndByInterrupt)
	{
		IsHookEndByInterrupt = isHookEndByInterrupt;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseExploreComponent baseExploreComponent = (BaseExploreComponent)(object)componentTemplate;
		if (baseExploreComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (baseExploreComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (baseExploreComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (baseExploreComponent.HighlightLogic == null)
		{
			HighlightLogic = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HighlightLogic), "HighlightLogic"))
		{
			return false;
		}
		CurrentIconTagId = baseExploreComponent.CurrentIconTagId;
		CurrentIconHighlightTagId = baseExploreComponent.CurrentIconHighlightTagId;
		LevelEventLightingSkill = baseExploreComponent.LevelEventLightingSkill;
		if (baseExploreComponent.InteractingTargetInternal == null)
		{
			InteractingTargetInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractingTargetInternal), "InteractingTargetInternal"))
		{
			return false;
		}
		InteractingTargetEntityId = baseExploreComponent.InteractingTargetEntityId;
		if (baseExploreComponent.FocusTargetInternal == null)
		{
			FocusTargetInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FocusTargetInternal), "FocusTargetInternal"))
		{
			return false;
		}
		FocusTargetLegalExceptSkill = baseExploreComponent.FocusTargetLegalExceptSkill;
		FocusTargetLegalInternal = baseExploreComponent.FocusTargetLegalInternal;
		if (baseExploreComponent.SimulateInteractingTarget == null)
		{
			SimulateInteractingTarget = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulateInteractingTarget), "SimulateInteractingTarget"))
		{
			return false;
		}
		if (baseExploreComponent.SimulateInteractingTargetLocation == null)
		{
			SimulateInteractingTargetLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulateInteractingTargetLocation), "SimulateInteractingTargetLocation"))
		{
			return false;
		}
		SyncEnabled = baseExploreComponent.SyncEnabled;
		IsHookEndByInterrupt = baseExploreComponent.IsHookEndByInterrupt;
		LogKey = baseExploreComponent.LogKey;
		ExploreComponentEnabled = baseExploreComponent.ExploreComponentEnabled;
		if (baseExploreComponent.PendingHighlightSkill == null)
		{
			PendingHighlightSkill = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingHighlightSkill), "PendingHighlightSkill"))
		{
			return false;
		}
		IsLockingTarget = baseExploreComponent.IsLockingTarget;
		return true;
	}
}
