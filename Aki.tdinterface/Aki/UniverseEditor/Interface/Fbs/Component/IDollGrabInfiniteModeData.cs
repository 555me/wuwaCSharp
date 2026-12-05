using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabInfiniteModeData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StandbyItemPoolLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RefreshIntervalCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StageConfigsLength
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

	public int ScoreRewardsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDollGrabInfiniteScoreReward? ScoreReward
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabInfiniteScoreReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int UnlockConditionGroupId
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IDollGrabInfiniteModeData GetRootAsIDollGrabInfiniteModeData(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabInfiniteModeData(_bb, default);
	}

	public static IDollGrabInfiniteModeData GetRootAsIDollGrabInfiniteModeData(ByteBuffer _bb, IDollGrabInfiniteModeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabInfiniteModeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDollGrabStandbyPoolItem? StandbyItemPool(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabStandbyPoolItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetRefreshIntervalCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRefreshIntervalCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IDollGrabInfiniteStageConfig? StageConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabInfiniteStageConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IDollGrabInfiniteScoreReward? ScoreRewards(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabInfiniteScoreReward).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDollGrabInfiniteModeData> CreateIDollGrabInfiniteModeData(FlatBufferBuilder builder, VectorOffset StandbyItemPoolOffset = default(VectorOffset), StringOffset RefreshIntervalCurveOffset = default(StringOffset), VectorOffset StageConfigsOffset = default(VectorOffset), VectorOffset ScoreRewardsOffset = default(VectorOffset), Offset<IDollGrabInfiniteScoreReward> ScoreRewardOffset = default(Offset<IDollGrabInfiniteScoreReward>), int UnlockConditionGroupId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddUnlockConditionGroupId(builder, UnlockConditionGroupId);
		AddScoreReward(builder, ScoreRewardOffset);
		AddScoreRewards(builder, ScoreRewardsOffset);
		AddStageConfigs(builder, StageConfigsOffset);
		AddRefreshIntervalCurve(builder, RefreshIntervalCurveOffset);
		AddStandbyItemPool(builder, StandbyItemPoolOffset);
		AddNullMask(builder, NullMask);
		return EndIDollGrabInfiniteModeData(builder);
	}

	public static void StartIDollGrabInfiniteModeData(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddStandbyItemPool(FlatBufferBuilder builder, VectorOffset standbyItemPoolOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, standbyItemPoolOffset.Value, 0);
	}

	public static VectorOffset CreateStandbyItemPoolVector(FlatBufferBuilder builder, Offset<IDollGrabStandbyPoolItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyItemPoolVectorBlock(FlatBufferBuilder builder, Offset<IDollGrabStandbyPoolItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDollGrabStandbyPoolItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyItemPoolVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDollGrabStandbyPoolItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDollGrabStandbyPoolItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyItemPoolVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDollGrabStandbyPoolItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStandbyItemPoolVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRefreshIntervalCurve(FlatBufferBuilder builder, StringOffset refreshIntervalCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, refreshIntervalCurveOffset.Value, 0);
	}

	public static void AddStageConfigs(FlatBufferBuilder builder, VectorOffset stageConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stageConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStageConfigsVector(FlatBufferBuilder builder, Offset<IDollGrabInfiniteStageConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStageConfigsVectorBlock(FlatBufferBuilder builder, Offset<IDollGrabInfiniteStageConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDollGrabInfiniteStageConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStageConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDollGrabInfiniteStageConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDollGrabInfiniteStageConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStageConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDollGrabInfiniteStageConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStageConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddScoreRewards(FlatBufferBuilder builder, VectorOffset scoreRewardsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, scoreRewardsOffset.Value, 0);
	}

	public static VectorOffset CreateScoreRewardsVector(FlatBufferBuilder builder, Offset<IDollGrabInfiniteScoreReward>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateScoreRewardsVectorBlock(FlatBufferBuilder builder, Offset<IDollGrabInfiniteScoreReward>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDollGrabInfiniteScoreReward>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScoreRewardsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDollGrabInfiniteScoreReward>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDollGrabInfiniteScoreReward>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScoreRewardsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDollGrabInfiniteScoreReward>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartScoreRewardsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddScoreReward(FlatBufferBuilder builder, Offset<IDollGrabInfiniteScoreReward> scoreRewardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, scoreRewardOffset.Value, 0);
	}

	public static void AddUnlockConditionGroupId(FlatBufferBuilder builder, int unlockConditionGroupId)
	{
		builder.AddInt(5, unlockConditionGroupId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IDollGrabInfiniteModeData> EndIDollGrabInfiniteModeData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabInfiniteModeData>(builder.EndTable());
	}

	public IDollGrabInfiniteModeDataT UnPack()
	{
		IDollGrabInfiniteModeDataT dollGrabInfiniteModeDataT = new IDollGrabInfiniteModeDataT();
		UnPackTo(dollGrabInfiniteModeDataT);
		return dollGrabInfiniteModeDataT;
	}

	public void UnPackTo(IDollGrabInfiniteModeDataT _o)
	{
		_o.StandbyItemPool = new List<IDollGrabStandbyPoolItemT>();
		for (int i = 0; i < StandbyItemPoolLength; i++)
		{
			_o.StandbyItemPool.Add(StandbyItemPool(i).HasValue ? StandbyItemPool(i).Value.UnPack() : null);
		}
		_o.RefreshIntervalCurve = RefreshIntervalCurve;
		_o.StageConfigs = new List<IDollGrabInfiniteStageConfigT>();
		for (int j = 0; j < StageConfigsLength; j++)
		{
			_o.StageConfigs.Add(StageConfigs(j).HasValue ? StageConfigs(j).Value.UnPack() : null);
		}
		_o.ScoreRewards = new List<IDollGrabInfiniteScoreRewardT>();
		for (int k = 0; k < ScoreRewardsLength; k++)
		{
			_o.ScoreRewards.Add(ScoreRewards(k).HasValue ? ScoreRewards(k).Value.UnPack() : null);
		}
		_o.ScoreReward = (ScoreReward.HasValue ? ScoreReward.Value.UnPack() : null);
		_o.UnlockConditionGroupId = UnlockConditionGroupId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDollGrabInfiniteModeData> Pack(FlatBufferBuilder builder, IDollGrabInfiniteModeDataT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset standbyItemPoolOffset = default;
		if (_o.StandbyItemPool != null)
		{
			Offset<IDollGrabStandbyPoolItem>[] array = new Offset<IDollGrabStandbyPoolItem>[_o.StandbyItemPool.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDollGrabStandbyPoolItem.Pack(builder, _o.StandbyItemPool[i]);
			}
			standbyItemPoolOffset = CreateStandbyItemPoolVector(builder, array);
		}
		StringOffset refreshIntervalCurveOffset = ((_o.RefreshIntervalCurve == null) ? default(StringOffset) : builder.CreateString(_o.RefreshIntervalCurve));
		VectorOffset stageConfigsOffset = default;
		if (_o.StageConfigs != null)
		{
			Offset<IDollGrabInfiniteStageConfig>[] array2 = new Offset<IDollGrabInfiniteStageConfig>[_o.StageConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IDollGrabInfiniteStageConfig.Pack(builder, _o.StageConfigs[j]);
			}
			stageConfigsOffset = CreateStageConfigsVector(builder, array2);
		}
		VectorOffset scoreRewardsOffset = default;
		if (_o.ScoreRewards != null)
		{
			Offset<IDollGrabInfiniteScoreReward>[] array3 = new Offset<IDollGrabInfiniteScoreReward>[_o.ScoreRewards.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IDollGrabInfiniteScoreReward.Pack(builder, _o.ScoreRewards[k]);
			}
			scoreRewardsOffset = CreateScoreRewardsVector(builder, array3);
		}
		Offset<IDollGrabInfiniteScoreReward> scoreRewardOffset = ((_o.ScoreReward == null) ? default(Offset<IDollGrabInfiniteScoreReward>) : IDollGrabInfiniteScoreReward.Pack(builder, _o.ScoreReward));
		return CreateIDollGrabInfiniteModeData(builder, standbyItemPoolOffset, refreshIntervalCurveOffset, stageConfigsOffset, scoreRewardsOffset, scoreRewardOffset, _o.UnlockConditionGroupId, _o.NullMask);
	}
}
