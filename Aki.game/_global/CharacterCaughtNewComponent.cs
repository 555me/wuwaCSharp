using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using UnrealEngine;

public class CharacterCaughtNewComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<int> PlayerInputLimitTagList = new _003C_003Ez__ReadOnlyArray<int>(new int[12]
	{
		GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"]
	});

	private const int DEFAULT_CAUGHT_LEVEL = 10;

	private const float ZOOM_PRECENTAGE = 0.1f;

	private const int ADD_LENGTH = 5;

	private const bool IS_DEBUG = false;

	private const string PROFILE_KEY2 = "FightCameraLogicComponent_CheckCollision_Camera";

	private const int DISABLE_CORRECT_MONSTER_ID = 125850038;

	private CharacterBuffComponent? BuffComponent;

	private BaseTagComponent? TagComponent;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private CharacterMoveComponent? MoveComp;

	private CharacterSkillComponent? SkillComp;

	private CharacterActorComponent? ActorComp;

	private SEntityProperty? CreatureProperty;

	private ITagTask? DieTagListenTask;

	private CaughtBindingInfo? CaughtBindingInfo;

	private UAnimMontage? CaughtMontage;

	private int? CaughtLevel;

	private int CatcherId;

	private readonly Vector MovePosition = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Dictionary<string, CaughtTriggerInfo> CaughtTriggerInfos = new Dictionary<string, CaughtTriggerInfo>();

	private readonly Dictionary<string, CaughtBindingInfo> CaughtBindingInfos = new Dictionary<string, CaughtBindingInfo>();

	private UDataTable? DtCaughtInfo;

	private double CustomTimeDilationSeconds = TimeUtil.Instance.Millisecond;

	private readonly Dictionary<ECollisionChannel, ECollisionResponse> CollisionResponseToChannel = new Dictionary<ECollisionChannel, ECollisionResponse>();

	private BaseTagComponent.TTagSwitchedCallback? DieTagListenTaskCallback;

	private bool InCaught;

	private bool BeCaught;

	private bool DisableCorrectPosition;

	private bool RemoteBeCaught;

	public Dictionary<string, (Entity, long, float)> PendingCaughtList = new Dictionary<string, (Entity, long, float)>();

	private readonly Dictionary<string, (Entity, long, float)> PendingRemoteCaughtList = new Dictionary<string, (Entity, long, float)>();

	private int CaughtPlayerInputLimitCount;

	private int SkillId;

	public long? CaughtTriggerAnsMessageId;

	public long? CaughtBindingAnsMessageId;

	private UTraceSphereElement? CameraSphereTrace;

	private readonly Vector BeginLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private bool IsHit;

	private bool IsBeginBlock;

	private readonly Vector HitDirection = Vector.Create();

	private Vector CurrentPosition = Vector.Create();

	public Action<ERemoveEntityType, EntityHandle>? OnCatcherForceRemove;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInit()
	{
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CreatureProperty = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetEntityPropertyConfig();
		SetCaughtLevel();
		RecordCollisionInfo();
		DieTagListenTaskCallback = (int _, bool bTagExists) =>
		{
			if (bTagExists)
			{
				if (InCaught)
				{
					EndCaught();
				}
				if (BeCaught)
				{
					EndBeCaught();
				}
			}
		};
		DieTagListenTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"], DieTagListenTaskCallback);
		InitTraceElements();
		OnCatcherForceRemove = OnCatcherForceRemoveImpl;
		return true;
	}

	protected override bool OnEnd()
	{
		StopCaughtMontage();
		ClearTraceElements();
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && ((EntityComponent)tagComponent).Valid)
		{
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.投技.抓取"]);
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]);
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
		}
		ClearPendingCaughtList("组件结束清理抓取搁置");
		ClearPendingRemoteCaughtList("组件结束清理远端抓取搁置");
		ClearCaughtPlayerInputLimit("组件结束清理自身输入限制");
		if (DieTagListenTask != null)
		{
			DieTagListenTask.EndTask();
		}
		DieTagListenTask = null;
		foreach (CaughtTriggerInfo value in CaughtTriggerInfos.Values)
		{
			value.Clear();
		}
		CaughtTriggerInfos.Clear();
		foreach (CaughtBindingInfo value2 in CaughtBindingInfos.Values)
		{
			value2.Clear();
		}
		CaughtBindingInfos.Clear();
		return true;
	}

	protected override void OnActivate()
	{
		DtCaughtInfo = WorldConfig.Instance.GetCaughtDataInfo();
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		CustomTimeDilationSeconds = (double)(timeDilation * num) * TimeUtil.Instance.Millisecond;
	}

	protected override void OnTick(float delta)
	{
		double num = (double)delta * CustomTimeDilationSeconds;
		float num2 = 1f;
		if (PendingCaughtList.Count > 0)
		{
			List<string> list = new List<string>();
			Dictionary<string, (Entity, long, float)> dictionary = new Dictionary<string, (Entity, long, float)>();
			foreach (var (text2, tuple2) in PendingCaughtList)
			{
				if (tuple2.Item1 != null)
				{
					if (tuple2.Item3 > num2)
					{
						list.Add(text2);
						CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "超时移除抓取搁置", ("caught id", (object)text2));
					}
					else
					{
						dictionary[text2] = (tuple2.Item1, tuple2.Item2, tuple2.Item3 + (float)num);
					}
					_ = tuple2.Item1.GetComponent<CharacterCaughtNewComponent>()?.BeCaught;
				}
			}
			foreach (KeyValuePair<string, (Entity, long, float)> item in dictionary)
			{
				PendingCaughtList[item.Key] = item.Value;
			}
			foreach (string item2 in list)
			{
				RemovePendingCaught(item2, "超时移除抓取搁置");
			}
		}
		if (PendingRemoteCaughtList.Count > 0)
		{
			List<string> list2 = new List<string>();
			Dictionary<string, (Entity, long, float)> dictionary2 = new Dictionary<string, (Entity, long, float)>();
			foreach (KeyValuePair<string, (Entity, long, float)> pendingRemoteCaught in PendingRemoteCaughtList)
			{
				string key = pendingRemoteCaught.Key;
				(Entity, long, float) value = pendingRemoteCaught.Value;
				if (value.Item1 != null)
				{
					if (value.Item3 > num2)
					{
						list2.Add(key);
						CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "超时移除远端抓取搁置", ("caught id", (object)key));
					}
					else
					{
						dictionary2[key] = (value.Item1, value.Item2, value.Item3 + (float)num);
					}
					_ = value.Item1.GetComponent<CharacterCaughtNewComponent>()?.BeCaught;
				}
			}
			foreach (KeyValuePair<string, (Entity, long, float)> item3 in dictionary2)
			{
				PendingRemoteCaughtList[item3.Key] = item3.Value;
			}
			foreach (string item4 in list2)
			{
				RemovePendingRemoteCaught(item4, "超时移除远端抓取搁置");
			}
		}
		if (BeCaught && !DisableCorrectPosition)
		{
			CorrectPosition();
		}
	}

	private void RecordCollisionInfo()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 33; i++)
		{
			TEnumAsByte<ECollisionResponse> collisionResponseToChannel = ((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).GetCollisionResponseToChannel((ECollisionChannel)i);
			CollisionResponseToChannel[(ECollisionChannel)i] = TEnumAsByte<ECollisionResponse>.op_Implicit(collisionResponseToChannel);
		}
	}

	private void SetCaughtLevel()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		EEntityType entityType = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType();
		if ((int)entityType == 0 || (int)entityType == 2)
		{
			CaughtLevel = CreatureProperty?.CaughtLevel;
		}
		else
		{
			CaughtLevel = 10;
		}
	}

	private bool IsTargetContainsTags(TArray<FGameplayTag> tags, Entity targetEntity)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (tags == null)
		{
			return true;
		}
		if (tags.Num() == 0)
		{
			return true;
		}
		BaseTagComponent component = targetEntity.GetComponent<BaseTagComponent>();
		for (int i = 0; i < tags.Num(); i++)
		{
			FGameplayTag val = tags.Get(i);
			if (component.HasTag(GameplayTagExtensions.TagId(val)))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsSameTarget(bool caughtAimTarget, int entityId)
	{
		if (!caughtAimTarget)
		{
			return true;
		}
		if (((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>().SkillTarget?.Id != entityId)
		{
			return false;
		}
		return true;
	}

	private void SetCollisionResponseToChannel(ECollisionChannel collisionChannel, ECollisionResponse collisionResponse)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel(collisionChannel, collisionResponse);
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("通道", collisionChannel);
		buffer[1] = ("应答", collisionResponse);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "抓取设置对象碰撞通道", buffer);
	}

	private void SetAllCollisionResponseToChannel(TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>>? map)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (map == null)
		{
			return;
		}
		Enumerator<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>> enumerator = map.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, val4) = enumerator.Current;
				SetCollisionResponseToChannel(TEnumAsByte<ECollisionChannel>.op_Implicit(val3), TEnumAsByte<ECollisionResponse>.op_Implicit(val4));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void ResetAllCollisionResponseToChannel()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (CollisionResponseToChannel == null)
		{
			return;
		}
		UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
		foreach (KeyValuePair<ECollisionChannel, ECollisionResponse> item in CollisionResponseToChannel)
		{
			((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(item.Key, item.Value);
		}
	}

	private void PlayCaughtMontage(long? preMessageId)
	{
		if (CaughtBindingInfo == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "[Caught.PlayCaughtMontage] 没有CaughtInfoInternal数据", ("EntityID:", (object)((ObjectBase)((EntityComponent)this).Entity).Id));
			return;
		}
		string targetMontagePath = CaughtBindingInfo.BindingInfo.TargetMontagePath;
		if ("" == targetMontagePath)
		{
			return;
		}
		Entity entity = ((EntityComponent)this).Entity;
		CharacterMontageComponent characterMontageComponent = ((entity != null) ? entity.GetComponent<CharacterMontageComponent>() : null);
		if (characterMontageComponent != null)
		{
			StopCaughtMontage();
			int? num = characterMontageComponent.CreateTaskWithName(targetMontagePath);
			if (num.HasValue)
			{
				CaughtMontage = characterMontageComponent.GetMontageByName(targetMontagePath);
				characterMontageComponent.PlayMontageTaskWhenReady(num.Value, 0f, preMessageId);
			}
		}
	}

	private void StopCaughtMontage()
	{
		UAnimMontage caughtMontage = CaughtMontage;
		CaughtMontage = null;
		if (caughtMontage != null)
		{
			Entity entity = ((EntityComponent)this).Entity;
			UAnimInstance val = ((entity == null) ? null : entity.GetComponent<CharacterAnimationComponent>()?.GetAnimInstance());
			if (val != null)
			{
				CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "结束被抓取动画", ("montage", (object)((UnrealUObject)caughtMontage).GetName()));
				val.Montage_Stop(0f, caughtMontage);
			}
		}
	}

	private void SetLocationToSocketLocation(Vector localSocketLocation, Vector caughtSocketLocation)
	{
	}

	private void SetRotator(CaughtBindingInfo info)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		if (CatcherId == 0)
		{
			return;
		}
		Entity val3 = EntitySystem.Instance.Get(CatcherId);
		TmpRotator.Reset();
		CharacterActorComponent actorComp = ActorComp;
		FVectorDouble val4 = ((AActor)actorComp.Actor).D_K2_GetActorLocation();
		val2.DeepCopy(ref val4);
		switch (TEnumAsByte<ECaughtDirectionType>.op_Implicit(info.BindingInfo.CaughtDirectionType))
		{
		case 0:
			val.DeepCopy(val3.GetComponent<CharacterActorComponent>().ActorLocationProxy);
			val.SubtractionEqual(val2);
			MathUtils.Instance.LookRotationUpFirst(val, MoveComp.GravityUp, (object)TmpRotator);
			break;
		case 1:
			if (info.BulletActorComponent == null)
			{
				return;
			}
			val.FromUeVector(info.BulletActorComponent.ActorLocationProxy);
			val.SubtractionEqual(val2);
			MathUtils.Instance.LookRotationUpFirst(val, MoveComp.GravityUp, (object)TmpRotator);
			break;
		case 2:
			if (info.BulletActorComponent == null)
			{
				return;
			}
			val.FromUeVector(info.BulletActorComponent.ActorLocationProxy);
			val.Subtraction(MovePosition, val);
			val.Set(0.0 - val.X, 0.0 - val.Y, 0.0);
			MathUtils.Instance.LookRotationUpFirst(val, MoveComp.GravityUp, (object)TmpRotator);
			break;
		case 3:
			return;
		}
		actorComp.SetActorRotation(TmpRotator.ToUeRotator(), "抓取", sweep: false);
	}

	private Nullable GetPointTransformBySpace(string socketName, ERelativeTransformSpace space)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return SkillUtils.GetTargetSocketTransform(((EntityComponent)this).Entity, socketName, space, "抓取");
	}

	private Nullable GetRefBoneWorldPosition(string boneName)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return ActorComp.SkeletalMesh.GetRefBoneWorldPosition(FNameUtil.GetDynamicFName(boneName) ?? FName.NAME_None);
	}

	public void BeginCaughtTrigger(TArray<string> caughtIds, int skillId)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("skillId", skillId);
		buffer[1] = ("caughtIds", caughtIds);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "开始抓取触发器", buffer);
		if (caughtIds == null)
		{
			return;
		}
		for (int i = 0; i < caughtIds.Num(); i++)
		{
			string text = caughtIds.Get(i);
			SCaughtInfo dataTableRow = DataTableUtil.GetDataTableRow<SCaughtInfo>(DtCaughtInfo, text.ToString());
			if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "抓取失败，配置不存在", ("caughtId", (object)text));
				break;
			}
			SkillId = skillId;
			CaughtTriggerInfo caughtTriggerInfo = new CaughtTriggerInfo();
			caughtTriggerInfo.Init(text, dataTableRow, ActorComp, this, SkillId);
			CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "创建抓取触发器信息", ("id", (object)text));
			CaughtTriggerInfos[text] = caughtTriggerInfo;
		}
	}

	public void EndCaughtTrigger()
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "结束抓取触发器", ("caughtIds", (object)string.Join(",", CaughtTriggerInfos.Keys)));
		foreach (CaughtTriggerInfo value in CaughtTriggerInfos.Values)
		{
			value.Clear();
		}
		CaughtTriggerInfos.Clear();
	}

	public ECaughtResultType CheckCaught(CaughtTriggerInfo info, Entity entity)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.处决.无视处决目标限制"]))
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			if (!component.IsRole() && (!component.IsMonster() || (int)component.GetMonsterMatchType().GetValueOrDefault() != 4))
			{
				return ECaughtResultType.Ignore;
			}
		}
		BaseTagComponent tagComponent2 = TagComponent;
		BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
		CharacterCaughtNewComponent component3 = entity.GetComponent<CharacterCaughtNewComponent>();
		if (component2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]) || !IsTargetContainsTags(info.TriggerInfo.CaughtTargetTag, entity) || !IsSameTarget(info.TriggerInfo.CaughtAimTarget, ((ObjectBase)entity).Id) || component2.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.投技.免疫抓取"]))
		{
			return ECaughtResultType.Ignore;
		}
		bool flag = component2.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.通用无敌"]);
		bool flag2 = component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避"]);
		bool flag3 = tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.投技.无视闪避"]);
		if (flag & flag2 & flag3)
		{
			return ECaughtResultType.Success;
		}
		bool flag4 = !tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.投技.无视阻挡"]) && component3.IsBlock(((EntityComponent)this).Entity);
		if (((flag || component2.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.投技.不可被抓取"])) | flag4) || info.TriggerInfo.CaughtLevel < component3.CaughtLevel.GetValueOrDefault())
		{
			return ECaughtResultType.Fail;
		}
		return ECaughtResultType.Success;
	}

	public void SetCaughtTriggerAnsInfo(long? anMessageId)
	{
		CaughtTriggerAnsMessageId = anMessageId;
	}

	public void SetCaughtBindingAnsInfo(long? anMessageId)
	{
		CaughtBindingAnsMessageId = anMessageId;
	}

	public void TryCaught(CaughtTriggerInfo info, Entity target)
	{
		switch (CheckCaught(info, target))
		{
		case ECaughtResultType.Success:
		{
			CaughtBindingInfos.TryGetValue(info.CaughtId, out CaughtBindingInfo value);
			if (InCaught && value != null)
			{
				if (value.Targets.Count >= info.TriggerInfo.CaughtMxNumber)
				{
					break;
				}
				CaughtTarget(value, target);
			}
			else
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("target EntityId", ((ObjectBase)target).Id);
				buffer[1] = ("target CreatureDataId", CreatureModel.Instance.GetCreatureDataId(((ObjectBase)target).Id));
				buffer[2] = ("CaughtId", info.CaughtId);
				instance.Info(CombatLog.EDebugModule.Caught, entity, "抓取目标至搁置", buffer);
				AddPendingCaught(info.CaughtId, target);
			}
			GlobalData.BpEventManager?.CaughtEntity.Broadcast(((ObjectBase)((EntityComponent)this).Entity).Id, ((ObjectBase)target).Id, info.CaughtId, ECaughtResultType.Success);
			((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>()?.SetTakeOverTick(takeOver: true);
			break;
		}
		case ECaughtResultType.Fail:
			GlobalData.BpEventManager?.CaughtEntity.Broadcast(((ObjectBase)((EntityComponent)this).Entity).Id, ((ObjectBase)target).Id, info.CaughtId, ECaughtResultType.Fail);
			break;
		case ECaughtResultType.Ignore:
			GlobalData.BpEventManager?.CaughtEntity.Broadcast(((ObjectBase)((EntityComponent)this).Entity).Id, ((ObjectBase)target).Id, info.CaughtId, ECaughtResultType.Ignore);
			break;
		}
	}

	public void BeginCaught(TArray<string> caughtIds, int skillId)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("skillId", skillId);
		buffer[1] = ("caughtIds", caughtIds);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "开始抓取绑定器", buffer);
		InCaught = true;
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.投技.抓取"]);
		for (int i = 0; i < caughtIds.Num(); i++)
		{
			string text = caughtIds.Get(i);
			SCaughtInfo dataTableRow = DataTableUtil.GetDataTableRow<SCaughtInfo>(DtCaughtInfo, text.ToString());
			if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "抓取失败，配置不存在", ("caughtId", (object)text));
				break;
			}
			SkillId = skillId;
			CaughtBindingInfo caughtBindingInfo = new CaughtBindingInfo(text, dataTableRow, ActorComp, this, SkillId);
			CaughtBindingInfos[text] = caughtBindingInfo;
			PendingCaughtList.TryGetValue(text, out (Entity, long, float) value);
			CombatLog instance2 = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CaughtId", text);
			buffer2[1] = ("target EntityId", ((ObjectBase)(value.Item1?)).Id);
			instance2.Info(CombatLog.EDebugModule.Caught, entity2, "创建抓取绑定信息", buffer2);
			if (value.Item1 != null)
			{
				RemovePendingCaught(text, "抓取搁置进入被抓取");
				CaughtTarget(caughtBindingInfo, value.Item1);
			}
			PendingRemoteCaughtList.TryGetValue(text, out (Entity, long, float) value2);
			if (value2.Item1 != null)
			{
				CombatLog instance3 = CombatLog.Instance;
				Entity entity3 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("id", text);
				buffer3[1] = ("remote id", ((ObjectBase)value2.Item1).Id);
				instance3.Info(CombatLog.EDebugModule.Caught, entity3, "抓取远端搁置目标", buffer3);
				RemovePendingRemoteCaught(text, "远端抓取搁置进入被抓取");
				value2.Item1.GetComponent<CharacterCaughtNewComponent>().BeginBeCaughtInternal(caughtBindingInfo, ((EntityComponent)this).Entity, isRemote: true);
			}
		}
	}

	public void CaughtTarget(CaughtBindingInfo info, Entity target)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CaughtId", info.CaughtId);
		buffer[1] = ("target EntityId", ((ObjectBase)target).Id);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "抓取目标", buffer);
		CharacterBuffComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		for (int i = 0; i < info.BindingInfo.SourceBuffIds.Num(); i++)
		{
			component.AddBuff(info.BindingInfo.SourceBuffIds.Get(i), new AddBuffParam
			{
				InstigatorId = component.CreatureDataId,
				PreMessageId = CaughtBindingAnsMessageId,
				Reason = "抓取目标添加buff"
			});
		}
		target.GetComponent<CharacterCaughtNewComponent>().BeginBeCaught(info, ((EntityComponent)this).Entity);
	}

	public void EndCaught()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "结束抓取绑定器", default(ReadOnlySpan<(string, object)>));
		InCaught = false;
		foreach (CaughtBindingInfo value in CaughtBindingInfos.Values)
		{
			foreach (Entity target in value.Targets)
			{
				target.GetComponent<CharacterCaughtNewComponent>()?.EndBeCaught();
			}
			if (!string.IsNullOrEmpty(value.BindingInfo.EndBulletId))
			{
				BulletUtil.CreateBulletFromAN(ActorComp.Actor, value.BindingInfo.EndBulletId, ActorComp.ActorTransform, SkillId, needSync: false, CaughtBindingAnsMessageId);
			}
			if (value.BulletEntityId.HasValue && value.BindingInfo.DestroyBullet)
			{
				BulletController.Instance.DestroyBullet(value.BulletEntityId.Value, value.BindingInfo.SummonChildBullet);
			}
			value.Clear();
		}
		CaughtBindingInfos.Clear();
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.投技.抓取"]);
	}

	public void BeginBeCaught(CaughtBindingInfo info, Entity catcher)
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "此对象开始被抓取", ("CaughtId", (object)info.CaughtId));
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(catcher);
		if (handleByEntity != null && !EventSystem.Instance.HasWithTarget(handleByEntity, EEventName.RemoveEntity, OnCatcherForceRemove))
		{
			EventSystem.Instance.AddWithTarget(handleByEntity, EEventName.RemoveEntity, OnCatcherForceRemove);
		}
		SkillComp.StopAllSkills("CharacterCaughtNewComponent.BeginBeCaught");
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnBeforeBeCaughtWithTarget, ((ObjectBase)catcher).Id);
		BeginBeCaughtInternal(info, catcher);
		CharacterCaughtNewComponent component = catcher.GetComponent<CharacterCaughtNewComponent>();
		for (int i = 0; i < info.BindingInfo.TargetBuffIds.Num(); i++)
		{
			BuffComponent.AddBuff(info.BindingInfo.TargetBuffIds.Get(i), new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				PreMessageId = component.CaughtBindingAnsMessageId,
				Reason = "被抓取者添加buff"
			});
		}
		CaughtPush val = CaughtPush.Create();
		val.Info = CaughtInfo.Create();
		val.Info.Attacker = MathUtils.Instance.NumberToLong(catcher.GetComponent<CreatureDataComponent>().GetCreatureDataId());
		val.Info.CaughtInfoId = MathUtils.Instance.BigIntToLong(long.Parse(info.CaughtId));
		val.Info.IsEnd = false;
		CombatNet.Instance.Send((EPushMessageId)16829, ((EntityComponent)this).Entity, (IMessage)(object)val);
	}

	private void BeginBeCaughtRemote(string caughtInfoId, Entity catcher)
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "远端被抓取", default(ReadOnlySpan<(string, object)>));
		CharacterCaughtNewComponent component = catcher.GetComponent<CharacterCaughtNewComponent>();
		component.CaughtBindingInfos.TryGetValue(caughtInfoId, out CaughtBindingInfo value);
		if (component.InCaught && value != null)
		{
			BeginBeCaughtInternal(value, catcher, isRemote: true);
			return;
		}
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CaughtId", caughtInfoId);
		buffer[1] = ("InCaught", component.InCaught);
		buffer[2] = ("bindingInfo", value != null);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "远端被抓取至搁置", buffer);
		component.AddPendingRemoteCaught(caughtInfoId, ((EntityComponent)this).Entity);
	}

	private void BeginBeCaughtInternal(CaughtBindingInfo info, Entity catcher, bool isRemote = false)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CaughtId", info.CaughtId);
		ref(string, object) reference = ref buffer[1];
		CharacterActorComponent? actorComp = ActorComp;
		reference = ("位置", (actorComp != null) ? new Nullable(((AActor)actorComp.Actor).D_K2_GetActorLocation()) : ((Nullable)null));
		buffer[2] = ("速度", ActorComp?.ActorVelocity);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "开始被抓取", buffer);
		info.Targets.Add(((EntityComponent)this).Entity);
		CurrentPosition.Reset();
		BeCaught = true;
		RemoteBeCaught = isRemote;
		CaughtBindingInfo = info;
		CatcherId = ((ObjectBase)catcher).Id;
		MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)5,
			CustomMode = 0,
			Context = "[CharacterCaughtNewComponent.BeginBeCaughtInternal]"
		});
		UnifiedStateComponent.SetMoveState(ECharMoveState.Captured);
		CreatureDataComponent component = catcher.GetComponent<CreatureDataComponent>();
		DisableCorrectPosition = component != null && component.GetPbDataId() == 125850038;
		ActorComp?.SetEnableVoxelDetection(enable: false, "被抓取者关闭体素检测，防止因为穿地导致误检测");
		MoveComp.EndWhirlpool("被抓取时终止位移吸附");
		SetAllCollisionResponseToChannel(info.BindingInfo.CollisionResponseToChannel);
		CharacterCaughtNewComponent component2 = catcher.GetComponent<CharacterCaughtNewComponent>();
		PlayCaughtMontage(component2.CaughtBindingAnsMessageId);
		TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]);
		TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
		BulletEntity bulletEntity = info.BulletEntity;
		if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
		{
			AActor owner = info.BulletActorComponent.Owner;
			FVectorDouble val = owner.D_K2_GetActorLocation();
			EAttachmentRule value = (EAttachmentRule)2;
			BulletActionInfoAttachActor bulletActionInfoAttachActor = BulletController.Instance.GetActionCenter().CreateBulletActionInfo(EBulletAction.AttachActor) as BulletActionInfoAttachActor;
			bulletActionInfoAttachActor.IsParentActor = false;
			bulletActionInfoAttachActor.Actor = (AActor?)(object)ActorComp.Actor;
			bulletActionInfoAttachActor.LocationRule = value;
			bulletActionInfoAttachActor.RotationRule = value;
			bulletActionInfoAttachActor.ScaleRule = value;
			bulletActionInfoAttachActor.WeldSimulatedBodies = true;
			bulletActionInfoAttachActor.RelativeRotation = bulletEntity.GetBulletInfo().BulletDataMain?.Data.基础设置.初始旋转;
			if (!string.IsNullOrEmpty(info.BindingInfo.TargetBoneName))
			{
				Nullable refBoneWorldPosition = GetRefBoneWorldPosition(info.BindingInfo.TargetBoneName);
				if (refBoneWorldPosition.HasValue)
				{
					FTransformDouble actorTransform = ActorComp.ActorTransform;
					FVectorDouble value2 = refBoneWorldPosition.Value;
					FVectorDouble val2 = actorTransform.InverseTransformPosition(ref value2);
					bulletActionInfoAttachActor.RelativeLocation = new FVectorDouble(0.0 - val2.X, 0.0 - val2.Y, 0.0 - val2.Z);
				}
			}
			BulletController.Instance.GetActionRunner().AddAction(bulletEntity.GetBulletInfo(), bulletActionInfoAttachActor);
		}
		else
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "抓取绑定失败", default(ReadOnlySpan<(string, object)>));
		}
		SetRotator(info);
		if (ActorComp != null)
		{
			ActorComp.SetRadiusAndHalfHeight(ActorComp.Radius * 0.1f, ActorComp.HalfHeight * 0.1f, bUpdateOverlaps: false);
		}
		GlobalData.BpEventManager?.抓取目标成功时.Broadcast(((ObjectBase)catcher).Id, ((ObjectBase)((EntityComponent)this).Entity).Id, info.CaughtId);
	}

	public void EndBeCaught()
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "结束被抓取", default(ReadOnlySpan<(string, object)>));
		bool remoteBeCaught = RemoteBeCaught;
		EndBeCaughtInternal();
		if (!remoteBeCaught)
		{
			CaughtPush val = CaughtPush.Create();
			val.Info = CaughtInfo.Create();
			val.Info.IsEnd = true;
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			(string, object) reference = ("CaughtId", CaughtBindingInfo?.CaughtId);
			instance.Info(CombatLog.EDebugModule.Caught, entity, "此对象结束被抓取,若联机通知远端", new ReadOnlySpan<(string, object)>(in reference));
			CombatNet.Instance.Send((EPushMessageId)16829, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	public void EndBeCaughtHandle()
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "远端结束被抓取", default(ReadOnlySpan<(string, object)>));
		EndBeCaughtInternal();
	}

	public void EndBeCaughtInternal()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (!BeCaught)
		{
			return;
		}
		BeCaught = false;
		DisableCorrectPosition = false;
		RemoteBeCaught = false;
		StopCaughtMontage();
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]);
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp != null)
		{
			actorComp.ResetCapsuleRadiusAndHeight();
			MathUtils.Instance.LookRotationUpFirst(actorComp.ActorForwardProxy, MoveComp.GravityUp, (object)TmpRotator);
			actorComp.SetActorRotation(TmpRotator.ToUeRotator(), "EndBeCaught", sweep: false);
		}
		if (CatcherId != 0)
		{
			EDetachmentRule val = (EDetachmentRule)1;
			if (actorComp != null)
			{
				((AActor)actorComp.Actor).K2_DetachFromActor(val, val, val);
			}
			ResetAllCollisionResponseToChannel();
		}
		actorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			CustomMode = 0,
			Context = "[CharacterCaughtNewComponent.EndBeCaughtInternal]"
		});
		UnifiedStateComponent.SetMoveState(ECharMoveState.Other);
		EndBeCaughtFixPos();
		CaughtBindingInfo = null;
		actorComp?.SetEnableVoxelDetection(enable: true, "被抓取者结束被抓取状态，恢复体素检测");
		CatcherId = 0;
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("位置", (actorComp != null) ? new Nullable(((AActor)actorComp.Actor).D_K2_GetActorLocation()) : ((Nullable)null));
		buffer[1] = ("速度", actorComp?.ActorVelocity);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "结束被抓取后状态信息", buffer);
	}

	private void EndBeCaughtFixPos()
	{
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		Entity val = EntitySystem.Instance.Get(CatcherId);
		if (val != null)
		{
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(val);
			if (handleByEntity != null && EventSystem.Instance.HasWithTarget(handleByEntity, EEventName.RemoveEntity, OnCatcherForceRemove))
			{
				EventSystem.Instance.RemoveWithTarget(handleByEntity, EEventName.RemoveEntity, OnCatcherForceRemove);
			}
			UKuroHitResult hitResult = ((UTraceBaseElement)CameraSphereTrace).HitResult;
			if (hitResult != null)
			{
				hitResult.Clear();
			}
			((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			Vector actorLocationProxy = val.GetComponent<CharacterActorComponent>().ActorLocationProxy;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)actorLocationProxy);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)actorComp.ActorLocationProxy);
			CameraSphereTrace.Radius = 0.3f;
			IsHit = TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera");
			if (IsHit)
			{
				TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)CameraSphereTrace).HitResult, 0, (IVector)(object)CurrentPosition);
				actorLocationProxy.Subtraction(actorComp.ActorLocationProxy, HitDirection);
				CurrentPosition = SetAddRadiusLocation(HitDirection, CurrentPosition, actorComp.Radius + 5f);
				if (!CurrentPosition.IsZero())
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)this).Entity;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("FixPos", CurrentPosition);
					buffer[1] = ("StartTrace", actorLocationProxy);
					buffer[2] = ("EndTrace", actorComp.ActorLocationProxy);
					buffer[3] = ("Radius", actorComp.Radius);
					instance.Info(CombatLog.EDebugModule.Caught, entity, "被抓取结束时与抓取者碰撞检测修正", buffer);
					actorComp.SetActorLocation(CurrentPosition.ToUeVector(false), "抓取.结束被抓取", sweep: false);
				}
			}
		}
		else
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "该实体被抓取结束时无法找到抓取者！", ("BeCaughtEntity", (object)((ObjectBase)((EntityComponent)this).Entity).Id));
		}
		UKuroHitResult hitResult2 = ((UTraceBaseElement)CameraSphereTrace).HitResult;
		if (hitResult2 != null)
		{
			hitResult2.Clear();
		}
		((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		Vector val2 = Vector.Create(actorComp.ActorLocationProxy.X, actorComp.ActorLocationProxy.Y, actorComp.ActorLocationProxy.Z + (double)actorComp.ScaledHalfHeight + 5.0);
		Vector val3 = Vector.Create(actorComp.ActorLocationProxy.X, actorComp.ActorLocationProxy.Y, actorComp.ActorLocationProxy.Z - (double)actorComp.ScaledHalfHeight - 5.0);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)val2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)val3);
		CameraSphereTrace.Radius = 0.3f;
		IsHit = TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera");
		if (IsHit)
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)CameraSphereTrace).HitResult, 0, (IVector)(object)CurrentPosition);
			CurrentPosition.Addition(Vector.Create(0.0, 0.0, (double)(actorComp.ScaledHalfHeight + 5f)), CurrentPosition);
			if (!CurrentPosition.IsZero())
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity entity2 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("FixPos", CurrentPosition);
				buffer2[1] = ("StartTrace", val2);
				buffer2[2] = ("EndTrace", actorComp.ActorLocationProxy);
				buffer2[3] = ("ScaledHalfHeight", actorComp.ScaledHalfHeight);
				instance2.Info(CombatLog.EDebugModule.Caught, entity2, "被抓取结束时地面碰撞检测修正", buffer2);
				actorComp.SetActorLocation(CurrentPosition.ToUeVector(false), "抓取.结束被抓取", sweep: false);
			}
		}
	}

	private void GetLockPosInEntity(Entity entity, Vector outVec)
	{
		CharacterAnimationComponent component = entity.GetComponent<CharacterAnimationComponent>();
		if (component != null)
		{
			component.GetCameraPosition(outVec);
		}
		else
		{
			outVec.DeepCopy(entity.GetComponent<BaseActorComponent>().ActorLocationProxy);
		}
	}

	private bool IsBlock(Entity entity)
	{
		UKuroHitResult hitResult = ((UTraceBaseElement)CameraSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		GetLockPosInEntity(entity, BeginLocation);
		GetLockPosInEntity(((EntityComponent)this).Entity, EndLocation);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)BeginLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)EndLocation);
		CameraSphereTrace.Radius = 0.3f;
		IsHit = TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera");
		IsBeginBlock = IsHit;
		return IsBeginBlock;
	}

	public void CorrectPosition()
	{
		Entity val = EntitySystem.Instance.Get(CatcherId);
		if ((val == null || !((ObjectBase)val).Valid) && BeCaught)
		{
			EndBeCaught();
		}
	}

	private void InitTraceElements()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		CameraSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraSphereTrace).bTraceComplex = true;
		if (ActorComp != null)
		{
			CameraSphereTrace.Radius = ActorComp.DefaultRadius;
			((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Add((AActor)(object)ActorComp.Actor);
		}
		((UTraceBaseElement)CameraSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)CameraSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
	}

	private void ClearTraceElements()
	{
		if (CameraSphereTrace != null)
		{
			((UTraceBaseElement)CameraSphereTrace).Dispose();
			CameraSphereTrace = null;
		}
	}

	protected Vector SetAddRadiusLocation(Vector dir, Vector location, float radius)
	{
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		val2.DeepCopy(location);
		val.DeepCopy(dir);
		val.Normalize(9.99999993922529E-09);
		val.Multiply((double)radius, val);
		val2.Addition(val, val2);
		return val2;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void CaughtNotify(Entity? entity, CaughtNotify data, CombatCommon? combatCommon = null)
	{
		string text = MathUtils.Instance.LongToBigInt(data.Info.CaughtInfoId).ToString();
		CombatLog instance = CombatLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("抓取Id", text);
		buffer[1] = ("is end", data.Info.IsEnd);
		instance.Info(CombatLog.EDebugModule.Caught, entity, "收到抓取Notify", buffer);
		CharacterCaughtNewComponent characterCaughtNewComponent = ((entity != null) ? entity.GetComponent<CharacterCaughtNewComponent>() : null);
		if (characterCaughtNewComponent == null)
		{
			return;
		}
		if (data.Info.IsEnd)
		{
			characterCaughtNewComponent.EndBeCaughtHandle();
			return;
		}
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(data.Info.Attacker));
		if (entity2?.Entity != null)
		{
			characterCaughtNewComponent.BeginBeCaughtRemote(text, (Entity)(object)entity2.Entity);
		}
	}

	private void OnCatcherForceRemoveImpl(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if (((int)removeType == 0 || (int)removeType == 3) && BeCaught)
		{
			EndBeCaught();
		}
		if (EventSystem.Instance.HasWithTarget(handle, EEventName.RemoveEntity, OnCatcherForceRemove))
		{
			EventSystem.Instance.RemoveWithTarget(handle, EEventName.RemoveEntity, OnCatcherForceRemove);
		}
	}

	private void DebugDrawBindBulletSocketCoords(CaughtBindingInfo bindInfo)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		BulletEntity bulletEntity = bindInfo.BulletEntity;
		if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
		{
			BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
			Nullable val = bulletInfo.BulletDataMain?.Data.移动设置.骨骼名字;
			_ = bulletInfo.BulletDataMain?.Data.移动设置.骨骼网格体名字;
			_ = bulletInfo.BulletDataMain?.Data.移动设置.子弹跟随类型;
			Nullable val2 = null;
			if (bulletInfo.Attacker != null && val.HasValue)
			{
				val2 = SkillUtils.GetTargetSocketTransform(bulletInfo.Attacker, val.ToString(), (ERelativeTransformSpace)0, "抓取");
			}
			if (val2.HasValue)
			{
				FTransformDouble value = val2.Value;
				FVectorDouble location = value.GetLocation();
				FQuat rotation = value.GetRotation();
				FRotator val3 = rotation.Rotator();
				UKismetSystemLibrary.D_DrawDebugCoordinateSystem((UObject)(object)GlobalData.World, location, val3, 64f, 16f, 4f);
			}
		}
	}

	private void DebugDrawLocationInfo(AActor? baseActor, Nullable location, string info, int size, FLinearColor color)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (location.HasValue)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, location.Value, (float)size, 16, (Nullable)color, 16f, 0f);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, location.Value, info, baseActor, (Nullable)color, 16f);
		}
	}

	private void AddPendingCaught(string caughtId, Entity target)
	{
		if (PendingCaughtList.TryGetValue(caughtId, out (Entity, long, float) value))
		{
			var (val, _, _) = value;
			if (((ObjectBase)(val?)).Id == ((ObjectBase)target).Id)
			{
				PendingCaughtList[caughtId] = (target, (long)Time.Instance.NowSeconds, 0f);
				return;
			}
			if (val != null)
			{
				val.GetComponent<CharacterCaughtNewComponent>()?.RemoveCaughtPlayerInputLimit("替换抓取搁置目标");
			}
		}
		target.GetComponent<CharacterCaughtNewComponent>()?.AddCaughtPlayerInputLimit("抓取目标至搁置");
		PendingCaughtList[caughtId] = (target, (long)Time.Instance.NowSeconds, 0f);
	}

	private void RemovePendingCaught(string caughtId, string reason)
	{
		if (PendingCaughtList.TryGetValue(caughtId, out (Entity, long, float) value))
		{
			PendingCaughtList.Remove(caughtId);
			var (val, _, _) = value;
			if (val != null)
			{
				val.GetComponent<CharacterCaughtNewComponent>()?.RemoveCaughtPlayerInputLimit(reason);
			}
		}
	}

	private void ClearPendingCaughtList(string reason)
	{
		foreach (string item in new List<string>(PendingCaughtList.Keys))
		{
			RemovePendingCaught(item, reason);
		}
	}

	private void AddPendingRemoteCaught(string caughtId, Entity target)
	{
		if (PendingRemoteCaughtList.TryGetValue(caughtId, out (Entity, long, float) value))
		{
			var (val, _, _) = value;
			if (((ObjectBase)(val?)).Id == ((ObjectBase)target).Id)
			{
				PendingRemoteCaughtList[caughtId] = (target, (long)Time.Instance.NowSeconds, 0f);
				return;
			}
			if (val != null)
			{
				val.GetComponent<CharacterCaughtNewComponent>()?.RemoveCaughtPlayerInputLimit("替换远端抓取搁置目标");
			}
		}
		target.GetComponent<CharacterCaughtNewComponent>()?.AddCaughtPlayerInputLimit("远端被抓取至搁置");
		PendingRemoteCaughtList[caughtId] = (target, (long)Time.Instance.NowSeconds, 0f);
	}

	private void RemovePendingRemoteCaught(string caughtId, string reason)
	{
		if (PendingRemoteCaughtList.TryGetValue(caughtId, out (Entity, long, float) value))
		{
			PendingRemoteCaughtList.Remove(caughtId);
			var (val, _, _) = value;
			if (val != null)
			{
				val.GetComponent<CharacterCaughtNewComponent>()?.RemoveCaughtPlayerInputLimit(reason);
			}
		}
	}

	private void ClearPendingRemoteCaughtList(string reason)
	{
		foreach (string item in new List<string>(PendingRemoteCaughtList.Keys))
		{
			RemovePendingRemoteCaught(item, reason);
		}
	}

	private void AddCaughtPlayerInputLimit(string reason)
	{
		CaughtPlayerInputLimitCount++;
		if (CaughtPlayerInputLimitCount <= 1)
		{
			UpdatePlayerInputLimitTags(1);
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("count", CaughtPlayerInputLimitCount);
			instance.Info(CombatLog.EDebugModule.Caught, entity, "抓取添加输入限制Tag", buffer);
		}
	}

	private void RemoveCaughtPlayerInputLimit(string reason)
	{
		if (CaughtPlayerInputLimitCount <= 0)
		{
			CaughtPlayerInputLimitCount = 0;
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "抓取输入限制Tag重复释放", ("reason", (object)reason));
			return;
		}
		CaughtPlayerInputLimitCount--;
		if (CaughtPlayerInputLimitCount <= 0)
		{
			UpdatePlayerInputLimitTags(-1);
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("count", CaughtPlayerInputLimitCount);
			instance.Info(CombatLog.EDebugModule.Caught, entity, "抓取移除输入限制Tag", buffer);
		}
	}

	private void ClearCaughtPlayerInputLimit(string reason)
	{
		if (CaughtPlayerInputLimitCount <= 0)
		{
			CaughtPlayerInputLimitCount = 0;
			return;
		}
		CaughtPlayerInputLimitCount = 0;
		UpdatePlayerInputLimitTags(-1);
		CombatLog.Instance.Info(CombatLog.EDebugModule.Caught, ((EntityComponent)this).Entity, "抓取清理输入限制Tag", ("reason", (object)reason));
	}

	private void UpdatePlayerInputLimitTags(int deltaCount)
	{
		BaseTagComponent baseTagComponent = TagComponent ?? ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (baseTagComponent == null)
		{
			return;
		}
		foreach (int playerInputLimitTag in PlayerInputLimitTagList)
		{
			baseTagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, playerInputLimitTag, deltaCount);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCaughtNewComponent characterCaughtNewComponent = (CharacterCaughtNewComponent)(object)componentTemplate;
		if (characterCaughtNewComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (characterCaughtNewComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterCaughtNewComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (characterCaughtNewComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterCaughtNewComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterCaughtNewComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)characterCaughtNewComponent.CreatureProperty == (UnrealScriptStructProxy)null)
		{
			CreatureProperty = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureProperty), "CreatureProperty"))
		{
			return false;
		}
		if (characterCaughtNewComponent.DieTagListenTask == null)
		{
			DieTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DieTagListenTask), "DieTagListenTask"))
		{
			return false;
		}
		if (characterCaughtNewComponent.CaughtBindingInfo == null)
		{
			CaughtBindingInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CaughtBindingInfo), "CaughtBindingInfo"))
		{
			return false;
		}
		if (characterCaughtNewComponent.CaughtMontage == null)
		{
			CaughtMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CaughtMontage), "CaughtMontage"))
		{
			return false;
		}
		CaughtLevel = characterCaughtNewComponent.CaughtLevel;
		CatcherId = characterCaughtNewComponent.CatcherId;
		if (characterCaughtNewComponent.MovePosition != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovePosition), "MovePosition"))
		{
			return false;
		}
		if (characterCaughtNewComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (characterCaughtNewComponent.CaughtTriggerInfos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CaughtTriggerInfos), "CaughtTriggerInfos"))
		{
			return false;
		}
		if (characterCaughtNewComponent.CaughtBindingInfos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CaughtBindingInfos), "CaughtBindingInfos"))
		{
			return false;
		}
		if (characterCaughtNewComponent.DtCaughtInfo == null)
		{
			DtCaughtInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DtCaughtInfo), "DtCaughtInfo"))
		{
			return false;
		}
		CustomTimeDilationSeconds = characterCaughtNewComponent.CustomTimeDilationSeconds;
		if (characterCaughtNewComponent.CollisionResponseToChannel != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionResponseToChannel), "CollisionResponseToChannel"))
		{
			return false;
		}
		if (characterCaughtNewComponent.DieTagListenTaskCallback == null)
		{
			DieTagListenTaskCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DieTagListenTaskCallback), "DieTagListenTaskCallback"))
		{
			return false;
		}
		InCaught = characterCaughtNewComponent.InCaught;
		BeCaught = characterCaughtNewComponent.BeCaught;
		DisableCorrectPosition = characterCaughtNewComponent.DisableCorrectPosition;
		RemoteBeCaught = characterCaughtNewComponent.RemoteBeCaught;
		if (characterCaughtNewComponent.PendingCaughtList == null)
		{
			PendingCaughtList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingCaughtList), "PendingCaughtList"))
		{
			return false;
		}
		if (characterCaughtNewComponent.PendingRemoteCaughtList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingRemoteCaughtList), "PendingRemoteCaughtList"))
		{
			return false;
		}
		CaughtPlayerInputLimitCount = characterCaughtNewComponent.CaughtPlayerInputLimitCount;
		SkillId = characterCaughtNewComponent.SkillId;
		CaughtTriggerAnsMessageId = characterCaughtNewComponent.CaughtTriggerAnsMessageId;
		CaughtBindingAnsMessageId = characterCaughtNewComponent.CaughtBindingAnsMessageId;
		if (characterCaughtNewComponent.CameraSphereTrace == null)
		{
			CameraSphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSphereTrace), "CameraSphereTrace"))
		{
			return false;
		}
		if (characterCaughtNewComponent.BeginLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BeginLocation), "BeginLocation"))
		{
			return false;
		}
		if (characterCaughtNewComponent.EndLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndLocation), "EndLocation"))
		{
			return false;
		}
		IsHit = characterCaughtNewComponent.IsHit;
		IsBeginBlock = characterCaughtNewComponent.IsBeginBlock;
		if (characterCaughtNewComponent.HitDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitDirection), "HitDirection"))
		{
			return false;
		}
		if (characterCaughtNewComponent.CurrentPosition == null)
		{
			CurrentPosition = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentPosition), "CurrentPosition"))
		{
			return false;
		}
		if (characterCaughtNewComponent.OnCatcherForceRemove == null)
		{
			OnCatcherForceRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnCatcherForceRemove), "OnCatcherForceRemove"))
		{
			return false;
		}
		return true;
	}
}
