using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class CharacterSkinDamageComponent : EntityComponent, IStaticVariableResetter
{
	private const int SKIN_DAMAGE_TIME = 20;

	private const int SKIN_DAMAGE_LEVEL1_COUNT = 7;

	private const int SKIN_DAMAGE_LEVEL2_COUNT = 14;

	[StaticVariableRuleIgnore]
	private static readonly FName newDamageIntensityName;

	[StaticVariableRuleIgnore]
	private static readonly FName newDamageOnName;

	[StaticVariableRuleIgnore]
	private static readonly FName newDamageOffName;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ESkinDamageType, int> skinDamageTagMap;

	private CreatureDataComponent? CreatureDataComp;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private UKuroChangeSkeletalMaterialsComponent? KuroChangeSkeletalMaterialsComponent;

	private ESkinDamageType SkinDamageTypeInternal;

	private double BattleStartTime;

	private double BattleEndTime;

	private int BeHitCount;

	private string Path = "";

	private TimerHandle? EndSkinDamageTimer;

	public string CuePath = "";

	public bool IsCueIgnoreEnableSetting;

	private TimerHandle? MorphTimer;

	private float MaterialPropertyValue = -1f;

	public static bool EnableSkinDamage;

	public ESkinDamageType SkinDamageType
	{
		get
		{
			return SkinDamageTypeInternal;
		}
		set
		{
			TagComp.RemoveTag(skinDamageTagMap[SkinDamageTypeInternal]);
			SkinDamageTypeInternal = value;
			TagComp.AddTag(skinDamageTagMap[SkinDamageTypeInternal]);
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterSkinDamageComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		newDamageIntensityName = new FName("DamageIntensity");
		newDamageOnName = new FName("NewDamageOn");
		newDamageOffName = new FName("NewDamageOff");
		skinDamageTagMap = new Dictionary<ESkinDamageType, int>
		{
			{
				ESkinDamageType.Normal,
				GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.无战损"]
			},
			{
				ESkinDamageType.Damage1,
				GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.战损.一级战损"]
			},
			{
				ESkinDamageType.Damage2,
				GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.战损.二级战损"]
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		MaterialPropertyValue = -1f;
		SkinDamageType = ESkinDamageType.Normal;
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add(EEventName.OnRoleGoDown, (Delegate)new Action<int>(OnRoleGoDown));
		EventSystem.Instance.Add(EEventName.OnResetSkinDamageMode, (Action)OnResetSkinDamageMode);
		EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, OnBeHit);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnRevive);
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
		EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.OnRoleGoDown, (Delegate)new Action<int>(OnRoleGoDown));
		EventSystem.Instance.Remove(EEventName.OnResetSkinDamageMode, (Action)OnResetSkinDamageMode);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnBeHit));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnRevive);
		EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
		EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		DestroyTimer();
		DestroyMorphTimer();
		return true;
	}

	private void TryAddKuroChangeSkeletalMaterialsComponent()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)ActorComp.Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroChangeSkeletalMaterialsComponent.StaticClass()));
		KuroChangeSkeletalMaterialsComponent = (UKuroChangeSkeletalMaterialsComponent?)(object)((componentByClass is UKuroChangeSkeletalMaterialsComponent) ? componentByClass : null);
		UKuroChangeSkeletalMaterialsComponent? kuroChangeSkeletalMaterialsComponent = KuroChangeSkeletalMaterialsComponent;
		if (kuroChangeSkeletalMaterialsComponent == null || !((UnrealObject)kuroChangeSkeletalMaterialsComponent).IsValid())
		{
			UActorComponent val = ((AActor)ActorComp.Actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroChangeSkeletalMaterialsComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, CharacterNameDefines.Instance.CHANGE_SKELETAL_MATERIALS_COMP_NAME);
			KuroChangeSkeletalMaterialsComponent = (UKuroChangeSkeletalMaterialsComponent?)(object)((val is UKuroChangeSkeletalMaterialsComponent) ? val : null);
		}
	}

	private void OnBattleStateChanged(bool inFight)
	{
		DestroyTimer();
		if (inFight)
		{
			BattleStartTime = Time.Instance.WorldTimeSeconds;
			BattleEndTime = 0.0;
		}
		else
		{
			BattleStartTime = 0.0;
			BattleEndTime = Time.Instance.WorldTimeSeconds;
			SetTimer();
		}
		BeHitCount = 0;
	}

	private void OnBeHit(HitInformation hitData, HitContext _)
	{
		if (BattleStartTime != 0.0)
		{
			CharacterActorComponent component = hitData.Attacker.GetComponent<CharacterActorComponent>();
			if (component == null || CampUtils.GetCampRelationship(component.Actor.Camp, ActorComp.Actor.Camp) == ERelation.Enemy)
			{
				BeHitCount++;
				ApplyBeHitCount();
			}
		}
	}

	private void ApplyBeHitCount()
	{
		double num = Time.Instance.WorldTimeSeconds - BattleStartTime;
		if (num > 20.0)
		{
			if (BeHitCount > 14)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("battleStartDuration", num);
				buffer[1] = ("BeHitCount", BeHitCount);
				ApplySkinDamageByType(ESkinDamageType.Damage2, force: false, "加载2级战损贴图（受击）", buffer);
			}
			else if (BeHitCount > 7)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("battleStartDuration", num);
				buffer2[1] = ("BeHitCount", BeHitCount);
				ApplySkinDamageByType(ESkinDamageType.Damage1, force: false, "加载1级战损贴图（受击）", buffer2);
			}
		}
	}

	private void OnRevive()
	{
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			ApplySkinDamageByType(ESkinDamageType.Damage2, false, "加载2级战损贴图（复活）", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnTeleportStart(bool _)
	{
		ApplySkinDamageByType(ESkinDamageType.Normal, false, "战损恢复（传送）", default(ReadOnlySpan<(string, object)>));
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		DestroyMorphTimer();
		MorphTimer = TimerSystem.Instance.Delay((TTimerAction)OnDelayAfterMorphTypeChanged, 100f, (Stat)null, (string)null, true, 1f);
	}

	private void OnDelayAfterMorphTypeChanged(float delta)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		MorphTimer = null;
		if (!(MaterialPropertyValue < 0f))
		{
			ActorComp?.Actor.CharRenderingComponent?.SetMaterialPropertyFloatV2(newDamageIntensityName, MaterialPropertyValue, (EKuroCharBodySpecifiedType)1, (EKuroCharSlotSpecifiedType)2, (EKuroCharMeshPart)17);
		}
	}

	private void DestroyMorphTimer()
	{
		if (TimerSystem.Instance.Has(MorphTimer))
		{
			TimerSystem.Instance.Remove(MorphTimer);
			MorphTimer = null;
		}
	}

	private void OnRoleGoDown(int entityId)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id && BattleEndTime != 0.0 && Time.Instance.WorldTimeSeconds - BattleEndTime > 20.0)
		{
			ApplySkinDamageByType(ESkinDamageType.Normal, false, "战损恢复（下场）", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void DestroyTimer()
	{
		if (EndSkinDamageTimer != null)
		{
			TimerSystem.Instance.Remove(EndSkinDamageTimer);
			EndSkinDamageTimer = null;
		}
	}

	private void SetTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		EndSkinDamageTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EndSkinDamageTimer = null;
			if (SceneTeamModel.Instance.GetCurrentEntity?.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				ApplySkinDamageByType(ESkinDamageType.Normal, false, "战损恢复（定时器）", default(ReadOnlySpan<(string, object)>));
			}
		}), 20f, (Stat)null, (string)null, true, 1f);
	}

	private string? GetSkinDamagePath(ESkinDamageType type)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = CreatureDataComp.GetRoleConfig();
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.SkinDamage((int)type);
		}
		string text = (string)obj;
		string text2 = null;
		if (!string.IsNullOrEmpty(text))
		{
			text2 = ActorComp.GetReplaceEffect(text);
		}
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		return text2;
	}

	public void ApplySkinDamageByType(ESkinDamageType type, bool force, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if ((SkinDamageType == type && !force) || (!EnableSkinDamage && !force))
		{
			return;
		}
		SkinDamageType = type;
		if (string.IsNullOrEmpty(CuePath) || force)
		{
			string skinDamagePath = GetSkinDamagePath(type);
			if (!string.IsNullOrEmpty(skinDamagePath))
			{
				ApplySkinDamage(skinDamagePath, force, message, pairs);
			}
		}
	}

	public void ApplySkinDamage(string damagePath, bool force, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if ((!EnableSkinDamage && !force) || Path == damagePath)
		{
			return;
		}
		Path = damagePath;
		ResourceSystem.Instance.LoadAsync<UKuroChangeMaterialsTextures>(damagePath, (Action<UKuroChangeMaterialsTextures, string>)((UKuroChangeMaterialsTextures? res, string path) =>
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			if (res != null)
			{
				Entity entity = ((EntityComponent)this).Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					TsBaseCharacter actor = ActorComp.Actor;
					if (actor != null && ((UnrealObject)actor).IsValid() && !(path != Path))
					{
						UKuroChangeSkeletalMaterialsComponent? kuroChangeSkeletalMaterialsComponent = KuroChangeSkeletalMaterialsComponent;
						if (kuroChangeSkeletalMaterialsComponent == null || !((UnrealObject)kuroChangeSkeletalMaterialsComponent).IsValid())
						{
							TryAddKuroChangeSkeletalMaterialsComponent();
						}
						if (res.ParameterName == newDamageOnName)
						{
							MaterialPropertyValue = 1f;
							ActorComp.Actor.CharRenderingComponent?.SetMaterialPropertyFloatV2(newDamageIntensityName, 1f, (EKuroCharBodySpecifiedType)1, (EKuroCharSlotSpecifiedType)2, (EKuroCharMeshPart)17);
						}
						else if (res.ParameterName == newDamageOffName)
						{
							MaterialPropertyValue = 0f;
							ActorComp.Actor.CharRenderingComponent?.SetMaterialPropertyFloatV2(newDamageIntensityName, 0f, (EKuroCharBodySpecifiedType)1, (EKuroCharSlotSpecifiedType)2, (EKuroCharMeshPart)17);
						}
						else
						{
							MaterialPropertyValue = -1f;
							UKuroChangeSkeletalMaterialsComponent? kuroChangeSkeletalMaterialsComponent2 = KuroChangeSkeletalMaterialsComponent;
							if (kuroChangeSkeletalMaterialsComponent2 != null)
							{
								kuroChangeSkeletalMaterialsComponent2.ChangeMaterialsWithDataAsset(res);
							}
						}
					}
				}
			}
		}), 100, "js_undefined");
	}

	private void OnResetSkinDamageMode()
	{
		if (!string.IsNullOrEmpty(CuePath) && IsCueIgnoreEnableSetting)
		{
			ApplySkinDamage(CuePath, true, "战损开关改变, 存在无视开关的Cue战损", default(ReadOnlySpan<(string, object)>));
		}
		else if (!EnableSkinDamage)
		{
			ApplySkinDamageByType(ESkinDamageType.Normal, true, "战损开关设置为关闭", default(ReadOnlySpan<(string, object)>));
		}
		else if (!string.IsNullOrEmpty(CuePath))
		{
			ApplySkinDamage(CuePath, false, "战损开关设置为开启, Cue战损重新生效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ApplyBeHitCount();
		}
	}

	public void ResetCueSkinDamage()
	{
		if (!string.IsNullOrEmpty(CuePath))
		{
			CuePath = string.Empty;
			bool isCueIgnoreEnableSetting = IsCueIgnoreEnableSetting;
			IsCueIgnoreEnableSetting = false;
			if (EnableSkinDamage)
			{
				ApplySkinDamageByType(SkinDamageType, isCueIgnoreEnableSetting, "GameplayCueSkinDamage销毁", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				ApplySkinDamageByType(ESkinDamageType.Normal, isCueIgnoreEnableSetting, "GameplayCueSkinDamage销毁", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		EnableSkinDamage = true;
	}

	public static void ResetStaticDefaultValue()
	{
		EnableSkinDamage = true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSkinDamageComponent characterSkinDamageComponent = (CharacterSkinDamageComponent)(object)componentTemplate;
		if (characterSkinDamageComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterSkinDamageComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSkinDamageComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterSkinDamageComponent.KuroChangeSkeletalMaterialsComponent == null)
		{
			KuroChangeSkeletalMaterialsComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KuroChangeSkeletalMaterialsComponent), "KuroChangeSkeletalMaterialsComponent"))
		{
			return false;
		}
		SkinDamageTypeInternal = characterSkinDamageComponent.SkinDamageTypeInternal;
		BattleStartTime = characterSkinDamageComponent.BattleStartTime;
		BattleEndTime = characterSkinDamageComponent.BattleEndTime;
		BeHitCount = characterSkinDamageComponent.BeHitCount;
		Path = characterSkinDamageComponent.Path;
		if (characterSkinDamageComponent.EndSkinDamageTimer == null)
		{
			EndSkinDamageTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndSkinDamageTimer), "EndSkinDamageTimer"))
		{
			return false;
		}
		CuePath = characterSkinDamageComponent.CuePath;
		IsCueIgnoreEnableSetting = characterSkinDamageComponent.IsCueIgnoreEnableSetting;
		if (characterSkinDamageComponent.MorphTimer == null)
		{
			MorphTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphTimer), "MorphTimer"))
		{
			return false;
		}
		MaterialPropertyValue = characterSkinDamageComponent.MaterialPropertyValue;
		return true;
	}
}
