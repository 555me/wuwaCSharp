using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueFromSummoned : GameplayCueBase
{
	private TsBaseCharacter? Summoned;

	private int? SummonedEntityId;

	private List<FName>? Sockets;

	private Transform? RelativeTransform;

	private int EffectViewHandle;

	private Transform? CurrentTransform;

	private Transform? EffectTransform;

	private bool NeedAttach;

	protected override void OnInit()
	{
		WorldEntity worldEntity = Instigator?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)49, "无法获取Buff施放者", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InitConfig();
		CurrentTransform = Transform.Create();
		CurrentTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
		EffectTransform = Transform.Create();
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)worldEntity).Id, CueConfig.CompName);
		Entity val = EntitySystem.Instance.Get(intValueByEntity.Value);
		Summoned = ((val == null) ? null : val.CheckGetComponent<CharacterActorComponent>()?.Actor);
		SummonedEntityId = ((ObjectBase)worldEntity).Id;
	}

	protected override void OnCreate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Summoned == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)49, "无法获取召唤物", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EffectViewHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Summoned, new Nullable(new FTransformDouble()), CueConfig.Path, "[GameplayCueFromSummoned.OnCreate]", new EffectContext(SummonedEntityId), EEffectType.Fight);
		UpdateEffect();
		if (CueConfig.Comp == 1)
		{
			NeedAttach = true;
		}
	}

	protected override void OnTick(float delta)
	{
		if (NeedAttach)
		{
			UpdateEffect();
		}
	}

	protected override void OnDestroy()
	{
		Summoned = null;
		SummonedEntityId = null;
		NeedAttach = false;
		RelativeTransform = null;
		Sockets = null;
		CurrentTransform = null;
		EffectTransform = null;
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueEffect.OnDestroy]", immediately: false);
			EffectViewHandle = 0;
		}
	}

	private void InitConfig()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Vector value = CueConfig.Location.Value;
		Vector val = Vector.Create((double)value.X, (double)value.Y, (double)value.Z);
		Vector value2 = CueConfig.Rotation.Value;
		Rotator val2 = Rotator.Create(value2.Y, value2.Z, value2.X);
		Vector value3 = CueConfig.Scale.Value;
		Vector val3 = Vector.Create((double)value3.X, (double)value3.Y, (double)value3.Z);
		RelativeTransform = Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val, (IVector)(object)val3);
		string[] array = CueConfig.Socket.Split('#');
		Sockets = new List<FName>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Sockets.Add(FNameUtil.GetDynamicFName(text).Value);
		}
	}

	private void UpdateEffect()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			return;
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		if (effectActor.IsValid())
		{
			Vector location = CurrentTransform.GetLocation();
			if (Sockets.Count > 0)
			{
				FVectorDouble val = ((USceneComponent)((ACharacter)Summoned).Mesh).D_GetSocketLocation(Sockets[0]);
				location.FromUeVector(ref val);
			}
			else
			{
				location.DeepCopy(Summoned.CharacterActorComponent.ActorLocationProxy);
			}
			Vector location2 = EffectTransform.GetLocation();
			if (Sockets.Count > 1)
			{
				FVectorDouble val = ((USceneComponent)((ACharacter)ActorInternal).Mesh).D_GetSocketLocation(Sockets[1]);
				location2.FromUeVector(ref val);
			}
			else
			{
				location2.DeepCopy(GetActorComponent().ActorLocationProxy);
			}
			Quat rotation = CurrentTransform.GetRotation();
			location2.SubtractionEqual(location).ToOrientationQuat((IQuat)(object)rotation);
			RelativeTransform.ComposeTransforms(CurrentTransform, EffectTransform);
			effectActor.D_K2_SetActorLocationAndRotation(EffectTransform.GetLocation().ToUeVector(false), EffectTransform.GetRotation().Rotator((Rotator)null).ToUeRotator(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
		}
	}
}
