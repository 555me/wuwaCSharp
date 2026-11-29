using System;
using UnrealEngine;

public class HandRuntime
{
	public bool InBind;

	public EHandType HandType;

	public double MaxBendLength;

	public Nullable CachedClavicle;

	public Nullable CachedShoulder;

	public Nullable CachedHand;

	public Nullable CachedRingFinger;

	public Transform RootAfterIk = Transform.Create();

	public Transform Clavicle = Transform.Create();

	public Transform Shoulder = Transform.Create();

	public Transform Hand = Transform.Create();

	public Transform RingFinger = Transform.Create();

	public Vector FingerLocalPos = Vector.Create();

	public Quat FingerLocalRot = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public double FingerOffsetSize;

	public Vector AnimBindPos = Vector.Create();

	public Vector AnimBindVec = Vector.Create();

	public double AnimBendLength;

	public Vector AnimHandNormal = Vector.Create();

	public Vector AnimFingerNormal = Vector.Create();

	public Vector ClavicleDir = Vector.Create();

	public Vector BindPos = Vector.Create();

	public Vector BindDir = Vector.Create();

	public Vector BindDirSmooth = Vector.Create();

	public Vector BindVec = Vector.Create();

	public double BendLength;

	public Vector FingerNormal = Vector.Create();

	public Vector HandNormal = Vector.Create();

	public Vector HandPosTarget = Vector.Create();

	public Quat HandRotTarget = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public float TargetAlpha;

	public IkTarget? IkTarget = new IkTarget();

	public FIKTarget? IkTargetUe;

	public Quat BindDirDeltaRot = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public Quat ArmDeltaRot = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public Vector ShoulderDir = Vector.Create();

	public Vector ShoulderDirLocal = Vector.Create();

	public Rotator ShoulderLocalEuler = Rotator.Create();

	public Vector BindVecOnNormal = Vector.Create();

	public Vector BindDirRootSpace = Vector.Create();

	public Rotator BindDirRsEuler = Rotator.Create();

	public void LerpAlphas(double damping, double deltaTime)
	{
		if (IkTarget != null)
		{
			IkTarget.Alpha = MathUtils.Instance.InterpTo(IkTarget.Alpha, (double)TargetAlpha, deltaTime, 1.0 / damping);
		}
	}
}
