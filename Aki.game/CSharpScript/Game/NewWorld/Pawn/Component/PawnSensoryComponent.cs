using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.NewWorld.Pawn.SensoryInfo;

namespace CSharpScript.Game.NewWorld.Pawn.Component;

public class PawnSensoryComponent : EntityComponent
{
	private const float TICK_INTERVAL_TIME = 1000f;

	private double LastSensoryRange;

	private SensoryInfoController? SensoryInfoController;

	private float IntervalTime;

	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private BaseActorComponent? ActorComp;

	private readonly Vector LastLocation = Vector.Create();

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		LastSensoryRange = 0.0;
		IntervalTime = 0f;
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		LastLocation.DeepCopy(ActorComp.ActorLocationProxy);
		SensoryInfoController = new SensoryInfoController();
		return true;
	}

	public int AddSensoryInfo(BaseSensoryInfo sensoryParam)
	{
		if (ActorComp == null)
		{
			ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		}
		int result = SensoryInfoController.AddSensoryInfo(sensoryParam);
		SetSensoryRange();
		return result;
	}

	public void RemoveSensoryInfo(int key)
	{
		SensoryInfoController.RemoveSensoryInfo(key);
		SetSensoryRange();
	}

	private void SetSensoryRange()
	{
		double maxSensoryRange = SensoryInfoController.MaxSensoryRange;
		if (LastSensoryRange != maxSensoryRange)
		{
			LastSensoryRange = maxSensoryRange;
		}
	}

	protected override void OnTick(float delta)
	{
		if (ActorComp == null || SensoryInfoController == null || SensoryInfoController.SensoryInfoType == 0)
		{
			return;
		}
		SensoryInfoController.Tick(delta);
		IntervalTime += delta;
		if (IntervalTime < 1000f)
		{
			return;
		}
		IntervalTime = 0f;
		if (TmpHandles != null)
		{
			if (!LastLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05))
			{
				LastLocation.DeepCopy(ActorComp.ActorLocationProxy);
			}
			CreatureModel.Instance.GetEntitiesInRangeWithLocation(ActorComp.ActorLocationProxy, (float)LastSensoryRange, (EEntityTypeQuery)511, TmpHandles);
			SensoryInfoController.HandleEntities(TmpHandles.ToArray(), ActorComp.ActorLocationProxy, ((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	protected override bool OnClear()
	{
		TmpHandles.Clear();
		SensoryInfoController?.Clear();
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PawnSensoryComponent pawnSensoryComponent = (PawnSensoryComponent)(object)componentTemplate;
		LastSensoryRange = pawnSensoryComponent.LastSensoryRange;
		if (pawnSensoryComponent.SensoryInfoController == null)
		{
			SensoryInfoController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SensoryInfoController), "SensoryInfoController"))
		{
			return false;
		}
		IntervalTime = pawnSensoryComponent.IntervalTime;
		if (pawnSensoryComponent.TmpHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpHandles), "TmpHandles"))
		{
			return false;
		}
		if (pawnSensoryComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (pawnSensoryComponent.LastLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLocation), "LastLocation"))
		{
			return false;
		}
		return true;
	}
}
