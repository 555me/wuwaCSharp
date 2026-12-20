using System;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public sealed class Formation3DMipRequest
{
	private readonly UiModelActorComponent? Actor;

	private readonly TArray<USkeletalMeshComponent>? EffectComponents;

	private readonly TargetMipRequest Request;

	public Formation3DMipRequest(UiModelActorComponent actor, TArray<USkeletalMesh> meshes, string context)
	{
		Actor = actor;
		Request = new TargetMipRequest(meshes, context, ResolveFormationView, ResolveComponents);
	}

	public Formation3DMipRequest(TArray<USkeletalMeshComponent> components, TArray<USkeletalMesh> meshes, string context)
	{
		EffectComponents = components;
		Request = new TargetMipRequest(meshes, context, ResolveFormationView, ResolveComponents);
	}

	public int Poll()
	{
		return Request.Poll();
	}

	private static TargetMipRequestView? ResolveFormationView()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		UiCameraModel instance = UiCameraModel.Instance;
		UiCameraHandleData uiCameraHandleData = instance?.CurrentHandle;
		UCineCameraComponent val = instance?.UiCamera?.CineCameraComponent;
		string text = uiCameraHandleData?.GetViewName();
		bool flag = text == EUiViewName.Formation3DView.ToString();
		bool flag2 = FormationDefine.FormationPositionToCameraRecord.TryGetValue(UiSceneManager.Instance.SelectFormationPosition, out string value) && text == value;
		if (uiCameraHandleData == null || (!flag && !flag2) || val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		FVectorDouble targetLocation = uiCameraHandleData.GetTargetLocation();
		FRotator targetRotation = uiCameraHandleData.GetTargetRotation();
		FVectorDouble targetArmOffsetLocation = uiCameraHandleData.GetTargetArmOffsetLocation();
		bool displayStateVerified = (flag2 ? Formation3DNearMipPreload.IsTargetCameraVerified(uiCameraHandleData) : (!instance.IsPlayingAnimation() && !instance.IsPlayingBlendInSequence() && !uiCameraHandleData.GetTargetArmCollisionTest()));
		return new TargetMipRequestView
		{
			Camera = (UCameraComponent)(object)val,
			Root = new FVector((float)targetLocation.X, (float)targetLocation.Y, (float)targetLocation.Z),
			Rotation = targetRotation,
			ArmOffset = new FVector((float)targetArmOffsetLocation.X, (float)targetArmOffsetLocation.Y, (float)targetArmOffsetLocation.Z),
			ArmRotation = uiCameraHandleData.GetTargetArmOffsetRotation(),
			ArmLength = uiCameraHandleData.GetTargetArmLength(),
			FieldOfView = uiCameraHandleData.GetTargetFieldOfView(),
			DisplayStateVerified = displayStateVerified
		};
	}

	private TArray<USkeletalMeshComponent>? ResolveComponents()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TArray<USkeletalMeshComponent> components = new TArray<USkeletalMeshComponent>();
		if (EffectComponents != null)
		{
			Enumerator<USkeletalMeshComponent> enumerator = EffectComponents.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					USkeletalMeshComponent current = enumerator.Current;
					if (!((UnrealObject)current).IsValid())
					{
						return null;
					}
					Add(current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		Add(Actor?.MainMeshComponent);
		if (Actor?.ChildMeshComponentList != null)
		{
			foreach (USkeletalMeshComponent childMeshComponent in Actor.ChildMeshComponentList)
			{
				Add(childMeshComponent);
			}
		}
		if (Actor?.DecorationMeshComponentList != null)
		{
			foreach (USkeletalMeshComponent decorationMeshComponent in Actor.DecorationMeshComponentList)
			{
				Add(decorationMeshComponent);
			}
		}
		return components;
		void Add(USkeletalMeshComponent? component)
		{
			if (component != null && ((UnrealObject)component).IsValid())
			{
				components.Add(component);
			}
		}
	}

	public void Release()
	{
		if (Request.RequestHandle >= 0)
		{
			Request.Release();
		}
	}
}
