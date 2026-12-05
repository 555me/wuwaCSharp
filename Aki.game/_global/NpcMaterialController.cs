using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.TypeScript.Game.NewWorld.Character.SimpleNpc.Blueprint;
using UnrealEngine;

public class NpcMaterialController
{
	protected Entity? Entity;

	protected BaseCharacterComponent? ActorComp;

	protected CreatureDataComponent? CreatureData;

	protected AActor? HolographicEffectActor;

	protected BP_NPCMaterialController_C? SimpleMatControlComponentInternal;

	protected bool IsInitSimpleMatController;

	protected Dictionary<int, NpcMatHandleInfo> MaterialEffectHandleMap = new Dictionary<int, NpcMatHandleInfo>();

	protected BP_NPCMaterialController_C? SimpleMatControlComponent
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			if (!IsInitSimpleMatController)
			{
				IsInitSimpleMatController = true;
				if (!(((AActor)ActorComp.Actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(BP_NPCMaterialController_C.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) is BP_NPCMaterialController_C bP_NPCMaterialController_C) || !((UnrealObject)bP_NPCMaterialController_C).IsValid())
				{
					return null;
				}
				SimpleMatControlComponentInternal = bP_NPCMaterialController_C;
			}
			return SimpleMatControlComponentInternal;
		}
	}

	public NpcMaterialController(Entity entity)
	{
		Entity = entity;
		CreatureData = Entity.GetComponent<CreatureDataComponent>();
		ActorComp = Entity.GetComponent<BaseCharacterComponent>();
	}

	public bool Dispose()
	{
		BP_NPCMaterialController_C? simpleMatControlComponentInternal = SimpleMatControlComponentInternal;
		if (simpleMatControlComponentInternal != null && ((UnrealObject)simpleMatControlComponentInternal).IsValid())
		{
			((UActorComponent)SimpleMatControlComponent).K2_DestroyComponent((UObject)(object)ActorComp.Actor);
		}
		AActor? holographicEffectActor = HolographicEffectActor;
		if (holographicEffectActor != null && ((UnrealObject)holographicEffectActor).IsValid())
		{
			if (HolographicEffectActor is BP_MaterialControllerRenderActor_C { CharRenderingComponent: { } charRenderingComponent })
			{
				charRenderingComponent.Destroy();
			}
			ActorSystem.Instance.Put("NpcMaterialController.Dispose", HolographicEffectActor, (TClearFunction)null);
		}
		return true;
	}

	public void LoadAndSetHolographicEffect()
	{
		AActor? holographicEffectActor = HolographicEffectActor;
		if (holographicEffectActor != null && ((UnrealObject)holographicEffectActor).IsValid())
		{
			return;
		}
		string daPath = "/Game/Aki/Effect/EffectGroup/Sequence/Common/DA_Fx_Group_Seq_Communicate.DA_Fx_Group_Seq_Communicate";
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerDataGroup_C>(daPath, (Action<PD_CharacterControllerDataGroup_C, string>)((PD_CharacterControllerDataGroup_C? effect, string _) =>
		{
			BaseCharacterComponent? actorComp = ActorComp;
			if (actorComp != null && ((UnrealObject)actorComp.Actor).IsValid())
			{
				if (effect == null || !((UnrealObject)effect).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("EffectPath", daPath);
					buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
					instance.Error((ELogModule)186, (ELogAuthor)51, "[NpcMaterialController.LoadAndSetHolographicEffect] 无法找到投影材质效果DA", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					ActorComp.Actor.CharRenderingComponent?.AddMaterialControllerDataGroup((UObject?)(object)effect);
				}
			}
		}), 100, "js_undefined");
	}

	public int ApplyMaterialEffect(string daPath)
	{
		if (daPath == "" || daPath == "None")
		{
			return 0;
		}
		NpcMatHandleInfo matInfo = new NpcMatHandleInfo();
		ResourceSystem.Instance.LoadAsync<UPrimaryDataAsset>(daPath, (Action<UPrimaryDataAsset, string>)((UPrimaryDataAsset? effect, string _) =>
		{
			BaseCharacterComponent? actorComp = ActorComp;
			if (actorComp != null)
			{
				TsBaseCharacter actor = actorComp.Actor;
				if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
				{
					if (effect == null || !((UnrealObject)effect).IsValid())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("EffectPath", daPath);
						buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
						instance.Error((ELogModule)186, (ELogAuthor)51, "[NpcMaterialController.ApplyMaterialEffect] 加载DA失败", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						ApplyMaterialEffectInternal(effect, matInfo);
					}
				}
			}
		}), 100, "js_undefined");
		return matInfo.Id;
	}

	public int ApplyMaterialEffectByAsset(UPrimaryDataAsset effect)
	{
		NpcMatHandleInfo npcMatHandleInfo = new NpcMatHandleInfo();
		ApplyMaterialEffectInternal(effect, npcMatHandleInfo);
		return npcMatHandleInfo.Id;
	}

	protected void ApplyMaterialEffectInternal(UPrimaryDataAsset effect, NpcMatHandleInfo matInfo)
	{
		if (effect != null && ((UnrealObject)effect).IsValid())
		{
			EMatDataType type = EMatDataType.Unknown;
			int num = 0;
			if (effect is PD_HolographicEffect_C effect2)
			{
				type = EMatDataType.SimpleMatData;
				num = -1;
				ApplySimpleMaterialEffectByAsset(effect2);
			}
			else if (effect is PD_CharacterControllerDataGroup_C)
			{
				type = EMatDataType.MatControllerGroup;
				num = (ActorComp?.Actor.CharRenderingComponent?.AddMaterialControllerDataGroup((UObject?)(object)effect)).GetValueOrDefault();
			}
			else if (effect is PD_CharacterControllerData_C)
			{
				type = EMatDataType.MatControllerData;
				num = (ActorComp?.Actor.CharRenderingComponent?.AddMaterialControllerData((UObject?)(object)effect)).GetValueOrDefault();
			}
			if (num == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Effect", effect);
				buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
				instance.Error((ELogModule)186, (ELogAuthor)51, "无法识别的材质特效类型", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				matInfo.Type = type;
				matInfo.Handle = num;
				MaterialEffectHandleMap[matInfo.Id] = matInfo;
			}
		}
	}

	public void ApplySimpleMaterialEffect(string daPath)
	{
		if (daPath == "" || daPath == "None")
		{
			return;
		}
		BP_NPCMaterialController_C? simpleMatControlComponent = SimpleMatControlComponent;
		if (simpleMatControlComponent == null || !((UnrealObject)simpleMatControlComponent).IsValid())
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<PD_HolographicEffect_C>(daPath, (Action<PD_HolographicEffect_C, string>)((PD_HolographicEffect_C? effect, string _) =>
		{
			TsBaseCharacter actor = ActorComp.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				BP_NPCMaterialController_C? simpleMatControlComponent2 = SimpleMatControlComponent;
				if (simpleMatControlComponent2 != null && ((UnrealObject)simpleMatControlComponent2).IsValid())
				{
					if (effect == null || !((UnrealObject)effect).IsValid())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("EffectPath", daPath);
						buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
						instance.Error((ELogModule)186, (ELogAuthor)51, "[NpcMaterialController.ApplySimpleMaterialEffect] 加载DA失败", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						ApplySimpleMaterialEffectByAsset(effect);
					}
				}
			}
		}), 100, "js_undefined");
	}

	public void ApplySimpleMaterialEffectByAsset(PD_HolographicEffect_C effect)
	{
		if (effect != null && ((UnrealObject)effect).IsValid())
		{
			BP_NPCMaterialController_C? simpleMatControlComponent = SimpleMatControlComponent;
			if (simpleMatControlComponent != null && ((UnrealObject)simpleMatControlComponent).IsValid())
			{
				SimpleMatControlComponent.DATA = effect;
				SimpleMatControlComponent.StartEffect();
			}
		}
	}

	public void RemoveMaterialEffect(int id)
	{
		if (MaterialEffectHandleMap.TryGetValue(id, out NpcMatHandleInfo value))
		{
			switch (value.Type)
			{
			case EMatDataType.SimpleMatData:
				RemoveSimpleMaterialEffect();
				break;
			case EMatDataType.MatControllerData:
				ActorComp?.Actor.CharRenderingComponent?.RemoveMaterialControllerData(value.Handle);
				break;
			case EMatDataType.MatControllerGroup:
				ActorComp?.Actor.CharRenderingComponent?.RemoveMaterialControllerDataGroup(value.Handle);
				break;
			}
			MaterialEffectHandleMap.Remove(id);
		}
	}

	public void RemoveSimpleMaterialEffect()
	{
		BP_NPCMaterialController_C? simpleMatControlComponent = SimpleMatControlComponent;
		if (simpleMatControlComponent != null && ((UnrealObject)simpleMatControlComponent).IsValid())
		{
			SimpleMatControlComponent.EndEffect();
		}
	}

	public NpcMatHandleInfo? GetMaterialInfo(int? id)
	{
		if (!id.HasValue || !MaterialEffectHandleMap.ContainsKey(id.Value))
		{
			return null;
		}
		return MaterialEffectHandleMap[id.Value];
	}
}
