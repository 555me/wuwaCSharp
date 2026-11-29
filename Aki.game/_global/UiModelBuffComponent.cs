using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class UiModelBuffComponent : UiModelComponentBase
{
	private UiModelActorComponent? ActorComponent;

	private UiModelEffectComponent? EffectComponent;

	private UiModelRenderingMaterialComponent? RenderingMaterialComponent;

	protected readonly Dictionary<long, BuffHandle> BuffToHandlesMap = new Dictionary<long, BuffHandle>();

	protected readonly Vector CacheLocation = Vector.Create();

	protected readonly Rotator CacheRotator = Rotator.Create();

	protected readonly Vector CacheScale = Vector.Create();

	protected readonly Transform CacheTransform = Transform.Create();

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		EffectComponent = Owner.CheckGetComponent<UiModelEffectComponent>();
		RenderingMaterialComponent = Owner.CheckGetComponent<UiModelRenderingMaterialComponent>();
	}

	protected override void OnEnd()
	{
		RemoveAllBuffId();
	}

	public void AddBuffByBuffId(long buffId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (BuffToHandlesMap.ContainsKey(buffId))
		{
			return;
		}
		Nullable config = ConfigBuffById.GetConfig(buffId, true);
		if (!config.HasValue)
		{
			return;
		}
		Buff value = config.Value;
		long[] array = value.GameplayCueIds();
		if (array.Length == 0)
		{
			return;
		}
		BuffHandle buffHandle = new BuffHandle();
		long[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Nullable config2 = ConfigGameplayCueById.GetConfig(array2[i], true);
			if (config2.HasValue)
			{
				ApplyCueConfig(config.Value, config2.Value, buffHandle);
			}
		}
		BuffToHandlesMap[buffId] = buffHandle;
	}

	private void ApplyCueConfig(Buff buffConfig, GameplayCue cueConfig, BuffHandle buffHandle)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		switch ((ECueType)cueConfig.CueType)
		{
		case ECueType.Effect:
		{
			int num2 = PlayEffectByConfig(buffConfig, cueConfig);
			if (num2 > 0)
			{
				buffHandle.EffectHandleSet.Add(num2);
			}
			break;
		}
		case ECueType.Material:
		{
			int num = AddMaterialControllerByCueConfig(cueConfig);
			if (num > 0)
			{
				buffHandle.MaterialHandleSet.Add(num);
			}
			break;
		}
		}
	}

	public int AddMaterialControllerByCueConfig(GameplayCue config)
	{
		string path = config.Path;
		if (StringUtils.IsBlank(path))
		{
			return 0;
		}
		if (RenderingMaterialComponent == null)
		{
			return 0;
		}
		return RenderingMaterialComponent.AddRenderingMaterialByPath(path);
	}

	public int PlayEffectByConfig(Buff buffConfig, GameplayCue cueConfig)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		float buffDuration = 0f;
		if (buffConfig.DurationPolicy == 2 && buffConfig.DurationMagnitudeLength > 0)
		{
			buffDuration = buffConfig.DurationMagnitude(0);
		}
		UiModelEffectPlayContext uiModelEffectPlayContext = new UiModelEffectPlayContext();
		uiModelEffectPlayContext.Reset();
		uiModelEffectPlayContext.EffectPath = cueConfig.Path;
		uiModelEffectPlayContext.AttachTargetComponent = (USceneComponent?)(object)ActorComponent.MainMeshComponent;
		uiModelEffectPlayContext.LocationRule = (EAttachmentRule)(byte)cueConfig.LocRule;
		uiModelEffectPlayContext.RotationRule = (EAttachmentRule)(byte)cueConfig.RotaRule;
		uiModelEffectPlayContext.ScaleRule = (EAttachmentRule)(byte)cueConfig.SclRule;
		Nullable location = cueConfig.Location;
		if (location.HasValue)
		{
			Vector value = location.Value;
			CacheLocation.Set((double)value.X, (double)value.Y, (double)value.Z);
			CacheTransform.SetLocation((IVector)(object)CacheLocation);
		}
		Nullable rotation = cueConfig.Rotation;
		if (rotation.HasValue)
		{
			Vector value2 = rotation.Value;
			CacheRotator.Set(value2.X, value2.Y, value2.Z);
			CacheTransform.SetRotation((IQuat)(object)CacheRotator.Quaternion((Quat)null));
		}
		Nullable scale = cueConfig.Scale;
		if (scale.HasValue)
		{
			Vector value3 = scale.Value;
			CacheScale.Set((double)value3.X, (double)value3.Y, (double)value3.Z);
			CacheTransform.SetScale3D((IVector)(object)CacheScale);
		}
		uiModelEffectPlayContext.Transform = CacheTransform.ToUeTransform();
		uiModelEffectPlayContext.SocketName = FNameUtil.GetDynamicFName(cueConfig.Socket) ?? FNameUtil.EMPTY;
		if (buffDuration > 0f)
		{
			uiModelEffectPlayContext.Callback = (ELoadEffectResult result, int handle) =>
			{
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Expected Obj, but got Unknown
				if (result == ELoadEffectResult.Success)
				{
					float num = buffDuration * (float)TimeUtil.Instance.InverseMillisecond;
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						StopEffectByCueEndRule(handle, (ECueEndRule)cueConfig.EndRule);
					}), num, (Stat)null, (string)null, true, 1f);
				}
			};
		}
		return EffectComponent.PlayEffectByContext(uiModelEffectPlayContext);
	}

	public void StopEffectByCueEndRule(int effectHandle, ECueEndRule endRule)
	{
		bool bFastStop = false;
		if (EffectSystem.Instance.IsValid(effectHandle))
		{
			switch (endRule)
			{
			case ECueEndRule.Recycle:
				bFastStop = true;
				break;
			case ECueEndRule.End:
				bFastStop = false;
				break;
			case ECueEndRule.Continue:
				EffectSystem.Instance.FreezeHandle(effectHandle, freeze: false);
				bFastStop = false;
				break;
			}
			EffectComponent.StopEffect(effectHandle, bFastStop);
		}
	}

	public void RemoveBuffByBuffId(long buffId)
	{
		if (!BuffToHandlesMap.TryGetValue(buffId, out BuffHandle value))
		{
			return;
		}
		foreach (int item in value.EffectHandleSet)
		{
			EffectComponent.StopEffect(item);
		}
		value.EffectHandleSet.Clear();
		foreach (int item2 in value.MaterialHandleSet)
		{
			RenderingMaterialComponent?.RemoveRenderingMaterial(item2);
		}
		value.MaterialHandleSet.Clear();
		BuffToHandlesMap.Remove(buffId);
	}

	public void RemoveAllBuffId()
	{
		if (BuffToHandlesMap.Count == 0)
		{
			return;
		}
		foreach (long item in new List<long>(BuffToHandlesMap.Keys))
		{
			RemoveBuffByBuffId(item);
		}
		BuffToHandlesMap.Clear();
	}
}
