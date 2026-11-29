using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharGrassInteraction : CharRenderBase
{
	public UKuroGrassInteractionSphereComponent? GrassInteractionComponent;

	public bool Enabled = true;

	public bool IsOnMobile;

	public UCapsuleComponent? OwnerCapsule;

	public USkeletalMeshComponent? OwnerSkeletal;

	public Nullable BaseBias;

	private float AverageBoneHeight;

	private bool NeedBoneMotion;

	public readonly float InteractionDefaultRadius = 70f;

	public readonly FVector InteractionDefaultBias = new FVector(0f, 0f, 70f);

	private double GetRefBoneHeight()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = ((USceneComponent)OwnerSkeletal).D_GetSocketTransform(new FName("Bip001Head"), (ERelativeTransformSpace)2);
		return val.GetLocation().Z;
	}

	public void SetEnabled(bool enabled)
	{
		Enabled = enabled;
		if (GrassInteractionComponent != null)
		{
			GrassInteractionComponent.bEnabled = enabled;
		}
	}

	public void SetConfig(PDA_InteractionPlayerConfig_C? config)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (config != null && !IsOnMobile)
		{
			float 植被交互半径 = config.植被交互半径;
			FVector 植被交互相对位置 = config.植被交互相对位置;
			bool 启用植被交互 = config.启用植被交互;
			UpdateInteraction(植被交互半径, 植被交互相对位置, 启用植被交互);
		}
	}

	private void UpdateInteraction(float radius, FVector bias, bool enabled)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (IsOnMobile)
		{
			return;
		}
		AActor cachedOwner = RenderComponent.GetCachedOwner();
		if (cachedOwner != null)
		{
			if (cachedOwner is TsBaseCharacter tsBaseCharacter)
			{
				OwnerCapsule = ((ACharacter)tsBaseCharacter).CapsuleComponent;
				OwnerSkeletal = ((ACharacter)tsBaseCharacter).Mesh;
			}
			else if (cachedOwner is TsBaseVehicle tsBaseVehicle)
			{
				OwnerCapsule = ((ACharacter)tsBaseVehicle).CapsuleComponent;
				OwnerSkeletal = ((ACharacter)tsBaseVehicle).Mesh;
			}
		}
		if (OwnerCapsule == null || OwnerSkeletal == null)
		{
			return;
		}
		ECharacterRenderingType? renderType = GetRenderingComponent().GetRenderType();
		bool flag;
		if (renderType.HasValue)
		{
			ECharacterRenderingType valueOrDefault = renderType.GetValueOrDefault();
			if (valueOrDefault <= ECharacterRenderingType.RemotePlayer)
			{
				flag = true;
				goto IL_009a;
			}
		}
		flag = false;
		goto IL_009a;
		IL_009a:
		if (flag && ((USkinnedMeshComponent)OwnerSkeletal).GetBoneIndex(new FName("Bip001Head")) != -1)
		{
			AverageBoneHeight = (float)GetRefBoneHeight();
			NeedBoneMotion = true;
		}
		BaseBias = new FVector(bias.X, bias.Y, bias.Z - OwnerCapsule.CapsuleHalfHeight);
		if (GrassInteractionComponent == null)
		{
			AActor owner = ((UActorComponent)GetRenderingComponent()).GetOwner();
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroGrassInteractionSphereComponent.StaticClass());
			FVector value = BaseBias.Value;
			FTransform val2 = new FTransform(ref value);
			UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, default(FName));
			GrassInteractionComponent = (UKuroGrassInteractionSphereComponent?)(object)((val3 is UKuroGrassInteractionSphereComponent) ? val3 : null);
		}
		GrassInteractionComponent.Radius = radius;
		GrassInteractionComponent.bEnabled = enabled;
		Enabled = enabled;
		UpdateForAimisi();
	}

	public override void Start()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		IsOnMobile = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)GlobalData.World) == 0;
		if (IsOnMobile)
		{
			OnInitSuccess();
			return;
		}
		if (RenderComponent.InteractionConfig != null)
		{
			SetConfig(RenderComponent.InteractionConfig);
		}
		else
		{
			UpdateInteraction(InteractionDefaultRadius, InteractionDefaultBias, enabled: true);
		}
		OnInitSuccess();
	}

	public override void Update()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOnMobile && GrassInteractionComponent != null && NeedBoneMotion)
		{
			float num = (float)GetRefBoneHeight();
			AverageBoneHeight = AverageBoneHeight * 0.9f + num * 0.1f;
			float num2 = num - AverageBoneHeight;
			if (num2 < -10f)
			{
				num2 = -10f;
			}
			FVectorDouble val = new FVectorDouble((double)BaseBias.Value.X, (double)BaseBias.Value.Y, (double)BaseBias.Value.Z + (double)num2 * 3.0);
			FHitResult val2 = new FHitResult();
			((USceneComponent)GrassInteractionComponent).D_K2_SetRelativeLocation(val, false, ref val2, false);
		}
	}

	public override void PostBodyInfoRuntimeInit(FName bodyName)
	{
		UpdateForAimisi();
	}

	public void UpdateForAimisi()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (GrassInteractionComponent == null)
		{
			return;
		}
		USkeletalMeshComponent? ownerSkeletal = OwnerSkeletal;
		USkeletalMesh val = ((ownerSkeletal != null) ? ((USkinnedMeshComponent)ownerSkeletal).SkeletalMesh : null);
		if (val != null)
		{
			string name = ((UnrealUObject)val).GetName();
			if (name == "R2T1AimisiGDMd10011")
			{
				GrassInteractionComponent.Radius = 150f;
				AverageBoneHeight = (float)GetRefBoneHeight();
				BaseBias = new FVector(0f, 0f, -7f);
			}
			else if (name == "R2T1AimisiMd10011")
			{
				GrassInteractionComponent.Radius = 70f;
				AverageBoneHeight = (float)GetRefBoneHeight();
				OwnerCapsule.CapsuleHalfHeight = 77f;
				BaseBias = new FVector(0f, 0f, -7f);
			}
		}
	}

	public override void Destroy()
	{
		if (GrassInteractionComponent != null)
		{
			AActor owner = ((UActorComponent)GrassInteractionComponent).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyComponent((UActorComponent)(object)GrassInteractionComponent);
			}
		}
	}

	public override string GetStatName()
	{
		return "CharGrassInteraction";
	}

	public override int GetComponentId()
	{
		return 11;
	}

	public CharGrassInteraction()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}
}
