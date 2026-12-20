using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine;

public static class NativeArrayProcessorFactory
{
	private static readonly ConcurrentDictionary<Type, object> _DynamicArrayProcessor = new ConcurrentDictionary<Type, object>();

	private static readonly BoolArrayProcessor s_BoolProcessor = new BoolArrayProcessor();

	private static readonly BlittableBuiltinTypeArrayProcessor<byte> s_ByteProcessor = new BlittableBuiltinTypeArrayProcessor<byte>();

	private static readonly BlittableBuiltinTypeArrayProcessor<sbyte> s_SByteProcessor = new BlittableBuiltinTypeArrayProcessor<sbyte>();

	private static readonly BlittableBuiltinTypeArrayProcessor<short> s_Int16Processor = new BlittableBuiltinTypeArrayProcessor<short>();

	private static readonly BlittableBuiltinTypeArrayProcessor<ushort> s_UInt16Processor = new BlittableBuiltinTypeArrayProcessor<ushort>();

	private static readonly BlittableBuiltinTypeArrayProcessor<int> s_Int32Processor = new BlittableBuiltinTypeArrayProcessor<int>();

	private static readonly BlittableBuiltinTypeArrayProcessor<uint> s_UInt32Processor = new BlittableBuiltinTypeArrayProcessor<uint>();

	private static readonly BlittableBuiltinTypeArrayProcessor<long> s_Int64Processor = new BlittableBuiltinTypeArrayProcessor<long>();

	private static readonly BlittableBuiltinTypeArrayProcessor<ulong> s_UInt64Processor = new BlittableBuiltinTypeArrayProcessor<ulong>();

	private static readonly BlittableBuiltinTypeArrayProcessor<float> s_FloatProcessor = new BlittableBuiltinTypeArrayProcessor<float>();

	private static readonly BlittableBuiltinTypeArrayProcessor<double> s_DoubleProcessor = new BlittableBuiltinTypeArrayProcessor<double>();

	private static readonly BlittableUnrealStructArrayProcessor<FName> s_FNameProcessor = new BlittableUnrealStructArrayProcessor<FName>();

	private static readonly StringArrayProcessor s_stringProcessor = new StringArrayProcessor();

	private static readonly FTextArrayProcessor s_FTextProcessor = new FTextArrayProcessor();

	internal static readonly BlittableUnrealStructArrayProcessor<FScriptInterface> s_FScriptInterfaceProcessor = new BlittableUnrealStructArrayProcessor<FScriptInterface>();

	private static BlittableUnrealScriptStructArrayProcessor<FBox> FBox_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FBox>();

	private static BlittableUnrealScriptStructArrayProcessor<FColor> FColor_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FColor>();

	private static BlittableUnrealScriptStructArrayProcessor<FFloatRange> FFloatRange_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FFloatRange>();

	private static BlittableUnrealScriptStructArrayProcessor<FGameplayTag> FGameplayTag_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FGameplayTag>();

	private static BlittableUnrealScriptStructArrayProcessor<FGuid> FGuid_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FGuid>();

	private static BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointFloat> FInterpCurvePointFloat_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointFloat>();

	private static BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointLinearColor> FInterpCurvePointLinearColor_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointLinearColor>();

	private static BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointTwoVectors> FInterpCurvePointTwoVectors_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointTwoVectors>();

	private static BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointVector> FInterpCurvePointVector_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointVector>();

	private static BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointVector2D> FInterpCurvePointVector2D_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FInterpCurvePointVector2D>();

	private static BlittableUnrealScriptStructArrayProcessor<FIntPoint> FIntPoint_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FIntPoint>();

	private static BlittableUnrealScriptStructArrayProcessor<FKuroBuildingGridCellVector> FKuroBuildingGridCellVector_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FKuroBuildingGridCellVector>();

	private static BlittableUnrealScriptStructArrayProcessor<FKuroSceneTeamItem> FKuroSceneTeamItem_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FKuroSceneTeamItem>();

	private static BlittableUnrealScriptStructArrayProcessor<FLinearColor> FLinearColor_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FLinearColor>();

	private static BlittableUnrealScriptStructArrayProcessor<FMatrix> FMatrix_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FMatrix>();

	private static BlittableUnrealScriptStructArrayProcessor<FObjectPoolInstanceConfig> FObjectPoolInstanceConfig_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FObjectPoolInstanceConfig>();

	private static BlittableUnrealScriptStructArrayProcessor<FQuat> FQuat_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FQuat>();

	private static BlittableUnrealScriptStructArrayProcessor<FRichCurveKey> FRichCurveKey_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FRichCurveKey>();

	private static BlittableUnrealScriptStructArrayProcessor<FRotator> FRotator_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FRotator>();

	private static BlittableUnrealScriptStructArrayProcessor<FTransform> FTransform_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FTransform>();

	private static BlittableUnrealScriptStructArrayProcessor<FTransformDouble> FTransformDouble_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FTransformDouble>();

	private static BlittableUnrealScriptStructArrayProcessor<FVector> FVector_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FVector>();

	private static BlittableUnrealScriptStructArrayProcessor<FVector2D> FVector2D_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FVector2D>();

	private static BlittableUnrealScriptStructArrayProcessor<FVector4> FVector4_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FVector4>();

	private static BlittableUnrealScriptStructArrayProcessor<FVectorDouble> FVectorDouble_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<FVectorDouble>();

	private static UnrealScriptStructProxyArrayProcessor<FAbilityTriggerData> FAbilityTriggerData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAbilityTriggerData>();

	private static UnrealScriptStructProxyArrayProcessor<FAchievementStruct> FAchievementStruct_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAchievementStruct>();

	private static UnrealScriptStructProxyArrayProcessor<FActiveCameraShakeInfo> FActiveCameraShakeInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FActiveCameraShakeInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FActiveGameplayEffectHandle> FActiveGameplayEffectHandle_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FActiveGameplayEffectHandle>();

	private static UnrealScriptStructProxyArrayProcessor<FAnimNotifyEvent> FAnimNotifyEvent_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAnimNotifyEvent>();

	private static UnrealScriptStructProxyArrayProcessor<FAnimSegment> FAnimSegment_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAnimSegment>();

	private static UnrealScriptStructProxyArrayProcessor<FAnimSlotGroup> FAnimSlotGroup_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAnimSlotGroup>();

	private static UnrealScriptStructProxyArrayProcessor<FAssetBundleEntry> FAssetBundleEntry_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAssetBundleEntry>();

	private static UnrealScriptStructProxyArrayProcessor<FAssetData> FAssetData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FAssetData>();

	private static UnrealScriptStructProxyArrayProcessor<FBTCompositeChild> FBTCompositeChild_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FBTCompositeChild>();

	private static UnrealScriptStructProxyArrayProcessor<FBtSaveLoadRecordItem> FBtSaveLoadRecordItem_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FBtSaveLoadRecordItem>();

	private static UnrealScriptStructProxyArrayProcessor<FBulletHitWorldEntityOperation> FBulletHitWorldEntityOperation_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FBulletHitWorldEntityOperation>();

	private static UnrealScriptStructProxyArrayProcessor<FCompositeSection> FCompositeSection_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FCompositeSection>();

	private static UnrealScriptStructProxyArrayProcessor<FDiceGameBoardDieInfo> FDiceGameBoardDieInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FDiceGameBoardDieInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FEmitterNode> FEmitterNode_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FEmitterNode>();

	private static UnrealScriptStructProxyArrayProcessor<FEngineShowFlagsSetting> FEngineShowFlagsSetting_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FEngineShowFlagsSetting>();

	private static UnrealScriptStructProxyArrayProcessor<FExtraMaterialInfo> FExtraMaterialInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FExtraMaterialInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FFrameNumber> FFrameNumber_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FFrameNumber>();

	private static UnrealScriptStructProxyArrayProcessor<FGameBudgetBlueprintGroupConfig> FGameBudgetBlueprintGroupConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FGameBudgetBlueprintGroupConfig>();

	private static UnrealScriptStructProxyArrayProcessor<FGamePartitionObject> FGamePartitionObject_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FGamePartitionObject>();

	private static UnrealScriptStructProxyArrayProcessor<FGameplayTagContainer> FGameplayTagContainer_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FGameplayTagContainer>();

	private static UnrealScriptStructProxyArrayProcessor<FHitResult> FHitResult_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FHitResult>();

	private static UnrealScriptStructProxyArrayProcessor<FInputActionKeyMapping> FInputActionKeyMapping_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FInputActionKeyMapping>();

	private static UnrealScriptStructProxyArrayProcessor<FInputAxisKeyMapping> FInputAxisKeyMapping_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FInputAxisKeyMapping>();

	private static UnrealScriptStructProxyArrayProcessor<FInterpCurvePointQuat> FInterpCurvePointQuat_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FInterpCurvePointQuat>();

	private static UnrealScriptStructProxyArrayProcessor<FKey> FKey_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKey>();

	private static UnrealScriptStructProxyArrayProcessor<FKMDDiceScrambleTarget> FKMDDiceScrambleTarget_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKMDDiceScrambleTarget>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_HeadHpContext> FKSC_HeadHpContext_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_HeadHpContext>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_LandFireContext> FKSC_LandFireContext_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_LandFireContext>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_MiniMapContext> FKSC_MiniMapContext_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_MiniMapContext>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_RemoveContext> FKSC_RemoveContext_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_RemoveContext>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_Segment> FKSC_Segment_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_Segment>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_Shape2D_DamageTotalInfo> FKSC_Shape2D_DamageTotalInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_Shape2D_DamageTotalInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FKSC_SpawnEntity> FKSC_SpawnEntity_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSC_SpawnEntity>();

	private static UnrealScriptStructProxyArrayProcessor<FKSCDamageRelated> FKSCDamageRelated_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKSCDamageRelated>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroBoneTranslationCurveExportInfo> FKuroBoneTranslationCurveExportInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroBoneTranslationCurveExportInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroCheckInfoEntry> FKuroCheckInfoEntry_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroCheckInfoEntry>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroCrowdAiAnimSequenceConfig> FKuroCrowdAiAnimSequenceConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroCrowdAiAnimSequenceConfig>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroCurveFloat> FKuroCurveFloat_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroCurveFloat>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroCurveLinearColor> FKuroCurveLinearColor_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroCurveLinearColor>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroEffectSpecChildData> FKuroEffectSpecChildData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroEffectSpecChildData>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroEffectSpecData> FKuroEffectSpecData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroEffectSpecData>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroGeometrySimplePolygon> FKuroGeometrySimplePolygon_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroGeometrySimplePolygon>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroNiagaraFishEffectChannel> FKuroNiagaraFishEffectChannel_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroNiagaraFishEffectChannel>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroNpcFootprintEventData> FKuroNpcFootprintEventData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroNpcFootprintEventData>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroParameterArrayVector> FKuroParameterArrayVector_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroParameterArrayVector>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroParameterFloat> FKuroParameterFloat_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroParameterFloat>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroParameterLinearColor> FKuroParameterLinearColor_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroParameterLinearColor>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroParameterVector> FKuroParameterVector_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroParameterVector>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroRequestDownloadInfo> FKuroRequestDownloadInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroRequestDownloadInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroRhythmGameNote> FKuroRhythmGameNote_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroRhythmGameNote>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroRhythmSkillEffectParam> FKuroRhythmSkillEffectParam_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroRhythmSkillEffectParam>();

	private static UnrealScriptStructProxyArrayProcessor<FKuroShaderPakTarget> FKuroShaderPakTarget_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FKuroShaderPakTarget>();

	private static UnrealScriptStructProxyArrayProcessor<FMorphTargetPreviewItem> FMorphTargetPreviewItem_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMorphTargetPreviewItem>();

	private static UnrealScriptStructProxyArrayProcessor<FMotorBodyShapeConfig> FMotorBodyShapeConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMotorBodyShapeConfig>();

	private static UnrealScriptStructProxyArrayProcessor<FMotorWheelDisplayInfo> FMotorWheelDisplayInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMotorWheelDisplayInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneBinding> FMovieSceneBinding_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneBinding>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneEvent> FMovieSceneEvent_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneEvent>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneFloatValue> FMovieSceneFloatValue_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneFloatValue>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneMarkedFrame> FMovieSceneMarkedFrame_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneMarkedFrame>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneMechanismEvent> FMovieSceneMechanismEvent_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneMechanismEvent>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneObjectBindingID> FMovieSceneObjectBindingID_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneObjectBindingID>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieScenePossessable> FMovieScenePossessable_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieScenePossessable>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneQteParams> FMovieSceneQteParams_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneQteParams>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneSpawnable> FMovieSceneSpawnable_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneSpawnable>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneSubQteParams> FMovieSceneSubQteParams_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneSubQteParams>();

	private static UnrealScriptStructProxyArrayProcessor<FMovieSceneTrackEvaluationFieldEntry> FMovieSceneTrackEvaluationFieldEntry_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FMovieSceneTrackEvaluationFieldEntry>();

	private static UnrealScriptStructProxyArrayProcessor<FNamedFilmbackPreset> FNamedFilmbackPreset_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FNamedFilmbackPreset>();

	private static UnrealScriptStructProxyArrayProcessor<FNamedLensPreset> FNamedLensPreset_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FNamedLensPreset>();

	private static UnrealScriptStructProxyArrayProcessor<FNiagaraAssetInfoEntry> FNiagaraAssetInfoEntry_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FNiagaraAssetInfoEntry>();

	private static UnrealScriptStructProxyArrayProcessor<FOverlapActorRecord> FOverlapActorRecord_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FOverlapActorRecord>();

	private static UnrealScriptStructProxyArrayProcessor<FPostProcessSettings> FPostProcessSettings_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FPostProcessSettings>();

	private static UnrealScriptStructProxyArrayProcessor<FPredictProjectilePathPointData> FPredictProjectilePathPointData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FPredictProjectilePathPointData>();

	private static UnrealScriptStructProxyArrayProcessor<FPrimaryAssetId> FPrimaryAssetId_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FPrimaryAssetId>();

	private static UnrealScriptStructProxyArrayProcessor<FPrimaryAssetType> FPrimaryAssetType_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FPrimaryAssetType>();

	private static UnrealScriptStructProxyArrayProcessor<FProductData> FProductData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FProductData>();

	private static UnrealScriptStructProxyArrayProcessor<FQteProgressSpineSegment> FQteProgressSpineSegment_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FQteProgressSpineSegment>();

	private static UnrealScriptStructProxyArrayProcessor<FReadFileData> FReadFileData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FReadFileData>();

	private static UnrealScriptStructProxyArrayProcessor<FRegisteredDeviceInfo> FRegisteredDeviceInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FRegisteredDeviceInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FRoadSegmentInfo> FRoadSegmentInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FRoadSegmentInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FSequencerBindingRuntimeProxy> FSequencerBindingRuntimeProxy_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSequencerBindingRuntimeProxy>();

	private static UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionFunctionGenerateDefine> FSharpherealReflectionFunctionGenerateDefine_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionFunctionGenerateDefine>();

	private static UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionFunctionParamGenerateDefine> FSharpherealReflectionFunctionParamGenerateDefine_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionFunctionParamGenerateDefine>();

	private static UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionPropertyGenerateDefine> FSharpherealReflectionPropertyGenerateDefine_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionPropertyGenerateDefine>();

	private static UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionPropertyTypeGenerateDefine> FSharpherealReflectionPropertyTypeGenerateDefine_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSharpherealReflectionPropertyTypeGenerateDefine>();

	private static UnrealScriptStructProxyArrayProcessor<FSharpherealTestSimpleStruct> FSharpherealTestSimpleStruct_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSharpherealTestSimpleStruct>();

	private static UnrealScriptStructProxyArrayProcessor<FSkeletalMaterial> FSkeletalMaterial_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSkeletalMaterial>();

	private static UnrealScriptStructProxyArrayProcessor<FSkelMeshComponentLODInfo> FSkelMeshComponentLODInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSkelMeshComponentLODInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FSkelMeshSkinWeightInfo> FSkelMeshSkinWeightInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSkelMeshSkinWeightInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FSlotAnimationTrack> FSlotAnimationTrack_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSlotAnimationTrack>();

	private static UnrealScriptStructProxyArrayProcessor<FSoftClassPath> FSoftClassPath_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSoftClassPath>();

	private static UnrealScriptStructProxyArrayProcessor<FSoftObjectPath> FSoftObjectPath_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSoftObjectPath>();

	private static UnrealScriptStructProxyArrayProcessor<FSpineData> FSpineData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSpineData>();

	private static UnrealScriptStructProxyArrayProcessor<FSplinePoint> FSplinePoint_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FSplinePoint>();

	private static UnrealScriptStructProxyArrayProcessor<FStaticMaterial> FStaticMaterial_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FStaticMaterial>();

	private static UnrealScriptStructProxyArrayProcessor<FStaticMeshSourceModel> FStaticMeshSourceModel_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FStaticMeshSourceModel>();

	private static UnrealScriptStructProxyArrayProcessor<FStreamingSourceShape> FStreamingSourceShape_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FStreamingSourceShape>();

	private static UnrealScriptStructProxyArrayProcessor<FTagAndValue> FTagAndValue_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FTagAndValue>();

	private static UnrealScriptStructProxyArrayProcessor<FTextureParameterValue> FTextureParameterValue_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FTextureParameterValue>();

	private static UnrealScriptStructProxyArrayProcessor<FTrophyData> FTrophyData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FTrophyData>();

	private static UnrealScriptStructProxyArrayProcessor<FTrophyDetailData> FTrophyDetailData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FTrophyDetailData>();

	private static UnrealScriptStructProxyArrayProcessor<FUIDropdownOptionData> FUIDropdownOptionData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FUIDropdownOptionData>();

	private static UnrealScriptStructProxyArrayProcessor<FVertexOffsetUsage> FVertexOffsetUsage_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FVertexOffsetUsage>();

	private static UnrealScriptStructProxyArrayProcessor<FWorldPartitionStreamingQuerySource> FWorldPartitionStreamingQuerySource_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FWorldPartitionStreamingQuerySource>();

	private static UnrealScriptStructProxyArrayProcessor<FXboxAchievementInfo> FXboxAchievementInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FXboxAchievementInfo>();

	private static UnrealScriptStructProxyArrayProcessor<FXboxRecentPlayerUpdate> FXboxRecentPlayerUpdate_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<FXboxRecentPlayerUpdate>();

	private static UnrealDelegateProxyArrayProcessor<FSharpherealTestDynDelegate0> FSharpherealTestDynDelegate0_ArrayProcessor => new UnrealDelegateProxyArrayProcessor<FSharpherealTestDynDelegate0>(40, 8);

	private static object GetOrCreateGenericProcessor(Type ProcessType, Type SrcType, bool SrcTypeIsGenericAndUseFirst)
	{
		if (!_DynamicArrayProcessor.TryGetValue(SrcType, out object value))
		{
			value = Activator.CreateInstance(ProcessType.MakeGenericType(SrcTypeIsGenericAndUseFirst ? SrcType.GetGenericArguments()[0] : SrcType));
			_DynamicArrayProcessor.TryAdd(SrcType, value);
		}
		return value;
	}

	public static NativeArrayProcessorBase<T> GetProcessor<T>()
	{
		Type typeFromHandle = typeof(T);
		UnrealReflectionPropertyTypeCode typeCode = UnrealReflectionPropertyType.GetTypeCode(typeFromHandle);
		if (typeCode <= UnrealReflectionPropertyTypeCode.Map)
		{
			if (typeCode <= UnrealReflectionPropertyTypeCode.ULong)
			{
				if (typeCode <= UnrealReflectionPropertyTypeCode.UShort)
				{
					UnrealReflectionPropertyTypeCode num = typeCode - 1;
					if (num <= (UnrealReflectionPropertyTypeCode.Bool | UnrealReflectionPropertyTypeCode.Sbyte))
					{
						switch ((uint)num)
						{
						case 0u:
							return Unsafe.As<NativeArrayProcessorBase<T>>(s_BoolProcessor);
						case 1u:
						case 3u:
							goto IL_031f;
						case 2u:
							goto IL_04fe;
						}
					}
					if (typeCode == UnrealReflectionPropertyTypeCode.Short || typeCode == UnrealReflectionPropertyTypeCode.UShort)
					{
						goto IL_031f;
					}
				}
				else if (typeCode <= UnrealReflectionPropertyTypeCode.UInt)
				{
					if (typeCode == UnrealReflectionPropertyTypeCode.Int || typeCode == UnrealReflectionPropertyTypeCode.UInt)
					{
						goto IL_031f;
					}
				}
				else if (typeCode == UnrealReflectionPropertyTypeCode.Long || typeCode == UnrealReflectionPropertyTypeCode.ULong)
				{
					goto IL_031f;
				}
			}
			else
			{
				switch (typeCode)
				{
				case UnrealReflectionPropertyTypeCode.Name:
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_FNameProcessor);
				case UnrealReflectionPropertyTypeCode.Float:
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_FloatProcessor);
				case UnrealReflectionPropertyTypeCode.Double:
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_DoubleProcessor);
				case UnrealReflectionPropertyTypeCode.String:
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_stringProcessor);
				case UnrealReflectionPropertyTypeCode.Text:
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_FTextProcessor);
				}
			}
		}
		else
		{
			switch (typeCode)
			{
			case UnrealReflectionPropertyTypeCode.UnrealObject:
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(UnrealUObjectArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
			case UnrealReflectionPropertyTypeCode.UnrealBlittableStruct:
			case UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy:
			{
				PropertyInfo property = typeof(NativeArrayProcessorFactory).GetProperty(typeFromHandle.Name + "_ArrayProcessor", BindingFlags.Static | BindingFlags.NonPublic);
				if (property == null)
				{
					if ((typeCode & UnrealReflectionPropertyTypeCode.UnrealProxyObject) != UnrealReflectionPropertyTypeCode.Unusable)
					{
						return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(UnrealScriptStructProxyArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
					}
					if (typeCode == UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)
					{
						if (typeFromHandle.GetInterface("IUnrealScriptStruct") != null)
						{
							return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(BlittableUnrealScriptStructArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
						}
						return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(BlittableUnrealStructArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
					}
				}
				return (NativeArrayProcessorBase<T>)property.GetValue(null);
			}
			case UnrealReflectionPropertyTypeCode.SoftClass:
			case UnrealReflectionPropertyTypeCode.SoftObject:
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(UnrealStructProxyArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
			case UnrealReflectionPropertyTypeCode.WeakObject:
			case UnrealReflectionPropertyTypeCode.LazyObject:
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(BlittableUnrealStructArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
			case UnrealReflectionPropertyTypeCode.EnumAsByte:
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(TEnumAsByteArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: true);
			case UnrealReflectionPropertyTypeCode.Interface:
				if (typeFromHandle == typeof(FScriptInterface))
				{
					return Unsafe.As<NativeArrayProcessorBase<T>>(s_FScriptInterfaceProcessor);
				}
				if (typeFromHandle.GetInterface("IUnrealBlueprintInterface") != null)
				{
					return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(UnrealBlueprintInterfaceArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
				}
				if (typeFromHandle.GetInterface("IUnrealNativeInterface") != null)
				{
					return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(UnrealNativeInterfaceArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
				}
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(TScriptInterfaceArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: true);
			case UnrealReflectionPropertyTypeCode.Subclass:
				return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(TSubclassOfArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: true);
			}
		}
		goto IL_04fe;
		IL_04fe:
		throw new NotImplementedException("Unsupported type " + typeFromHandle.FullName);
		IL_031f:
		if (typeFromHandle.IsEnum)
		{
			return (NativeArrayProcessorBase<T>)GetOrCreateGenericProcessor(typeof(EnumArrayProcessor<>), typeFromHandle, SrcTypeIsGenericAndUseFirst: false);
		}
		return typeCode switch
		{
			UnrealReflectionPropertyTypeCode.Sbyte => Unsafe.As<NativeArrayProcessorBase<T>>(s_SByteProcessor), 
			UnrealReflectionPropertyTypeCode.Byte => Unsafe.As<NativeArrayProcessorBase<T>>(s_ByteProcessor), 
			UnrealReflectionPropertyTypeCode.Short => Unsafe.As<NativeArrayProcessorBase<T>>(s_Int16Processor), 
			UnrealReflectionPropertyTypeCode.UShort => Unsafe.As<NativeArrayProcessorBase<T>>(s_UInt16Processor), 
			UnrealReflectionPropertyTypeCode.Int => Unsafe.As<NativeArrayProcessorBase<T>>(s_Int32Processor), 
			UnrealReflectionPropertyTypeCode.UInt => Unsafe.As<NativeArrayProcessorBase<T>>(s_UInt32Processor), 
			UnrealReflectionPropertyTypeCode.Long => Unsafe.As<NativeArrayProcessorBase<T>>(s_Int64Processor), 
			UnrealReflectionPropertyTypeCode.ULong => Unsafe.As<NativeArrayProcessorBase<T>>(s_UInt64Processor), 
			_ => throw new UnreachableException(), 
		};
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void AddRef(object Processor)
	{
		if (Processor is IScriptStructProcessor scriptStructProcessor)
		{
			BuiltinUtils.AddRefForUUserDefinedStruct((nint)scriptStructProcessor.GetNativeScriptStructPtr());
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void DecRef(object Processor)
	{
		if (Processor is IScriptStructProcessor scriptStructProcessor)
		{
			BuiltinUtils.DecRefForUUserDefinedStruct((nint)scriptStructProcessor.GetNativeScriptStructPtr());
		}
	}
}
public static class NativeArrayProcessorFactory<T>
{
	public static NativeArrayProcessorBase<T> Processor
	{
		get
		{
			try
			{
				NativeArrayProcessorBase<T> processor = NativeArrayProcessorFactory.GetProcessor<T>();
				if (processor.IsStructProxyProcessor && ((IScriptStructProcessor)processor).GetNativeScriptStructPtr().ScriptStructPtr == IntPtr.Zero)
				{
					UnrealLogger.ErrorNoTrace("Unable to find UScriptStruct* for " + typeof(T).Name);
					return null;
				}
				return processor;
			}
			catch (Exception ex)
			{
				UnrealLogger.ErrorNoTrace(ex.ToString());
				return null;
			}
		}
	}

	public static NativeArrayProcessorBase<T> HashProcessor
	{
		get
		{
			try
			{
				NativeArrayProcessorBase<T> processor = Processor;
				if (!processor.HasGetTypeHash)
				{
					UnrealLogger.ErrorNoTrace("It seems that " + typeof(T).Name + " doesn't implement GetTypeHash, plz see " + processor.GetType().Name);
					return null;
				}
				return processor;
			}
			catch (Exception ex)
			{
				UnrealLogger.ErrorNoTrace(ex.ToString());
				return null;
			}
		}
	}
}
