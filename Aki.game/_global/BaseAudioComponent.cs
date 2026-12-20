using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class BaseAudioComponent : EntityComponent
{
	private static readonly (EEntityType, string)[] ENTITY_TYPE_VOLUME_CONTROLS;

	public readonly Dictionary<string, UAkComponent> AkComponentMap = new Dictionary<string, UAkComponent>();

	protected CreatureDataComponent? CreatureData;

	protected BaseActorComponent? ActorComp;

	private bool? UnderwaterState;

	private bool IsUnderwaterAudioReady;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CreatureDataComponent),
		typeof(BaseActorComponent)
	};

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	static BaseAudioComponent()
	{
		ENTITY_TYPE_VOLUME_CONTROLS = new (EEntityType, string)[8]
		{
			((EEntityType)8, "entity_type_volume_control_animal"),
			((EEntityType)6, "entity_type_volume_control_custom_other"),
			((EEntityType)2, "entity_type_volume_control_monster"),
			((EEntityType)1, "entity_type_volume_control_npc"),
			((EEntityType)0, "entity_type_volume_control_player_role"),
			((EEntityType)5, "entity_type_volume_control_scene_item"),
			((EEntityType)7, "entity_type_volume_control_vision"),
			((EEntityType)10, "entity_type_volume_control_vehicle")
		};
	}

	protected override bool OnInit()
	{
		CreatureData = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		ClearUnderwaterAudio();
		AkComponentMap.Clear();
		return true;
	}

	protected override bool OnStart()
	{
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || ActorComp.Owner == null)
		{
			return false;
		}
		IsUnderwaterAudioReady = true;
		return true;
	}

	protected override void OnPostActivate()
	{
		((EntityComponent)this).OnPostActivate();
		RefreshUnderwaterState();
	}

	protected override void OnEnable()
	{
		((EntityComponent)this).OnEnable();
		RefreshUnderwaterState();
	}

	protected override void OnDisable(string reason)
	{
		((EntityComponent)this).OnDisable(reason);
		GameAudioController.Instance.OnUnderwaterAudioChanged(this, null);
	}

	public UAkComponent? GetAkComponent(Nullable socketName = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		BaseActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			AActor? owner = actorComp.Owner;
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)((obj is USkeletalMeshComponent) ? obj : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		string text = "None";
		if (socketName.HasValue)
		{
			string text2 = socketName.ToString();
			text = ((text2.Length > 0) ? text2 : "None");
		}
		if (AkComponentMap.TryGetValue(text, out UAkComponent value) && value != null && ((UnrealObject)value).IsValid())
		{
			return value;
		}
		UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit((USceneComponent)(object)val), FNameUtil.GetDynamicFName(text), (Action<AActor, UAkComponent>)((AActor actor, UAkComponent component) =>
		{
			OnAkComponentCreated();
		}));
		if (akComponent != null && ((UnrealObject)akComponent).IsValid())
		{
			Nullable val2 = CreatureData?.GetEntityType();
			if ((int)val2.GetValueOrDefault() == 1 || (int)val2.GetValueOrDefault() == 2 || (int)val2.GetValueOrDefault() == 10)
			{
				akComponent.bEnableOcclusion = true;
			}
			SetEntityTypeVolumeControl();
			AkComponentMap[text] = akComponent;
			return akComponent;
		}
		return null;
	}

	public UAkComponent? GetAkComponent(string? socketName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		BaseActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			AActor? owner = actorComp.Owner;
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)((obj is USkeletalMeshComponent) ? obj : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		string text = "None";
		if (socketName != null)
		{
			text = ((socketName.Length > 0) ? socketName : "None");
		}
		if (AkComponentMap.TryGetValue(text, out UAkComponent value) && value != null && ((UnrealObject)value).IsValid())
		{
			return value;
		}
		UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit((USceneComponent)(object)val), FNameUtil.GetDynamicFName(text), (Action<AActor, UAkComponent>)((AActor actor, UAkComponent component) =>
		{
			OnAkComponentCreated();
		}));
		if (akComponent != null && ((UnrealObject)akComponent).IsValid())
		{
			Nullable val2 = CreatureData?.GetEntityType();
			if ((int)val2.GetValueOrDefault() == 1 || (int)val2.GetValueOrDefault() == 2 || (int)val2.GetValueOrDefault() == 10)
			{
				akComponent.bEnableOcclusion = true;
			}
			SetEntityTypeVolumeControl();
			AkComponentMap[text] = akComponent;
			return akComponent;
		}
		return null;
	}

	protected virtual void OnAkComponentCreated()
	{
		if (UnderwaterState.HasValue)
		{
			ApplyUnderwaterRtpc();
		}
		else
		{
			RefreshUnderwaterState();
		}
	}

	private void SetEntityTypeVolumeControl()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorComp?.Owner;
		Nullable val2 = CreatureData?.GetEntityType();
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)56, "实体类型设置音量控制: 无法获取角色Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		(EEntityType, string)[] eNTITY_TYPE_VOLUME_CONTROLS = ENTITY_TYPE_VOLUME_CONTROLS;
		for (int i = 0; i < eNTITY_TYPE_VOLUME_CONTROLS.Length; i++)
		{
			(EEntityType, string) tuple = eNTITY_TYPE_VOLUME_CONTROLS[i];
			EEntityType item = tuple.Item1;
			string item2 = tuple.Item2;
			int num = ((val2 == (Nullable)item) ? 1 : 0);
			AudioSystem.Instance.SetRtpcValue(item2, (float)num, (Nullable)new SetRtpcValueArgs
			{
				Actor = val
			});
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("actor", val);
		buffer[1] = ("entityType", val2);
		instance.Info((ELogModule)34, (ELogAuthor)56, "实体类型设置音量控制: SOLO此类型, 静音其他类型", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void ClearUnderwaterAudio()
	{
		if (IsUnderwaterAudioReady)
		{
			IsUnderwaterAudioReady = false;
			GameAudioController.Instance.OnUnderwaterAudioEnded(this);
		}
		UnderwaterState = null;
	}

	internal bool? RefreshUnderwaterState(bool notifyController = true)
	{
		if (!IsUnderwaterAudioReady || !((ObjectBase)((EntityComponent)this).Entity).Valid)
		{
			UnderwaterState = null;
			return null;
		}
		UnderwaterState = QueryUnderwaterState();
		ApplyUnderwaterRtpc();
		if (notifyController)
		{
			GameAudioController.Instance.OnUnderwaterAudioChanged(this, ((EntityComponent)this).Active ? UnderwaterState : ((bool?)null));
		}
		return UnderwaterState;
	}

	internal void OnUnderwaterStateChanged(bool underwater)
	{
		if (IsUnderwaterAudioReady && ((ObjectBase)((EntityComponent)this).Entity).Valid && UnderwaterState != underwater)
		{
			UnderwaterState = underwater;
			ApplyUnderwaterRtpc();
			GameAudioController.Instance.OnUnderwaterAudioChanged(this, ((EntityComponent)this).Active ? new bool?(underwater) : ((bool?)null));
		}
	}

	private bool? QueryUnderwaterState()
	{
		MechaWaterComponent component = ((EntityComponent)this).Entity.GetComponent<MechaWaterComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			if (!component.TryRefreshUnderwaterState(out var inWater))
			{
				return null;
			}
			return inWater;
		}
		CharacterDivingComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterDivingComponent>();
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			if (!component2.TryGetUnderwaterState(out var underwater))
			{
				return null;
			}
			return underwater;
		}
		MonsterWaterMoveComponent component3 = ((EntityComponent)this).Entity.GetComponent<MonsterWaterMoveComponent>();
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			if (!component3.TryGetUnderwaterState(out var underwater2))
			{
				return null;
			}
			return underwater2;
		}
		return null;
	}

	private void ApplyUnderwaterRtpc()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (UnderwaterState.HasValue)
		{
			AActor val = ActorComp?.Owner;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				AudioSystem.Instance.SetRtpcValue("role_underwater", UnderwaterState.Value ? 1f : 0f, (Nullable)new SetRtpcValueArgs
				{
					Actor = val
				});
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseAudioComponent baseAudioComponent = (BaseAudioComponent)(object)componentTemplate;
		if (baseAudioComponent.AkComponentMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AkComponentMap), "AkComponentMap"))
		{
			return false;
		}
		if (baseAudioComponent.CreatureData == null)
		{
			CreatureData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureData), "CreatureData"))
		{
			return false;
		}
		if (baseAudioComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		UnderwaterState = baseAudioComponent.UnderwaterState;
		IsUnderwaterAudioReady = baseAudioComponent.IsUnderwaterAudioReady;
		return true;
	}
}
