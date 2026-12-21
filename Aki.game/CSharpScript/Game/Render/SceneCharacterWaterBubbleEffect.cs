using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Render;

internal sealed class SceneCharacterWaterBubbleEffect
{
	private const string CHARACTER_WATER_TAG = "行为状态.位置状态.水中";

	private const string MECH_WATER_TAG = "角色.机甲通用.状态.水中";

	private const string EFFECT_PATH = "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_FX_BodyBubbles.DA_FX_BodyBubbles";

	private const float RETRY_INTERVAL_SECONDS = 1f;

	private const int WATER_SURFACE_QUERY_INTERVAL_FRAMES = 3;

	private const double MAX_WATER_HIT_XY_DISTANCE = 100.0;

	private readonly EffectParameterNiagara WaterSurfaceParameters = new EffectParameterNiagara();

	private double WaterSurfaceWorldZ;

	private bool WaterSurfaceValid;

	private int WaterSurfaceQueryFramesRemaining;

	private TsBaseCharacter? Owner;

	private BaseTagComponent? TagComponent;

	private USkeletalMeshComponent? MeshComponent;

	private USkeletalMesh? MeshAsset;

	private int Handle;

	private int Generation;

	private float RetryRemaining;

	public void Update(TsBaseCharacter? owner, float deltaSeconds)
	{
		if (owner == null || !((UnrealObject)owner).IsValid() || owner != Global.BaseCharacter)
		{
			Reset();
			return;
		}
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		USkeletalMeshComponent mesh = ((ACharacter)owner).Mesh;
		USkeletalMesh val = ((mesh != null && ((UnrealObject)mesh).IsValid()) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null);
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid || !IsInWater(baseTagComponent) || val == null || !((UnrealObject)val).IsValid())
		{
			Reset();
			return;
		}
		if (Owner != owner || TagComponent != baseTagComponent || MeshComponent != mesh || MeshAsset != val)
		{
			Reset();
			Owner = owner;
			TagComponent = baseTagComponent;
			MeshComponent = mesh;
			MeshAsset = val;
		}
		if (EffectSystem.Instance.IsValid(Handle))
		{
			UpdateWaterSurfaceParameters(owner, Handle, forceRefresh: false);
			return;
		}
		RetryRemaining = Math.Max(0f, RetryRemaining - Math.Max(0f, deltaSeconds));
		if (!(RetryRemaining > 0f))
		{
			RetryRemaining = 1f;
			SpawnEffect(owner, mesh);
		}
	}

	private void UpdateWaterSurfaceParameters(TsBaseCharacter owner, int handle, bool forceRefresh)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (forceRefresh || WaterSurfaceQueryFramesRemaining <= 0)
		{
			FVectorDouble point = ((AActor)owner).D_K2_GetActorLocation();
			WaterSurfaceWorldZ = 0.0;
			WaterSurfaceValid = false;
			if (double.IsFinite(point.X) && double.IsFinite(point.Y) && double.IsFinite(point.Z) && WaterUtils.TryGetWaterDepth(in point, out var waterDepth) && float.IsFinite(waterDepth))
			{
				WaterSurfaceWorldZ = point.Z + (double)waterDepth;
				UActorComponent componentByClass = ((AActor)owner).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
				UKuroEnviInteractionComponent val = (UKuroEnviInteractionComponent)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
				if (val != null && val.bUpdateWaterEID)
				{
					FKuroEnviInteractionData enviInteractionData = val.GetEnviInteractionData();
					if (enviInteractionData != null && enviInteractionData.bTraceWater)
					{
						FVector hitWaterLocationWithOffset = enviInteractionData.HitWaterLocationWithOffset;
						double num = (double)hitWaterLocationWithOffset.X - point.X;
						double num2 = (double)hitWaterLocationWithOffset.Y - point.Y;
						if (float.IsFinite(hitWaterLocationWithOffset.Z) && num * num + num2 * num2 <= 10000.0)
						{
							WaterSurfaceWorldZ = hitWaterLocationWithOffset.Z;
						}
					}
				}
				WaterSurfaceValid = double.IsFinite(WaterSurfaceWorldZ);
			}
			WaterSurfaceQueryFramesRemaining = 2;
		}
		else
		{
			WaterSurfaceQueryFramesRemaining--;
		}
		float num3 = 0f;
		bool flag = WaterSurfaceValid;
		if (flag)
		{
			num3 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)owner, new FVectorDouble(0.0, 0.0, WaterSurfaceWorldZ)).Z;
			flag = float.IsFinite(num3);
		}
		List<(FName, float)> list = WaterSurfaceParameters.UserParameterFloat;
		if (list == null)
		{
			list = new List<(FName, float)>
			{
				(FNameUtil.GetDynamicFName("WaterSurfaceHeight").Value, 0f),
				(FNameUtil.GetDynamicFName("WaterSurfaceValid").Value, 0f)
			};
			WaterSurfaceParameters.UserParameterFloat = list;
		}
		list[0] = (list[0].Item1, flag ? num3 : 0f);
		list[1] = (list[1].Item1, flag ? 1f : 0f);
		EffectSystem.Instance.SetEffectParameterNiagara(handle, WaterSurfaceParameters);
	}

	private static bool IsInWater(BaseTagComponent tagComponent)
	{
		if (!HasTag(tagComponent, "行为状态.位置状态.水中"))
		{
			return HasTag(tagComponent, "角色.机甲通用.状态.水中");
		}
		return true;
	}

	private static bool HasTag(BaseTagComponent tagComponent, string tagName)
	{
		if (GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}

	private bool IsCurrentTarget(int generation)
	{
		if (generation == Generation && Owner != null && ((UnrealObject)Owner).IsValid() && Owner == Global.BaseCharacter)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && ((EntityComponent)tagComponent).Valid)
			{
				CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
				object obj;
				if (characterActorComponent == null)
				{
					obj = null;
				}
				else
				{
					Entity entity = ((EntityComponent)characterActorComponent).Entity;
					obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
				}
				if (obj == TagComponent && IsInWater(TagComponent) && MeshComponent != null && ((UnrealObject)MeshComponent).IsValid() && ((ACharacter)Owner).Mesh == MeshComponent && MeshAsset != null && ((UnrealObject)MeshAsset).IsValid())
				{
					return ((USkinnedMeshComponent)MeshComponent).SkeletalMesh == MeshAsset;
				}
			}
		}
		return false;
	}

	private void SpawnEffect(TsBaseCharacter owner, USkeletalMeshComponent mesh)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int generation = ++Generation;
		EffectSystem instance = EffectSystem.Instance;
		TsBaseCharacter worldContext = owner;
		Nullable transform = ((USceneComponent)mesh).D_K2_GetComponentToWorld();
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		int num = instance.SpawnEffect((UObject?)(object)worldContext, in transform, "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_FX_BodyBubbles.DA_FX_BodyBubbles", "[SceneCharacterWaterBubbleEffect.SpawnEffect]", new SkeletalMeshEffectContext((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id, (UObject?)(object)owner)
		{
			SkeletalMeshComp = mesh
		}, EEffectType.Fight, null, null, (int effectId) =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (!IsCurrentTarget(generation))
			{
				StopEffect(effectId);
			}
			else
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(effectId);
				if (!effectActor.HasValue)
				{
					StopEffect(effectId);
				}
				else
				{
					effectActor.K2_AttachToComponent((USceneComponent?)(object)mesh, null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
					UpdateWaterSurfaceParameters(owner, effectId, forceRefresh: true);
				}
			}
		}, prepare: false, forceCreateActor: true);
		if (IsCurrentTarget(generation) && EffectSystem.Instance.IsValid(num))
		{
			Handle = num;
		}
		else
		{
			StopEffect(num);
		}
	}

	private static void StopEffect(int handle)
	{
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.StopEffectById(handle, "[SceneCharacterWaterBubbleEffect.StopEffect]", immediately: true);
		}
	}

	public void Reset()
	{
		Generation++;
		int handle = Handle;
		Handle = 0;
		Owner = null;
		TagComponent = null;
		MeshComponent = null;
		MeshAsset = null;
		RetryRemaining = 0f;
		WaterSurfaceWorldZ = 0.0;
		WaterSurfaceValid = false;
		WaterSurfaceQueryFramesRemaining = 0;
		StopEffect(handle);
	}
}
