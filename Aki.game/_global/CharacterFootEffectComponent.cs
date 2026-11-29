using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Season;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Extension;

public class CharacterFootEffectComponent : EntityComponent
{
	[EnumExtensions]
	public enum EFootstepTexture
	{
		[EnumStringMember("DirtSurface")]
		DirtSurface,
		[EnumStringMember("ConcreteSurface")]
		ConcreteSurface,
		[EnumStringMember("GrassSurface")]
		GrassSurface,
		[EnumStringMember("MetalSheetSurface")]
		MetalSheetSurface,
		[EnumStringMember("MetalHardSurface")]
		MetalHardSurface,
		[EnumStringMember("WoodFloorSurface")]
		WoodFloorSurface,
		[EnumStringMember("WaterSurface")]
		WaterSurface,
		[EnumStringMember("FabricSurface")]
		FabricSurface,
		[EnumStringMember("SandSurface")]
		SandSurface,
		[EnumStringMember("IceSurface")]
		IceSurface,
		[EnumStringMember("SnowSurface")]
		SnowSurface,
		[EnumStringMember("VoicelessSurface")]
		VoicelessSurface
	}

	public class CharacterFootEffectConfig
	{
		public TSoftObjectPtr<UEffectModelBase>? EffectPath;

		public bool PriorToGlobal;
	}

	public class CharacterSpecialFootEffectConfig
	{
		public FGameplayTag Tag;

		public int SortId;

		public int OverrideGlobalFootEffect;

		public int OverrideOtherCharacterFootEffect;

		public TSoftObjectPtr<UEffectModelBase>? EffectPath;
	}

	private const string PROFILE_KEY = "CharacterFootEffectComponent_FootTrace";

	private const int FOOTPRINT_DETECT_DURATION = 150;

	private const int FOOTPRINT_SPAWN_DURATION = 200;

	private const int FOOTPRINT_SPAWN_MIN_DISTANCE_SQUARED = 500;

	private const int SPRINT_FOOTEFFECT_DETECT_HEIGHT = 50;

	private const int NORMAL_FOOTEFFECT_DETECT_HEIGHT = 15;

	private const int MATERIAL_ID_WAT = 6;

	private const int MATERIAL_ID_SHR = 14;

	private const int FOOTPRINT_FORWARD_OFFSET = 5;

	private const int SNOW_DETECT_SKY_HEIGHT = 5000;

	private const int SNOW_FOOTPRINT_EPSILON = 50;

	private const string RAIN_FOOT_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_FX_SI3_Water_Step01.DA_FX_SI3_Water_Step01";

	private CharacterActorComponent? ActorComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	private UKuroEnviInteractionComponent? EnviInteractionComp;

	private UTraceSphereElement? FootTraceElement;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector TmpHitLocation = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Vector FootLocation = Vector.Create();

	private Stat StatTraceDelegate = Stat.Create("CharacterFootEffectComponent.AsyncTraceDelegate", "", "");

	private Stat StatGetFootTexture = Stat.Create("CharacterFootEffectComponent.GetFootTexture", "", "");

	private Stat StatPostFootsteupAudio = Stat.Create("CharacterFootEffectComponent.PostFootStepAudio", "", "");

	private readonly Dictionary<EPhysicalSurface, CharacterFootEffectConfig> FootprintMap = new Dictionary<EPhysicalSurface, CharacterFootEffectConfig>();

	private readonly Dictionary<int, List<CharacterSpecialFootEffectConfig>> CharacterFootprintMap = new Dictionary<int, List<CharacterSpecialFootEffectConfig>>();

	private double LastSpawnFootprintTime;

	private double LastDetectFootstepTime;

	private readonly Vector LastSpawnFootprintLocation = Vector.Create();

	private readonly Vector LeftHitLocation = Vector.Create();

	private readonly Vector RightHitLocation = Vector.Create();

	public static readonly FName LeftFootSocketName = new FName("Bip001LFoot");

	public static readonly FName RightFootSocketName = new FName("Bip001RFoot");

	private FAsyncTraceDelegate? LeftFootprintDelegate;

	private FAsyncTraceDelegate? RightFootprintDelegate;

	private FAsyncTraceDelegate? FootVoiceDelegate;

	private FAsyncTraceDelegate? SeasonFootstepDelegate;

	private UTraceLineElement? SeasonTraceElement;

	public bool IsOnExposedSurface = true;

	private readonly Vector SnowHitLocation = Vector.Create();

	private readonly Vector FootVoiceHitLocation = Vector.Create();

	private CharacterAnimationComponent? AnimComp;

	private bool IsLeftFootOnGround;

	private bool IsRightFootOnGround;

	private bool IsTriggerEffect;

	private bool IsLeftFootHit;

	private bool IsRightFootHit;

	public static readonly FName FootstepCurveName = new FName("Foot_voice");

	private TraceHandle? TraceHandleLeftFootprint;

	private TraceHandle? TraceHandleRightFootprint;

	private TraceHandle? TraceHandleFootVoice;

	private TraceHandle? TraceHandleSnowFootprint;

	public override Type[] Dependencies => new Type[5]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterAudioComponent),
		typeof(CharacterAnimationComponent),
		typeof(CharacterUnifiedStateComponent),
		typeof(CreatureDataComponent)
	};

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		((EntityComponent)this).OnInit();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected Obj, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		((EntityComponent)this).OnStart();
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		CharacterAnimationComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		CharacterAudioComponent component3 = ((EntityComponent)this).Entity.GetComponent<CharacterAudioComponent>();
		if (component3 == null || !((EntityComponent)component3).Valid)
		{
			return false;
		}
		CreatureDataComponent component4 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component4 == null || !((EntityComponent)component4).Valid)
		{
			return false;
		}
		CharacterUnifiedStateComponent component5 = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		if (component5 == null || !((EntityComponent)component5).Valid)
		{
			return false;
		}
		ActorComp = component;
		UnifiedStateComp = component5;
		TsBaseCharacter actor = ActorComp.Actor;
		if (((UnrealObject)actor).IsValid())
		{
			UActorComponent componentByClass = ((AActor)actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
			EnviInteractionComp = (UKuroEnviInteractionComponent?)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
		}
		FootTraceElement = UE.NewObject<UTraceSphereElement>((UnrealUObject)(object)GlobalData.World, (string)null, (EObjectFlags)0);
		((UTraceBaseElement)FootTraceElement).bIsSingle = true;
		((UTraceBaseElement)FootTraceElement).bTraceComplex = true;
		((UTraceBaseElement)FootTraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)FootTraceElement).WorldContextObject = (UObject)(object)ActorComp.Actor;
		FootTraceElement.Radius = 10f;
		((UTraceBaseElement)FootTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		foreach (SFootprint item in DataTableUtil.GetDataTableAllRow<SFootprint>(EDataTable.Footprint))
		{
			CharacterFootEffectConfig characterFootEffectConfig = new CharacterFootEffectConfig();
			characterFootEffectConfig.EffectPath = item.Effect;
			characterFootEffectConfig.PriorToGlobal = item.PriorToGlobal;
			FootprintMap.Add(TEnumAsByte<EPhysicalSurface>.op_Implicit(item.SurfaceType), characterFootEffectConfig);
		}
		List<SCharacterFootprint> dataTableAllRow = DataTableUtil.GetDataTableAllRow<SCharacterFootprint>(EDataTable.SCharacterFootPrint);
		for (int i = 0; i < dataTableAllRow.Count; i++)
		{
			SCharacterFootprint sCharacterFootprint = dataTableAllRow[i];
			CharacterSpecialFootEffectConfig characterSpecialFootEffectConfig = new CharacterSpecialFootEffectConfig();
			characterSpecialFootEffectConfig.Tag = sCharacterFootprint.Tag;
			characterSpecialFootEffectConfig.EffectPath = sCharacterFootprint.Effect;
			characterSpecialFootEffectConfig.SortId = sCharacterFootprint.SortID;
			characterSpecialFootEffectConfig.OverrideGlobalFootEffect = sCharacterFootprint.OverrideGlobalFootEffect;
			characterSpecialFootEffectConfig.OverrideOtherCharacterFootEffect = sCharacterFootprint.OverrideOtherCharacterFootEffect;
			int key = GameplayTagExtensions.TagId(sCharacterFootprint.Tag);
			CharacterFootprintMap.TryAdd(key, new List<CharacterSpecialFootEffectConfig>());
			CharacterFootprintMap[key].Add(characterSpecialFootEffectConfig);
		}
		LeftFootprintDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(LeftFootprintHandle));
		RightFootprintDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(RightFootprintHandle));
		FootVoiceDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(FootVoiceHandle));
		SeasonFootstepDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(SeasonFootstepHandle));
		SeasonTraceElement = new UTraceLineElement();
		((UTraceBaseElement)SeasonTraceElement).bIsSingle = true;
		((UTraceBaseElement)SeasonTraceElement).bTraceComplex = false;
		((UTraceBaseElement)SeasonTraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)SeasonTraceElement).WorldContextObject = (UObject)(object)ActorComp.Actor;
		((UTraceBaseElement)SeasonTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		return true;
	}

	protected override bool OnEnd()
	{
		ActorComp = null;
		UTraceSphereElement? footTraceElement = FootTraceElement;
		if (footTraceElement != null)
		{
			((UTraceBaseElement)footTraceElement).Dispose();
		}
		FootTraceElement = null;
		FootprintMap.Clear();
		CharacterFootprintMap.Clear();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(LeftFootprintHandle));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(RightFootprintHandle));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(FootVoiceHandle));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(SeasonFootstepHandle));
		LeftFootprintDelegate = null;
		RightFootprintDelegate = null;
		FootVoiceDelegate = null;
		SeasonFootstepDelegate = null;
		UTraceLineElement? seasonTraceElement = SeasonTraceElement;
		if (seasonTraceElement != null)
		{
			((UTraceBaseElement)seasonTraceElement).Dispose();
		}
		SeasonTraceElement = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		UpdateEnvironmentInfoAtFootLocation();
	}

	public TraceHandle DetectFootGround(FName boneName, FAsyncTraceDelegate delg)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		if (obj == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)64, "CharacterFootEffectComponent's ActorComp or ActorComp.Actor or ActorComp.Actor.Mesh is null!", default(ReadOnlySpan<(string, object)>));
			throw new ArgumentNullException();
		}
		if (UnifiedStateComp == null)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)64, "CharacterFootEffectComponent's UnifiedStateComp is null!", default(ReadOnlySpan<(string, object)>));
			throw new ArgumentNullException();
		}
		LastDetectFootstepTime = Time.Instance.Now;
		Vector startLocation = StartLocation;
		FVectorDouble val = ((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketLocation(boneName);
		startLocation.FromUeVector(ref val);
		ActorComp.ActorUpProxy.Multiply((double)((UnifiedStateComp.MoveState == ECharMoveState.Sprint) ? (-50) : (-15)), EndLocation);
		EndLocation.AdditionEqual(StartLocation);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)FootTraceElement, (IVector)(object)StartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)FootTraceElement, (IVector)(object)EndLocation);
		return TraceElementCommon.Instance.AsyncSphereTrace(FootTraceElement, "CharacterFootEffectComponent_FootTrace", delg);
	}

	private Nullable GetPlayerInsideSeason()
	{
		SeasonController instance = SeasonController.Instance;
		SeasonModel instance2 = SeasonModel.Instance;
		if (instance2 != null && instance != null)
		{
			foreach (int activeAreaId in instance2.ActiveAreaIds)
			{
				if (instance2.IsAreaActive(activeAreaId))
				{
					return instance.GetSeasonByAreaId(activeAreaId);
				}
			}
		}
		return null;
	}

	public EFootstepTexture GetFootstepTexture()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		if (FootTraceElement == null)
		{
			throw new ArgumentNullException("FootTraceElement");
		}
		UTraceSphereElement? footTraceElement = FootTraceElement;
		UKuroHitResult val = ((footTraceElement != null) ? ((UTraceBaseElement)footTraceElement).HitResult : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return EFootstepTexture.DirtSurface;
		}
		TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
		if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid())
		{
			return EFootstepTexture.DirtSurface;
		}
		Vector tmpHitLocation = TmpHitLocation;
		bool flag = false;
		Nullable val2 = ((val.PhysMaterials.Num() > 0) ? new Nullable(val.PhysMaterials.Get(0)) : ((Nullable)null));
		CharRenderingComponent? charRenderingComponent = tsBaseCharacter.CharRenderingComponent;
		if (charRenderingComponent != null && charRenderingComponent.GetInWater())
		{
			flag = (double)tsBaseCharacter.CharRenderingComponent.GetWaterHitLocationZ() > tmpHitLocation.Z - (double)FootTraceElement.Radius;
		}
		else
		{
			UPhysicalMaterial componentPhysicalMaterial = UKuroRenderingRuntimeBPPluginBPLibrary.GetComponentPhysicalMaterial(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.Components.Get(0)));
			if (componentPhysicalMaterial != null && ((UnrealObject)componentPhysicalMaterial).IsValid() && ((UnrealUObject)componentPhysicalMaterial).GetName() == "WaterLightLand")
			{
				flag = true;
			}
		}
		if (flag)
		{
			return CheckWaterSurfaceType();
		}
		TraceElementCommon.Instance.GetHitLocation(val, 0, (IVector)(object)tmpHitLocation);
		FoliageAudioInfo foliageAudioInfo = AudioUtils.Instance.QueryFoliageAudioPhysicalMaterial(tmpHitLocation.ToUeVector(false), ((EntityComponent)this).Entity);
		bool flag2 = false;
		EFootstepTexture result = EFootstepTexture.DirtSurface;
		if (foliageAudioInfo.IsHitFoliage && foliageAudioInfo.PhysicalMaterial != null)
		{
			val2 = new TWeakObjectPtr<UPhysicalMaterial>(foliageAudioInfo.PhysicalMaterial);
		}
		if ((int)GetPlayerInsideSeason().GetValueOrDefault() == 3 && IsOnExposedSurface)
		{
			flag2 = true;
			result = EFootstepTexture.SnowSurface;
		}
		else if (val2.HasValue && val2.GetValueOrDefault().IsValid(false, false))
		{
			TEnumAsByte<EPhysicalSurface> surfaceType = val2.Value.Get().SurfaceType;
			if (surfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)6) || surfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)14))
			{
				flag2 = true;
				result = EFootstepTexture.DirtSurface;
			}
			else
			{
				flag2 = Enum.TryParse<EFootstepTexture>(((object)UKuroAudioMaterialSettings.GetFootstepTextureName(TEnumAsByte<EPhysicalSurface>.op_Implicit(surfaceType))/*cast due to constrained. prefix*/).ToString(), out result);
				if (!flag2)
				{
					result = EFootstepTexture.DirtSurface;
				}
			}
		}
		if (!flag2)
		{
			result = EFootstepTexture.DirtSurface;
		}
		return result;
	}

	public void PostFootstepVoice()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		if (!(Time.Instance.Now - LastDetectFootstepTime < 150.0))
		{
			LastDetectFootstepTime = Time.Instance.Now;
			if (ActorComp != null)
			{
				StartLocation.DeepCopy(ActorComp.ActorLocationProxy);
				ActorComp.ActorUpProxy.Multiply((double)(-15f - ActorComp.ScaledHalfHeight), EndLocation);
				EndLocation.AdditionEqual(StartLocation);
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)FootTraceElement, (IVector)(object)StartLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)FootTraceElement, (IVector)(object)EndLocation);
				TraceHandleFootVoice = TraceElementCommon.Instance.AsyncSphereTrace(FootTraceElement, "CharacterFootEffectComponent_FootTrace", FootVoiceDelegate);
				if ((int)GetPlayerInsideSeason().GetValueOrDefault() == 3)
				{
					ActorComp.ActorUpProxy.Multiply(5000.0, TmpVector);
					TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
					TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SeasonTraceElement, (IVector)(object)TmpVector);
					TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SeasonTraceElement, (IVector)(object)EndLocation);
					TraceHandleSnowFootprint = TraceElementCommon.Instance.AsyncLineTrace(SeasonTraceElement, "CharacterFootEffectComponent_FootTrace", SeasonFootstepDelegate);
				}
				else
				{
					IsOnExposedSurface = false;
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)29, (ELogAuthor)64, "CharacterFootEffectComponent's ActorComp is null!", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			PostFootstepAudio();
		}
	}

	private string? GetFootprintEffectPath(UPhysicalMaterial localPhysMaterial)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UPhysicalMaterial getPhysMaterial = SceneTeamModel.Instance.GetPhysMaterial;
		FootprintMap.TryGetValue(TEnumAsByte<EPhysicalSurface>.op_Implicit(localPhysMaterial.SurfaceType), out CharacterFootEffectConfig value);
		string text = null;
		if (getPhysMaterial != null)
		{
			FootprintMap.TryGetValue(TEnumAsByte<EPhysicalSurface>.op_Implicit(getPhysMaterial.SurfaceType), out CharacterFootEffectConfig value2);
			if (value2 != null && (value == null || !value.PriorToGlobal))
			{
				TSoftObjectPtr<UEffectModelBase>? effectPath = value2.EffectPath;
				text = ((effectPath != null) ? ((FSoftObjectPtr)effectPath).ToAssetPathName() : null);
			}
		}
		if (string.IsNullOrEmpty(text) && value != null)
		{
			TSoftObjectPtr<UEffectModelBase>? effectPath2 = value.EffectPath;
			text = ((effectPath2 != null) ? ((FSoftObjectPtr)effectPath2).ToAssetPathName() : null);
		}
		return text;
	}

	private List<string> GetFootprintEffectPaths(UPhysicalMaterial localPhysMaterial)
	{
		string footprintEffectPath = GetFootprintEffectPath(localPhysMaterial);
		CharacterSpecialFootEffectConfig bestCharacterFootEffectConfig = GetBestCharacterFootEffectConfig();
		if (bestCharacterFootEffectConfig == null)
		{
			if (string.IsNullOrEmpty(footprintEffectPath))
			{
				return new List<string>();
			}
			int num = 1;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = footprintEffectPath;
			return list;
		}
		return ApplyCharacterEffectStrategy(bestCharacterFootEffectConfig, footprintEffectPath);
	}

	private CharacterSpecialFootEffectConfig? GetBestCharacterFootEffectConfig()
	{
		Entity entity = ((EntityComponent)this).Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return null;
		}
		CharacterSpecialFootEffectConfig result = null;
		int num = int.MinValue;
		foreach (KeyValuePair<int, List<CharacterSpecialFootEffectConfig>> item in CharacterFootprintMap)
		{
			if (!baseTagComponent.HasTag(item.Key))
			{
				continue;
			}
			foreach (CharacterSpecialFootEffectConfig item2 in item.Value)
			{
				if (item2.SortId > num)
				{
					num = item2.SortId;
					result = item2;
				}
			}
		}
		return result;
	}

	private List<string> ApplyCharacterEffectStrategy(CharacterSpecialFootEffectConfig characterConfig, string? baseEffectPath)
	{
		TSoftObjectPtr<UEffectModelBase>? effectPath = characterConfig.EffectPath;
		string text = ((effectPath != null) ? ((FSoftObjectPtr)effectPath).ToAssetPathName() : null);
		List<string> list = new List<string>();
		switch (characterConfig.OverrideGlobalFootEffect)
		{
		case 2:
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			break;
		case 1:
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			if (!string.IsNullOrEmpty(baseEffectPath))
			{
				list.Add(baseEffectPath);
			}
			break;
		default:
			if (!string.IsNullOrEmpty(baseEffectPath))
			{
				list.Add(baseEffectPath);
			}
			break;
		}
		return list;
	}

	private void CalculateFootprintTransform(UKuroHitResult hitResult, Vector baseLocation, Vector outLocation, Rotator outRotation)
	{
		if (ActorComp == null)
		{
			throw new ArgumentNullException("ActorComp");
		}
		ActorComp.ActorForwardProxy.Multiply(5.0, TmpVector);
		TraceElementCommon.Instance.GetImpactNormal(hitResult, 0, (IVector)(object)TmpVector2);
		Vector.VectorPlaneProject(TmpVector, TmpVector2, TmpVector3);
		TmpVector3.AdditionEqual(baseLocation);
		outLocation.DeepCopy(TmpVector3);
		MathUtils.Instance.LookRotationUpFirst(ActorComp.ActorForwardProxy, TmpVector2, (object)outRotation);
	}

	private void SpawnRainFootEffect(Vector location, Rotator rotation, UPhysicalMaterial? localPhysmaterial)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (localPhysmaterial != null && EnviInteractionComp != null && ActorComp != null && EnviInteractionComp.bUpdateRainOcclusion && localPhysmaterial.SurfaceType != TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)10) && EnviInteractionComp.GetRainWalkOcclusionParam() < 0.9f && !EnviInteractionComp.GetEnviInteractionData().bInWater)
		{
			Vector tmpVector = TmpVector3;
			if (ActorComp.Owner is TsBaseCharacter tsBaseCharacter && tsBaseCharacter != null && ((ACharacter)tsBaseCharacter).Mesh != null)
			{
				tmpVector.Z = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_K2_GetComponentLocation().Z;
			}
			EffectSystem instance = EffectSystem.Instance;
			UWorld? world = GlobalData.World;
			FRotator val = TmpRotator.ToUeRotator();
			FVectorDouble val2 = TmpVector3.ToUeVector(false);
			FVectorDouble val3 = Vector.OneVectorProxy.ToUeVector(false);
			FVector val4 = FVectorDouble.op_Implicit(ref val3);
			instance.SpawnUnloopedEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val, ref val2, ref val4)), "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_FX_SI3_Water_Step01.DA_FX_SI3_Water_Step01", "[SceneCharacterFootprintEffect.SpawnRainFootEffect]");
		}
	}

	private void TriggerFootprintEffectInternal(UKuroHitResult? hitResult)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (hitResult != null && hitResult.bBlockingHit && !(Time.Instance.Now - LastSpawnFootprintTime < 200.0))
		{
			Vector tmpHitLocation = TmpHitLocation;
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)tmpHitLocation);
			if (!(Vector.DistSquared(tmpHitLocation, LastSpawnFootprintLocation) < 500.0) && hitResult.PhysMaterials != null && hitResult.PhysMaterials.Num() > 0)
			{
				TWeakObjectPtr<UPhysicalMaterial> val = hitResult.PhysMaterials.Get(0);
				CalculateFootprintTransform(hitResult, tmpHitLocation, TmpVector3, TmpRotator);
				SpawnRainFootEffect(TmpVector3, TmpRotator, TWeakObjectPtr<UPhysicalMaterial>.op_Implicit(val));
				LastSpawnFootprintTime = Time.Instance.Now;
				LastSpawnFootprintLocation.DeepCopy(tmpHitLocation);
			}
		}
	}

	public void TriggerFootprint(bool isLeftFoot)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		if (FootTraceElement == null || ((UTraceBaseElement)FootTraceElement).HitResult == null || !((UTraceBaseElement)FootTraceElement).HitResult.bBlockingHit || ((UTraceBaseElement)FootTraceElement).HitResult.GetHitCount() == 0 || Time.Instance.Now - LastSpawnFootprintTime < 200.0)
		{
			return;
		}
		if (ActorComp == null)
		{
			throw new ArgumentNullException("ActorComp");
		}
		USkeletalMeshComponent mesh = ((ACharacter)(ActorComp.Actor ?? throw new ArgumentNullException("ActorComp.Actor"))).Mesh;
		if (mesh == null)
		{
			throw new ArgumentNullException("ActorComp.Actor.Mesh");
		}
		if (isLeftFoot)
		{
			Vector footLocation = FootLocation;
			FVectorDouble val = ((USceneComponent)mesh).D_GetSocketLocation(LeftFootSocketName);
			footLocation.FromUeVector(ref val);
		}
		else
		{
			Vector footLocation2 = FootLocation;
			FVectorDouble val = ((USceneComponent)mesh).D_GetSocketLocation(RightFootSocketName);
			footLocation2.FromUeVector(ref val);
		}
		if (Vector.DistSquared(FootLocation, LastSpawnFootprintLocation) < 500.0)
		{
			return;
		}
		UPhysicalMaterial componentPhysicalMaterial = UKuroRenderingRuntimeBPPluginBPLibrary.GetComponentPhysicalMaterial(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(((UTraceBaseElement)FootTraceElement).HitResult.Components.Get(0)));
		Nullable val2 = ((UTraceBaseElement)FootTraceElement).HitResult.PhysMaterials?.Get(0);
		List<string> list = new List<string>();
		if (componentPhysicalMaterial != null)
		{
			list = GetFootprintEffectPaths(componentPhysicalMaterial);
		}
		if (val2.HasValue)
		{
			Nullable val3 = val2;
			foreach (string footprintEffectPath in GetFootprintEffectPaths(val3.HasValue ? TWeakObjectPtr<UPhysicalMaterial>.op_Implicit(val3.GetValueOrDefault()) : null))
			{
				if (!list.Contains(footprintEffectPath))
				{
					list.Add(footprintEffectPath);
				}
			}
		}
		CalculateFootprintTransform(((UTraceBaseElement)FootTraceElement).HitResult, FootLocation, TmpVector3, TmpRotator);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (!string.IsNullOrEmpty(text))
			{
				string reason = ((list.Count == 1) ? "[SceneCharacterFootprintEffect.SpawnEffect]" : $"[SceneCharacterFootprintEffect.SpawnEffect.${i}]");
				EffectSystem instance = EffectSystem.Instance;
				UWorld? world = GlobalData.World;
				FRotator val4 = TmpRotator.ToUeRotator();
				FVectorDouble val = TmpVector3.ToUeVector(false);
				FVectorDouble val5 = Vector.OneVectorProxy.ToUeVector(false);
				FVector val6 = FVectorDouble.op_Implicit(ref val5);
				instance.SpawnUnloopedEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val4, ref val, ref val6)), text, reason);
			}
		}
		if (isLeftFoot)
		{
			if (LeftFootprintDelegate == null)
			{
				throw new ArgumentNullException("LeftFootprintDelegate");
			}
			TraceHandleLeftFootprint = DetectFootGround(LeftFootSocketName, LeftFootprintDelegate);
		}
		else
		{
			if (RightFootprintDelegate == null)
			{
				throw new ArgumentNullException("RightFootprintDelegate");
			}
			TraceHandleRightFootprint = DetectFootGround(RightFootSocketName, RightFootprintDelegate);
		}
	}

	private void LeftFootprintHandle(bool hitResult, UTraceBaseElement element, double frame, double index)
	{
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if ((TraceHandleLeftFootprint != null && frame < (double)TraceHandleLeftFootprint.Frame) || (TraceHandleLeftFootprint != null && frame == (double)TraceHandleLeftFootprint.Frame && index < (double)TraceHandleLeftFootprint.Index))
		{
			return;
		}
		if (!hitResult)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("location", ActorComp?.ActorLocationProxy);
			buffer[1] = ("start", StartLocation);
			buffer[2] = ("end", EndLocation);
			instance.Warn((ELogModule)86, (ELogAuthor)6, "Detect Footprint Failed", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		TraceElementCommon.Instance.GetHitLocation(element.HitResult, 0, (IVector)(object)TmpHitLocation);
		TriggerFootprintEffectInternal(element.HitResult);
		if (hitResult)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnCharFootOnTheGround, p1: true);
			EventSystem.Instance.Emit(EEventName.OnCharFootOnTheGround, p1: true);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("location", ActorComp?.ActorLocationProxy);
			buffer2[1] = ("start", StartLocation);
			buffer2[2] = ("end", EndLocation);
			instance2.Warn((ELogModule)86, (ELogAuthor)6, "Detect TriggerEffect Failed", (ReadOnlySpan<(string, object)>)buffer2);
		}
		WorldController.Instance.EnvironmentInfoUpdate(TmpHitLocation.ToUeVector(false), ActorComp.IsRoleAndCtrlByMe);
	}

	private void RightFootprintHandle(bool hitResult, UTraceBaseElement element, double frame, double index)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		if ((TraceHandleRightFootprint != null && frame < (double)TraceHandleRightFootprint.Frame) || (TraceHandleRightFootprint != null && frame == (double)TraceHandleRightFootprint.Frame && index < (double)TraceHandleRightFootprint.Index))
		{
			return;
		}
		if (!hitResult)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("location", ActorComp?.ActorLocationProxy);
			buffer[1] = ("start", StartLocation);
			buffer[2] = ("end", EndLocation);
			instance.Warn((ELogModule)86, (ELogAuthor)6, "Detect Footprint Failed", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		TraceElementCommon.Instance.GetHitLocation(element.HitResult, 0, (IVector)(object)TmpHitLocation);
		TriggerFootprintEffectInternal(element.HitResult);
		if (hitResult)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnCharFootOnTheGround, p1: false);
			EventSystem.Instance.Emit(EEventName.OnCharFootOnTheGround, p1: false);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("location", ActorComp?.ActorLocationProxy);
			buffer2[1] = ("start", StartLocation);
			buffer2[2] = ("end", EndLocation);
			instance2.Warn((ELogModule)86, (ELogAuthor)6, "Detect TriggerEffect Failed", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (ActorComp == null)
		{
			throw new ArgumentNullException("ActorComp");
		}
		WorldController.Instance.EnvironmentInfoUpdate(TmpHitLocation.ToUeVector(false), ActorComp.IsRoleAndCtrlByMe);
	}

	private void FootVoiceHandle(bool hitResult, UTraceBaseElement element, double frame, double index)
	{
		if (TraceHandleFootVoice != null && frame < (double)TraceHandleFootVoice.Frame)
		{
			PostFootstepAudio();
		}
		else if (TraceHandleFootVoice != null && frame == (double)TraceHandleFootVoice.Frame && index < (double)TraceHandleFootVoice.Index)
		{
			PostFootstepAudio();
		}
		else if (!hitResult)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("location", ActorComp?.ActorLocationProxy);
			buffer[1] = ("start", StartLocation);
			buffer[2] = ("end", EndLocation);
			instance.Warn((ELogModule)86, (ELogAuthor)6, "Detect Footprint Failed", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (((element != null) ? element.HitResult : null) != null)
			{
				TraceElementCommon.Instance.GetHitLocation(element.HitResult, 0, (IVector)(object)TmpHitLocation);
			}
			FootVoiceHitLocation.DeepCopy(TmpHitLocation);
			PostFootstepAudio();
		}
	}

	private void SeasonFootstepHandle(bool hitResult, UTraceBaseElement element, double frame, double index)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if ((TraceHandleSnowFootprint != null && frame < (double)TraceHandleSnowFootprint.Frame) || (TraceHandleSnowFootprint != null && frame == (double)TraceHandleSnowFootprint.Frame && index < (double)TraceHandleSnowFootprint.Index))
		{
			return;
		}
		if (hitResult && element != null)
		{
			UKuroHitResult hitResult2 = element.HitResult;
			if (((hitResult2 != null) ? new bool?(hitResult2.bBlockingHit) : ((bool?)null)) == true)
			{
				TraceElementCommon.Instance.GetHitLocation(element.HitResult, 0, (IVector)(object)SnowHitLocation);
				bool flag = false;
				if (element.HitResult.Actors.Num() > 0)
				{
					TWeakObjectPtr<AActor> val = element.HitResult.Actors.Get(0);
					ULevel val2 = (val.IsValid(false, false) ? val.Get().GetLevel() : null);
					if (val2 != null && !val2.bIsPartitioned)
					{
						flag = true;
					}
				}
				double num = Math.Abs(SnowHitLocation.Z - FootVoiceHitLocation.Z);
				IsOnExposedSurface = num <= 50.0 && !flag;
				return;
			}
		}
		IsOnExposedSurface = true;
	}

	private void PostFootstepAudio()
	{
		EFootstepTexture footstepTexture = GetFootstepTexture();
		((EntityComponent)this).Entity.GetComponent<CharacterAudioComponent>()?.PostFootstepAudio(footstepTexture);
	}

	private void UpdateEnvironmentInfoAtFootLocation()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!TeleportModel.Instance.IsTeleport && ActorComp.EnableVoxelDetection && ActorComp != null && UnifiedStateComp != null && UnifiedStateComp.MoveState != ECharMoveState.Stand)
		{
			WorldController.Instance.EnvironmentInfoUpdate(ActorComp.ActorLocation, ActorComp.IsRoleAndCtrlByMe);
		}
	}

	private EFootstepTexture CheckWaterSurfaceType()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return EFootstepTexture.WaterSurface;
		}
		AActor? owner = ActorComp.Owner;
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass())) : null);
		UKuroEnviInteractionComponent val = (UKuroEnviInteractionComponent)(object)((obj is UKuroEnviInteractionComponent) ? obj : null);
		if (val != null && ActorComp.Owner != null)
		{
			UKuroInteractionEffectSystem kuroInteractionEffectSystem = UKuroInteractionEffectSystem.GetKuroInteractionEffectSystem(UObjectExtensions.GetWorld((UObject)(object)ActorComp.Owner));
			if (kuroInteractionEffectSystem != null)
			{
				TWeakObjectPtr<UKuroEnviInteractionComponent> val2 = new TWeakObjectPtr<UKuroEnviInteractionComponent>(val);
				FKuroEnviInteractionData val3 = kuroInteractionEffectSystem.EnviInteractionCollections.Get(val2);
				if (val3 != null && val3.WaterType == 1)
				{
					return EFootstepTexture.VoicelessSurface;
				}
			}
		}
		return EFootstepTexture.WaterSurface;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterFootEffectComponent characterFootEffectComponent = (CharacterFootEffectComponent)(object)componentTemplate;
		if (characterFootEffectComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterFootEffectComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterFootEffectComponent.EnviInteractionComp == null)
		{
			EnviInteractionComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnviInteractionComp), "EnviInteractionComp"))
		{
			return false;
		}
		if (characterFootEffectComponent.FootTraceElement == null)
		{
			FootTraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FootTraceElement), "FootTraceElement"))
		{
			return false;
		}
		if (characterFootEffectComponent.StartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartLocation), "StartLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.EndLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndLocation), "EndLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.TmpHitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpHitLocation), "TmpHitLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (characterFootEffectComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (characterFootEffectComponent.TmpVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector3), "TmpVector3"))
		{
			return false;
		}
		if (characterFootEffectComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (characterFootEffectComponent.FootLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FootLocation), "FootLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.StatTraceDelegate == null)
		{
			StatTraceDelegate = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatTraceDelegate), "StatTraceDelegate"))
		{
			return false;
		}
		if (characterFootEffectComponent.StatGetFootTexture == null)
		{
			StatGetFootTexture = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatGetFootTexture), "StatGetFootTexture"))
		{
			return false;
		}
		if (characterFootEffectComponent.StatPostFootsteupAudio == null)
		{
			StatPostFootsteupAudio = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatPostFootsteupAudio), "StatPostFootsteupAudio"))
		{
			return false;
		}
		if (characterFootEffectComponent.FootprintMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FootprintMap), "FootprintMap"))
		{
			return false;
		}
		if (characterFootEffectComponent.CharacterFootprintMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterFootprintMap), "CharacterFootprintMap"))
		{
			return false;
		}
		LastSpawnFootprintTime = characterFootEffectComponent.LastSpawnFootprintTime;
		LastDetectFootstepTime = characterFootEffectComponent.LastDetectFootstepTime;
		if (characterFootEffectComponent.LastSpawnFootprintLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSpawnFootprintLocation), "LastSpawnFootprintLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.LeftHitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LeftHitLocation), "LeftHitLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.RightHitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RightHitLocation), "RightHitLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.LeftFootprintDelegate == null)
		{
			LeftFootprintDelegate = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LeftFootprintDelegate), "LeftFootprintDelegate"))
		{
			return false;
		}
		if (characterFootEffectComponent.RightFootprintDelegate == null)
		{
			RightFootprintDelegate = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RightFootprintDelegate), "RightFootprintDelegate"))
		{
			return false;
		}
		if (characterFootEffectComponent.FootVoiceDelegate == null)
		{
			FootVoiceDelegate = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FootVoiceDelegate), "FootVoiceDelegate"))
		{
			return false;
		}
		if (characterFootEffectComponent.SeasonFootstepDelegate == null)
		{
			SeasonFootstepDelegate = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SeasonFootstepDelegate), "SeasonFootstepDelegate"))
		{
			return false;
		}
		if (characterFootEffectComponent.SeasonTraceElement == null)
		{
			SeasonTraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SeasonTraceElement), "SeasonTraceElement"))
		{
			return false;
		}
		IsOnExposedSurface = characterFootEffectComponent.IsOnExposedSurface;
		if (characterFootEffectComponent.SnowHitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SnowHitLocation), "SnowHitLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.FootVoiceHitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FootVoiceHitLocation), "FootVoiceHitLocation"))
		{
			return false;
		}
		if (characterFootEffectComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		IsLeftFootOnGround = characterFootEffectComponent.IsLeftFootOnGround;
		IsRightFootOnGround = characterFootEffectComponent.IsRightFootOnGround;
		IsTriggerEffect = characterFootEffectComponent.IsTriggerEffect;
		IsLeftFootHit = characterFootEffectComponent.IsLeftFootHit;
		IsRightFootHit = characterFootEffectComponent.IsRightFootHit;
		if (characterFootEffectComponent.TraceHandleLeftFootprint == null)
		{
			TraceHandleLeftFootprint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceHandleLeftFootprint), "TraceHandleLeftFootprint"))
		{
			return false;
		}
		if (characterFootEffectComponent.TraceHandleRightFootprint == null)
		{
			TraceHandleRightFootprint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceHandleRightFootprint), "TraceHandleRightFootprint"))
		{
			return false;
		}
		if (characterFootEffectComponent.TraceHandleFootVoice == null)
		{
			TraceHandleFootVoice = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceHandleFootVoice), "TraceHandleFootVoice"))
		{
			return false;
		}
		if (characterFootEffectComponent.TraceHandleSnowFootprint == null)
		{
			TraceHandleSnowFootprint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceHandleSnowFootprint), "TraceHandleSnowFootprint"))
		{
			return false;
		}
		return true;
	}

	static CharacterFootEffectComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
