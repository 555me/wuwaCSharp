using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CharacterAkComponent : EntityComponent
{
	private const int DEBUG_RADIUS = 15;

	private const int DEBUG_SEG = 12;

	public const string ROLE_MOVE_GROUP = "role_move";

	private const int ENVIRONMENT_AUDIO_UPDATE_INTERVAL = 500;

	private const int ENVIRONMENT_AUDIO_UPDATE_DIST_SQUARED = 4;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EEntityType, string> AUDIO_ENTITY_TYPE_VOLUME_CONTROL = new Dictionary<EEntityType, string>
	{
		[(EEntityType)8] = "entity_type_volume_control_animal",
		[(EEntityType)6] = "entity_type_volume_control_custom_other",
		[(EEntityType)2] = "entity_type_volume_control_monster",
		[(EEntityType)1] = "entity_type_volume_control_npc",
		[(EEntityType)0] = "entity_type_volume_control_player_role",
		[(EEntityType)5] = "entity_type_volume_control_scene_item",
		[(EEntityType)7] = "entity_type_volume_control_vision"
	};

	private CreatureDataComponent? CreatureData;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private bool IsFirstGet;

	public bool IsRole;

	public bool IsP1;

	public Nullable AkComponentConfig;

	private readonly FoleySynthAllConfig? FoleySynthAllConfig;

	private bool Debug;

	public double WaterDepth;

	private FoleySynthController? FoleySynthController;

	public AkComponentDynamicConditionProxy DynamicConditionProxy;

	public string FootSwitch = "";

	private double LastUpdateEnvironmentAudioTime;

	private readonly Vector LastUpdateEnvironmentAudioLocation = Vector.Create();

	private PlayResult AudioResult;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CreatureDataComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		DynamicConditionProxy = new AkComponentDynamicConditionProxy();
		AudioResult = new PlayResult();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		CreatureData = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureData == null)
		{
			return false;
		}
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (ActorComp?.Actor == null)
		{
			return false;
		}
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			return false;
		}
		Debug = false;
		IsFirstGet = true;
		AkComponentStatic.Load();
		DynamicConditionProxy.Init(ActorComp, AkComponentConfig.Value);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (Debug)
		{
			DebugText();
		}
		if (IsRole && IsP1)
		{
			UpdateMoveState();
			UpdateAudioEnvironment();
			if (FoleySynthController != null)
			{
				FoleySynthController.Tick(delta);
			}
		}
	}

	protected override void OnActivate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		CreatureDataComponent? creatureData = CreatureData;
		IsRole = creatureData != null && (int)creatureData.GetEntityType() == 0;
		IsP1 = false;
		if (IsRole)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsAutonomousProxy)
			{
				IsP1 = true;
				goto IL_0093;
			}
		}
		CreatureDataComponent? creatureData2 = CreatureData;
		if (creatureData2 != null && creatureData2.IsConcomitantEntity)
		{
			long summonerId = CreatureData.GetSummonerId();
			int entityId = CreatureModel.Instance.GetEntityId(summonerId);
			CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
			if (component != null && component.IsP1)
			{
				IsP1 = true;
			}
		}
		goto IL_0093;
		IL_0093:
		if (IsRole)
		{
			TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
			if (IsP1)
			{
				FoleySynthController = new FoleySynthController(ActorComp, this, TagComp);
				FoleySynthController.Init(FoleySynthAllConfig);
			}
		}
		UpdateSwitch();
	}

	private void UpdateSwitch()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			GameAudioController.Instance.SetRolePriority((!IsP1) ? ERoleAudioPriorityType.OtherControl : ERoleAudioPriorityType.PlayerControl, (AActor)(object)ActorComp.Actor);
		}
	}

	private void UpdateMoveState()
	{
		if (AkComponentStatic.AkMoveState == EAkMoveState.Normal)
		{
			foreach (KeyValuePair<EAkMoveState, int> item in AkComponentStatic.AkMoveStateMap)
			{
				EAkMoveState key = item.Key;
				int value = item.Value;
				BaseTagComponent? tagComp = TagComp;
				if (tagComp != null && tagComp.HasTag(value))
				{
					AkComponentStatic.AkMoveState = key;
					AudioSystem.Instance.SetState("role_move", key.ToString(), true);
					break;
				}
			}
			return;
		}
		int valueOrDefault = AkComponentStatic.AkMoveStateMap.GetValueOrDefault(AkComponentStatic.AkMoveState, 0);
		BaseTagComponent? tagComp2 = TagComp;
		if (tagComp2 != null && tagComp2.HasTag(valueOrDefault))
		{
			return;
		}
		foreach (KeyValuePair<EAkMoveState, int> item2 in AkComponentStatic.AkMoveStateMap)
		{
			EAkMoveState key2 = item2.Key;
			int value2 = item2.Value;
			BaseTagComponent? tagComp3 = TagComp;
			if (tagComp3 != null && tagComp3.HasTag(value2))
			{
				AkComponentStatic.AkMoveState = key2;
				AudioSystem.Instance.SetState("role_move", key2.ToString(), true);
				return;
			}
		}
		AkComponentStatic.AkMoveState = EAkMoveState.Normal;
		AudioSystem.Instance.SetState("role_move", "Normal", true);
	}

	private void RefreshEntityTypesVolumeControl()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CreatureData?.GetEntityType();
		TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
		if (!val.HasValue || tsBaseCharacter == null)
		{
			if (!val.HasValue)
			{
				throw new Exception("实体类型设置音量控制: 无法获取实体类型");
			}
			if (tsBaseCharacter == null)
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)56, "实体类型设置音量控制: 无法获取角色Actor", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		foreach (KeyValuePair<EEntityType, string> item in AUDIO_ENTITY_TYPE_VOLUME_CONTROL)
		{
			EEntityType key = item.Key;
			string value = item.Value;
			if (val == (Nullable)key)
			{
				AudioSystem.Instance.SetRtpcValue(value, 1f, (Nullable)new SetRtpcValueArgs
				{
					Actor = (AActor)(object)tsBaseCharacter
				});
			}
			else
			{
				AudioSystem.Instance.SetRtpcValue(value, 0f, (Nullable)new SetRtpcValueArgs
				{
					Actor = (AActor)(object)tsBaseCharacter
				});
			}
		}
	}

	protected override bool OnEnd()
	{
		DynamicConditionProxy.Clear();
		if (FoleySynthController != null)
		{
			FoleySynthController.Clear();
		}
		IsFirstGet = true;
		return true;
	}

	public void PostAudioEvent(string action)
	{
		int roleId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleId();
		RoleAnimAudioData audioPathByName = RoleModel.Instance.GetRoleDataById(roleId).GetAudioData().GetAudioPathByName(action);
		if (audioPathByName == null || (!string.IsNullOrEmpty(AudioResult.EventPath) && !audioPathByName.CanInterrupt))
		{
			return;
		}
		string audioPath = audioPathByName.AudioPath;
		if (!(AudioResult.EventPath == audioPath))
		{
			AudioController.Instance.StopEvent(AudioResult, true, (int?)null);
			if (!string.IsNullOrEmpty(audioPath))
			{
				AudioController.Instance.PostEvent(audioPath, (AActor)(object)ActorComp.Actor, AudioResult, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			}
		}
	}

	public void SetSwitchByData(UAkComponent charAkComponent, string[] switchData)
	{
		for (int i = 0; i < switchData.Length; i++)
		{
			string[] array = switchData[i].Split('.');
			if (array.Length == 2)
			{
				charAkComponent.SetSwitch((UAkSwitchValue)null, array[0], array[1]);
				continue;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActorName:", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("switchArray:", array);
			instance.Warn((ELogModule)34, (ELogAuthor)58, "[PostAkEvent] switchData配置无效", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetSwitchByUeData(UAkComponent charAkComponent, TArray<string> switchData)
	{
		for (int i = 0; i < switchData.Num(); i++)
		{
			string[] array = switchData.Get(i).Split('.');
			if (array.Length == 2)
			{
				charAkComponent.SetSwitch((UAkSwitchValue)null, array[0], array[1]);
				continue;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActorName:", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("switchArray:", array);
			instance.Warn((ELogModule)34, (ELogAuthor)58, "[PostAkEvent] switchData配置无效", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public int PostAkEvent(UAkComponent charAkComponent, UAkAudioEvent? eventPtr, string attachName, TArray<string> switchData, bool bFollow)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (eventPtr == null)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)58, "[PostAkEvent] eventPtr无效", new ReadOnlySpan<(string, object)>(("ActorName:", (object)((UnrealUObject)ActorComp.Actor).GetName())));
			return -1;
		}
		SetSwitchByUeData(charAkComponent, switchData);
		DynamicConditionProxy.Do(ActorComp);
		if (bFollow)
		{
			FOnAkPostEventCallback val = null;
			return ((UAkGameObject)charAkComponent).PostAkEvent(eventPtr, 0, ref val, ((UnrealUObject)eventPtr).GetName());
		}
		return UAkGameplayStatics.D_PostEventAtLocation(eventPtr, ActorComp.ActorLocation, Rotator.ZeroRotator, ((UnrealUObject)eventPtr).GetName(), (UObject)(object)ActorComp.Actor);
	}

	public void SetDebug(bool bDebug)
	{
		Debug = bDebug;
	}

	public bool GetDebug()
	{
		return Debug;
	}

	private void DebugText()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter actor = ActorComp.Actor;
		string name = ((UnrealUObject)actor).GetName();
		TArray<UActorComponent> val = ((AActor)actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()));
		Log.Instance.Info((ELogModule)34, (ELogAuthor)58, "---------------------------------------------", default(ReadOnlySpan<(string, object)>));
		Log.Instance.Info((ELogModule)34, (ELogAuthor)58, "CharacterAkComponent Tick Debug;", new ReadOnlySpan<(string, object)>(("Actor:", (object)name)));
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			UAkComponent val3 = (UAkComponent)(object)((val2 is UAkComponent) ? val2 : null);
			if (val3 != null)
			{
				FVectorDouble val4 = ((USceneComponent)val3).D_K2_GetComponentLocation();
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)actor, val4, 15f, 12, (Nullable)ColorUtils.LinearRed, 0f, 0f);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Comp:", val3);
				buffer[1] = ("AttachSocketName:", ((USceneComponent)val3).AttachSocketName);
				instance.Info((ELogModule)34, (ELogAuthor)58, "-----------AkComponent信息:", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		Log.Instance.Info((ELogModule)34, (ELogAuthor)58, "-----------AkStatic信息:", new ReadOnlySpan<(string, object)>(("State:", (object)AkComponentStatic.AkMoveState)));
	}

	public UAkComponent GetAkComponentBySocketName(FName socketName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		FName val = socketName;
		if (FNameUtil.IsEmpty((Nullable)val))
		{
			val = CharacterNameDefines.Instance.HIT_CASE_NAME;
		}
		TsBaseCharacter actor = ActorComp.Actor;
		UAkComponent val2;
		if (IsFirstGet)
		{
			UActorComponent componentByClass = ((AActor)actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()));
			val2 = (UAkComponent)(object)((componentByClass is UAkComponent) ? componentByClass : null);
			IsFirstGet = false;
			if (val2 == null)
			{
				UActorComponent val3 = ((AActor)actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				val2 = (UAkComponent)(object)((val3 is UAkComponent) ? val3 : null);
			}
		}
		else
		{
			UActorComponent val4 = ((AActor)actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			val2 = (UAkComponent)(object)((val4 is UAkComponent) ? val4 : null);
		}
		((USceneComponent)val2).K2_AttachToComponent((USceneComponent)(object)((ACharacter)ActorComp.Actor).Mesh, val, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, true, true);
		Nullable val5 = CreatureData?.GetEntityType();
		if ((int)val5.GetValueOrDefault() == 1 || (int)val5.GetValueOrDefault() == 2)
		{
			val2.bEnableOcclusion = true;
		}
		UpdateSwitch();
		DynamicConditionProxy.Init(ActorComp, AkComponentConfig.Value);
		RefreshEntityTypesVolumeControl();
		return val2;
	}

	private void UpdateAudioEnvironment()
	{
		if (Time.Instance.Now - LastUpdateEnvironmentAudioTime > 500.0)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp == null || !((EntityComponent)actorComp).Valid)
			{
				LastUpdateEnvironmentAudioTime = Time.Instance.Now;
			}
			else if (Vector.DistSquared(LastUpdateEnvironmentAudioLocation, ActorComp.ActorLocationProxy) > 4.0)
			{
				LastUpdateEnvironmentAudioLocation.DeepCopy(ActorComp.ActorLocationProxy);
				LastUpdateEnvironmentAudioTime = Time.Instance.Now;
			}
		}
	}

	public void SetFoleySynthFileDebug(bool debug, int[] models)
	{
		FoleySynthController?.SetDebug(debug, models);
	}

	public static void SetGlobalCharacterFoleySynthFileDebug(bool debug, int[] models)
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		CharacterAkComponent component = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterAkComponent>();
		if (component != null)
		{
			if (models.Length != 0)
			{
				component.SetFoleySynthFileDebug(debug, models);
			}
			else
			{
				component.SetDebug(debug);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterAkComponent characterAkComponent = (CharacterAkComponent)(object)componentTemplate;
		if (characterAkComponent.CreatureData == null)
		{
			CreatureData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureData), "CreatureData"))
		{
			return false;
		}
		if (characterAkComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterAkComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterAkComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		IsFirstGet = characterAkComponent.IsFirstGet;
		IsRole = characterAkComponent.IsRole;
		IsP1 = characterAkComponent.IsP1;
		AkComponentConfig = characterAkComponent.AkComponentConfig;
		if (characterAkComponent.FoleySynthAllConfig != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FoleySynthAllConfig), "FoleySynthAllConfig"))
		{
			return false;
		}
		Debug = characterAkComponent.Debug;
		WaterDepth = characterAkComponent.WaterDepth;
		if (characterAkComponent.FoleySynthController == null)
		{
			FoleySynthController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FoleySynthController), "FoleySynthController"))
		{
			return false;
		}
		if (characterAkComponent.DynamicConditionProxy == null)
		{
			DynamicConditionProxy = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DynamicConditionProxy), "DynamicConditionProxy"))
		{
			return false;
		}
		FootSwitch = characterAkComponent.FootSwitch;
		LastUpdateEnvironmentAudioTime = characterAkComponent.LastUpdateEnvironmentAudioTime;
		if (characterAkComponent.LastUpdateEnvironmentAudioLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastUpdateEnvironmentAudioLocation), "LastUpdateEnvironmentAudioLocation"))
		{
			return false;
		}
		if (characterAkComponent.AudioResult == null)
		{
			AudioResult = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioResult), "AudioResult"))
		{
			return false;
		}
		return true;
	}
}
