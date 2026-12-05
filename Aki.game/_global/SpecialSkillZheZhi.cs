using System;
using System.Collections.Generic;
using Aki.Protocol.Summon;
using CSharpScript.Game;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class SpecialSkillZheZhi(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const int HE_MAX_COUNT = 3;

	private const float HE_ACTIVE_DIS = 3000f;

	private const string BLACKBOARD_KEY = "FlyTargetHe";

	private static readonly int activeTag = GameplayTagDefine.EGameplayTagId["角色.R2T1ZhezhiMd10011.状态.飞鹤可触发"];

	private const long MARK_CUE_ID = 1105001040L;

	private const long LINE_CUE_ID = 1105001041L;

	private Entity? ZheZhiEntity;

	private CharacterActorComponent? ActorComponent;

	private readonly Dictionary<int, EntityHandle> HeEntityMap = new Dictionary<int, EntityHandle>();

	private readonly HashSet<EntityHandle> HeInRangeSet = new HashSet<EntityHandle>();

	private BaseTagComponent? TagComponent;

	private GameplayCueEffect? MarkCue;

	private int MarkCueHandle;

	private bool LastMarkCueVisiblity;

	private int LineCueHandle;

	private int CurSelectHePos;

	private bool IsInit;

	private FVector2D ResultPositionRef = new FVector2D();

	private readonly Vector2D ViewPortCenter = Vector2D.Create();

	private int SizeX;

	private int SizeY;

	public override void OnStart()
	{
		ZheZhiEntity = ((EntityComponent)SpecialSkillComponent).Entity;
		ActorComponent = ZheZhiEntity.GetComponent<CharacterActorComponent>();
		CreatureDataComponent component = ZheZhiEntity.GetComponent<CreatureDataComponent>();
		if (component.GetPlayerId() != CreatureModel.Instance.GetPlayerId())
		{
			return;
		}
		TagComponent = ZheZhiEntity.GetComponent<BaseTagComponent>();
		for (int i = 1; i < 4; i++)
		{
			EntityHandle customEntity = PhantomUtil.GetSummonedEntity(ZheZhiEntity, (ESummonType)2, i);
			EntityHandle entityHandle = customEntity;
			if (entityHandle == null || !entityHandle.Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("CurGetPosition", i);
				buffer[1] = ("ZhezhiEntityId", ((ObjectBase)ZheZhiEntity).Id);
				buffer[2] = ("ZhezhiCreatureDataId", component?.GetCreatureDataId());
				buffer[3] = ("CustomServerEntityIds", component?.CustomServerEntityIds);
				instance.Error((ELogModule)35, (ELogAuthor)4, "折枝伴生物初始化失败", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			HeEntityMap[i] = customEntity;
			PawnSensoryInfoComponent component2 = ((Entity)customEntity.Entity).GetComponent<PawnSensoryInfoComponent>();
			component2.SetLogicRange(3000f);
			WorldEntity? entity = customEntity.Entity;
			component2.CreatePerceptionEvent(3000f, (entity != null) ? ((Entity)entity).GameBudgetManagedToken : 0u, () =>
			{
				HeInRangeSet.Add(customEntity);
			}, () =>
			{
				if (HeInRangeSet.Contains(customEntity))
				{
					HeInRangeSet.Remove(customEntity);
				}
			});
		}
		IsInit = true;
	}

	public override void OnDisable()
	{
		ClearSelectTargetState();
	}

	public override void OnEnd()
	{
		ClearSelectTargetState();
		HeInRangeSet.Clear();
		HeEntityMap.Clear();
		IsInit = false;
	}

	public override void OnTick(float delta)
	{
		if (IsInit)
		{
			UpdateTargetHe();
		}
	}

	private void UpdateTargetHe()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MaxValue;
		int num2 = 0;
		double num3 = double.MaxValue;
		int num4 = 0;
		UpdateScreenSize();
		foreach (var (num6, entityHandle2) in HeEntityMap)
		{
			WorldEntity entity = entityHandle2.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (entity == null || !((Entity)entity).Active || !HeInRangeSet.Contains(entityHandle2) || baseTagComponent == null || !baseTagComponent.HasTag(activeTag))
			{
				continue;
			}
			CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
			TsCharacterController? characterController = Global.CharacterController;
			FVectorDouble val = component.ActorLocationProxy.ToUeVector(false);
			bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ResultPositionRef, true);
			FVector2D resultPositionRef = ResultPositionRef;
			if (flag && resultPositionRef.X > 0f && resultPositionRef.X < (float)SizeX && resultPositionRef.Y > 0f && resultPositionRef.Y < (float)SizeY)
			{
				ViewPortCenter.Set((double)(resultPositionRef.X - (float)SizeX / 2f), (double)((resultPositionRef.Y - (float)SizeY / 2f) / 10f));
				double num7 = ViewPortCenter.SizeSquared();
				if (num7 < num)
				{
					num2 = num6;
					num = num7;
				}
			}
			else
			{
				double num8 = Vector.DistSquared(component.ActorLocationProxy, ActorComponent.ActorLocationProxy);
				if (num8 < num3)
				{
					num4 = num6;
					num3 = num8;
				}
			}
		}
		int num9 = ((num2 > 0) ? num2 : num4);
		if (num9 == 0 && CurSelectHePos != 0)
		{
			ClearSelectTargetState();
		}
		if (num9 != 0)
		{
			if (CurSelectHePos == num9)
			{
				UpdateSelectMark();
			}
			else
			{
				UpdateSelectEffect(num9);
			}
		}
	}

	private void UpdateScreenSize()
	{
		if (Global.CharacterController != null)
		{
			((APlayerController)Global.CharacterController).GetViewportSize(ref SizeX, ref SizeY);
		}
	}

	private void UpdateSelectEffect(int newIndex)
	{
		if (HeEntityMap.TryGetValue(newIndex, out EntityHandle value))
		{
			ClearAllCues();
			SetMarkCue(value);
			SetLineCue(value);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)ZheZhiEntity).Id, "FlyTargetHe", ((ObjectBase)value.Entity).Id);
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(activeTag))
		{
			TagComponent?.AddTag(activeTag);
		}
		CharacterSkillComponent component = ZheZhiEntity.GetComponent<CharacterSkillComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.CallAnimBreakPoint();
		}
		CurSelectHePos = newIndex;
	}

	private void ClearSelectTargetState()
	{
		if (CurSelectHePos != 0)
		{
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)ZheZhiEntity).Id, "FlyTargetHe", 0);
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(activeTag))
			{
				TagComponent.RemoveTag(activeTag);
			}
			ClearAllCues();
			CurSelectHePos = 0;
		}
	}

	private void SetMarkCue(EntityHandle targetEntityHandle)
	{
		CharacterGameplayCueComponent component = ((Entity)targetEntityHandle.Entity).GetComponent<CharacterGameplayCueComponent>();
		MarkCueHandle = component.AddCue(1105001040L);
		MarkCue = component.GetCueByHandle(MarkCueHandle) as GameplayCueEffect;
	}

	private void SetLineCue(EntityHandle targetEntityHandle)
	{
		CharacterGameplayCueComponent component = ZheZhiEntity.GetComponent<CharacterGameplayCueComponent>();
		LineCueHandle = component.AddCue(1105001041L, new GameplayCueParam
		{
			Instigator = targetEntityHandle
		});
	}

	private void UpdateSelectMark()
	{
		if (MarkCue == null || !EffectSystem.Instance.IsValid(MarkCue.EffectViewHandle))
		{
			return;
		}
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(MarkCue.EffectViewHandle);
		if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid())
		{
			bool flag = sureEffectActor.WasRecentlyRenderedOnScreen(0.2f);
			if (!LastMarkCueVisiblity & flag)
			{
				EffectSystem.Instance.ReplayEffect(MarkCue.EffectViewHandle, "UpdateHeSelectMark", (Nullable)null);
			}
			LastMarkCueVisiblity = flag;
		}
	}

	private void ClearAllCues()
	{
		if (HeEntityMap.TryGetValue(CurSelectHePos, out EntityHandle value) && value.Valid)
		{
			CharacterGameplayCueComponent component = ((Entity)value.Entity).GetComponent<CharacterGameplayCueComponent>();
			if (MarkCueHandle != 0)
			{
				component?.RemoveCueByHandle(MarkCueHandle);
			}
			MarkCueHandle = 0;
			MarkCue = null;
		}
		Entity? zheZhiEntity = ZheZhiEntity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((zheZhiEntity != null) ? zheZhiEntity.GetComponent<CharacterGameplayCueComponent>() : null);
		if (LineCueHandle != 0)
		{
			characterGameplayCueComponent?.RemoveCueByHandle(LineCueHandle);
		}
		LineCueHandle = 0;
	}
}
