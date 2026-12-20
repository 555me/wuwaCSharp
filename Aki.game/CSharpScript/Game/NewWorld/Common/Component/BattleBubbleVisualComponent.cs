using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public sealed class BattleBubbleVisualComponent : EntityComponent, IStaticVariableResetter
{
	private const string MPC_PATH = "/Game/Aki/Render/RuntimeBP/PCG/EasyWater/System/Materials/ParameterCollections/MPC_EasyWaterscape.MPC_EasyWaterscape";

	private const string MESH_PATH = "/Game/Aki/Effect/Mesh/Scene/Mod_SL_4_0_Bubble_26001.Mod_SL_4_0_Bubble_26001";

	private const string NIAGARA_PATH = "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/4_0BFLSM/DA_FX_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_SL_4_0_BFLSM_Bubble_Sphere";

	private const string EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/BigWorld/4_0BFLSM/DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere";

	private const float SHELL_SCALE = 0.6047889f;

	private const float BOUNDS_SCALE = 1.25f;

	private const float EPSILON = 0.0001f;

	private static Dictionary<UWorld, List<BattleBubbleVisualComponent>>? Publishers;

	private UWorld? World;

	private UMaterialParameterCollection? Collection;

	private BattleBubbleComponent? Bubble;

	private AActor? Owner;

	private FVector BoundsMin;

	private FVector BoundsMax;

	private bool Registered;

	private int EffectHandle;

	private int ClosingEffectHandle;

	private float ShellEndTime;

	private bool Listening;

	private bool ShellRequested;

	private UStaticMeshComponent? HiddenDome;

	private UStaticMeshComponent? HiddenPlane;

	private UStaticMeshComponent? HiddenDomeOutward;

	private UStaticMeshComponent? HiddenPlaneOutward;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(BattleBubbleComponent),
		typeof(BaseActorComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedAfterTickInternal => true;

	static BattleBubbleVisualComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Publishers = new Dictionary<UWorld, List<BattleBubbleVisualComponent>>();
	}

	public static void ResetStaticDefaultValue()
	{
		Publishers = null;
	}

	protected override bool OnStart()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		Bubble = ((EntityComponent)this).Entity.GetComponent<BattleBubbleComponent>();
		Owner = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner;
		World = GlobalData.World;
		if (Bubble != null)
		{
			AActor? owner = Owner;
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				UWorld? world = World;
				if (world != null && ((UnrealObject)world).IsValid())
				{
					Collection = ResourceSystem.Instance.Load<UMaterialParameterCollection>("/Game/Aki/Render/RuntimeBP/PCG/EasyWater/System/Materials/ParameterCollections/MPC_EasyWaterscape.MPC_EasyWaterscape", "js_undefined");
					UStaticMesh val = ResourceSystem.Instance.Load<UStaticMesh>("/Game/Aki/Effect/Mesh/Scene/Mod_SL_4_0_Bubble_26001.Mod_SL_4_0_Bubble_26001", "js_undefined");
					UEffectModelNiagara val2 = ResourceSystem.Instance.Load<UEffectModelNiagara>("/Game/Aki/Effect/DataAsset/Niagara/BigWorld/4_0BFLSM/DA_FX_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_SL_4_0_BFLSM_Bubble_Sphere", "js_undefined");
					UMaterialParameterCollection? collection = Collection;
					FKuroCurveFloat val3 = default;
					if (collection == null || !((UnrealObject)collection).IsValid() || val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid() || !val2.FloatParameters.TryGetValue(new FName("Size"), ref val3) || val3.bUseCurve || !float.IsFinite(val3.Constant) || val3.Constant <= 0f)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "水泡表现资源无效，Niagara Size 必须为正的常量", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
						Collection = null;
						return true;
					}
					FBox boundingBox = val.GetBoundingBox();
					ShellEndTime = ((UEffectModelBase)val2).EndTime;
					BoundsMin = (ref boundingBox.Min) * (val3.Constant * 1.25f);
					BoundsMax = (ref boundingBox.Max) * (val3.Constant * 1.25f);
					EventSystem.Instance.Add<int, bool>(EEventName.OnSetActorHidden, OnOwnerVisibilityChanged);
					Listening = true;
					HideGameplayMesh();
					RefreshRegistration();
					return true;
				}
			}
		}
		return true;
	}

	protected override void OnEnable()
	{
		RefreshRegistration();
	}

	protected override void OnDisable(string reason)
	{
		Unregister();
	}

	protected override bool OnEnd()
	{
		if (Listening)
		{
			EventSystem.Instance.Remove(EEventName.OnSetActorHidden, (Delegate)new Action<int, bool>(OnOwnerVisibilityChanged));
		}
		Listening = false;
		Unregister(immediately: true);
		Collection = null;
		Bubble = null;
		Owner = null;
		HiddenDome = null;
		HiddenPlane = null;
		HiddenDomeOutward = null;
		HiddenPlaneOutward = null;
		World = null;
		return true;
	}

	private void OnOwnerVisibilityChanged(int entityId, bool visible)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			if (visible)
			{
				RefreshRegistration();
			}
			else
			{
				Unregister();
			}
		}
	}

	private void RefreshRegistration()
	{
		if (((EntityComponent)this).Active && Publishers != null && Collection != null)
		{
			UWorld? world = World;
			if (world != null && ((UnrealObject)world).IsValid())
			{
				AActor? owner = Owner;
				if (owner != null && ((UnrealObject)owner).IsValid() && !Owner.bHidden)
				{
					if (!Publishers.TryGetValue(World, out List<BattleBubbleVisualComponent> value))
					{
						Publishers.Add(World, value = new List<BattleBubbleVisualComponent>());
					}
					if (!Registered)
					{
						value.Add(this);
						Registered = true;
					}
					HideGameplayMesh();
					value[0].UpdateShape();
					return;
				}
			}
		}
		Unregister();
	}

	private void Unregister(bool immediately = false)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		StopShell(immediately);
		if (Registered && World != null && Publishers != null && Publishers.TryGetValue(World, out List<BattleBubbleVisualComponent> value))
		{
			bool flag = value.Count > 0 && value[0] == this;
			value.Remove(this);
			Registered = false;
			if (value.Count == 0)
			{
				Publishers.Remove(World);
				WriteRegion(default(FLinearColor), default(FLinearColor));
			}
			else if (flag)
			{
				value[0].UpdateShape();
			}
		}
	}

	protected override void OnAfterTick(float delta)
	{
		if (Registered)
		{
			HideGameplayMesh();
		}
		if (Registered && World != null && Publishers != null && Publishers.TryGetValue(World, out List<BattleBubbleVisualComponent> value) && value.Count > 0 && value[0] == this)
		{
			UpdateShape();
		}
	}

	private void HideGameplayMesh()
	{
		Hide(Bubble?.DomeMeshComp, ref HiddenDome);
		Hide(Bubble?.PlaneMeshComp, ref HiddenPlane);
		Hide(Bubble?.DomeOutwardMeshComp, ref HiddenDomeOutward);
		Hide(Bubble?.PlaneOutwardMeshComp, ref HiddenPlaneOutward);
		static void Hide(UStaticMeshComponent? comp, ref UStaticMeshComponent? hidden)
		{
			if (comp != null && ((UnrealObject)comp).IsValid() && comp != hidden)
			{
				((USceneComponent)comp).SetVisibility(false, true);
				hidden = comp;
			}
		}
	}

	private void UpdateShape()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = World;
		if (world == null || !((UnrealObject)world).IsValid())
		{
			return;
		}
		AActor? owner = Owner;
		if (owner == null || !((UnrealObject)owner).IsValid() || Bubble == null)
		{
			return;
		}
		UStaticMeshComponent domeMeshComp = Bubble.DomeMeshComp;
		FTransformDouble val = Owner.D_GetTransform();
		float num = 0.6047889f * Bubble.SphereRadius / 3000f;
		if (domeMeshComp != null && ((UnrealObject)domeMeshComp).IsValid())
		{
			val = ((USceneComponent)domeMeshComp).D_K2_GetComponentToWorld();
			num = 0.060478892f;
		}
		FVector scale3D = val.GetScale3D();
		FVector val2 = (ref scale3D) * num;
		FQuat rotation = val.GetRotation();
		FVectorDouble location = val.GetLocation();
		FTransformDouble transform = new FTransformDouble(ref rotation, ref location, ref val2);
		if (!TryGetRegion(in transform, FVectorDouble.op_Implicit(ref val2), out var sphere, out var plane))
		{
			StopShell(immediately: true);
			WriteRegion(default(FLinearColor), default(FLinearColor));
			return;
		}
		WriteRegion(in sphere, in plane);
		if (!ShellRequested)
		{
			StopClosingShell();
			ShellRequested = true;
			EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)World, new Nullable(transform), "/Game/Aki/Effect/EffectGroup/BigWorld/4_0BFLSM/DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere", "BattleBubbleVisualComponent", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id, (UObject?)(object)Owner), EEffectType.Fight);
		}
		else if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			FHitResult sweepHitResult = WorldGlobal.SweepHitResult;
			EffectSystem.Instance.GetEffectActor(EffectHandle).D_K2_SetActorTransform(in transform, bSweep: false, ref sweepHitResult, bTeleport: true);
		}
	}

	private bool TryGetRegion(in FTransformDouble transform, in FVectorDouble scale, out FLinearColor sphere, out FLinearColor plane)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		sphere = default;
		plane = default;
		double num = Math.Max(Math.Abs(scale.X), Math.Max(Math.Abs(scale.Y), Math.Abs(scale.Z)));
		double num2 = Math.Min(Math.Abs(scale.X), Math.Min(Math.Abs(scale.Y), Math.Abs(scale.Z)));
		float num3 = Math.Max(BoundsMax.X - BoundsMin.X, BoundsMax.Y - BoundsMin.Y) * 0.5f;
		float num4 = BoundsMax.Z - BoundsMin.Z;
		if (!double.IsFinite(num) || !double.IsFinite(num2) || num2 <= 9.999999747378752E-05 || num - num2 > num * 9.999999747378752E-05 || num3 <= 0.0001f || num4 <= 0.0001f)
		{
			return false;
		}
		float num5 = ((num4 < num3) ? ((num3 * num3 + num4 * num4) / (2f * num4)) : num3);
		FVectorDouble val = new FVectorDouble((double)(BoundsMin.X + BoundsMax.X) * 0.5, (double)(BoundsMin.Y + BoundsMax.Y) * 0.5, (double)(BoundsMax.Z - num5));
		FVectorDouble val2 = new FVectorDouble(val.X, val.Y, (double)BoundsMin.Z);
		FVector val3 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)World, UKismetMathLibrary.D_TransformLocation(ref transform, val));
		FVector val4 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)World, UKismetMathLibrary.D_TransformLocation(ref transform, val2));
		FQuat rotation = transform.GetRotation();
		FVector upVector = rotation.GetUpVector();
		FVector val5 = (ref upVector) * (float)Math.Sign(scale.Z);
		sphere = new FLinearColor(val3.X, val3.Y, val3.Z, (float)((double)num5 * num));
		plane = new FLinearColor(val5.X, val5.Y, val5.Z, val5.X * val4.X + val5.Y * val4.Y + val5.Z * val4.Z);
		return true;
	}

	private void WriteRegion(in FLinearColor sphere, in FLinearColor plane)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			UMaterialParameterCollection? collection = Collection;
			if (collection != null && ((UnrealObject)collection).IsValid())
			{
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)World, Collection, new FName("CombatBubbleSphere"), ref sphere);
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)World, Collection, new FName("CombatBubbleCapPlane"), ref plane);
			}
		}
	}

	private void StopShell(bool immediately)
	{
		if (immediately)
		{
			StopClosingShell();
		}
		int effectHandle = EffectHandle;
		EffectHandle = 0;
		ShellRequested = false;
		if (!EffectSystem.Instance.IsValid(effectHandle))
		{
			return;
		}
		if (!immediately)
		{
			UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(effectHandle);
			if (effectModel != null && ShellEndTime > effectModel.EndTime)
			{
				UKuroEffectSystemFunctionLibrary.SetThreeStageTime(effectHandle, effectModel.StartTime, effectModel.LoopTime, ShellEndTime, false);
			}
			ClosingEffectHandle = effectHandle;
			EffectSystem.Instance.AddFinishCallback(effectHandle, OnShellFinished);
		}
		EffectSystem.Instance.StopEffectById(effectHandle, "BattleBubbleVisualComponent.Close", immediately);
	}

	private void OnShellFinished(int handle)
	{
		if (ClosingEffectHandle == handle)
		{
			ClosingEffectHandle = 0;
		}
	}

	private void StopClosingShell()
	{
		int closingEffectHandle = ClosingEffectHandle;
		ClosingEffectHandle = 0;
		if (EffectSystem.Instance.IsValid(closingEffectHandle))
		{
			EffectSystem.Instance.RemoveFinishCallback(closingEffectHandle, OnShellFinished);
			EffectSystem.Instance.StopEffectById(closingEffectHandle, "BattleBubbleVisualComponent.CancelClose", immediately: true);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BattleBubbleVisualComponent battleBubbleVisualComponent = (BattleBubbleVisualComponent)(object)componentTemplate;
		if (battleBubbleVisualComponent.World == null)
		{
			World = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)World), "World"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Collection == null)
		{
			Collection = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Collection), "Collection"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Bubble == null)
		{
			Bubble = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Bubble), "Bubble"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Owner == null)
		{
			Owner = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Owner), "Owner"))
		{
			return false;
		}
		BoundsMin = battleBubbleVisualComponent.BoundsMin;
		BoundsMax = battleBubbleVisualComponent.BoundsMax;
		Registered = battleBubbleVisualComponent.Registered;
		EffectHandle = battleBubbleVisualComponent.EffectHandle;
		ClosingEffectHandle = battleBubbleVisualComponent.ClosingEffectHandle;
		ShellEndTime = battleBubbleVisualComponent.ShellEndTime;
		Listening = battleBubbleVisualComponent.Listening;
		ShellRequested = battleBubbleVisualComponent.ShellRequested;
		if (battleBubbleVisualComponent.HiddenDome == null)
		{
			HiddenDome = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenDome), "HiddenDome"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenPlane == null)
		{
			HiddenPlane = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenPlane), "HiddenPlane"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenDomeOutward == null)
		{
			HiddenDomeOutward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenDomeOutward), "HiddenDomeOutward"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenPlaneOutward == null)
		{
			HiddenPlaneOutward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenPlaneOutward), "HiddenPlaneOutward"))
		{
			return false;
		}
		return true;
	}
}
