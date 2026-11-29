using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemLevitateMagnetComponent : EntityComponent, IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly double COS_45;

	public LevitateMagnetComponent? Config;

	private SceneItemActorComponent? ActorComp;

	private SceneItemMoveComponent? MoveComp;

	private SceneItemHitComponent? HitComp;

	private SceneItemJigsawItemComponent? ItemComp;

	private LevelTagComponent? TagComp;

	private JigsawIndex? TargetIndex;

	private int DisableKey = -1;

	private UTraceBoxElement? BoxTrace;

	private EOnlineInteractType OnlineType;

	private FVector Extent = new FVector();

	public static bool TraceDebug;

	private float OffsetHeight;

	private AActor? MainActor;

	private readonly Vector LastLoc = Vector.Create();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static SceneItemLevitateMagnetComponent()
	{
		COS_45 = Math.Cos(Math.PI / 4.0);
		TraceDebug = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TraceDebug = false;
	}

	public static void ResetStaticDefaultValue()
	{
		TraceDebug = false;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemLevitateMagnetComponent>();
		LevitateMagnetComponent config = (LevitateMagnetComponent)((param is LevitateMagnetComponent) ? param : null);
		Config = config;
		BaseInfoComponent baseInfo = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetBaseInfo();
		OnlineType = baseInfo.OnlineInteractType;
		return true;
	}

	protected override bool OnStart()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMoveComponent>();
		HitComp = ((EntityComponent)this).Entity.GetComponent<SceneItemHitComponent>();
		HitComp.RegisterComponent((EntityComponent)(object)this);
		ItemComp = ((EntityComponent)this).Entity.GetComponent<SceneItemJigsawItemComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.静止"]);
		TagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.静默"], OnSilent);
		if (!TagComp.ContainsTag(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.静默"]).Value))
		{
			EventSystem.Instance.AddWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
			EventSystem.Instance.AddWithTarget<HitInformation>(((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitAlways, OnHitAlways);
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, InitBoxTrace);
		DisableKey = ((EntityComponent)this).Disable("[SceneItemHitMoveComp]初始化关闭Tick");
		return true;
	}

	protected override bool OnEnd()
	{
		TagComp.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.静默"], OnSilent);
		if (EventSystem.Instance.HasWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit))
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
		}
		if (EventSystem.Instance.HasWithTarget<HitInformation>(((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitAlways, OnHitAlways))
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation>(((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitAlways, OnHitAlways);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, InitBoxTrace))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, InitBoxTrace);
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (!MoveComp.IsMoving)
		{
			DisableKey = ((EntityComponent)this).Disable("[SceneItemHitMoveComp]运动结束关闭Tick");
			SceneItemJigsawItemComponent? itemComp = ItemComp;
			if (itemComp != null && ((EntityComponent)itemComp).Valid)
			{
				ItemComp.OnMove(TargetIndex);
			}
			RemoveMovingTags();
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.静止"]);
		}
	}

	private void OnHitAlways(HitInformation hitData)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int id = ((ObjectBase)hitData.Attacker).Id;
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		int? num;
		if (baseCharacter == null)
		{
			num = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			num = ((characterActorComponent != null) ? new int?(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id) : ((int?)null));
		}
		if (id == num)
		{
			LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(OnlineType);
		}
	}

	private void OnHit(HitInformation hitData)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		if (MoveComp.IsMoving)
		{
			return;
		}
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			EOnlineInteractType onlineType = OnlineType;
			switch ((int)onlineType)
			{
			case 2:
				return;
			case 0:
			{
				SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(((ObjectBase)hitData.Attacker).Id, new GetTeamItemOptions
				{
					ParamType = ETeamParamType.EntityId
				});
				if ((teamItem != null && !teamItem.IsMyRole()) || !hitData.Attacker.GetComponent<CharacterActorComponent>().IsAutonomousProxy)
				{
					return;
				}
				break;
			}
			}
		}
		Vector actorLocationProxy = hitData.Attacker.GetComponent<BaseActorComponent>().ActorLocationProxy;
		Vector val = Vector.Create();
		ActorComp.ActorLocationProxy.Subtraction(actorLocationProxy, val);
		val.Normalize(9.99999993922529E-09);
		SceneItemJigsawItemComponent? itemComp = ItemComp;
		if (itemComp != null && ((EntityComponent)itemComp).Valid)
		{
			var (flag, val2, targetIndex) = ItemComp.GetNextMoveTargetOnHit(val).Value;
			if (flag)
			{
				double num = Vector.Dist2D(val2, ActorComp.ActorLocationProxy) / (double)Config.MoveSpeed;
				MoveComp.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)val2, (float)num));
				TargetIndex = targetIndex;
				((EntityComponent)this).Enable((int?)DisableKey, "SceneItemLevitateMagnetComponent.OnHit");
				ItemComp.RemoveMagnetTipsTag();
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.静止"]);
				AddMovingTagByDirection(val);
			}
		}
	}

	private void OnSilent(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
			EventSystem.Instance.RemoveWithTarget<HitInformation>(((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitAlways, OnHitAlways);
		}
	}

	private void AddMovingTagByDirection(Vector direction)
	{
		Vector val = Vector.Create((IVector)(object)direction);
		Vector val2 = Vector.Create((IVector)(object)ActorComp.ActorUpProxy);
		val2.Normalize(9.99999993922529E-09);
		Vector val3 = Vector.Create();
		double num = direction.DotProduct(val2);
		val2.Multiply(num, val3);
		val.SubtractionEqual(val3);
		val.Normalize(9.99999993922529E-09);
		Vector val4 = Vector.Create(0.0, 0.0, 0.0);
		ActorComp.ActorQuatProxy.RotateVector(Vector.BackwardVectorProxy, val4);
		Vector val5 = Vector.Create(0.0, 0.0, 0.0);
		ActorComp.ActorQuatProxy.RotateVector(Vector.LeftVectorProxy, val5);
		_003C_003Ey__InlineArray4<(Vector, int)> buffer = default;
		buffer[0] = (ActorComp.ActorForwardProxy, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.前"]);
		buffer[1] = (ActorComp.ActorRightProxy, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.右"]);
		buffer[2] = (val4, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.后"]);
		buffer[3] = (val5, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.左"]);
		Span<(Vector, int)> span = buffer;
		for (int i = 0; i < span.Length; i++)
		{
			(Vector, int) tuple = span[i];
			if (MathUtils.Instance.DotProduct((IVector)(object)val, (IVector)(object)tuple.Item1) > COS_45)
			{
				TagComp.AddTag(tuple.Item2);
				break;
			}
		}
	}

	private void RemoveMovingTags()
	{
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.前"]);
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.后"]);
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.左"]);
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.磁石.移动.右"]);
	}

	private void InitBoxTrace()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		BoxTrace = new UTraceBoxElement();
		((UTraceBaseElement)BoxTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		((UTraceBaseElement)BoxTrace).bIsSingle = true;
		((UTraceBaseElement)BoxTrace).bIgnoreSelf = true;
		((UTraceBaseElement)BoxTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)BoxTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldDynamic);
		((UTraceBaseElement)BoxTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		((UTraceBaseElement)BoxTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Destructible);
		((UTraceBaseElement)BoxTrace).DrawTime = 0.5f;
		MainActor = SceneInteractionManager.Get().GetMainCollisionActor(ActorComp.GetSceneInteractionLevelHandleId());
		TArray<AActor> sceneInteractionAllActorsInLevel = SceneInteractionManager.Get().GetSceneInteractionAllActorsInLevel(ActorComp.GetSceneInteractionLevelHandleId());
		for (int i = 0; i < sceneInteractionAllActorsInLevel.Num(); i++)
		{
			((UTraceBaseElement)BoxTrace).ActorsToIgnore.Add(sceneInteractionAllActorsInLevel.Get(i));
		}
		OffsetHeight = (float)(MainActor.D_K2_GetActorLocation().Z - ActorComp.ActorLocationProxy.Z);
		Vector val = Vector.Create();
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			actorComp.ActorUpProxy.Multiply((double)OffsetHeight, val);
		}
		LastLoc.DeepCopy(ActorComp?.ActorLocationProxy ?? Vector.ZeroVectorProxy);
		LastLoc.AdditionEqual(val);
		FRotator actorRotation = ActorComp.ActorRotation;
		ActorComp.SetActorRotation(Rotator.ZeroRotator);
		FVectorDouble val2 = new FVectorDouble();
		MainActor.D_GetActorBounds(false, ref val2, ref Extent, false);
		TraceElementCommon.Instance.SetBoxHalfSize(BoxTrace, (IVector)(object)Extent);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)BoxTrace, (IVector)(object)LastLoc);
		TraceElementCommon.Instance.SetBoxOrientation(BoxTrace, (IRotator)(object)actorRotation);
		ActorComp.SetActorRotation(actorRotation);
	}

	public void UpdateBoxTrace(SceneItemJigsawBaseComponent baseComp, JigsawIndex socketIndex)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (BoxTrace != null)
		{
			AActor? mainCollisionActor = SceneInteractionManager.Get().GetMainCollisionActor(ActorComp.GetSceneInteractionLevelHandleId());
			Vector val = Vector.Create((IVector)(object)baseComp.GetBlockLocationByIndex(socketIndex));
			Vector val2 = Vector.Create();
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp != null)
			{
				actorComp.ActorUpProxy.Multiply((double)OffsetHeight, val2);
			}
			if (val != null)
			{
				val.AdditionEqual(val2);
			}
			Rotator val3 = Rotator.Create((IRotator)(object)ActorComp.ActorRotation);
			ActorComp.SetActorRotation(Rotator.ZeroRotator);
			FVectorDouble val4 = new FVectorDouble();
			mainCollisionActor.D_GetActorBounds(false, ref val4, ref Extent, false);
			TraceElementCommon.Instance.SetBoxHalfSize(BoxTrace, (IVector)(object)Extent);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)BoxTrace, (IVector)(object)val);
			TraceElementCommon.Instance.SetBoxOrientation(BoxTrace, (IRotator)(object)val3);
			ActorComp.SetActorRotation(val3.ToUeRotator());
			Vector lastLoc = LastLoc;
			FVectorDouble val5 = MainActor.D_K2_GetActorLocation();
			lastLoc.DeepCopy(ref val5);
		}
	}

	public bool StartBoxTrace(Vector end)
	{
		if (BoxTrace == null)
		{
			return false;
		}
		if (TraceDebug)
		{
			((UTraceBaseElement)BoxTrace).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		Vector val = Vector.Create((IVector)(object)LastLoc);
		Vector val2 = Vector.Create((IVector)(object)end);
		val2.SubtractionEqual(val);
		Vector val3 = Vector.Create((IVector)(object)val2);
		Vector val4 = Vector.Create((IVector)(object)ActorComp.ActorUpProxy);
		val4.Normalize(9.99999993922529E-09);
		Vector val5 = Vector.Create();
		double num = val3.DotProduct(val4);
		val4.Multiply(num, val5);
		val3.SubtractionEqual(val5);
		Vector val6 = Vector.Create((IVector)(object)val);
		val6.AdditionEqual(val3);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)BoxTrace, (IVector)(object)val6);
		return TraceElementCommon.Instance.BoxTrace(BoxTrace, "[SceneItemLevitateMagnetComponent.StartBoxTrace]");
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemLevitateMagnetComponent sceneItemLevitateMagnetComponent = (SceneItemLevitateMagnetComponent)(object)componentTemplate;
		if (sceneItemLevitateMagnetComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.HitComp == null)
		{
			HitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComp), "HitComp"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.ItemComp == null)
		{
			ItemComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemComp), "ItemComp"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.TargetIndex == null)
		{
			TargetIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetIndex), "TargetIndex"))
		{
			return false;
		}
		DisableKey = sceneItemLevitateMagnetComponent.DisableKey;
		if (sceneItemLevitateMagnetComponent.BoxTrace == null)
		{
			BoxTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoxTrace), "BoxTrace"))
		{
			return false;
		}
		OnlineType = sceneItemLevitateMagnetComponent.OnlineType;
		Extent = sceneItemLevitateMagnetComponent.Extent;
		OffsetHeight = sceneItemLevitateMagnetComponent.OffsetHeight;
		if (sceneItemLevitateMagnetComponent.MainActor == null)
		{
			MainActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainActor), "MainActor"))
		{
			return false;
		}
		if (sceneItemLevitateMagnetComponent.LastLoc != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLoc), "LastLoc"))
		{
			return false;
		}
		return true;
	}

	public SceneItemLevitateMagnetComponent()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
	}
}
