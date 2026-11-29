using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

public class SkillUtils : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector;

	private static UTraceLineElement? _lineTrace;

	static SkillUtils()
	{
		TmpVector = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static ESkillGenre[] GetSkillGenres(SSkillInfo? info)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)info == (UnrealScriptStructProxy)null)
		{
			return Array.Empty<ESkillGenre>();
		}
		TArray<TEnumAsByte<ESkillGenre>> skillGenreGroup = info.SkillGenreGroup;
		if (skillGenreGroup == null || skillGenreGroup.Num() <= 0)
		{
			return new ESkillGenre[1] { TEnumAsByte<ESkillGenre>.op_Implicit(info.SkillGenre) };
		}
		ESkillGenre[] array = new ESkillGenre[skillGenreGroup.Num()];
		for (int i = 0; i < skillGenreGroup.Num(); i++)
		{
			array[i] = TEnumAsByte<ESkillGenre>.op_Implicit(skillGenreGroup.Get(i));
		}
		return array;
	}

	public static bool HasSkillGenre(SSkillInfo info, ESkillGenre genre)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TArray<TEnumAsByte<ESkillGenre>> skillGenreGroup = info.SkillGenreGroup;
		if (skillGenreGroup != null && skillGenreGroup.Num() > 0)
		{
			return skillGenreGroup.Contains(TEnumAsByte<ESkillGenre>.op_Implicit(genre));
		}
		return TEnumAsByte<ESkillGenre>.op_Implicit(info.SkillGenre) == genre;
	}

	public static void GetSkillRotateDirect(EntityHandle? entityHandle, SkillRotateTarget? skillRotateTarget, AnimNotifyStateSkillRotateStyle? skillRotateStyle, Vector outVector)
	{
		outVector.Reset();
		if (entityHandle == null || !entityHandle.Valid || skillRotateTarget == null)
		{
			return;
		}
		BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		BaseSkillComponent component2 = ((Entity)entityHandle.Entity).GetComponent<BaseSkillComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return;
		}
		Vector actorLocationProxy = component.ActorLocationProxy;
		switch (skillRotateTarget.Type)
		{
		case ESkillRotateType.None:
			if (component2.SkillTarget != null && component2.SkillTarget.Valid)
			{
				BaseActorComponent target = ((Entity)component2.SkillTarget.Entity).CheckGetComponent<BaseActorComponent>();
				Vector currentSkillRotateTargetDirect = component2.GetCurrentSkillRotateTargetDirect(target, actorLocationProxy);
				outVector.DeepCopy(currentSkillRotateTargetDirect);
			}
			break;
		case ESkillRotateType.Location:
		{
			Vector targetVector2 = skillRotateTarget.TargetVector;
			if (targetVector2 != null)
			{
				TmpVector.DeepCopy(targetVector2);
				TmpVector.SubtractionEqual(actorLocationProxy);
				outVector.DeepCopy(TmpVector);
			}
			break;
		}
		case ESkillRotateType.Direct:
		{
			Vector targetVector = skillRotateTarget.TargetVector;
			if (targetVector != null)
			{
				outVector.DeepCopy(targetVector);
			}
			break;
		}
		case ESkillRotateType.BlackBoardEntityId:
		case ESkillRotateType.BlackBoardInt:
		{
			int? num = null;
			num = ((skillRotateTarget.Type != ESkillRotateType.BlackBoardEntityId) ? BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)entityHandle.Entity).Id, skillRotateTarget.TargetString) : BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entityHandle.Entity).Id, skillRotateTarget.TargetString));
			if (num.HasValue)
			{
				Entity val = EntitySystem.Instance.Get(num.Value);
				BaseActorComponent baseActorComponent = ((val != null) ? val.CheckGetComponent<BaseActorComponent>() : null);
				if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid)
				{
					TmpVector.DeepCopy(baseActorComponent.ActorLocationProxy);
					TmpVector.SubtractionEqual(actorLocationProxy);
					outVector.DeepCopy(TmpVector);
				}
			}
			break;
		}
		case ESkillRotateType.BlackBoardLocation:
		{
			Vector vectorValueByEntity2 = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)entityHandle.Entity).Id, skillRotateTarget.TargetString);
			if (vectorValueByEntity2 != null)
			{
				TmpVector.DeepCopy((IVector)(object)vectorValueByEntity2);
				TmpVector.SubtractionEqual(actorLocationProxy);
				outVector.DeepCopy(TmpVector);
			}
			break;
		}
		case ESkillRotateType.BlackBoardDirect:
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)entityHandle.Entity).Id, skillRotateTarget.TargetString);
			if (vectorValueByEntity != null)
			{
				outVector.DeepCopy((IVector)(object)vectorValueByEntity);
			}
			break;
		}
		case ESkillRotateType.StandBy:
			outVector.DeepCopy(component.ActorForwardProxy);
			break;
		}
		if (skillRotateStyle == null)
		{
			return;
		}
		if (skillRotateStyle.IsUseAnsRotateOffset && skillRotateStyle.AnsRotateOffset != 0f)
		{
			MathUtils.Instance.CommonTempRotator.Set(0f, skillRotateStyle.AnsRotateOffset, 0f);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(component, outVector);
			GravityUtils.Instance.RotateDirectInGravityForActor(component, MathUtils.Instance.CommonTempRotator, outVector);
		}
		Vector actorForwardProxy = component.ActorForwardProxy;
		float angleOffsetInGravityAbsForActor = GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(component, outVector, actorForwardProxy);
		if (skillRotateStyle.IsPaused)
		{
			if (skillRotateStyle.ResumeRotateThreshold > 0f)
			{
				if (angleOffsetInGravityAbsForActor < skillRotateStyle.ResumeRotateThreshold)
				{
					outVector.DeepCopy(actorForwardProxy);
				}
				else
				{
					skillRotateStyle.IsPaused = false;
				}
			}
		}
		else if (skillRotateStyle.PauseRotateThreshold > 0f && angleOffsetInGravityAbsForActor < skillRotateStyle.PauseRotateThreshold)
		{
			skillRotateStyle.IsPaused = true;
			outVector.DeepCopy(actorForwardProxy);
		}
	}

	public static UTraceLineElement GetStaticLineTrace()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_lineTrace == null)
		{
			_lineTrace = new UTraceLineElement();
			((UTraceBaseElement)_lineTrace).bIsSingle = true;
			((UTraceBaseElement)_lineTrace).bIgnoreSelf = true;
			((UTraceBaseElement)_lineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
			((UTraceBaseElement)_lineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		}
		((UTraceBaseElement)_lineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)_lineTrace).ClearCacheData(false);
		return _lineTrace;
	}

	public static Nullable GetTargetSocketTransform(Entity target, string socketName, ERelativeTransformSpace space, string reason, ESocketTransformDefault defaultTransform = ESocketTransformDefault.None)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = target.GetComponent<CharacterActorComponent>();
		TsBaseCharacter tsBaseCharacter = component?.Actor;
		if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid() && !string.IsNullOrEmpty(socketName))
		{
			USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
			Nullable dynamicFName = FNameUtil.GetDynamicFName(socketName);
			if (mesh != null && dynamicFName.HasValue && ((USceneComponent)mesh).DoesSocketExist(dynamicFName.Value))
			{
				return ((USceneComponent)mesh).D_GetSocketTransform(dynamicFName.Value, space);
			}
		}
		return defaultTransform switch
		{
			ESocketTransformDefault.BaseActor => target.GetComponent<BaseActorComponent>()?.ActorTransform, 
			ESocketTransformDefault.CharacterActor => component?.ActorTransform, 
			_ => null, 
		};
	}

	private static void AddRemoveEntityListener(EntityHandle myHandle)
	{
		if (!EventSystem.Instance.HasWithTarget((object)myHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(myHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private static void RemoveRemoveEntityListener(EntityHandle myHandle)
	{
		if (EventSystem.Instance.HasWithTarget((object)myHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.RemoveWithTarget((object)myHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private static void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		EndAbsoluteTimeStop(handle.Id);
		EndTimeStopRequest(handle.Id);
	}

	public static void BeginAbsoluteTimeStop(int entityId, float duration, bool stopMove, float timeScale = 0f)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		if (GameModeModel.Instance.IsMulti)
		{
			return;
		}
		EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(entityId);
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityHandle))
		{
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			if ((component == null || !component.IsRole()) && (component == null || !component.IsAutoRole()))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "只有角色才能使用动画和子弹冻结功能", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (!TimeController.Instance.AddLock(entityId, stopMove, timeScale))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "重复调用动画和子弹冻结功能，将不做处理", default(ReadOnlySpan<(string, object)>));
				return;
			}
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "开启大招时停", default(ReadOnlySpan<(string, object)>));
			AddRemoveEntityListener(entityHandle);
			RTimeStopAnimPush val = new RTimeStopAnimPush();
			val.Dilation = (int)(timeScale * 100f);
			val.Duration = (int)(duration * (float)TimeUtil.Instance.InverseMillisecond);
			CombatNet.Instance.Send((EPushMessageId)27218, (Entity)(object)entity, (IMessage)(object)val);
			EventSystem.Instance.Emit(EEventName.OnAbsoluteTimeStop, p1: true, duration);
			EventSystem.Instance.EmitWithTarget(entity, EEventName.OnAbsoluteTimeStop, p1: true, duration);
		}
	}

	public static void EndAbsoluteTimeStop(int entityId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (TimeController.Instance.RemoveLock(entityId))
		{
			EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(entityId);
			if (entityHandle != null && entityHandle.Valid)
			{
				WorldEntity entity = entityHandle.Entity;
				CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "结束大招时停", default(ReadOnlySpan<(string, object)>));
				RemoveRemoveEntityListener(entityHandle);
				RTimeStopAnimPush val = new RTimeStopAnimPush();
				val.Dilation = 100;
				val.Duration = 0;
				CombatNet.Instance.Send((EPushMessageId)27218, (Entity)(object)entity, (IMessage)(object)val);
				EventSystem.Instance.Emit(EEventName.OnAbsoluteTimeStop, p1: false, 0f);
				EventSystem.Instance.EmitWithTarget(entity, EEventName.OnAbsoluteTimeStop, p1: false, 0f);
			}
		}
	}

	public static void BeginTimeStopRequest(int entityId, float duration, float timeScale = 0f)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(entityId);
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (!GameModeModel.Instance.IsMulti && CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityHandle))
		{
			if (!TimeController.Instance.AddTimeStopRequestLock(entityId, timeScale))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "重复进入副本时停，将不做处理", default(ReadOnlySpan<(string, object)>));
				return;
			}
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "开启副本时停", default(ReadOnlySpan<(string, object)>));
			AddRemoveEntityListener(entityHandle);
			RTimeStopPush val = new RTimeStopPush();
			val.Dilation = (int)(timeScale * 100f);
			val.Duration = (int)(duration * (float)TimeUtil.Instance.InverseMillisecond);
			CombatNet.Instance.Send((EPushMessageId)26866, (Entity)(object)entity, (IMessage)(object)val);
			EventSystem.Instance.Emit(EEventName.OnTimeStopRequest, p1: true, duration);
			EventSystem.Instance.EmitWithTarget(entity, EEventName.OnTimeStopRequest, p1: true, duration);
		}
	}

	public static void EndTimeStopRequest(int entityId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (TimeController.Instance.RemoveTimeStopRequestLock(entityId))
		{
			EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(entityId);
			if (entityHandle != null && entityHandle.Valid)
			{
				WorldEntity entity = entityHandle.Entity;
				CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "结束副本时停", default(ReadOnlySpan<(string, object)>));
				RemoveRemoveEntityListener(entityHandle);
				RTimeStopPush val = new RTimeStopPush();
				val.Dilation = 100;
				val.Duration = 0;
				CombatNet.Instance.Send((EPushMessageId)26866, (Entity)(object)entity, (IMessage)(object)val);
				EventSystem.Instance.Emit(EEventName.OnTimeStopRequest, p1: false, 0f);
				EventSystem.Instance.EmitWithTarget(entity, EEventName.OnTimeStopRequest, p1: false, 0f);
			}
		}
	}

	public static bool IsTsActor(EntityHandle? skillTarget)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		Nullable val;
		if (skillTarget == null)
		{
			val = null;
		}
		else
		{
			WorldEntity? entity = skillTarget.Entity;
			val = ((entity == null) ? ((Nullable)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetEntityType());
		}
		Nullable val2 = val;
		if (val2 == (Nullable)0 || (int)val2.GetValueOrDefault() == 1 || (int)val2.GetValueOrDefault() == 2 || (int)val2.GetValueOrDefault() == 7)
		{
			return true;
		}
		return false;
	}

	public static void Log(CombatLog.ELogType logType, ESkillLogType skillLogType, Entity entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		switch (logType)
		{
		case CombatLog.ELogType.Info:
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, entity, message, pairs);
			break;
		case CombatLog.ELogType.Warn:
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, entity, message, pairs);
			break;
		case CombatLog.ELogType.Error:
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, entity, message, pairs);
			break;
		case CombatLog.ELogType.Debug:
			break;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_lineTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_lineTrace = null;
	}
}
