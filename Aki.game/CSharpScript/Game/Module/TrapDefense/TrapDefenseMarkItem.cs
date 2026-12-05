using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public abstract class TrapDefenseMarkItem
{
	private int InnerMarkId;

	protected Vector WorldPositionVector = Vector.Create();

	private Vector UiPositionVector = Vector.Create();

	private AActor? TrackTargetInner;

	protected bool EnableCachePosition;

	public abstract TrapDefenseDefine.ETrapDefenseMarkType MarkType { get; }

	public int MarkId
	{
		get
		{
			return InnerMarkId;
		}
		set
		{
			InnerMarkId = value;
		}
	}

	public AActor? TrackTarget
	{
		get
		{
			return TrackTargetInner;
		}
		set
		{
			TrackTargetInner = value;
		}
	}

	public virtual Vector WorldPosition
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			if (!EnableCachePosition)
			{
				if (TrackTarget != null)
				{
					Vector worldPositionVector = WorldPositionVector;
					FVectorDouble val = TrackTarget.D_K2_GetActorLocation();
					worldPositionVector.FromUeVector(ref val);
				}
				UiPositionVector = WorldPosition2UiPosition(WorldPositionVector, UiPositionVector);
			}
			return WorldPositionVector;
		}
	}

	public Vector UiPosition
	{
		get
		{
			UiPositionVector = WorldPosition2UiPosition(WorldPosition, UiPositionVector);
			return UiPositionVector;
		}
	}

	private Vector WorldPosition2UiPosition(Vector position, Vector? receiveVector = null)
	{
		Vector val = receiveVector ?? Vector.Create();
		position.Multiply(TrapDefenseDefine.worldToTrapDefenseUiUnit, val);
		return val;
	}

	public TrapDefenseMarkItem(int markId, object? extraParam = null)
	{
		InnerMarkId = markId;
		EnableCachePosition = true;
	}

	public void Initialize(AActor trackEntity)
	{
		TrackTargetInner = trackEntity;
		OnInitialize();
	}

	protected abstract void OnInitialize();
}
