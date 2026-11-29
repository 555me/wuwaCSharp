using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICompleteGuide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGuideTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGuideTriggerType.BeginnerGuide;
			}
			return (EGuideTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ConditionsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GuideId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompleteGuide GetRootAsICompleteGuide(ByteBuffer _bb)
	{
		return GetRootAsICompleteGuide(_bb, default);
	}

	public static ICompleteGuide GetRootAsICompleteGuide(ByteBuffer _bb, ICompleteGuide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompleteGuide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICondition2_Union ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return ICondition2_Union.NONE;
		}
		return (ICondition2_Union)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ICondition2_Union> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<ICondition2_Union>(6, 1);
	}

	public ICondition2_Union[] GetConditionsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ICondition2_Union[] array = new ICondition2_Union[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ICondition2_Union)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Conditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICompleteGuide> CreateICompleteGuide(FlatBufferBuilder builder, EGuideTriggerType Type = EGuideTriggerType.BeginnerGuide, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset), int GuideId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddGuideId(builder, GuideId);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICompleteGuide(builder);
	}

	public static void StartICompleteGuide(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGuideTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionsType(FlatBufferBuilder builder, VectorOffset conditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, ICondition2_Union[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ICondition2_Union[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ICondition2_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<ICondition2_Union> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ICondition2_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ICondition2_Union>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddGuideId(FlatBufferBuilder builder, int guideId)
	{
		builder.AddInt(3, guideId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICompleteGuide> EndICompleteGuide(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompleteGuide>(builder.EndTable());
	}

	public ICompleteGuideT UnPack()
	{
		ICompleteGuideT completeGuideT = new ICompleteGuideT();
		UnPackTo(completeGuideT);
		return completeGuideT;
	}

	public void UnPackTo(ICompleteGuideT _o)
	{
		_o.Type = Type;
		_o.Conditions = new List<ICondition2_UnionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			ICondition2_UnionUnion condition2_UnionUnion = new ICondition2_UnionUnion();
			condition2_UnionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case ICondition2_Union.ICondition2:
				condition2_UnionUnion.Value = (this.Conditions<ICondition2>(i).HasValue ? this.Conditions<ICondition2>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareVarCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareVarCondition>(i).HasValue ? this.Conditions<ICompareVarCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IQuestStateEqualCondition:
				condition2_UnionUnion.Value = (this.Conditions<IQuestStateEqualCondition>(i).HasValue ? this.Conditions<IQuestStateEqualCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareExploreLevelCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareExploreLevelCondition>(i).HasValue ? this.Conditions<ICompareExploreLevelCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareCalabashLevelCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareCalabashLevelCondition>(i).HasValue ? this.Conditions<ICompareCalabashLevelCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareLiftCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareLiftCondition>(i).HasValue ? this.Conditions<ICompareLiftCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareEntityStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareEntityStateCondition>(i).HasValue ? this.Conditions<ICompareEntityStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareNpcPerformStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareNpcPerformStateCondition>(i).HasValue ? this.Conditions<ICompareNpcPerformStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTreasureBeenClaimedCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTreasureBeenClaimedCondition>(i).HasValue ? this.Conditions<ICheckTreasureBeenClaimedCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareEntityGroupStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareEntityGroupStateCondition>(i).HasValue ? this.Conditions<ICompareEntityGroupStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareEntitySelfStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareEntitySelfStateCondition>(i).HasValue ? this.Conditions<ICompareEntitySelfStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareLevelPlayRewardStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareLevelPlayRewardStateCondition>(i).HasValue ? this.Conditions<ICompareLevelPlayRewardStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IHourToHourCondition:
				condition2_UnionUnion.Value = (this.Conditions<IHourToHourCondition>(i).HasValue ? this.Conditions<IHourToHourCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IRangeSphere:
				condition2_UnionUnion.Value = (this.Conditions<IRangeSphere>(i).HasValue ? this.Conditions<IRangeSphere>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckItems:
				condition2_UnionUnion.Value = (this.Conditions<ICheckItems>(i).HasValue ? this.Conditions<ICheckItems>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IHasBuff:
				condition2_UnionUnion.Value = (this.Conditions<IHasBuff>(i).HasValue ? this.Conditions<IHasBuff>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSystemFunction:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSystemFunction>(i).HasValue ? this.Conditions<ICheckSystemFunction>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckAiState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckAiState>(i).HasValue ? this.Conditions<ICheckAiState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareDungeonId:
				condition2_UnionUnion.Value = (this.Conditions<ICompareDungeonId>(i).HasValue ? this.Conditions<ICompareDungeonId>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareTimePeriod:
				condition2_UnionUnion.Value = (this.Conditions<ICompareTimePeriod>(i).HasValue ? this.Conditions<ICompareTimePeriod>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareWeather:
				condition2_UnionUnion.Value = (this.Conditions<ICompareWeather>(i).HasValue ? this.Conditions<ICompareWeather>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckLevelPlayState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckLevelPlayState>(i).HasValue ? this.Conditions<ICheckLevelPlayState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckLevelPlayCompleteNumber:
				condition2_UnionUnion.Value = (this.Conditions<ICheckLevelPlayCompleteNumber>(i).HasValue ? this.Conditions<ICheckLevelPlayCompleteNumber>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckLevelPlayChildQuestFinished:
				condition2_UnionUnion.Value = (this.Conditions<ICheckLevelPlayChildQuestFinished>(i).HasValue ? this.Conditions<ICheckLevelPlayChildQuestFinished>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCurrentRole:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCurrentRole>(i).HasValue ? this.Conditions<ICheckCurrentRole>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerGender:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerGender>(i).HasValue ? this.Conditions<ICheckPlayerGender>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckInCombat:
				condition2_UnionUnion.Value = (this.Conditions<ICheckInCombat>(i).HasValue ? this.Conditions<ICheckInCombat>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHasFollowShooter:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHasFollowShooter>(i).HasValue ? this.Conditions<ICheckHasFollowShooter>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckFollowShooterActive:
				condition2_UnionUnion.Value = (this.Conditions<ICheckFollowShooterActive>(i).HasValue ? this.Conditions<ICheckFollowShooterActive>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckChildQuestFinished:
				condition2_UnionUnion.Value = (this.Conditions<ICheckChildQuestFinished>(i).HasValue ? this.Conditions<ICheckChildQuestFinished>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSyncLevelPlayCompleteNumber:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSyncLevelPlayCompleteNumber>(i).HasValue ? this.Conditions<ICheckSyncLevelPlayCompleteNumber>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCrossSceneSyncKillMonsterFinished:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCrossSceneSyncKillMonsterFinished>(i).HasValue ? this.Conditions<ICheckCrossSceneSyncKillMonsterFinished>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckNodeStatus:
				condition2_UnionUnion.Value = (this.Conditions<ICheckNodeStatus>(i).HasValue ? this.Conditions<ICheckNodeStatus>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckChildQuestStatus:
				condition2_UnionUnion.Value = (this.Conditions<ICheckChildQuestStatus>(i).HasValue ? this.Conditions<ICheckChildQuestStatus>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntitiesExist:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntitiesExist>(i).HasValue ? this.Conditions<ICheckEntitiesExist>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerPosition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerPosition>(i).HasValue ? this.Conditions<ICheckPlayerPosition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityPosition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityPosition>(i).HasValue ? this.Conditions<ICheckEntityPosition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDungeonFinish:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDungeonFinish>(i).HasValue ? this.Conditions<ICheckDungeonFinish>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityIsVisibility:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityIsVisibility>(i).HasValue ? this.Conditions<ICheckEntityIsVisibility>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IComparePlayerMotionState:
				condition2_UnionUnion.Value = (this.Conditions<IComparePlayerMotionState>(i).HasValue ? this.Conditions<IComparePlayerMotionState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IComparePlayerMotionState2:
				condition2_UnionUnion.Value = (this.Conditions<IComparePlayerMotionState2>(i).HasValue ? this.Conditions<IComparePlayerMotionState2>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDataLayerCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDataLayerCondition>(i).HasValue ? this.Conditions<ICheckDataLayerCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHookLockPointCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHookLockPointCondition>(i).HasValue ? this.Conditions<ICheckHookLockPointCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerSkillReadyCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerSkillReadyCondition>(i).HasValue ? this.Conditions<ICheckPlayerSkillReadyCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerUseSkillCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerUseSkillCondition>(i).HasValue ? this.Conditions<ICheckPlayerUseSkillCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerStateRestrictionCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerStateRestrictionCondition>(i).HasValue ? this.Conditions<ICheckPlayerStateRestrictionCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckLordGymFinishCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckLordGymFinishCondition>(i).HasValue ? this.Conditions<ICheckLordGymFinishCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCalabashDevelopRewardCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCalabashDevelopRewardCondition>(i).HasValue ? this.Conditions<ICheckCalabashDevelopRewardCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareFishingPrestigeLevelCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareFishingPrestigeLevelCondition>(i).HasValue ? this.Conditions<ICompareFishingPrestigeLevelCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCertainFishingItemCount:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCertainFishingItemCount>(i).HasValue ? this.Conditions<ICheckCertainFishingItemCount>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompleteCertainFishingEntrust:
				condition2_UnionUnion.Value = (this.Conditions<ICompleteCertainFishingEntrust>(i).HasValue ? this.Conditions<ICompleteCertainFishingEntrust>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareFishingBoatState:
				condition2_UnionUnion.Value = (this.Conditions<ICompareFishingBoatState>(i).HasValue ? this.Conditions<ICompareFishingBoatState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckJigsawInfoCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckJigsawInfoCondition>(i).HasValue ? this.Conditions<ICheckJigsawInfoCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGameplayTagCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGameplayTagCondition>(i).HasValue ? this.Conditions<ICheckGameplayTagCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckFormationRoleInfoCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckFormationRoleInfoCondition>(i).HasValue ? this.Conditions<ICheckFormationRoleInfoCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTargetAttributeCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTargetAttributeCondition>(i).HasValue ? this.Conditions<ICheckTargetAttributeCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckRogueAbilitySelectCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckRogueAbilitySelectCondition>(i).HasValue ? this.Conditions<ICheckRogueAbilitySelectCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDirectionCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDirectionCondition>(i).HasValue ? this.Conditions<ICheckDirectionCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSceneItemDirectionCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSceneItemDirectionCondition>(i).HasValue ? this.Conditions<ICheckSceneItemDirectionCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerFaceToCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerFaceToCondition>(i).HasValue ? this.Conditions<ICheckPlayerFaceToCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerCanJoinActivityCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerCanJoinActivityCondition>(i).HasValue ? this.Conditions<ICheckPlayerCanJoinActivityCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSystemStateCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSystemStateCondition>(i).HasValue ? this.Conditions<ICheckSystemStateCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckInRangeCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckInRangeCondition>(i).HasValue ? this.Conditions<ICheckInRangeCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckInRangeProperlyCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckInRangeProperlyCondition>(i).HasValue ? this.Conditions<ICheckInRangeProperlyCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityLockedCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityLockedCondition>(i).HasValue ? this.Conditions<ICheckEntityLockedCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareTeammateDieCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICompareTeammateDieCondition>(i).HasValue ? this.Conditions<ICompareTeammateDieCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IListenEntitySelfEventCondition:
				condition2_UnionUnion.Value = (this.Conditions<IListenEntitySelfEventCondition>(i).HasValue ? this.Conditions<IListenEntitySelfEventCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityDistanceCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityDistanceCondition>(i).HasValue ? this.Conditions<ICheckEntityDistanceCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityHasSceneItemAttributeTag:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityHasSceneItemAttributeTag>(i).HasValue ? this.Conditions<ICheckEntityHasSceneItemAttributeTag>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IListenEntityThroughPortal:
				condition2_UnionUnion.Value = (this.Conditions<IListenEntityThroughPortal>(i).HasValue ? this.Conditions<IListenEntityThroughPortal>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTeleControlState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTeleControlState>(i).HasValue ? this.Conditions<ICheckTeleControlState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICustomJsonCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICustomJsonCondition>(i).HasValue ? this.Conditions<ICustomJsonCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckChessWinner:
				condition2_UnionUnion.Value = (this.Conditions<ICheckChessWinner>(i).HasValue ? this.Conditions<ICheckChessWinner>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckVehicleCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckVehicleCondition>(i).HasValue ? this.Conditions<ICheckVehicleCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckMechState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckMechState>(i).HasValue ? this.Conditions<ICheckMechState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckExploreSkillState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckExploreSkillState>(i).HasValue ? this.Conditions<ICheckExploreSkillState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareAlertValue:
				condition2_UnionUnion.Value = (this.Conditions<ICompareAlertValue>(i).HasValue ? this.Conditions<ICompareAlertValue>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityGravityDirection:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityGravityDirection>(i).HasValue ? this.Conditions<ICheckEntityGravityDirection>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCollectAnimalParts:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCollectAnimalParts>(i).HasValue ? this.Conditions<ICheckCollectAnimalParts>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPreloadComplete:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPreloadComplete>(i).HasValue ? this.Conditions<ICheckPreloadComplete>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckFinishLoading:
				condition2_UnionUnion.Value = (this.Conditions<ICheckFinishLoading>(i).HasValue ? this.Conditions<ICheckFinishLoading>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckFishingPointHasFish:
				condition2_UnionUnion.Value = (this.Conditions<ICheckFishingPointHasFish>(i).HasValue ? this.Conditions<ICheckFishingPointHasFish>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckFishingCageFillingRatio:
				condition2_UnionUnion.Value = (this.Conditions<ICheckFishingCageFillingRatio>(i).HasValue ? this.Conditions<ICheckFishingCageFillingRatio>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareFishingTechLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICompareFishingTechLevel>(i).HasValue ? this.Conditions<ICompareFishingTechLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGuestCharacter:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGuestCharacter>(i).HasValue ? this.Conditions<ICheckGuestCharacter>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSubLevelState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSubLevelState>(i).HasValue ? this.Conditions<ICheckSubLevelState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.IComparePlayerNumInDungeon:
				condition2_UnionUnion.Value = (this.Conditions<IComparePlayerNumInDungeon>(i).HasValue ? this.Conditions<IComparePlayerNumInDungeon>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckAlertAreaEnabled:
				condition2_UnionUnion.Value = (this.Conditions<ICheckAlertAreaEnabled>(i).HasValue ? this.Conditions<ICheckAlertAreaEnabled>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckClientEvent:
				condition2_UnionUnion.Value = (this.Conditions<ICheckClientEvent>(i).HasValue ? this.Conditions<ICheckClientEvent>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsGramophonePlayingMusic:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsGramophonePlayingMusic>(i).HasValue ? this.Conditions<ICheckIsGramophonePlayingMusic>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityReward:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityReward>(i).HasValue ? this.Conditions<ICheckEntityReward>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDungeonHasSaveConfig:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDungeonHasSaveConfig>(i).HasValue ? this.Conditions<ICheckDungeonHasSaveConfig>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSystemEventBvb:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSystemEventBvb>(i).HasValue ? this.Conditions<ICheckSystemEventBvb>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDangoCultivationProgress:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDangoCultivationProgress>(i).HasValue ? this.Conditions<ICheckDangoCultivationProgress>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerMoraleLevelRange:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerMoraleLevelRange>(i).HasValue ? this.Conditions<ICheckPlayerMoraleLevelRange>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsGlobalTimeScaleEnabled:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsGlobalTimeScaleEnabled>(i).HasValue ? this.Conditions<ICheckIsGlobalTimeScaleEnabled>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ISaveConfigEnterMethod:
				condition2_UnionUnion.Value = (this.Conditions<ISaveConfigEnterMethod>(i).HasValue ? this.Conditions<ISaveConfigEnterMethod>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsEntityTimeScaleEnabled:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsEntityTimeScaleEnabled>(i).HasValue ? this.Conditions<ICheckIsEntityTimeScaleEnabled>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsCharacterHoldingHands:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsCharacterHoldingHands>(i).HasValue ? this.Conditions<ICheckIsCharacterHoldingHands>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsTrackingCurrentQuest:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsTrackingCurrentQuest>(i).HasValue ? this.Conditions<ICheckIsTrackingCurrentQuest>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsTrackingQuest:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsTrackingQuest>(i).HasValue ? this.Conditions<ICheckIsTrackingQuest>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckMusicEvent:
				condition2_UnionUnion.Value = (this.Conditions<ICheckMusicEvent>(i).HasValue ? this.Conditions<ICheckMusicEvent>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareGameDifficulty:
				condition2_UnionUnion.Value = (this.Conditions<ICompareGameDifficulty>(i).HasValue ? this.Conditions<ICompareGameDifficulty>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPhotographCameraParam:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPhotographCameraParam>(i).HasValue ? this.Conditions<ICheckPhotographCameraParam>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityHasBuff:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityHasBuff>(i).HasValue ? this.Conditions<ICheckEntityHasBuff>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityBuffStack:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityBuffStack>(i).HasValue ? this.Conditions<ICheckEntityBuffStack>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckAvailableSunSpiritCount:
				condition2_UnionUnion.Value = (this.Conditions<ICheckAvailableSunSpiritCount>(i).HasValue ? this.Conditions<ICheckAvailableSunSpiritCount>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerEnterClientTriggerDir:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerEnterClientTriggerDir>(i).HasValue ? this.Conditions<ICheckPlayerEnterClientTriggerDir>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerRelativeDistance:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerRelativeDistance>(i).HasValue ? this.Conditions<ICheckPlayerRelativeDistance>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerRelativeAngle:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerRelativeAngle>(i).HasValue ? this.Conditions<ICheckPlayerRelativeAngle>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryGetItem:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryGetItem>(i).HasValue ? this.Conditions<ICheckHonamiStoryGetItem>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryEquipItem:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryEquipItem>(i).HasValue ? this.Conditions<ICheckHonamiStoryEquipItem>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryActivateTalent:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryActivateTalent>(i).HasValue ? this.Conditions<ICheckHonamiStoryActivateTalent>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryUnlockSlot:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryUnlockSlot>(i).HasValue ? this.Conditions<ICheckHonamiStoryUnlockSlot>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryLifeSupportLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryLifeSupportLevel>(i).HasValue ? this.Conditions<ICheckHonamiStoryLifeSupportLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryTowerComplete:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryTowerComplete>(i).HasValue ? this.Conditions<ICheckHonamiStoryTowerComplete>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryPlayerCorruptedLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryPlayerCorruptedLevel>(i).HasValue ? this.Conditions<ICheckHonamiStoryPlayerCorruptedLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryUnlockMascot:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryUnlockMascot>(i).HasValue ? this.Conditions<ICheckHonamiStoryUnlockMascot>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStoryChestOpenTime:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStoryChestOpenTime>(i).HasValue ? this.Conditions<ICheckHonamiStoryChestOpenTime>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckHonamiStorySuccessfulEvacuation:
				condition2_UnionUnion.Value = (this.Conditions<ICheckHonamiStorySuccessfulEvacuation>(i).HasValue ? this.Conditions<ICheckHonamiStorySuccessfulEvacuation>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckBvbChallengeState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckBvbChallengeState>(i).HasValue ? this.Conditions<ICheckBvbChallengeState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckBvbActivityRank:
				condition2_UnionUnion.Value = (this.Conditions<ICheckBvbActivityRank>(i).HasValue ? this.Conditions<ICheckBvbActivityRank>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDiceGameChallengeState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDiceGameChallengeState>(i).HasValue ? this.Conditions<ICheckDiceGameChallengeState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareDiceGameRankLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICompareDiceGameRankLevel>(i).HasValue ? this.Conditions<ICompareDiceGameRankLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCollectedSunSpiritCount:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCollectedSunSpiritCount>(i).HasValue ? this.Conditions<ICheckCollectedSunSpiritCount>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTargetSunSpiritCollected:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTargetSunSpiritCollected>(i).HasValue ? this.Conditions<ICheckTargetSunSpiritCollected>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerIsInDeadEyeProcess:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerIsInDeadEyeProcess>(i).HasValue ? this.Conditions<ICheckPlayerIsInDeadEyeProcess>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntitySelfDirection:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntitySelfDirection>(i).HasValue ? this.Conditions<ICheckEntitySelfDirection>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDollGrabItemComboAchievedInOnceDelivery:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDollGrabItemComboAchievedInOnceDelivery>(i).HasValue ? this.Conditions<ICheckDollGrabItemComboAchievedInOnceDelivery>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDollGrabShowcaseItemComboAchieved:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDollGrabShowcaseItemComboAchieved>(i).HasValue ? this.Conditions<ICheckDollGrabShowcaseItemComboAchieved>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckRoverRogueAbilitySelectCondition:
				condition2_UnionUnion.Value = (this.Conditions<ICheckRoverRogueAbilitySelectCondition>(i).HasValue ? this.Conditions<ICheckRoverRogueAbilitySelectCondition>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDarkTidePoisonCircleShrinkFinished:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDarkTidePoisonCircleShrinkFinished>(i).HasValue ? this.Conditions<ICheckDarkTidePoisonCircleShrinkFinished>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDarkTideCurrentStage:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDarkTideCurrentStage>(i).HasValue ? this.Conditions<ICheckDarkTideCurrentStage>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDollGrabMachineFinished:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDollGrabMachineFinished>(i).HasValue ? this.Conditions<ICheckDollGrabMachineFinished>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTrafficBlocked:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTrafficBlocked>(i).HasValue ? this.Conditions<ICheckTrafficBlocked>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDrinksPreferenceLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDrinksPreferenceLevel>(i).HasValue ? this.Conditions<ICheckDrinksPreferenceLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerIsInMotorcycleCruise:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerIsInMotorcycleCruise>(i).HasValue ? this.Conditions<ICheckPlayerIsInMotorcycleCruise>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckPlayerIsControlledByAi:
				condition2_UnionUnion.Value = (this.Conditions<ICheckPlayerIsControlledByAi>(i).HasValue ? this.Conditions<ICheckPlayerIsControlledByAi>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckTetrisEndlessScore:
				condition2_UnionUnion.Value = (this.Conditions<ICheckTetrisEndlessScore>(i).HasValue ? this.Conditions<ICheckTetrisEndlessScore>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckDartLevelComplete:
				condition2_UnionUnion.Value = (this.Conditions<ICheckDartLevelComplete>(i).HasValue ? this.Conditions<ICheckDartLevelComplete>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckAtlasUnlocked:
				condition2_UnionUnion.Value = (this.Conditions<ICheckAtlasUnlocked>(i).HasValue ? this.Conditions<ICheckAtlasUnlocked>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckSheriffUnlockEnding:
				condition2_UnionUnion.Value = (this.Conditions<ICheckSheriffUnlockEnding>(i).HasValue ? this.Conditions<ICheckSheriffUnlockEnding>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsInDragActorPlay:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsInDragActorPlay>(i).HasValue ? this.Conditions<ICheckIsInDragActorPlay>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsInDollGrabGamePlay:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsInDollGrabGamePlay>(i).HasValue ? this.Conditions<ICheckIsInDollGrabGamePlay>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsInDartGameplay:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsInDartGameplay>(i).HasValue ? this.Conditions<ICheckIsInDartGameplay>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsInRideFlyingCarGameplay:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsInRideFlyingCarGameplay>(i).HasValue ? this.Conditions<ICheckIsInRideFlyingCarGameplay>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckEntityPrefabPerformanceType:
				condition2_UnionUnion.Value = (this.Conditions<ICheckEntityPrefabPerformanceType>(i).HasValue ? this.Conditions<ICheckEntityPrefabPerformanceType>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsSupportedWalking:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsSupportedWalking>(i).HasValue ? this.Conditions<ICheckIsSupportedWalking>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGiantStableValue:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGiantStableValue>(i).HasValue ? this.Conditions<ICheckGiantStableValue>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGiantTotalProgressCanActivateNode:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGiantTotalProgressCanActivateNode>(i).HasValue ? this.Conditions<ICheckGiantTotalProgressCanActivateNode>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGiantTotalProgressInteractActivatedNode:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGiantTotalProgressInteractActivatedNode>(i).HasValue ? this.Conditions<ICheckGiantTotalProgressInteractActivatedNode>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckGiantRegionCultivationTriggeredUpgradeLevel:
				condition2_UnionUnion.Value = (this.Conditions<ICheckGiantRegionCultivationTriggeredUpgradeLevel>(i).HasValue ? this.Conditions<ICheckGiantRegionCultivationTriggeredUpgradeLevel>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckElementalBoxState:
				condition2_UnionUnion.Value = (this.Conditions<ICheckElementalBoxState>(i).HasValue ? this.Conditions<ICheckElementalBoxState>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsTargetHoldElementalBox:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsTargetHoldElementalBox>(i).HasValue ? this.Conditions<ICheckIsTargetHoldElementalBox>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckElementalEffectActive:
				condition2_UnionUnion.Value = (this.Conditions<ICheckElementalEffectActive>(i).HasValue ? this.Conditions<ICheckElementalEffectActive>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckElementalWaterBoxStagnationSeq:
				condition2_UnionUnion.Value = (this.Conditions<ICheckElementalWaterBoxStagnationSeq>(i).HasValue ? this.Conditions<ICheckElementalWaterBoxStagnationSeq>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICompareSeasonAndWeather:
				condition2_UnionUnion.Value = (this.Conditions<ICompareSeasonAndWeather>(i).HasValue ? this.Conditions<ICompareSeasonAndWeather>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckIsSpecialWeatherUnlocked:
				condition2_UnionUnion.Value = (this.Conditions<ICheckIsSpecialWeatherUnlocked>(i).HasValue ? this.Conditions<ICheckIsSpecialWeatherUnlocked>(i).Value.UnPack() : null);
				break;
			case ICondition2_Union.ICheckCollectiblesDetectionAllowed:
				condition2_UnionUnion.Value = (this.Conditions<ICheckCollectiblesDetectionAllowed>(i).HasValue ? this.Conditions<ICheckCollectiblesDetectionAllowed>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(condition2_UnionUnion);
		}
		_o.GuideId = GuideId;
		_o.NullMask = NullMask;
	}

	public static Offset<ICompleteGuide> Pack(FlatBufferBuilder builder, ICompleteGuideT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset conditions_typeOffset = default;
		if (_o.Conditions != null)
		{
			ICondition2_Union[] array = new ICondition2_Union[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Conditions[i].Type;
			}
			conditions_typeOffset = CreateConditionsTypeVector(builder, array);
		}
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			int[] array2 = new int[_o.Conditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ICondition2_UnionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateICompleteGuide(builder, _o.Type, conditions_typeOffset, conditionsOffset, _o.GuideId, _o.NullMask);
	}
}
