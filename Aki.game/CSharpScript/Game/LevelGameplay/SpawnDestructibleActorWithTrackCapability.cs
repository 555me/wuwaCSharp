using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public class SpawnDestructibleActorWithTrackCapability
{
	public string KuroDestructibleAsset { get; set; }

	public string KuroDestructibleDestructionAsset { get; set; }

	public FTransformDouble StartTransform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float TrackSpeed { get; set; }

	public ETrackMethod TrackMethod
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float TrackPredictionFactor { get; set; }

	public float StopTrackTargetDistance { get; set; }

	public APawn? TargetToTrack { get; set; }

	public FTransform ModelTransform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public IFauxPhysicsRotateParam RotateParam { get; set; }

	public int DamageAmount { get; set; }

	public int? HitBuff { get; set; }

	public int? RevertMaxHp { get; set; }
}
