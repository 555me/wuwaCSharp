using System;
using System.Collections.Generic;
using System.Text;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using UnrealEngine;
using UnrealEngine.Extension;

public class BaseCharacterComponent : BaseActorComponent
{
	private const string PROFILE_KEY = "CharacterActorComponent_FixBornLocation";

	private const int FIX_LOCATION_TOLERANCE = 2;

	protected int SubEntityType;

	protected EEntityType EntityType = (EEntityType)1;

	public string ModelResPath = "";

	protected ABaseCharacter? ClassDefaultObject;

	private bool WasFixBornMeshLocation;

	private readonly Vector TopLocation = Vector.Create();

	public bool IsDefaultPerformanceFaceActive;

	private bool IsNpcCombineAssetLoaded;

	private USkeletalMesh? NpcCombineOriginalFace;

	public TsBaseCharacter Actor => ActorInternal as TsBaseCharacter;

	public override USkeletalMeshComponent? SkeletalMesh => ((ACharacter)Actor).Mesh;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected void SetCamp(TsBaseCharacter actor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if ((component != null && (int)component.GetEntityType() == 1) || (component != null && (int)component.GetEntityType() == 2) || (component != null && (int)component.GetEntityType() == 7) || (component != null && (int)component.GetEntityType() == 8))
		{
			ECamp? eCamp = component?.GetEntityCamp();
			if ((eCamp.HasValue || eCamp == ECamp.Player) && actor != null)
			{
				actor.Camp = eCamp.Value;
			}
		}
	}

	public (bool, Vector?) FixActorLocation(float offset, bool showLog = true, Vector? target = null, string context = "unknown.FixActorLocation", bool bTryTwice = true, bool ignoreHalfHeight = false)
	{
		UCapsuleComponent capsuleComponent = ((ACharacter)Actor).CapsuleComponent;
		if (capsuleComponent == null || !((UnrealObject)capsuleComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer[2] = ("Context", context);
			instance.Error((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] capsule为空。", (ReadOnlySpan<(string, object)>)buffer);
			return (false, null);
		}
		Vector val = target ?? ActorLocationProxy;
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
		if (ignoreHalfHeight)
		{
			ActorUpProxy.Multiply((double)ScaledRadius, commonStartLocation);
			ActorUpProxy.Multiply((double)(0f - ScaledRadius + offset), commonEndLocation);
		}
		else
		{
			ActorUpProxy.Multiply((double)(ScaledHalfHeight - ScaledRadius), commonStartLocation);
			ActorUpProxy.Multiply((double)(0f - ScaledHalfHeight + offset), commonEndLocation);
		}
		commonStartLocation.AdditionEqual(val);
		commonEndLocation.AdditionEqual(val);
		(bool, Vector) result = FixBornLocationInternal(val, commonStartLocation, commonEndLocation, allowStartPenetrating: false, showLog, context);
		if (!result.Item1 & bTryTwice)
		{
			ActorUpProxy.Multiply((double)ScaledRadius, MathUtils.Instance.CommonTempVector);
			commonStartLocation.AdditionEqual(MathUtils.Instance.CommonTempVector);
			result = FixBornLocationInternal(val, commonStartLocation, commonEndLocation, allowStartPenetrating: true, showLog, context);
		}
		return result;
	}

	protected (bool, Vector?) FixBornLocationInternal(Vector position, Vector start, Vector end, bool allowStartPenetrating, bool showLog = true, string context = "unknown.FixBornLocationInternal")
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit(CreatureDataInternal.GetEntityType())) & showLog;
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer[2] = ("K2_GetActorLocation", ((AActor)Actor).D_K2_GetActorLocation());
			buffer[3] = ("ActorLocationProxy", position);
			buffer[4] = ("InitLocation", CreatureDataInternal.GetInitLocation());
			buffer[5] = ("射线开始位置", start);
			buffer[6] = ("射线结束位置", end);
			buffer[7] = ("Context", context);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:前", (ReadOnlySpan<(string, object)>)buffer);
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)Actor;
		actorTrace.Radius = ScaledRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)end);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item2 in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item2);
		}
		bool flag2 = TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "CharacterActorComponent_FixBornLocation", "CharacterActorComponent_FixBornLocation");
		UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
		if (flag)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer2[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer2[2] = ("isHit", flag2);
			buffer2[3] = ("hitResult.bBlockingHit", hitResult.bBlockingHit);
			buffer2[4] = ("allowStartPenetrating", allowStartPenetrating);
			buffer2[5] = ("hitResult.bStartPenetrating", hitResult.bStartPenetrating);
			buffer2[6] = ("Context", context);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:检测地面结果", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (flag2 && hitResult.bBlockingHit)
		{
			if (!allowStartPenetrating && hitResult.bStartPenetrating)
			{
				return (false, null);
			}
			Vector commonHitLocation = TraceElementModel.Instance.CommonHitLocation;
			StringBuilder stringBuilder = new StringBuilder();
			int num = hitResult.Actors.Num();
			int num2 = -1;
			string item = "";
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)commonHitLocation);
			for (int i = 0; i < num; i++)
			{
				TWeakObjectPtr<AActor> val = hitResult.Actors.Get(i);
				AActor val2 = val.Get();
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					continue;
				}
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendFormatted(val.GetName());
				handler.AppendLiteral(", ");
				stringBuilder2.Append(ref handler);
				if (!(val.Get() is ACharacter))
				{
					if (!allowStartPenetrating && (double)hitResult.TimeArray.Get(i) < 1E-08)
					{
						if (flag)
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray8<(string, object)> buffer3 = default;
							buffer3[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
							buffer3[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
							buffer3[2] = ("isHit", flag2);
							buffer3[3] = ("hitResult.bBlockingHit", hitResult.bBlockingHit);
							buffer3[4] = ("allowStartPenetrating", allowStartPenetrating);
							buffer3[5] = ("hitResult.bStartPenetrating", hitResult.bStartPenetrating);
							buffer3[6] = ("hitResult.time", hitResult.TimeArray.Get(i));
							buffer3[7] = ("Context", context);
							instance3.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:起始碰撞", (ReadOnlySpan<(string, object)>)buffer3);
						}
						return (false, null);
					}
					num2 = i;
					item = val.GetName();
					TraceElementCommon.Instance.GetHitLocation(hitResult, i, (IVector)(object)commonHitLocation);
					break;
				}
			}
			ActorUpProxy.Multiply((double)(ScaledHalfHeight - ScaledRadius + 2f), MathUtils.Instance.CommonTempVector);
			commonHitLocation.AdditionEqual(MathUtils.Instance.CommonTempVector);
			if (flag)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer4 = default;
				buffer4[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
				buffer4[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
				buffer4[2] = ("Actors", stringBuilder);
				buffer4[3] = ("HitLocationIndex", num2);
				buffer4[4] = ("HitLocationName", item);
				buffer4[5] = ("经过修正的位置", commonHitLocation);
				buffer4[6] = ("Context", context);
				instance4.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:射线碰到地面", (ReadOnlySpan<(string, object)>)buffer4);
			}
			if (!WasFixBornMeshLocation && CreatureDataInternal.IsNpc())
			{
				WasFixBornMeshLocation = true;
				CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
				if (component != null)
				{
					TsBaseCharacter? actor = component.Actor;
					if (((actor != null) ? ((ACharacter)actor).Mesh : null) != null)
					{
						FTransformDouble meshTransform = component.GetMeshTransform();
						FVectorDouble location = meshTransform.GetLocation();
						MathUtils.Instance.CommonTempVector.Set(0.0, 0.0, -2.0);
						component.AddModelLocation(MathUtils.Instance.CommonTempVector);
						if (flag)
						{
							Log instance5 = Log.Instance;
							_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
							buffer5[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
							buffer5[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
							buffer5[2] = ("OrigMeshLocation", location);
							ref(string, object) reference = ref buffer5[3];
							meshTransform = component.GetMeshTransform();
							reference = ("FixMeshLocation", meshTransform.GetLocation());
							buffer5[4] = ("Context", context);
							instance5.Info((ELogModule)9, (ELogAuthor)51, "[CharacterActorComponent.FixBornLocation] 实体地面修正:模型位置修正", (ReadOnlySpan<(string, object)>)buffer5);
						}
					}
				}
			}
			TraceElementModel.Instance.ClearActorTrace();
			return (true, commonHitLocation);
		}
		TraceElementModel.Instance.ClearActorTrace();
		return (false, null);
	}

	protected AActor? InitActorNew(int modelId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent creatureDataInternal = CreatureDataInternal;
		FTransformDouble transform = creatureDataInternal.D_GetTransform();
		AActor result = null;
		CreatureDataInternal.SetModelConfig(modelId);
		UpdateModelResPath();
		SModelConfig modelConfig = CreatureDataInternal.GetModelConfig();
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", creatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ModelId", modelId);
			instance.Error((ELogModule)29, (ELogAuthor)7, "[CharacterActorComponent.OnInit] 缺少ModelConfig配置", (ReadOnlySpan<(string, object)>)buffer);
			return result;
		}
		result = ActorUtils.LoadActorByModelConfig(modelConfig, transform);
		if (result == null || !((UnrealObject)result).IsValid())
		{
			return null;
		}
		UClass loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UClass>(((FSoftObjectPtr)modelConfig.蓝图).ToAssetPathName());
		UObject defaultObject = UKuroStaticLibrary.GetDefaultObject(((UnrealUObject)loadedAsset).GetClass());
		ClassDefaultObject = (ABaseCharacter?)(object)((defaultObject is ABaseCharacter) ? defaultObject : null);
		if (ObjectUtils.SoftObjectPathIsValid(modelConfig.DA))
		{
			string text = ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
			if (text != null && text.Length > 0 && text != "None")
			{
				UObject loadedAsset2 = ResourceSystem.Instance.GetLoadedAsset<UObject>(((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString());
				if (loadedAsset2 == null || !((UnrealObject)loadedAsset2).IsValid())
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
					buffer2[1] = ("Actor", ((UnrealUObject)result).GetPathName());
					buffer2[2] = ("DA", text);
					instance2.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] NPC DA 未完成预加载", (ReadOnlySpan<(string, object)>)buffer2);
					ActorSystem.Instance.Put("NPC DA is not loaded", result, (TClearFunction)null);
					return null;
				}
				if (loadedAsset2 != null && ((UnrealObject)loadedAsset2).IsValid() && result is TsBaseCharacter tsBaseCharacter)
				{
					FTransform partTransform = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).GetRelativeTransform();
					UKuroNpcCombineAsset val = (UKuroNpcCombineAsset)(object)((loadedAsset2 is UKuroNpcCombineAsset) ? loadedAsset2 : null);
					if (val != null)
					{
						ModelComponent? modelComponent = CreatureDataInternal.GetModelComponent();
						IModelConfig obj = ((modelComponent != null) ? modelComponent.ModelType : null);
						IModelConfig obj2 = ((obj is INpcModel) ? obj : null);
						INpcModelConfig obj3 = ((obj2 != null) ? ((INpcModel)obj2).NpcModel : null);
						INpcModelConfig obj4 = ((obj3 is ICombineDaNpcModel) ? obj3 : null);
						List<string> initialHiddenAttachTypes = ((obj4 != null) ? ((ICombineDaNpcModel)obj4).InitialHiddenAttachTypes : null);
						if (Log.Instance.CheckInfo())
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
							buffer3[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
							buffer3[1] = ("Actor", ((UnrealUObject)result).GetPathName());
							buffer3[2] = ("DA", text);
							instance3.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 普通实体进入新 DA 组装分支", (ReadOnlySpan<(string, object)>)buffer3);
						}
						if (!NpcCombineLoader.Load(result, ((ACharacter)tsBaseCharacter).Mesh, val, in partTransform, initialHiddenAttachTypes))
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
							buffer4[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
							buffer4[1] = ("Actor", ((UnrealUObject)result).GetPathName());
							buffer4[2] = ("DA", text);
							instance4.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 普通实体组装失败，回收 Actor", (ReadOnlySpan<(string, object)>)buffer4);
							ActorSystem.Instance.Put("NpcCombineLoader.Load failed", result, (TClearFunction)null);
							return null;
						}
						IsNpcCombineAssetLoaded = true;
						UKuroMaterialControllerComponent val2 = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(result);
						object npcCombineOriginalFace;
						if (val2 == null)
						{
							npcCombineOriginalFace = null;
						}
						else
						{
							USkeletalMeshComponent registeredSkeletalMeshComponent = val2.GetRegisteredSkeletalMeshComponent(new FName("Face"));
							npcCombineOriginalFace = ((registeredSkeletalMeshComponent != null) ? ((USkinnedMeshComponent)registeredSkeletalMeshComponent).SkeletalMesh : null);
						}
						NpcCombineOriginalFace = (USkeletalMesh?)npcCombineOriginalFace;
						if (!Log.Instance.CheckDebug())
						{
						}
					}
					else
					{
						if (!(loadedAsset2 is PD_NpcSetupData_C config))
						{
							Log instance5 = Log.Instance;
							_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
							buffer5[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
							buffer5[1] = ("Actor", ((UnrealUObject)result).GetPathName());
							buffer5[2] = ("DA", text);
							buffer5[3] = ("ActualType", ((object)loadedAsset2).GetType().Name);
							buffer5[4] = ("ExpectedType", "UKuroNpcCombineAsset / PD_NpcSetupData_C");
							instance5.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] NPC DA 资源类型错误", (ReadOnlySpan<(string, object)>)buffer5);
							ActorSystem.Instance.Put("Unsupported NPC DA type", result, (TClearFunction)null);
							return null;
						}
						CombineMeshTool.LoadDaConfig(result, partTransform, ((ACharacter)tsBaseCharacter).Mesh, config);
					}
					ApplyDefaultPerformanceFace(tsBaseCharacter);
					if (tsBaseCharacter.RenderType == ECharacterRenderingType.Npc)
					{
						tsBaseCharacter.CharRenderingComponent.UpdateNpcDitherComponent();
					}
				}
			}
			if (((FSoftObjectPtr)modelConfig.动画蓝图).IsValid())
			{
				UClassStackOnlyPtr val3 = modelConfig.动画蓝图.Get();
				if (result is TsBaseCharacter tsBaseCharacter2)
				{
					((ACharacter)tsBaseCharacter2).Mesh.SetAnimClass(new UClassStackOnlyPtr(val3._NativePtr));
				}
			}
		}
		else if (result is TsBaseCharacter tsBaseCharacter3)
		{
			TSoftClassPtr<UAnimInstance> animBlueprintClass = modelConfig.动画蓝图.As<UAnimInstance>();
			ActorUtils.LoadAndChangeMeshAnim(((ACharacter)tsBaseCharacter3).Mesh, modelConfig.网格体, animBlueprintClass);
		}
		if (GlobalData.IsPlayInEditor)
		{
			int pbDataId = CreatureDataInternal.GetPbDataId();
			result.Tags.Add(new FName($"PbDataId:{pbDataId}"));
		}
		return result;
	}

	protected override void InitSizeInternal()
	{
		RadiusInternal = ((ACharacter)Actor).CapsuleComponent.CapsuleRadius;
		HalfHeightInternal = ((ACharacter)Actor).CapsuleComponent.CapsuleHalfHeight;
		DefaultRadiusInternal = RadiusInternal;
		DefaultHalfHeightInternal = HalfHeightInternal;
	}

	public void UpdateModelResPath()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)CreatureDataInternal.GetEntityType() != 1)
		{
			return;
		}
		SModelConfig modelConfig = CreatureDataInternal.GetModelConfig();
		if (!((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null))
		{
			string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)ClassExtension.ToClass(modelConfig.蓝图.Get()));
			if (!string.IsNullOrEmpty(pathName) && !(pathName == "None"))
			{
				string text = pathName.Substring(0, pathName.LastIndexOf("/"));
				text = text.Substring(0, text.LastIndexOf("/"));
				List<string> list = new List<string>();
				list.Add(text);
				list.Add("/Montage");
				ModelResPath = string.Join("", list);
			}
		}
	}

	public void SwitchFace(bool isSeqFace, USkeletalMesh? seqFace = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (IsDefaultPerformanceFaceActive || (int)CreatureDataInternal.GetEntityType() != 1)
		{
			return;
		}
		SModelConfig modelConfig = CreatureDataInternal.GetModelConfig();
		if (!ObjectUtils.SoftObjectPathIsValid(modelConfig.DA))
		{
			return;
		}
		if (isSeqFace)
		{
			if (seqFace != null && ((UnrealObject)seqFace).IsValid() && ActorInternal is TsBaseCharacter actor)
			{
				CombineMeshTool.SetFace(actor, seqFace);
			}
			return;
		}
		if (IsNpcCombineAssetLoaded)
		{
			USkeletalMesh? npcCombineOriginalFace = NpcCombineOriginalFace;
			if (npcCombineOriginalFace != null && ((UnrealObject)npcCombineOriginalFace).IsValid() && ActorInternal is TsBaseCharacter tsBaseCharacter)
			{
				CombineMeshTool.SetFace(tsBaseCharacter, NpcCombineOriginalFace);
				if (Log.Instance.CheckInfo())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
					buffer[1] = ("Actor", ((UnrealUObject)tsBaseCharacter).GetPathName());
					buffer[2] = ("Face", ((UnrealUObject)NpcCombineOriginalFace).GetPathName());
					instance.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 恢复新 DA 初始 Face", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", CreatureDataInternal.GetPbDataId());
				buffer2[1] = ("DA", ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString());
				ref(string, object) reference = ref buffer2[2];
				USkeletalMesh? npcCombineOriginalFace2 = NpcCombineOriginalFace;
				reference = ("FaceValid", npcCombineOriginalFace2 != null && ((UnrealObject)npcCombineOriginalFace2).IsValid());
				buffer2[3] = ("ActorType", ((object)ActorInternal)?.GetType().Name);
				instance2.Warn((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 跳过 Face 恢复：初始 Face 为空、已失效或 Actor 类型不匹配", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return;
		}
		string text = ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
		if (text == null || text.Length <= 0 || !(text != "None"))
		{
			return;
		}
		PD_NpcSetupData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<PD_NpcSetupData_C>(((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString());
		if (loadedAsset != null && ((UnrealObject)loadedAsset).IsValid() && ActorInternal is TsBaseCharacter actor2)
		{
			USkeletalMesh? skel_Face = loadedAsset.Skel_Face;
			if (skel_Face != null && ((UnrealObject)skel_Face).IsValid())
			{
				CombineMeshTool.SetFace(actor2, loadedAsset.Skel_Face);
			}
		}
	}

	private void ApplyDefaultPerformanceFace(TsBaseCharacter baseCharacter)
	{
		IsDefaultPerformanceFaceActive = false;
		ModelComponent val = CreatureDataInternal?.GetModelComponent();
		if (val != null && val.IsUseSeqFace == true && !string.IsNullOrEmpty(val.PerformanceFaceSkeletalMeshPath))
		{
			USkeletalMesh loadedAsset = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(val.PerformanceFaceSkeletalMeshPath);
			if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataInternal?.GetPbDataId());
				buffer[1] = ("Path", val.PerformanceFaceSkeletalMeshPath);
				instance.Warn((ELogModule)29, (ELogAuthor)27, "无法获取实体默认演出脸资源", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				CombineMeshTool.SetFace(baseCharacter, loadedAsset);
				IsDefaultPerformanceFaceActive = true;
			}
		}
	}

	public override Vector GetWatchedPoint()
	{
		if (MoveComp?.GravityUp == null)
		{
			return ActorLocationProxy;
		}
		MoveComp.GravityUp.Multiply((double)ScaledHalfHeight, TopLocation);
		TopLocation.AdditionEqual(ActorLocationProxy);
		return TopLocation;
	}

	protected override bool OnClear()
	{
		if (IsNpcCombineAssetLoaded)
		{
			NpcCombineLoader.Clear(ActorInternal);
			IsNpcCombineAssetLoaded = false;
		}
		NpcCombineOriginalFace = null;
		IsDefaultPerformanceFaceActive = false;
		return base.OnClear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseCharacterComponent baseCharacterComponent = (BaseCharacterComponent)(object)componentTemplate;
		SubEntityType = baseCharacterComponent.SubEntityType;
		EntityType = baseCharacterComponent.EntityType;
		ModelResPath = baseCharacterComponent.ModelResPath;
		if (baseCharacterComponent.ClassDefaultObject == null)
		{
			ClassDefaultObject = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClassDefaultObject), "ClassDefaultObject"))
		{
			return false;
		}
		WasFixBornMeshLocation = baseCharacterComponent.WasFixBornMeshLocation;
		if (baseCharacterComponent.TopLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TopLocation), "TopLocation"))
		{
			return false;
		}
		IsDefaultPerformanceFaceActive = baseCharacterComponent.IsDefaultPerformanceFaceActive;
		IsNpcCombineAssetLoaded = baseCharacterComponent.IsNpcCombineAssetLoaded;
		if (baseCharacterComponent.NpcCombineOriginalFace == null)
		{
			NpcCombineOriginalFace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NpcCombineOriginalFace), "NpcCombineOriginalFace"))
		{
			return false;
		}
		return true;
	}

	public BaseCharacterComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
