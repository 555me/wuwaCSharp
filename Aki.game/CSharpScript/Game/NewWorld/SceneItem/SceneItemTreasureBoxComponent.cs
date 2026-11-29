using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemTreasureBoxComponent : EntityComponent
{
	private enum ETreasureBoxType
	{
		Common = 1,
		Phantom,
		LevelPlayRefresh
	}

	private Nullable EntityOnlineType;

	private ETreasureBoxType? TreasureBoxType;

	private int? CurPhantomPerformTag;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemTreasureBoxComponent>();
		TreasureBoxComponent val = (TreasureBoxComponent)((param is TreasureBoxComponent) ? param : null);
		TreasureBoxType = (ETreasureBoxType?)((val != null) ? new int?(val.TypeId) : ((int?)null));
		return true;
	}

	protected override bool OnStart()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		BaseInfoComponent val = component?.GetBaseInfo();
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureGenID:", component?.GetOwnerId());
			buffer[1] = ("PbDataId:", component?.GetPbDataId());
			instance.Error((ELogModule)33, (ELogAuthor)7, "[SceneItemTreasureBoxComponent.OnStart] 宝箱组件初始化失败,没有基础信息配置(baseInfo)", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		EntityOnlineType = val.OnlineInteractType;
		return true;
	}

	protected override void OnActivate()
	{
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Error((ELogModule)4, (ELogAuthor)32, "SceneItemTreasureBoxComponent.OnActivate: 重复添加事件", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (TreasureBoxType == ETreasureBoxType.Phantom)
		{
			EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemLockPropChange, HandleLockPropChange);
			EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, HandlePreUpdateState);
		}
		CurPhantomPerformTag = null;
		if (!((EntityComponent)this).Entity.CheckGetComponent<SceneItemStateComponent>().IsInState(SceneItemStateComponent.ESceneItemState.Born))
		{
			HandleUpdateState();
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		if (TreasureBoxType == ETreasureBoxType.Phantom)
		{
			EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemLockPropChange, HandleLockPropChange);
			EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, HandlePreUpdateState);
		}
		return true;
	}

	private void UpdatePhantomBoxPerform()
	{
		SceneItemStateComponent sceneItemStateComponent = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemStateComponent>();
		LevelTagComponent levelTagComponent = ((EntityComponent)this).Entity.CheckGetComponent<LevelTagComponent>();
		int? num = null;
		int? num2 = null;
		switch (sceneItemStateComponent.State)
		{
		case SceneItemStateComponent.ESceneItemState.Normal:
			if (((EntityComponent)this).Entity.CheckGetComponent<SceneItemPropertyComponent>().IsLocked)
			{
				num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.解锁"];
				num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.封锁"];
			}
			else
			{
				num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.封锁"];
				num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.解锁"];
			}
			break;
		case SceneItemStateComponent.ESceneItemState.Active:
			num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.解锁"];
			num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.幻象宝箱.开启"];
			break;
		}
		if (num.HasValue && CurPhantomPerformTag != num)
		{
			levelTagComponent.NotifyLock++;
			if (num2.HasValue && CurPhantomPerformTag == num2)
			{
				levelTagComponent.RemoveTag(num2);
			}
			CurPhantomPerformTag = num;
			levelTagComponent.AddTag(num);
			levelTagComponent.NotifyLock--;
		}
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		HandleUpdateState();
	}

	private void HandleUpdateState()
	{
		UpdatePhantomBoxPerform();
		if (((EntityComponent)this).Entity.CheckGetComponent<SceneItemStateComponent>().IsInState(SceneItemStateComponent.ESceneItemState.Active))
		{
			DeathProcess();
		}
	}

	private void HandlePreUpdateState(int stateId)
	{
		UpdatePhantomBoxPerform();
	}

	private void HandleLockPropChange(bool lockValue)
	{
		UpdatePhantomBoxPerform();
	}

	private void DeathProcess()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerInfoModel.Instance.GetId() == CreatureModel.Instance.GetWorldOwner() && LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(EntityOnlineType.Value))
		{
			LevelGamePlayController.Instance.GetRewardTreasureBoxRequest(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	public void CloseAllCollisions()
	{
		SceneItemActorComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		CloseCollisionsByParentActor(component.Owner);
		TArray<AActor> sceneInteractionAllActorsInLevel = SceneInteractionManager.Get().GetSceneInteractionAllActorsInLevel(component.GetSceneInteractionLevelHandleId());
		if (sceneInteractionAllActorsInLevel != null)
		{
			int i = 0;
			for (int num = sceneInteractionAllActorsInLevel.Num(); i < num; i++)
			{
				CloseCollisionsByParentActor(sceneInteractionAllActorsInLevel.Get(i));
			}
		}
	}

	private static void CloseCollisionsByParentActor(AActor parentActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = parentActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass()));
		if (val != null)
		{
			int i = 0;
			for (int num = val.Num(); i < num; i++)
			{
				UActorComponent val2 = val.Get(i);
				UActorComponent obj = ((val2 is UPrimitiveComponent) ? val2 : null);
				((UPrimitiveComponent)obj).CanCharacterStepUpOn = TEnumAsByte<ECanBeCharacterBase>.op_Implicit((ECanBeCharacterBase)0);
				((UPrimitiveComponent)obj).SetCollisionResponseToAllChannels((ECollisionResponse)0);
				((UPrimitiveComponent)obj).SetCollisionResponseToChannel(KuroCollisionChannel.Pawn, (ECollisionResponse)2);
				((UPrimitiveComponent)obj).SetCollisionResponseToChannel(KuroCollisionChannel.PawnPlayer, (ECollisionResponse)2);
				((UPrimitiveComponent)obj).SetCollisionResponseToChannel(KuroCollisionChannel.PawnMonster, (ECollisionResponse)2);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTreasureBoxComponent sceneItemTreasureBoxComponent = (SceneItemTreasureBoxComponent)(object)componentTemplate;
		EntityOnlineType = sceneItemTreasureBoxComponent.EntityOnlineType;
		TreasureBoxType = sceneItemTreasureBoxComponent.TreasureBoxType;
		CurPhantomPerformTag = sceneItemTreasureBoxComponent.CurPhantomPerformTag;
		return true;
	}
}
