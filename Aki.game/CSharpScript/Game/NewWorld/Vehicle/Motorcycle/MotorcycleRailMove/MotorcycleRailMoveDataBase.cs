using System;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public abstract class MotorcycleRailMoveDataBase(EMotorcycleRailMoveDataType type, Entity ownerEntity, MotorcycleRailComponent? relatedRail)
{
	public EMotorcycleRailMoveDataType Type = type;

	public Entity OwnerEntity = ownerEntity;

	public MotorcycleRailComponent? RelatedRail = relatedRail;

	public bool IsFinishMove;

	public bool IsFinishMoveOnFailure;

	public bool Enter(MotorcycleRailMoveDataBase? lastRailMoveData)
	{
		Log.Instance.Info((ELogModule)317, (ELogAuthor)40, "[MotorcycleRailMoveData] MotorcycleRailMoveData.Enter", new ReadOnlySpan<(string, object)>(("Type", (object)Type)));
		return OnEnter(lastRailMoveData);
	}

	public virtual bool OnEnter(MotorcycleRailMoveDataBase? lastRailMoveData)
	{
		return true;
	}

	public void Exit()
	{
		Log.Instance.Info((ELogModule)317, (ELogAuthor)40, "[MotorcycleRailMoveData] MotorcycleRailMoveData.Exit", new ReadOnlySpan<(string, object)>(("Type", (object)Type)));
		OnExit();
	}

	public virtual void OnExit()
	{
	}

	public void Tick(float deltaSeconds)
	{
		OnTick(deltaSeconds);
	}

	public virtual void OnTick(float deltaSeconds)
	{
	}

	public virtual bool GetVelocity(Vector outVelocity)
	{
		return false;
	}
}
