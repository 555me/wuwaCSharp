using System;
using UnrealEngine;

public sealed class TargetMipRequest
{
	private readonly Func<TargetMipRequestView?> ResolveView;

	private readonly Func<TArray<USkeletalMeshComponent>?> ResolveComponents;

	private readonly TArray<USkeletalMesh> Meshes;

	private readonly long StartedAt = Environment.TickCount64;

	private int Handle;

	public int RequestHandle => Handle;

	public TargetMipRequest(TArray<USkeletalMesh> meshes, string context, Func<TargetMipRequestView?> resolveView, Func<TArray<USkeletalMeshComponent>?> resolveComponents)
	{
		Meshes = meshes;
		ResolveView = resolveView;
		ResolveComponents = resolveComponents;
		Handle = UKuroMeshDemandPredictionFunctionLibrary.BeginFormationMipRequest(context);
	}

	public int Poll()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Handle < 0)
		{
			return -1;
		}
		if (UKismetSystemLibrary.GetConsoleVariableIntValue("r.Streaming.KuroMipStreamer") == 0 || UKismetSystemLibrary.GetConsoleVariableIntValue("r.TextureStreaming") == 0)
		{
			return -1;
		}
		TargetMipRequestView targetMipRequestView = ResolveView();
		if (targetMipRequestView != null)
		{
			UCameraComponent camera = targetMipRequestView.Camera;
			if (camera != null && ((UnrealObject)camera).IsValid())
			{
				TArray<USkeletalMeshComponent> val = ResolveComponents();
				if (val == null)
				{
					return -1;
				}
				return UKuroMeshDemandPredictionFunctionLibrary.UpdateFormationMipRequest(Handle, ref val, ref Meshes, targetMipRequestView.Camera, targetMipRequestView.Root, targetMipRequestView.Rotation, targetMipRequestView.ArmOffset, targetMipRequestView.ArmRotation, targetMipRequestView.ArmLength, targetMipRequestView.FieldOfView, targetMipRequestView.DisplayStateVerified);
			}
		}
		if (Environment.TickCount64 - StartedAt <= 30000)
		{
			return 0;
		}
		return -1;
	}

	public void Release()
	{
		if (Handle >= 0)
		{
			UKuroMeshDemandPredictionFunctionLibrary.EndFormationMipRequest(Handle);
			Handle = -1;
		}
	}
}
