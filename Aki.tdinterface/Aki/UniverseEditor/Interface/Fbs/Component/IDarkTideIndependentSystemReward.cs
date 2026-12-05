using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDarkTideIndependentSystemReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EIndependentSystemRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EIndependentSystemRewardType.DarkTide;
			}
			return (EIndependentSystemRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RewardId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardIdListLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDarkTideIndependentSystemReward GetRootAsIDarkTideIndependentSystemReward(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideIndependentSystemReward(_bb, default);
	}

	public static IDarkTideIndependentSystemReward GetRootAsIDarkTideIndependentSystemReward(ByteBuffer _bb, IDarkTideIndependentSystemReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideIndependentSystemReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIdList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRewardIdListArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IDarkTideIndependentSystemReward> CreateIDarkTideIndependentSystemReward(FlatBufferBuilder builder, EIndependentSystemRewardType Type = EIndependentSystemRewardType.DarkTide, int RewardId = 0, VectorOffset RewardIdListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRewardIdList(builder, RewardIdListOffset);
		AddRewardId(builder, RewardId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDarkTideIndependentSystemReward(builder);
	}

	public static void StartIDarkTideIndependentSystemReward(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EIndependentSystemRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static void AddRewardIdList(FlatBufferBuilder builder, VectorOffset rewardIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rewardIdListOffset.Value, 0);
	}

	public static VectorOffset CreateRewardIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDarkTideIndependentSystemReward> EndIDarkTideIndependentSystemReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideIndependentSystemReward>(builder.EndTable());
	}

	public IDarkTideIndependentSystemRewardT UnPack()
	{
		IDarkTideIndependentSystemRewardT darkTideIndependentSystemRewardT = new IDarkTideIndependentSystemRewardT();
		UnPackTo(darkTideIndependentSystemRewardT);
		return darkTideIndependentSystemRewardT;
	}

	public void UnPackTo(IDarkTideIndependentSystemRewardT _o)
	{
		_o.Type = Type;
		_o.RewardId = RewardId;
		_o.RewardIdList = new List<int>();
		for (int i = 0; i < RewardIdListLength; i++)
		{
			_o.RewardIdList.Add(RewardIdList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDarkTideIndependentSystemReward> Pack(FlatBufferBuilder builder, IDarkTideIndependentSystemRewardT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset rewardIdListOffset = default;
		if (_o.RewardIdList != null)
		{
			int[] data = _o.RewardIdList.ToArray();
			rewardIdListOffset = CreateRewardIdListVector(builder, data);
		}
		return CreateIDarkTideIndependentSystemReward(builder, _o.Type, _o.RewardId, rewardIdListOffset, _o.NullMask);
	}
}
