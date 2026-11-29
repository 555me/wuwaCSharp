using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Enum;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Extension;

public class HoldingHandsUtils : Singleton
{
	public readonly bool Debug;

	public Vector TempVector;

	public Vector TempVector2;

	public Quat TempQuat;

	public FIntVector WorldOrigin;

	private Dictionary<EHandType, FName> ClavicleNames;

	private Dictionary<EHandType, FName> ShoulderNames;

	private Dictionary<EHandType, FName> HandNames;

	private Dictionary<EHandType, FName> RingFingerNames;

	private Dictionary<EHandType, FName> RingFingerNamesMs;

	private static HoldingHandsUtils? _instance;

	public static HoldingHandsUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HoldingHandsUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public HoldingHandsUtils()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		Debug = false;
		TempVector = Vector.Create();
		TempVector2 = Vector.Create();
		TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		WorldOrigin = new FIntVector(0, 0, 0);
		ClavicleNames = new Dictionary<EHandType, FName>();
		ClavicleNames[EHandType.Left] = FNameUtil.GetDynamicFName("Bip001LClavicle") ?? FNameUtil.EMPTY;
		ClavicleNames[EHandType.Right] = FNameUtil.GetDynamicFName("Bip001RClavicle") ?? FNameUtil.EMPTY;
		ShoulderNames = new Dictionary<EHandType, FName>();
		ShoulderNames[EHandType.Left] = FNameUtil.GetDynamicFName("Bip001LUpperArm") ?? FNameUtil.EMPTY;
		ShoulderNames[EHandType.Right] = FNameUtil.GetDynamicFName("Bip001RUpperArm") ?? FNameUtil.EMPTY;
		HandNames = new Dictionary<EHandType, FName>();
		HandNames[EHandType.Left] = FNameUtil.GetDynamicFName("Bip001LHand") ?? FNameUtil.EMPTY;
		HandNames[EHandType.Right] = FNameUtil.GetDynamicFName("Bip001RHand") ?? FNameUtil.EMPTY;
		RingFingerNames = new Dictionary<EHandType, FName>();
		RingFingerNames[EHandType.Left] = FNameUtil.GetDynamicFName("Bip001LFinger3") ?? FNameUtil.EMPTY;
		RingFingerNames[EHandType.Right] = FNameUtil.GetDynamicFName("Bip001RFinger3") ?? FNameUtil.EMPTY;
		RingFingerNamesMs = new Dictionary<EHandType, FName>();
		RingFingerNamesMs[EHandType.Left] = FNameUtil.GetDynamicFName("Bip001LFinger31") ?? FNameUtil.EMPTY;
		RingFingerNamesMs[EHandType.Right] = FNameUtil.GetDynamicFName("Bip001RFinger31") ?? FNameUtil.EMPTY;
	}

	public void UpdateBinding(Binding? binding, double deltaTime)
	{
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		if (binding == null || binding.State == EBindingState.None)
		{
			return;
		}
		binding.LastReachable = binding.Reachable;
		binding.Reachable = false;
		HandRuntime leaderRuntime = binding.LeaderRuntime;
		HandRuntime followerRuntime = binding.FollowerRuntime;
		if (binding.Leader == null || binding.Follower == null || leaderRuntime == null || followerRuntime == null)
		{
			return;
		}
		PrepareBindingRuntimeData(binding);
		double deltaTime2 = deltaTime;
		if (binding.NoLerpNextUpdate)
		{
			deltaTime2 = 2147483647.0;
			binding.NoLerpNextUpdate = false;
		}
		HoldingHandsParams holdingHandsParams = binding.Leader.Params;
		UpdateBindingReachable(binding, deltaTime2);
		if (binding.State == EBindingState.LeaderAnim)
		{
			leaderRuntime.BindVec.DeepCopy(leaderRuntime.AnimBindVec);
		}
		else if (!SolveTriangle(binding.ShoulderDeltaUnit, binding.ShoulderDelta.Size(), leaderRuntime.BendLength, followerRuntime.BendLength, binding.Down, leaderRuntime.BindVec))
		{
			leaderRuntime.BindVec = leaderRuntime.AnimBindVec;
		}
		leaderRuntime.BindVec.GetUnsafeNormal(leaderRuntime.BindDir);
		float reachableExtra = (float)binding.Leader.Params.ReachableExtraAngle;
		float reachableExtra2 = (float)binding.Follower.Params.ReachableExtraAngle;
		bool reachable = binding.Reachable;
		ClampBindDir(leaderRuntime, binding.Leader.Params.PitchRange, binding.Leader.Params.YawRange, binding.LastReachable, reachableExtra);
		ClampShoulderDirection(leaderRuntime, binding.Leader.Params.ShoulderPitchRange, binding.Leader.Params.ShoulderYawRange, binding.LastReachable, reachableExtra);
		SmoothBindDir(leaderRuntime.BindDirSmooth, leaderRuntime.BindDir, binding.BindDirDamping, deltaTime2);
		leaderRuntime.BindDirSmooth.Multiply(leaderRuntime.BendLength, leaderRuntime.BindVec);
		leaderRuntime.Shoulder.GetLocation().Addition(leaderRuntime.BindVec, leaderRuntime.BindPos);
		leaderRuntime.BindPos.Subtraction(followerRuntime.Shoulder.GetLocation(), followerRuntime.BindVec);
		followerRuntime.BindVec.GetUnsafeNormal(followerRuntime.BindDir);
		followerRuntime.BendLength = Math.Min(followerRuntime.MaxBendLength, followerRuntime.BindVec.Size());
		reachable = reachable && ClampBindDir(followerRuntime, binding.Follower.Params.PitchRange, binding.Follower.Params.YawRange, binding.LastReachable, reachableExtra2) && ClampShoulderDirection(followerRuntime, binding.Follower.Params.ShoulderPitchRange, binding.Follower.Params.ShoulderYawRange, binding.LastReachable, reachableExtra2);
		followerRuntime.BindDir.Multiply(followerRuntime.BendLength, followerRuntime.BindVec);
		followerRuntime.Shoulder.GetLocation().Addition(followerRuntime.BindVec, followerRuntime.BindPos);
		if (!reachable)
		{
			followerRuntime.BindPos.Subtraction(leaderRuntime.Shoulder.GetLocation(), leaderRuntime.BindVec);
			leaderRuntime.BindVec.GetUnsafeNormal(leaderRuntime.BindDir);
			reachable = ClampBindDir(leaderRuntime, binding.Leader.Params.PitchRange, binding.Leader.Params.YawRange, binding.LastReachable, reachableExtra) && ClampShoulderDirection(leaderRuntime, binding.Leader.Params.ShoulderPitchRange, binding.Leader.Params.ShoulderYawRange, binding.LastReachable, reachableExtra);
			if (!reachable)
			{
				leaderRuntime.BendLength = MathUtils.Instance.InterpTo(leaderRuntime.BendLength, Math.Min(leaderRuntime.MaxBendLength, leaderRuntime.BindVec.Size()), deltaTime, 0.005);
			}
			SmoothBindDir(leaderRuntime.BindDirSmooth, leaderRuntime.BindDir, binding.BindDirDamping, deltaTime2);
			leaderRuntime.BindDirSmooth.Multiply(leaderRuntime.BendLength, leaderRuntime.BindVec);
			leaderRuntime.Shoulder.GetLocation().Addition(leaderRuntime.BindVec, leaderRuntime.BindPos);
		}
		followerRuntime.BindPos.Subtraction(leaderRuntime.BindPos, binding.BindPosDelta);
		if (!reachable)
		{
			binding.Reachable = binding.Reachable && binding.BindPosDelta.Size() < (binding.LastReachable ? holdingHandsParams.BindDistanceReachable : holdingHandsParams.BindDistanceUnReachable);
		}
		CalLeaderHandTarget(leaderRuntime, binding.Down, binding.State == EBindingState.LeaderAnim);
		CalFollowerHandTarget(followerRuntime, leaderRuntime, holdingHandsParams.BindPosDistance, holdingHandsParams.HandMinAngle);
		bool flag = CheckBindingObstacle(binding);
		binding.Reachable = binding.Reachable && !flag;
		bool flag2 = CheckHeightReachable(binding);
		binding.Reachable &= flag2;
		if (binding.Reachable && (Debug || binding.Leader.Params.Debug))
		{
			UKismetSystemLibrary.DrawDebugLine((UObject)(object)GlobalData.World, leaderRuntime.BindPos.ToUeVectorOld(), leaderRuntime.HandPosTarget.ToUeVectorOld(), ColorUtils.LinearRed, 0f, 1f);
			UKismetSystemLibrary.DrawDebugLine((UObject)(object)GlobalData.World, followerRuntime.BindPos.ToUeVectorOld(), followerRuntime.HandPosTarget.ToUeVectorOld(), ColorUtils.LinearBlue, 0f, 1f);
			UWorld? world = GlobalData.World;
			FVector val = leaderRuntime.BindPos.ToUeVectorOld();
			FVector val2 = leaderRuntime.BindPos.ToUeVectorOld();
			FVector val3 = leaderRuntime.HandNormal.ToUeVectorOld();
			FVector val4 = (ref val3) * 10f;
			UKismetSystemLibrary.DrawDebugLine((UObject)(object)world, val, (ref val2) + (ref val4), ColorUtils.LinearRed, 0f, 1f);
		}
		leaderRuntime.RootAfterIk.InverseTransformPosition(leaderRuntime.HandPosTarget, leaderRuntime.IkTarget.Location);
		leaderRuntime.RootAfterIk.InverseTransformRotation(leaderRuntime.HandRotTarget, leaderRuntime.IkTarget.Rotation);
		followerRuntime.RootAfterIk.InverseTransformPosition(followerRuntime.HandPosTarget, followerRuntime.IkTarget.Location);
		followerRuntime.RootAfterIk.InverseTransformRotation(followerRuntime.HandRotTarget, followerRuntime.IkTarget.Rotation);
		if (binding.Reachable)
		{
			leaderRuntime.TargetAlpha = (followerRuntime.TargetAlpha = 1f);
		}
		else
		{
			leaderRuntime.TargetAlpha = (followerRuntime.TargetAlpha = 0f);
		}
		leaderRuntime.LerpAlphas(binding.Leader.Params.IkAlphaDamping, deltaTime2);
		followerRuntime.LerpAlphas(binding.Follower.Params.IkAlphaDamping, deltaTime2);
		if (binding.Reachable)
		{
			binding.ReachableTime += deltaTime;
			binding.UnReachableTime = 0.0;
		}
		else
		{
			binding.ReachableTime = 0.0;
			binding.UnReachableTime += deltaTime;
		}
	}

	private bool PrepareBindingRuntimeData(Binding binding)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		HandRuntime leaderRuntime = binding.LeaderRuntime;
		HandRuntime followerRuntime = binding.FollowerRuntime;
		bool isMsBody = TEnumAsByte<EBodyType>.op_Implicit(binding.Follower.ActorComp.CreatureData.GetModelConfig().体型类型) == EBodyType.FemaleMS;
		if (!PrepareRuntimeData(leaderRuntime, binding.Leader.AnimInstance, binding.Leader.SkelMesh, binding.Leader.Params, isLeader: true, isMsBody: false) || !PrepareRuntimeData(followerRuntime, binding.Follower.AnimInstance, binding.Follower.SkelMesh, binding.Follower.Params, isLeader: false, isMsBody))
		{
			return false;
		}
		binding.Down = GravityUtils.Instance.GetGravityDirectForActor(binding.Leader.ActorComp);
		followerRuntime.Shoulder.GetLocation().Subtraction(leaderRuntime.Shoulder.GetLocation(), binding.ShoulderDelta);
		double num = binding.ShoulderDelta.Size();
		binding.ShoulderDelta.Division(num, binding.ShoulderDeltaUnit);
		leaderRuntime.AnimBindPos.Subtraction(followerRuntime.Shoulder.GetLocation(), binding.FoShoulderToLeAnimBindPos);
		if (!binding.Updated)
		{
			leaderRuntime.BendLength = leaderRuntime.AnimBendLength;
			followerRuntime.BendLength = followerRuntime.AnimBendLength;
		}
		binding.Updated = true;
		return true;
	}

	private bool PrepareRuntimeData(HandRuntime runtime, UKuroAnimInstanceChar animInstance, USkeletalMeshComponent skelMesh, HoldingHandsParams @params, bool isLeader, bool isMsBody)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		EHandType handType = runtime.HandType;
		FName val = ((!isMsBody) ? RingFingerNames[handType] : RingFingerNamesMs[handType]);
		if (runtime.MaxBendLength == 0.0)
		{
			FName val2 = ShoulderNames[handType];
			FTransform defaultBoneComponentPoseByName = UKuroAnimLibrary.GetDefaultBoneComponentPoseByName(skelMesh, ref val2);
			FTransform defaultBoneComponentPoseByName2 = UKuroAnimLibrary.GetDefaultBoneComponentPoseByName(skelMesh, ref val);
			FVector location = defaultBoneComponentPoseByName2.GetLocation();
			FVector location2 = defaultBoneComponentPoseByName.GetLocation();
			FVector val3 = (ref location) - (ref location2);
			runtime.MaxBendLength = val3.Size();
		}
		runtime.CachedClavicle = ((UAnimInstance)animInstance).GetKuroCachedBoneTransform(ClavicleNames[handType]);
		runtime.CachedShoulder = ((UAnimInstance)animInstance).GetKuroCachedBoneTransform(ShoulderNames[handType]);
		runtime.CachedHand = ((UAnimInstance)animInstance).GetKuroCachedBoneTransform(HandNames[handType]);
		runtime.CachedRingFinger = ((UAnimInstance)animInstance).GetKuroCachedBoneTransform(val);
		if (!runtime.CachedClavicle.HasValue || !runtime.CachedShoulder.HasValue || !runtime.CachedHand.HasValue || !runtime.CachedRingFinger.HasValue)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)83, "[HoldingHandsUtils.PrepareRuntimeData] KuroCacheBones未正确配置BoneName", new ReadOnlySpan<(string, object)>(("AnimInstance", (object)animInstance)));
			return false;
		}
		Transform rootAfterIk = runtime.RootAfterIk;
		FTransform socketTransform = ((USceneComponent)skelMesh).GetSocketTransform(FNameUtil.GetDynamicFName("Root") ?? FNameUtil.EMPTY, (ERelativeTransformSpace)0);
		rootAfterIk.FromUeTransform(ref socketTransform);
		Transform clavicle = runtime.Clavicle;
		socketTransform = runtime.CachedClavicle.Value;
		clavicle.FromUeTransform(ref socketTransform);
		runtime.Clavicle.ComposeTransforms(runtime.RootAfterIk, runtime.Clavicle);
		Transform shoulder = runtime.Shoulder;
		socketTransform = runtime.CachedShoulder.Value;
		shoulder.FromUeTransform(ref socketTransform);
		runtime.Shoulder.ComposeTransforms(runtime.RootAfterIk, runtime.Shoulder);
		Transform hand = runtime.Hand;
		socketTransform = runtime.CachedHand.Value;
		hand.FromUeTransform(ref socketTransform);
		runtime.Hand.ComposeTransforms(runtime.RootAfterIk, runtime.Hand);
		Transform ringFinger = runtime.RingFinger;
		socketTransform = runtime.CachedRingFinger.Value;
		ringFinger.FromUeTransform(ref socketTransform);
		runtime.RingFinger.ComposeTransforms(runtime.RootAfterIk, runtime.RingFinger);
		runtime.Hand.InverseTransformPosition(runtime.RingFinger.GetLocation(), runtime.FingerLocalPos);
		runtime.Hand.InverseTransformRotation(runtime.RingFinger.GetRotation(), runtime.FingerLocalRot);
		runtime.FingerLocalPos.Y = (runtime.FingerLocalPos.Z = 0.0);
		if (isLeader)
		{
			Vector fingerLocalPos = runtime.FingerLocalPos;
			fingerLocalPos.X *= @params.LeaderBindPosScale;
		}
		else
		{
			Vector fingerLocalPos2 = runtime.FingerLocalPos;
			fingerLocalPos2.X *= @params.FollowerBindPosScale;
		}
		runtime.FingerOffsetSize = runtime.FingerLocalPos.X;
		runtime.Hand.TransformPosition(runtime.FingerLocalPos, runtime.AnimBindPos);
		runtime.AnimBindPos.Subtraction(runtime.Shoulder.GetLocation(), runtime.AnimBindVec);
		runtime.AnimBendLength = Math.Min(runtime.AnimBindVec.Size(), runtime.MaxBendLength);
		runtime.Hand.TransformVector(Vector.RightVectorProxy, runtime.AnimHandNormal);
		runtime.RingFinger.TransformVector(Vector.RightVectorProxy, runtime.AnimFingerNormal);
		runtime.Clavicle.TransformVector(Vector.RightVectorProxy, runtime.ClavicleDir);
		return true;
	}

	private void UpdateBindingReachable(Binding binding, double deltaTime)
	{
		HandRuntime leaderRuntime = binding.LeaderRuntime;
		HandRuntime followerRuntime = binding.FollowerRuntime;
		HoldingHandsParams holdingHandsParams = binding.Leader.Params;
		bool flag = binding.State == EBindingState.LeaderAnim;
		double num = binding.ShoulderDelta.Size();
		double num2 = 1.0 / (binding.LastReachable ? holdingHandsParams.ReachableDistanceScale : holdingHandsParams.UnReachableDistanceScale);
		double num3 = num * num2;
		double num4 = (flag ? leaderRuntime.AnimBendLength : leaderRuntime.MaxBendLength) + followerRuntime.MaxBendLength;
		double num5 = num3 - num4;
		if (flag)
		{
			num5 = binding.FoShoulderToLeAnimBindPos.Size() - followerRuntime.MaxBendLength;
		}
		binding.ToReachableDistance = num5;
		binding.Reachable = num5 < 0.0;
		ModifyBindingBendLength(binding, num3, deltaTime);
	}

	private void ModifyBindingBendLength(Binding binding, double requiredLength, double deltaTime)
	{
		HandRuntime leaderRuntime = binding.LeaderRuntime;
		HandRuntime followerRuntime = binding.FollowerRuntime;
		bool flag = binding.State == EBindingState.LeaderAnim;
		double num = leaderRuntime.AnimBendLength + followerRuntime.AnimBendLength;
		double num2 = (flag ? leaderRuntime.AnimBendLength : leaderRuntime.MaxBendLength);
		double num3 = num2 + followerRuntime.MaxBendLength;
		bool flag2 = requiredLength <= num;
		bool flag3 = !flag2 && requiredLength <= num3;
		if (flag)
		{
			double num4 = binding.FoShoulderToLeAnimBindPos.Size();
			flag2 = num4 <= followerRuntime.AnimBendLength;
			flag3 = !flag2 && num4 <= followerRuntime.MaxBendLength;
		}
		double bendLength = followerRuntime.AnimBendLength;
		double bendLength2 = leaderRuntime.AnimBendLength;
		if (flag2)
		{
			double num5 = Vector.DotProduct(binding.ShoulderDelta, binding.Down);
			double val = 1.0 - Math.Pow(Math.Abs(num5 / binding.ShoulderDelta.Size()), 2.0);
			val = Math.Max(val, 0.2);
			double num6 = num - requiredLength;
			if (num5 > 0.0)
			{
				bendLength = Math.Max(followerRuntime.AnimBendLength * val, followerRuntime.AnimBendLength - num6);
			}
			else
			{
				bendLength2 = Math.Max(leaderRuntime.AnimBendLength * val, leaderRuntime.AnimBendLength - num6);
			}
		}
		else if (flag3)
		{
			double num7 = requiredLength - num;
			if (!flag)
			{
				double num8 = leaderRuntime.MaxBendLength - leaderRuntime.AnimBendLength;
				double num9 = followerRuntime.MaxBendLength - followerRuntime.AnimBendLength;
				double num10 = num7 * (num8 / (num8 + num9));
				double num11 = num7 * (num9 / (num8 + num9));
				bendLength = followerRuntime.AnimBendLength + num11;
				bendLength2 = leaderRuntime.AnimBendLength + num10;
			}
			else
			{
				bendLength = followerRuntime.AnimBendLength + num7;
			}
		}
		else
		{
			bendLength2 = num2 * 0.95;
			bendLength = followerRuntime.MaxBendLength * 0.95;
		}
		leaderRuntime.BendLength = bendLength2;
		followerRuntime.BendLength = bendLength;
	}

	private bool SolveTriangle(Vector abUnit, double abSize, double acSize, double bcSize, Vector vert, Vector @out)
	{
		if (abSize > acSize + bcSize)
		{
			return false;
		}
		double num = MathUtils.Instance.Clamp((acSize * acSize + abSize * abSize - bcSize * bcSize) / (2.0 * acSize * abSize), -1.0, 1.0);
		double num2 = Math.Sqrt(1.0 - num * num);
		Vector.CrossProduct(abUnit, vert, TempVector);
		Vector.CrossProduct(abUnit, TempVector, TempVector);
		TempVector.Normalize(9.99999993922529E-09);
		TempVector.Multiply((0.0 - num2) * acSize, TempVector);
		abUnit.Multiply(num * acSize, TempVector2);
		TempVector2.Addition(TempVector, @out);
		return true;
	}

	private void SmoothBindDir(Vector inBindDir, Vector bindDirTarget, double damping, double deltaTime)
	{
		if (inBindDir.IsZero() || damping == 0.0)
		{
			inBindDir.DeepCopy(bindDirTarget);
			return;
		}
		inBindDir.X = MathUtils.Instance.InterpTo(inBindDir.X, bindDirTarget.X, deltaTime, 1.0 / damping);
		inBindDir.Y = MathUtils.Instance.InterpTo(inBindDir.Y, bindDirTarget.Y, deltaTime, 1.0 / damping);
		inBindDir.Z = MathUtils.Instance.InterpTo(inBindDir.Z, bindDirTarget.Z, deltaTime, 1.0 / damping);
		inBindDir.Normalize(9.99999993922529E-09);
	}

	private bool ClampBindDir(HandRuntime runtime, HoldingHandsRange pitchRange, HoldingHandsRange yawRange, bool lastReachable, float reachableExtra)
	{
		float num = pitchRange.Min;
		float num2 = pitchRange.Max;
		float num3 = yawRange.Min;
		float num4 = yawRange.Max;
		if (lastReachable)
		{
			num -= reachableExtra;
			num2 += reachableExtra;
			num3 -= reachableExtra;
			num4 += reachableExtra;
		}
		runtime.RootAfterIk.InverseTransformVector(runtime.BindDir, runtime.BindDirRootSpace);
		if (runtime.HandType == EHandType.Right)
		{
			runtime.BindDirRootSpace.X = 0.0 - runtime.BindDirRootSpace.X;
		}
		runtime.BindDirRootSpace.ToOrientationRotator((IRotator)(object)runtime.BindDirRsEuler);
		bool num5 = runtime.BindDirRsEuler.Pitch < num || runtime.BindDirRsEuler.Pitch > num2 || runtime.BindDirRsEuler.Yaw < num3 || runtime.BindDirRsEuler.Yaw > num4;
		runtime.BindDirRsEuler.Pitch = MathUtils.Instance.Clamp(runtime.BindDirRsEuler.Pitch, num, num2);
		runtime.BindDirRsEuler.Yaw = MathUtils.Instance.Clamp(runtime.BindDirRsEuler.Yaw, num3, num4);
		runtime.BindDirRsEuler.Vector(runtime.BindDirRootSpace);
		if (runtime.HandType == EHandType.Right)
		{
			runtime.BindDirRootSpace.X = 0.0 - runtime.BindDirRootSpace.X;
		}
		runtime.RootAfterIk.TransformVector(runtime.BindDirRootSpace, runtime.BindDir);
		return !num5;
	}

	private bool ClampShoulderDirection(HandRuntime runtime, HoldingHandsRange pitchRange, HoldingHandsRange yawRange, bool lastReachable, float reachableExtra)
	{
		float num = pitchRange.Min;
		float num2 = pitchRange.Max;
		float num3 = yawRange.Min;
		float num4 = yawRange.Max;
		if (lastReachable)
		{
			num -= reachableExtra;
			num2 += reachableExtra;
			num3 -= reachableExtra;
			num4 += reachableExtra;
		}
		float num5 = num;
		float num6 = num2;
		if (runtime.HandType == EHandType.Right)
		{
			num = 0f - num6;
			num2 = 0f - num5;
		}
		Quat.FindBetweenVectors(runtime.AnimBindVec, runtime.BindDir, runtime.BindDirDeltaRot);
		runtime.Shoulder.GetRotation().RotateVector(Vector.ForwardVectorProxy, runtime.ShoulderDir);
		Quat.FindBetweenVectors(runtime.ShoulderDir, runtime.AnimBindVec, runtime.ArmDeltaRot);
		runtime.BindDirDeltaRot.RotateVector(runtime.ShoulderDir, runtime.ShoulderDir);
		runtime.Clavicle.InverseTransformVector(runtime.ShoulderDir, runtime.ShoulderDirLocal);
		runtime.ShoulderDirLocal.ToOrientationRotator((IRotator)(object)runtime.ShoulderLocalEuler);
		bool num7 = runtime.ShoulderLocalEuler.Pitch < num || runtime.ShoulderLocalEuler.Pitch > num2 || runtime.ShoulderLocalEuler.Yaw < num3 || runtime.ShoulderLocalEuler.Yaw > num4;
		runtime.ShoulderLocalEuler.Pitch = MathUtils.Instance.Clamp(runtime.ShoulderLocalEuler.Pitch, num, num2);
		runtime.ShoulderLocalEuler.Yaw = MathUtils.Instance.Clamp(runtime.ShoulderLocalEuler.Yaw, num3, num4);
		runtime.ShoulderLocalEuler.Vector(runtime.ShoulderDirLocal);
		runtime.Clavicle.TransformVector(runtime.ShoulderDirLocal, runtime.ShoulderDir);
		runtime.ArmDeltaRot.RotateVector(runtime.ShoulderDir, runtime.BindDir);
		runtime.BindDir.Normalize(9.99999993922529E-09);
		return !num7;
	}

	private void GetLeaderHandNormal(Vector targetDir, Vector right, Vector down, Vector animNormal, Vector @out)
	{
		Vector.CrossProduct(targetDir, down, @out);
		@out.Normalize(9.99999993922529E-09);
		@out.MultiplyEqual(-1.0);
		Vector.CrossProduct(right, down, TempVector);
		TempVector.MultiplyEqual(-1.0);
		if (Vector.DotProduct(targetDir, TempVector) > 0.0)
		{
			double num = Vector.DotProduct(@out, right);
			right.Multiply(num * 2.0, TempVector2);
			@out.SubtractionEqual(TempVector2);
		}
		double num2 = Vector.DotProduct(@out, animNormal);
		if (num2 < 0.0)
		{
			animNormal.GetSafeNormal(TempVector2, 9.99999993922529E-09);
			TempVector2.MultiplyEqual(num2 * 2.0);
			@out.SubtractionEqual(TempVector2);
		}
		Vector.Lerp(animNormal, @out, 0.5, @out);
	}

	private void CalLeaderHandTarget(HandRuntime runtime, Vector gravity, bool useLeaderAnim)
	{
		if (useLeaderAnim)
		{
			runtime.HandNormal = runtime.AnimHandNormal;
		}
		else
		{
			GetLeaderHandNormal(runtime.BindVec, runtime.ClavicleDir, gravity, runtime.AnimFingerNormal, runtime.FingerNormal);
			runtime.FingerLocalRot.UnRotateVector(runtime.FingerNormal, runtime.HandNormal);
		}
		Quat.FindBetweenVectors(runtime.AnimBindVec, runtime.BindVec, runtime.BindDirDeltaRot);
		runtime.AnimBindPos.Subtraction(runtime.Hand.GetLocation(), TempVector);
		runtime.BindDirDeltaRot.RotateVector(TempVector, TempVector);
		runtime.BindPos.Subtraction(TempVector, runtime.HandPosTarget);
		TempVector.CrossProduct(runtime.HandNormal, TempVector2);
		MathUtils.Instance.LookRotationForwardFirst(TempVector, TempVector2, (object)runtime.HandRotTarget);
	}

	private void CalFollowerHandTarget(HandRuntime foRuntime, HandRuntime leRuntime, double bindPosDistance, double minAngle)
	{
		leRuntime.FingerNormal.Multiply(-1.0, foRuntime.FingerNormal);
		foRuntime.FingerLocalRot.UnRotateVector(foRuntime.FingerNormal, foRuntime.HandNormal);
		foRuntime.FingerNormal.Multiply(bindPosDistance, TempVector);
		foRuntime.BindPos.Addition(TempVector, foRuntime.BindPos);
		leRuntime.FingerNormal.Multiply(Vector.DotProduct(foRuntime.BindVec, leRuntime.FingerNormal), TempVector);
		foRuntime.BindVec.Subtraction(TempVector, foRuntime.BindVecOnNormal);
		foRuntime.BindVecOnNormal.Normalize(9.99999993922529E-09);
		leRuntime.FingerNormal.Multiply(Vector.DotProduct(leRuntime.BindVec, leRuntime.FingerNormal), TempVector);
		leRuntime.BindVec.Subtraction(TempVector, leRuntime.BindVecOnNormal);
		leRuntime.BindVecOnNormal.Normalize(9.99999993922529E-09);
		double num = Math.Acos(Vector.DotProduct(leRuntime.BindVecOnNormal, foRuntime.BindVecOnNormal));
		Vector.CrossProduct(leRuntime.BindVecOnNormal, foRuntime.BindVecOnNormal, TempVector);
		if (Vector.DotProduct(TempVector, leRuntime.FingerNormal) < 0.0)
		{
			num = 0.0 - num;
		}
		double num2 = minAngle * 0.01745329238474369;
		num = ((!(num < 0.0)) ? Math.Max(num2, num) : Math.Min(0.0 - num2, num));
		Quat.ConstructorByAxisAngle(leRuntime.FingerNormal, (float)num, TempQuat);
		leRuntime.BindPos.Subtraction(leRuntime.HandPosTarget, TempVector);
		TempQuat.RotateVector(TempVector, TempVector);
		TempVector.Normalize(9.99999993922529E-09);
		TempVector.MultiplyEqual(foRuntime.FingerOffsetSize);
		foRuntime.BindPos.Subtraction(TempVector, foRuntime.HandPosTarget);
		TempVector.CrossProduct(foRuntime.HandNormal, TempVector2);
		MathUtils.Instance.LookRotationForwardFirst(TempVector, TempVector2, (object)foRuntime.HandRotTarget);
	}

	private bool CheckBindingObstacle(Binding binding)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		CharacterHoldingHandsComponent leader = binding.Leader;
		if (leader == null)
		{
			return false;
		}
		if (leader.TraceElement == null)
		{
			leader.CreateTraceElement();
		}
		UTraceSphereElement traceElement = leader.TraceElement;
		bool flag = Debug || leader.Params.Debug;
		((UTraceBaseElement)traceElement).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)traceElement).ActorsToIgnore.Add(item);
		}
		((UTraceBaseElement)traceElement).WorldContextObject = (UObject)(object)GlobalData.World;
		Vector handPosTarget = binding.LeaderRuntime.HandPosTarget;
		Vector handPosTarget2 = binding.FollowerRuntime.HandPosTarget;
		WorldOrigin = UGameplayStatics.GetWorldOriginLocation((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.World));
		FVector val = new FVector((float)WorldOrigin.X, (float)WorldOrigin.Y, (float)WorldOrigin.Z);
		TempVector.FromUeVector(ref val);
		TempVector.AdditionEqual(handPosTarget);
		TempVector2.FromUeVector(ref val);
		TempVector2.AdditionEqual(handPosTarget2);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)traceElement, (IVector)(object)TempVector);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)traceElement, (IVector)(object)TempVector2);
		bool flag2 = TraceElementCommon.Instance.SphereTrace(traceElement, "CharacterHoldingHandsComponent.CheckBindingObstacle");
		if (flag2 & flag)
		{
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, TempVector.ToUeVector(false), TempVector2.ToUeVector(false), ColorUtils.LinearRed, 0f, 1f);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)83, "[HoldingHandsUtils] CheckBindingObstacle", default(ReadOnlySpan<(string, object)>));
		}
		return flag2;
	}

	private bool CheckHeightReachable(Binding binding)
	{
		CharacterActorComponent actorComp = binding.Leader.ActorComp;
		CharacterActorComponent actorComp2 = binding.Follower.ActorComp;
		Vector actorLocationProxy = actorComp.ActorLocationProxy;
		Vector actorLocationProxy2 = actorComp2.ActorLocationProxy;
		Vector tempVector = TempVector;
		actorLocationProxy.Subtraction(actorLocationProxy2, tempVector);
		Vector gravityDirectForActor = GravityUtils.Instance.GetGravityDirectForActor(actorComp);
		double num = Math.Abs(Vector.DotProduct(tempVector, gravityDirectForActor));
		double num2 = Math.Min(actorComp.HalfHeight, actorComp2.HalfHeight);
		Vector tempVector2 = TempVector;
		binding.LeaderRuntime.Shoulder.GetLocation().Subtraction(binding.FollowerRuntime.Shoulder.GetLocation(), tempVector2);
		double num3 = Math.Abs(Vector.DotProduct(tempVector2, gravityDirectForActor));
		double num4 = (binding.LastReachable ? binding.Leader.Params.ShoulderDeltaHeightReachable : binding.Leader.Params.ShoulderDeltaHeightUnReachable);
		if (num < num2)
		{
			return num3 < num4;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HoldingHandsUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HoldingHandsUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
