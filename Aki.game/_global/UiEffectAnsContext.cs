using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class UiEffectAnsContext : UiAnsContextBase
{
	public int? Handle;

	private bool WasInterrupted;

	private bool BeforeDelayedEndStart;

	public string EffectPath { get; }

	public USkeletalMeshComponent MeshComponent { get; }

	public FName Socket
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool Attached { get; }

	public bool AttachLocationOnly { get; }

	public FVectorDouble Location
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public FRotator Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public FVectorDouble Scale
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool PlayOnEnd { get; }

	public bool FasterStop { get; }

	public bool ForceImmediateStop
	{
		get
		{
			if (WasInterrupted)
			{
				if (!ForceImmediateStopOnInterrupt)
				{
					return BeforeDelayedEndStart;
				}
				return true;
			}
			return false;
		}
	}

	public bool AllowDelayedEnd
	{
		get
		{
			if (WasInterrupted && !BeforeDelayedEndStart)
			{
				return AllowDelayedEndOnInterrupt;
			}
			return false;
		}
	}

	private bool ForceImmediateStopOnInterrupt { get; }

	private bool AllowDelayedEndOnInterrupt { get; }

	public EffectContext EffectContext { get; }

	public FName MultiInstanceKey
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public Action<USkeletalMeshComponent, int> OnEffectSpawn { get; }

	public UiEffectAnsContext(string effectPath, USkeletalMeshComponent meshComponent, FName socket, bool attached, bool attachLocationOnly, FVectorDouble location, FRotator rotation, FVectorDouble scale, bool playOnEnd, bool fasterStop, EffectContext effectContext, FName effectInstanceName, Action<USkeletalMeshComponent, int> onEffectSpawn)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		EffectPath = effectPath;
		MeshComponent = meshComponent;
		Socket = socket;
		Attached = attached;
		AttachLocationOnly = attachLocationOnly;
		Location = location;
		Rotation = rotation;
		Scale = scale;
		PlayOnEnd = playOnEnd;
		FasterStop = fasterStop;
		ForceImmediateStopOnInterrupt = effectContext.EndInnerAnimNotifyStatesOnStop && !effectContext.EndInnerAnimNotifyStatesOnStopInUi;
		AllowDelayedEndOnInterrupt = effectContext.EndInnerAnimNotifyStatesOnStop && effectContext.EndInnerAnimNotifyStatesOnStopInUi && !fasterStop;
		EffectContext = effectContext;
		MultiInstanceKey = effectInstanceName;
		OnEffectSpawn = onEffectSpawn;
	}

	public void SetEndReason(bool interrupted, bool beforeDelayedEndStart = false)
	{
		WasInterrupted = interrupted;
		BeforeDelayedEndStart = beforeDelayedEndStart;
	}

	public override bool IsValid()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (EffectPath != null && Socket != FName.op_Implicit((string)null))
		{
			return MeshComponent != null;
		}
		return false;
	}

	public override bool IsEqual(UiAnsContextBase inAnsContext)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (inAnsContext is UiEffectAnsContext uiEffectAnsContext)
		{
			if (!IsValid() || !uiEffectAnsContext.IsValid())
			{
				return false;
			}
			FName val = ((MultiInstanceKey == default(FName)) ? FNameUtil.NONE : MultiInstanceKey);
			FName val2 = ((uiEffectAnsContext.MultiInstanceKey == default(FName)) ? FNameUtil.NONE : uiEffectAnsContext.MultiInstanceKey);
			if (ForceImmediateStopOnInterrupt == uiEffectAnsContext.ForceImmediateStopOnInterrupt && AllowDelayedEndOnInterrupt == uiEffectAnsContext.AllowDelayedEndOnInterrupt && EffectPath == uiEffectAnsContext.EffectPath && Socket == uiEffectAnsContext.Socket && MeshComponent == uiEffectAnsContext.MeshComponent)
			{
				return val == val2;
			}
			return false;
		}
		return false;
	}
}
