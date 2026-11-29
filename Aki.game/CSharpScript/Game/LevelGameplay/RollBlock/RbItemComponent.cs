using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.RollBlock.ItemLogic;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RbItemComponent : RbBaseComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorCompInternal;

	private RbItemLogicBase? ItemLogic;

	public FTransformDouble ActorTransform
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorCompInternal.ActorTransform;
		}
	}

	public long CreatureDataId => CreatureDataComp.GetCreatureDataId();

	public SceneItemActorComponent ActorComp => ActorCompInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureDataComp == null)
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)32, "[RbItemComp] CreatureDataComp is null", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ActorCompInternal = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorCompInternal == null)
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)32, "[RbItemComp] ActorCompInternal is null", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		object obj;
		if (creatureDataComp == null)
		{
			obj = null;
		}
		else
		{
			RbItemComponentPb? rbItemInfo = creatureDataComp.RbItemInfo;
			obj = ((rbItemInfo != null) ? rbItemInfo.OccupiedCellPositions : null);
		}
		RepeatedField<RbGridPosition> val = (RepeatedField<RbGridPosition>)obj;
		if (val != null)
		{
			foreach (RbGridPosition item in val)
			{
				OccupiedCellIndex.Add(new JigsawIndex(item.X, item.Y));
			}
		}
		return true;
	}

	public override void OnActualShow()
	{
		InitItemLogic();
	}

	private void InitItemLogic()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		RbItemComponentPb rbItemInfo = CreatureDataComp.RbItemInfo;
		if (rbItemInfo == null)
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)32, "[RbItemComp] rbItemInfo is null", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)CreatureDataComp.GetCreatureDataId())));
			return;
		}
		if (rbItemInfo.BreakableObstacleType != null)
		{
			ItemLogic = new RbBreakableObstacleItemLogic(this);
			ItemLogic.Start(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType>.op_Implicit(rbItemInfo.BreakableObstacleType));
		}
		if (rbItemInfo.RbLaserEmitterType != null)
		{
			ItemLogic = new RbLightBeamItemLogic(this);
			ItemLogic.Start(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType>.op_Implicit(rbItemInfo.RbLaserEmitterType));
		}
	}

	protected override void OnEnable()
	{
		if (!EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (!EventSystem.Instance.HasWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, OnStateChange))
		{
			EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, OnStateChange);
		}
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnStateChange)))
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnStateChange));
		}
	}

	protected override void OnDisable(string reason)
	{
		if (ItemLogic != null)
		{
			ItemLogic.End();
			ItemLogic = null;
		}
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (EventSystem.Instance.HasWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, OnStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChange, OnStateChange);
		}
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnStateChange)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnStateChange));
		}
	}

	public void UpdateRollBlockItem(RbItemComponentPb rbItemInfo)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (rbItemInfo == null)
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)94, "[UpdateRollBlockItem] rbItemInfo is null", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)CreatureDataComp.GetCreatureDataId())));
			return;
		}
		CreatureDataComp.RbItemInfo = rbItemInfo;
		if (ItemLogic != null)
		{
			if (rbItemInfo.BreakableObstacleType != null)
			{
				ItemLogic.OnRbItemUpdate(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType>.op_Implicit(rbItemInfo.BreakableObstacleType));
			}
			if (rbItemInfo.RbLaserEmitterType != null)
			{
				ItemLogic.OnRbItemUpdate(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType>.op_Implicit(rbItemInfo.RbLaserEmitterType));
			}
		}
	}

	private void OnSceneItemStateChange(int stateId, bool _)
	{
		OnStateChange(stateId);
	}

	public void OnStateChange(int stateId)
	{
		if (ItemLogic != null)
		{
			ItemLogic.OnStateChange(stateId);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RbItemComponent rbItemComponent = (RbItemComponent)(object)componentTemplate;
		if (rbItemComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (rbItemComponent.ActorCompInternal == null)
		{
			ActorCompInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorCompInternal), "ActorCompInternal"))
		{
			return false;
		}
		if (rbItemComponent.ItemLogic == null)
		{
			ItemLogic = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemLogic), "ItemLogic"))
		{
			return false;
		}
		return true;
	}
}
