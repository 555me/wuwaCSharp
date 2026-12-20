using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using Google.Protobuf;
using UnrealEngine;

public class RoleQteComponent : EntityComponent
{
	private const string PROFILE_KEY = "RoleQteComponent_SetQtePosition";

	private const float DEFAULT_ADD_HEIGHT = -1000f;

	private const float SUB_SIZE = 5f;

	private const int QTE_LOCKON_CONFIG_ID = 4;

	private readonly int normalQteTag = GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.普通QTE"];

	public const float MAX_MULTI_QTE_DISTANCE = 5000f;

	private CharacterActorComponent? ActorComponent;

	private CharacterAbilityComponent? AbilityComponent;

	private BaseTagComponent? TagComponent;

	private CharacterBuffComponent? BuffComponent;

	private RoleTeamComponent? TeamComponent;

	private CharacterSkillComponent? SkillComponent;

	private RoleElementComponent? ElementComponent;

	private UTraceSphereElement? SphereElement;

	private UTraceLineElement? LineElement;

	private readonly Vector TempVector = Vector.Create();

	private readonly HashSet<int> ConsumedQteEntitySet = new HashSet<int>();

	public bool IsInQte;

	private readonly List<ITagTask> QteTagListeners = new List<ITagTask>();

	private readonly Dictionary<int, string> QteTagMap = new Dictionary<int, string>();

	private string QteTagRowName = "";

	public TsBaseCharacter? GoBattleActor;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		AbilityComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAbilityComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		BuffComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		TeamComponent = ((EntityComponent)this).Entity.CheckGetComponent<RoleTeamComponent>();
		SkillComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterSkillComponent>();
		ElementComponent = ((EntityComponent)this).Entity.CheckGetComponent<RoleElementComponent>();
		QteTagListeners.Add(TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE"], OnActiveQteTagChange));
		QteTagListeners.Add(TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.QTE"], OnQteSkillTagChange));
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Add<int>(EEventName.CharQteConsume, QteConsume);
		InitTriggerTags();
		return true;
	}

	protected override bool OnEnd()
	{
		foreach (ITagTask qteTagListener in QteTagListeners)
		{
			qteTagListener.EndTask();
		}
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Remove(EEventName.CharQteConsume, (Delegate)new Action<int>(QteConsume));
		return true;
	}

	private void InitTriggerTags()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		TagComponent.AddTag(normalQteTag);
		Dictionary<int, string>.ValueCollection values = WorldConfig.Instance.GetQteTagDataMap().Values;
		UDataTable qteTagDataTable = WorldConfig.Instance.GetQteTagDataTable();
		foreach (string item in values)
		{
			int num = GameplayTagExtensions.TagId(DataTableUtil.GetDataTableRow<SQteTag>(qteTagDataTable, item).QteTag);
			QteTagListeners.Add(TagComponent.ListenForTagAddOrRemove(num, OnQteTagTriggerChange));
			if (TagComponent.HasTag(num))
			{
				QteTagMap[num] = item;
			}
		}
		RefreshQteTagRowName();
	}

	private void OnActiveQteTagChange(int tagId, bool bTagExists)
	{
		EventSystem.Instance.Emit(bTagExists ? EEventName.CharQteActive : EEventName.CharQteConsume, ((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	private void QteConsume(int charId)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Id != charId)
		{
			ConsumedQteEntitySet.Remove(charId);
		}
	}

	private void OnEnterOnlineWorld()
	{
		ConsumedQteEntitySet.Clear();
	}

	private void OnQteSkillTagChange(int tagId, bool bTagExists)
	{
		if (!bTagExists)
		{
			IsInQte = false;
			BuffComponent.RemoveBuffByTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.QTE无敌"], "QTE结束移除");
			SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(((ObjectBase)((EntityComponent)this).Entity).Id, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			if (teamItem != null && teamItem.IsMyRole() && !teamItem.IsControl() && !teamItem.IsAiControl())
			{
				TeamComponent.DisableRoleWithEffect();
			}
		}
		else
		{
			IsInQte = true;
		}
		EventSystem.Instance.Emit(EEventName.CharInQteChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, IsInQte);
	}

	public bool IsQteReady(EntityHandle goDownPlayerHandle)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (IsInQte)
		{
			return false;
		}
		if (!FormationDataController.Instance.GlobalIsInFight)
		{
			return false;
		}
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return false;
		}
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止QTE"]))
		{
			return false;
		}
		SQteTag qteTagData = GetQteTagData();
		if ((UnrealScriptStructProxy)(object)qteTagData == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		if (TagComponent.HasTag(GameplayTagExtensions.TagId(qteTagData.NoTag)))
		{
			return false;
		}
		BaseTagComponent component = ((Entity)goDownPlayerHandle.Entity).GetComponent<BaseTagComponent>();
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return false;
		}
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"]) && ConsumedQteEntitySet.Contains(goDownPlayerHandle.Id))
		{
			return false;
		}
		CharacterActorComponent component2 = ((Entity)goDownPlayerHandle.Entity).GetComponent<CharacterActorComponent>();
		if (FormationDataController.Instance.IsBattleMulti())
		{
			if (component2.IsAutonomousProxy)
			{
				return false;
			}
			CreatureDataComponent component3 = ((Entity)goDownPlayerHandle.Entity).GetComponent<CreatureDataComponent>();
			if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsMecha() || component3.IsMecha())
			{
				return false;
			}
			List<SceneTeamItem> teamItemsInRange = SceneTeamModel.Instance.GetTeamItemsInRange(ActorComponent.ActorLocationProxy, 5000f);
			bool flag = false;
			foreach (SceneTeamItem item in teamItemsInRange)
			{
				if (item.EntityHandle == goDownPlayerHandle)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public void UseExitSkill(EntityHandle goBattlePlayerHandle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SQteTag qteTagData = ((Entity)goBattlePlayerHandle.Entity).GetComponent<RoleQteComponent>().GetQteTagData();
		if (!((UnrealScriptStructProxy)(object)qteTagData == (UnrealScriptStructProxy)null) && !(qteTagData.ExitSkillTrigger.TagName == FName.NAME_None))
		{
			GoBattleActor = ((Entity)goBattlePlayerHandle.Entity).GetComponent<CharacterActorComponent>().Actor;
			FGameplayEventData val = new FGameplayEventData();
			val.Instigator = (AActor)(object)ActorComponent.Actor;
			val.Target = (AActor)(object)GoBattleActor;
			AbilityComponent.SendGameplayEventToActor(qteTagData.ExitSkillTrigger, val);
			GoBattleActor = null;
		}
	}

	public ERoleQteType GetRoleQteType(EntityHandle goDownPlayerHandle)
	{
		if (((Entity)goDownPlayerHandle.Entity).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"]) && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.角色标识.同奏体系.同奏体系角色"]))
		{
			return ERoleQteType.TongZou;
		}
		return ERoleQteType.Normal;
	}

	public bool ExecuteQte(EntityHandle goDownPlayerHandle)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		SQteTag qteTagData = GetQteTagData();
		if ((UnrealScriptStructProxy)(object)qteTagData == (UnrealScriptStructProxy)null || qteTagData.QteTrigger.TagName == FName.NAME_None)
		{
			return false;
		}
		long value = ExecuteQte2Server(goDownPlayerHandle);
		ERoleQteType roleQteType = GetRoleQteType(goDownPlayerHandle);
		SelectTarget(goDownPlayerHandle);
		TeamComponent.InterruptDisableWithEffect();
		TeamComponent.SetTeamTag(ETeamState.OnStage);
		((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)1, true);
		AbilityComponent.SendGameplayEventToActor(qteTagData.QteTrigger);
		for (int i = 0; i < qteTagData.QteBuffs.Num(); i++)
		{
			BuffComponent.AddBuff(qteTagData.QteBuffs.Get(i), new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				PreMessageId = value,
				Reason = "ExecuteQte"
			});
		}
		RoleElementComponent component = ((Entity)goDownPlayerHandle.Entity).GetComponent<RoleElementComponent>();
		BaseTagComponent component2 = ((Entity)goDownPlayerHandle.Entity).GetComponent<BaseTagComponent>();
		component.TriggerEvents(((EntityComponent)this).Entity);
		if (!component2.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"]))
		{
			for (int j = 0; j < qteTagData.ConsumeBuffs.Num(); j++)
			{
				component.ClearElementEnergy(((EntityComponent)this).Entity, qteTagData.ConsumeBuffs.Get(j));
			}
		}
		EventSystem.Instance.Emit(EEventName.CharExecuteQte, ((ObjectBase)((EntityComponent)this).Entity).Id, goDownPlayerHandle.Id, (int)roleQteType);
		return true;
	}

	public ERoleQteType GetMultiRoleQteType()
	{
		return ERoleQteType.Normal;
	}

	public bool ExecuteMultiQte(EntityHandle goDownPlayerHandle)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SQteTag qteTagData = GetQteTagData();
		if ((UnrealScriptStructProxy)(object)qteTagData == (UnrealScriptStructProxy)null || qteTagData.QteTrigger.TagName == FName.NAME_None)
		{
			return false;
		}
		long value = ExecuteQte2Server(goDownPlayerHandle);
		ERoleQteType multiRoleQteType = GetMultiRoleQteType();
		AbilityComponent.SendGameplayEventToActor(qteTagData.QteTrigger);
		for (int i = 0; i < qteTagData.QteBuffs.Num(); i++)
		{
			BuffComponent.AddBuff(qteTagData.QteBuffs.Get(i), new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				PreMessageId = value,
				Reason = "ExecuteQte"
			});
		}
		RoleElementComponent component = ((Entity)goDownPlayerHandle.Entity).GetComponent<RoleElementComponent>();
		BaseTagComponent component2 = ((Entity)goDownPlayerHandle.Entity).GetComponent<BaseTagComponent>();
		component.TriggerEvents(((EntityComponent)this).Entity);
		if (!component2.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"]))
		{
			if (SceneTeamModel.Instance.GetTeamPlayerSize() > 2)
			{
				component.ClearElementEnergy(((EntityComponent)this).Entity, 3026L);
			}
			else
			{
				for (int j = 0; j < qteTagData.ConsumeBuffs.Num(); j++)
				{
					component.ClearElementEnergy(((EntityComponent)this).Entity, qteTagData.ConsumeBuffs.Get(j));
				}
			}
			ConsumedQteEntitySet.Add(goDownPlayerHandle.Id);
		}
		EventSystem.Instance.Emit(EEventName.CharExecuteMultiQte, ((ObjectBase)((EntityComponent)this).Entity).Id, goDownPlayerHandle.Id, (int)multiRoleQteType);
		return true;
	}

	private void CreateSphereElement()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (SphereElement == null)
		{
			SphereElement = new UTraceSphereElement();
			((UTraceBaseElement)SphereElement).WorldContextObject = (UObject)(object)GlobalData.World;
			SphereElement.Radius = ActorComponent.ScaledRadius;
			((UTraceBaseElement)SphereElement).bIsSingle = true;
			((UTraceBaseElement)SphereElement).bIgnoreSelf = true;
			((UTraceBaseElement)SphereElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		}
	}

	private void CreateLineElement()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (LineElement == null)
		{
			LineElement = new UTraceLineElement();
			((UTraceBaseElement)LineElement).WorldContextObject = (UObject)(object)GlobalData.World;
			((UTraceBaseElement)LineElement).bIsSingle = true;
			((UTraceBaseElement)LineElement).bIgnoreSelf = true;
			((UTraceBaseElement)LineElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
			((UTraceBaseElement)LineElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		}
	}

	private void InitTrack(UTraceBaseElement traceElement, BaseActorComponent selectTarget, CharacterActorComponent currentRole)
	{
		UKuroHitResult hitResult = traceElement.HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		traceElement.ActorsToIgnore.Empty(true);
		traceElement.ActorsToIgnore.Add(selectTarget.Owner);
		traceElement.ActorsToIgnore.Add((AActor)(object)currentRole.Actor);
		TArray<AActor> val = ((EntityComponent)currentRole).Entity.GetComponent<CharacterFollowComponent>()?.GetAttributeSharerActors();
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				traceElement.ActorsToIgnore.Add(val.Get(i));
			}
		}
	}

	public void SetQtePosition(IOffsetParam offsetParam)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)23, "GetQtePosition error, currentRole not found", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseActorComponent baseActorComponent = characterActorComponent;
		Vector val = Vector.Create();
		val.DeepCopy(baseActorComponent.ActorLocationProxy);
		if (offsetParam.ReferenceTarget)
		{
			EntityHandle skillTarget = SkillComponent.SkillTarget;
			if (skillTarget != null && skillTarget.Valid)
			{
				baseActorComponent = ((Entity)skillTarget.Entity).GetComponent<BaseActorComponent>();
				FTransformDouble targetTransform = SkillComponent.GetTargetTransform();
				FVectorDouble location = targetTransform.GetLocation();
				val.DeepCopy(ref location);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("targetName", baseActorComponent.Owner);
		buffer[1] = ("currentLocation", ActorComponent.ActorLocationProxy);
		buffer[2] = ("targetLocation", val);
		instance.Info((ELogModule)29, (ELogAuthor)49, "Qte设置位置开始", (ReadOnlySpan<(string, object)>)buffer);
		CreateSphereElement();
		InitTrack((UTraceBaseElement)(object)SphereElement, baseActorComponent, characterActorComponent);
		CreateLineElement();
		InitTrack((UTraceBaseElement)(object)LineElement, baseActorComponent, characterActorComponent);
		float radius = 0f;
		float halfHeight = 0f;
		if (baseActorComponent is CharacterActorComponent characterActorComponent2)
		{
			radius = characterActorComponent2.ScaledRadius;
			halfHeight = characterActorComponent2.HalfHeight;
		}
		else if (baseActorComponent is SceneItemActorComponent sceneItemActorComponent)
		{
			halfHeight = (radius = sceneItemActorComponent.GetRadius());
		}
		ITargetParam targetParam = new ITargetParam
		{
			Location = val,
			Radius = radius,
			HalfHeight = halfHeight
		};
		Vector val2;
		string context;
		if (offsetParam.QteType == EQteType.InAir)
		{
			val2 = GetQteLocationAir(characterActorComponent, offsetParam, targetParam);
			context = "Qte.设置空中位置";
		}
		else
		{
			val2 = GetQteLocationLand(characterActorComponent, offsetParam, targetParam);
			context = "Qte.设置地面位置";
		}
		CharacterActorComponent actorComponent = ActorComponent;
		Vector actorLocationProxy = actorComponent.ActorLocationProxy;
		UTraceLineElement lineElement = LineElement;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineElement, (IVector)(object)characterActorComponent.ActorLocationProxy);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineElement, (IVector)(object)val2);
		bool flag = TraceElementCommon.Instance.LineTrace(lineElement, "RoleQteComponent_SetQtePosition");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineElement).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val2);
			Vector tempVector = TempVector;
			val2.Subtraction(actorLocationProxy, tempVector);
			tempVector.Normalize(9.99999993922529E-09);
			tempVector.Multiply((double)actorComponent.ScaledRadius, tempVector);
			val2.Subtraction(tempVector, val2);
		}
		float scaledHalfHeight = actorComponent.ScaledHalfHeight;
		Vector val3 = Vector.Create((IVector)(object)val2);
		Vector val4 = Vector.Create((IVector)(object)val2);
		GravityUtils.Instance.AddZnInGravityForActor(actorComponent, val3, scaledHalfHeight);
		GravityUtils.Instance.AddZnInGravityForActor(actorComponent, val4, 0f - scaledHalfHeight);
		SphereElement.Radius = actorComponent.ScaledRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val3);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val4);
		bool flag2 = TraceElementCommon.Instance.SphereTrace(SphereElement, "RoleQteComponent_SetQtePosition");
		UKuroHitResult hitResult2 = ((UTraceBaseElement)SphereElement).HitResult;
		if (flag2 && hitResult2.bBlockingHit)
		{
			Vector commonHitLocation = TraceElementModel.Instance.CommonHitLocation;
			TraceElementCommon.Instance.GetHitLocation(hitResult2, 0, (IVector)(object)commonHitLocation);
			GravityUtils.Instance.AddZnInGravityForActor(actorComponent, commonHitLocation, scaledHalfHeight);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)49, "Qte设置位置，地面检测修正位置", new ReadOnlySpan<(string, object)>(("fixedLocation", (object)commonHitLocation)));
			actorComponent.SetActorLocation(commonHitLocation.ToUeVector(false), "Qte.修正位置", sweep: false);
		}
		else
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)49, "Qte设置位置", new ReadOnlySpan<(string, object)>(("location", (object)val2)));
			actorComponent.SetActorLocation(val2.ToUeVector(false), context, sweep: false);
		}
	}

	private Vector GetQteLocationAir(CharacterActorComponent currentRole, IOffsetParam offsetParam, ITargetParam targetParam)
	{
		float num = offsetParam.Length;
		Vector val = Vector.Create();
		currentRole.ActorLocationProxy.Subtraction(targetParam.Location, val);
		if (val.IsNearlyZero(9.999999747378752E-05))
		{
			val.DeepCopy(currentRole.ActorForwardProxy);
		}
		else
		{
			num += targetParam.Radius;
		}
		GravityUtils.Instance.SetZnInGravityForActor(currentRole, val, 0.0);
		val.RotateAngleAxis((double)offsetParam.Rotate, currentRole.MoveComp.GravityUp, val);
		val.Normalize(9.99999993922529E-09);
		val.Multiply((double)num, val);
		Vector val2 = Vector.Create();
		val2.DeepCopy(targetParam.Location);
		val2.Addition(val, val2);
		GravityUtils.Instance.AddZnInGravityForActor(currentRole, val2, offsetParam.Height);
		Vector actorLocationProxy = currentRole.ActorLocationProxy;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)actorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(currentRole, val2, targetParam.HalfHeight / 2f);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val2);
		bool flag = TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)currentRole.Actor).CapsuleComponent, (UTraceBaseElement)(object)SphereElement, "RoleQteComponent_SetQtePosition", "RoleQteComponent_SetQtePosition");
		UKuroHitResult hitResult = ((UTraceBaseElement)SphereElement).HitResult;
		GravityUtils.Instance.AddZnInGravityForActor(currentRole, val2, (0f - targetParam.HalfHeight) / 2f);
		if (flag && hitResult.bBlockingHit)
		{
			Vector val3 = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)SphereElement).HitResult, 0, (IVector)(object)val3);
			Vector tempVector = TempVector;
			currentRole.ActorLocationProxy.Subtraction(val3, tempVector);
			GravityUtils.Instance.SetZnInGravityForActor(currentRole, tempVector, 0.0);
			tempVector.Normalize(9.99999993922529E-09);
			float num2 = targetParam.Radius + currentRole.GetRadius();
			tempVector.Multiply((double)num2, tempVector);
			val2.DeepCopy(val3);
			val2.Addition(tempVector, val2);
			GravityUtils.Instance.AddZnInGravityForActor(currentRole, val2, offsetParam.Height);
		}
		return val2;
	}

	private Vector GetQteLocationLand(CharacterActorComponent currentRole, IOffsetParam offsetParam, ITargetParam targetParam)
	{
		Vector val = Vector.Create();
		val.DeepCopy(targetParam.Location);
		float num = targetParam.HalfHeight - 5f;
		GravityUtils.Instance.AddZnInGravityForActor(currentRole, val, num);
		Vector val2 = Vector.Create();
		currentRole.ActorLocationProxy.Subtraction(targetParam.Location, val2);
		if (val2.IsNearlyZero(9.999999747378752E-05))
		{
			val2.DeepCopy(currentRole.ActorForwardProxy);
		}
		GravityUtils.Instance.SetZnInGravityForActor(currentRole, val2, 0.0);
		val2.RotateAngleAxis((double)offsetParam.Rotate, currentRole.MoveComp.GravityUp, val2);
		val2.Normalize(9.99999993922529E-09);
		float addHeight = num + offsetParam.Height - -1000f;
		float walkableFloorAngle = ((ACharacter)currentRole.Actor).CharacterMovement.K2_GetWalkableFloorAngle();
		float length = offsetParam.Length + targetParam.Radius;
		Vector val3 = GetValidLocation(val, val2, length, addHeight, walkableFloorAngle);
		if (val3 == null)
		{
			val2.Normalize(9.99999993922529E-09);
			val2.Multiply(-1.0, val2);
			val3 = GetValidLocation(val, val2, length, addHeight, walkableFloorAngle);
			if (val3 == null)
			{
				val3 = Vector.Create((IVector)(object)currentRole.ActorLocationProxy);
			}
		}
		GravityUtils.Instance.AddZnInGravityForActor(currentRole, val3, offsetParam.Height);
		return val3;
	}

	private Vector? GetValidLocation(Vector startLocation, Vector direction, float length, float addHeight, float walkableFloorAngle)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		UCapsuleComponent capsuleComponent = ((ACharacter)ActorComponent.Actor).CapsuleComponent;
		direction.Multiply((double)length, direction);
		Vector val = Vector.Create();
		val.DeepCopy(startLocation);
		Vector val2 = Vector.Create();
		val2.DeepCopy(val);
		val2.Addition(direction, val2);
		UKuroHitResult hitResult = ((UTraceBaseElement)SphereElement).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val2);
		bool flag = TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsuleComponent, (UTraceBaseElement)(object)SphereElement, "RoleQteComponent_SetQtePosition", "RoleQteComponent_SetQtePosition");
		UKuroHitResult hitResult2 = ((UTraceBaseElement)SphereElement).HitResult;
		Vector val3 = Vector.Create();
		Vector val4 = Vector.Create();
		val.DeepCopy(val2);
		if (flag && hitResult2.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult2, 0, (IVector)(object)val3);
			TraceElementCommon.Instance.GetImpactNormal(hitResult2, 0, (IVector)(object)val4);
			if (MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(val4), Vector.op_Implicit(ActorComponent.MoveComp.GravityUp)) > (double)walkableFloorAngle)
			{
				return null;
			}
			val.DeepCopy(val3);
		}
		double num = (double)length / Math.Tan(walkableFloorAngle * ((float)Math.PI / 180f)) + (double)addHeight;
		val2.DeepCopy(val);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComponent, val2, 0.0 - num);
		UKuroHitResult hitResult3 = ((UTraceBaseElement)SphereElement).HitResult;
		if (hitResult3 != null)
		{
			hitResult3.Clear();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereElement, (IVector)(object)val2);
		bool flag2 = TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsuleComponent, (UTraceBaseElement)(object)SphereElement, "RoleQteComponent_SetQtePosition", "RoleQteComponent_SetQtePosition");
		hitResult2 = ((UTraceBaseElement)SphereElement).HitResult;
		val3.Reset();
		val4.Reset();
		if (flag2 && hitResult2.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult2, 0, (IVector)(object)val3);
			TraceElementCommon.Instance.GetImpactNormal(hitResult2, 0, (IVector)(object)val4);
			if (MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(val4), Vector.op_Implicit(ActorComponent.MoveComp.GravityUp)) > (double)walkableFloorAngle)
			{
				return null;
			}
			return val3;
		}
		return null;
	}

	private void SelectTarget(EntityHandle goDownPlayerHandle)
	{
		WorldEntity entity = goDownPlayerHandle.Entity;
		bool flag = ((Entity)entity).GetComponent<CharacterManipulateComponent>()?.IsManipulating() ?? false;
		CharacterSkillComponent component = ((Entity)entity).GetComponent<CharacterSkillComponent>();
		EntityHandle skillTarget = component.SkillTarget;
		if (!flag && skillTarget != null && skillTarget.Valid)
		{
			WorldEntity? entity2 = skillTarget.Entity;
			if (entity2 != null && ((Entity)entity2).Active)
			{
				BaseTagComponent component2 = ((Entity)skillTarget.Entity).GetComponent<BaseTagComponent>();
				if (component2 == null || !component2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
				{
					SkillComponent.SkillTarget = skillTarget;
					SkillComponent.SkillTargetSocket = component.SkillTargetSocket;
					return;
				}
			}
		}
		CharacterLockOnComponent component3 = ((Entity)entity).GetComponent<CharacterLockOnComponent>();
		component3.DetectSoftLockTarget(new SkillTargetImpl
		{
			LockOnConfigId = 4
		});
		SkillComponent.SkillTarget = component3.GetCurrentTarget();
		SkillComponent.SkillTargetSocket = component3.GetCurrentTargetSocketName();
	}

	private void OnQteTagTriggerChange(int tagId, bool bTagExists)
	{
		if (bTagExists)
		{
			QteTagMap[tagId] = WorldConfig.Instance.GetQteTagDataMap()[tagId];
			RefreshQteTagRowName();
			return;
		}
		string valueOrDefault = QteTagMap.GetValueOrDefault(tagId);
		QteTagMap.Remove(tagId);
		if (QteTagRowName == valueOrDefault)
		{
			RefreshQteTagRowName();
		}
	}

	private void RefreshQteTagRowName()
	{
		UDataTable qteTagDataTable = WorldConfig.Instance.GetQteTagDataTable();
		int num = 0;
		foreach (string value in QteTagMap.Values)
		{
			SQteTag dataTableRow = DataTableUtil.GetDataTableRow<SQteTag>(qteTagDataTable, value);
			if (dataTableRow.Priority >= num)
			{
				QteTagRowName = value;
				ElementComponent.TriggerEnergy = dataTableRow.Energy;
				num = dataTableRow.Priority;
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharQteTagRowNameChanged);
	}

	public SQteTag? GetQteTagData()
	{
		if (!string.IsNullOrEmpty(QteTagRowName))
		{
			return DataTableUtil.GetDataTableRow<SQteTag>(WorldConfig.Instance.GetQteTagDataTable(), QteTagRowName);
		}
		return null;
	}

	private long ExecuteQte2Server(EntityHandle goDownPlayerHandle)
	{
		ExecuteQtePush val = ExecuteQtePush.Create();
		val.DownEntityId = CreatureModel.Instance.GetCreatureDataId(((ObjectBase)goDownPlayerHandle.Entity).Id);
		val.UpEntityId = CreatureModel.Instance.GetCreatureDataId(((ObjectBase)((EntityComponent)this).Entity).Id);
		val.QteId = UGASBPLibrary.FnvHash(QteTagRowName);
		long num = CombatMessageModel.Instance.GenMessageId();
		CombatNet.Instance.Send((EPushMessageId)23122, ((EntityComponent)this).Entity, (IMessage)(object)val, null, num);
		return num;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ExecuteQteNotify(Entity? entity, ExecuteQteNotify data, CombatCommon? combatCommon = null)
	{
		int entityId = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.UpEntityId));
		int entityId2 = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.DownEntityId));
		EventSystem.Instance.Emit(EEventName.CharExecuteMultiQte, entityId, entityId2, 0);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleQteComponent roleQteComponent = (RoleQteComponent)(object)componentTemplate;
		if (roleQteComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (roleQteComponent.AbilityComponent == null)
		{
			AbilityComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityComponent), "AbilityComponent"))
		{
			return false;
		}
		if (roleQteComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleQteComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (roleQteComponent.TeamComponent == null)
		{
			TeamComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TeamComponent), "TeamComponent"))
		{
			return false;
		}
		if (roleQteComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (roleQteComponent.ElementComponent == null)
		{
			ElementComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ElementComponent), "ElementComponent"))
		{
			return false;
		}
		if (roleQteComponent.SphereElement == null)
		{
			SphereElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SphereElement), "SphereElement"))
		{
			return false;
		}
		if (roleQteComponent.LineElement == null)
		{
			LineElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LineElement), "LineElement"))
		{
			return false;
		}
		if (roleQteComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (roleQteComponent.ConsumedQteEntitySet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ConsumedQteEntitySet), "ConsumedQteEntitySet"))
		{
			return false;
		}
		IsInQte = roleQteComponent.IsInQte;
		if (roleQteComponent.QteTagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QteTagListeners), "QteTagListeners"))
		{
			return false;
		}
		if (roleQteComponent.QteTagMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QteTagMap), "QteTagMap"))
		{
			return false;
		}
		QteTagRowName = roleQteComponent.QteTagRowName;
		if (roleQteComponent.GoBattleActor == null)
		{
			GoBattleActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GoBattleActor), "GoBattleActor"))
		{
			return false;
		}
		return true;
	}
}
