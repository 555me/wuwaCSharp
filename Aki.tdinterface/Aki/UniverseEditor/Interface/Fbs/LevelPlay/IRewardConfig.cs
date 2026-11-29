using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRewardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RewardNodeIdsLength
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

	public int TreasureBoxIdsLength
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

	public int CompleteRewardIdsLength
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

	public static IRewardConfig GetRootAsIRewardConfig(ByteBuffer _bb)
	{
		return GetRootAsIRewardConfig(_bb, default);
	}

	public static IRewardConfig GetRootAsIRewardConfig(ByteBuffer _bb, IRewardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRewardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardNodeIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardNodeIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetRewardNodeIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public int TreasureBoxIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTreasureBoxIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetTreasureBoxIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int CompleteRewardIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCompleteRewardIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetCompleteRewardIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IRewardConfig> CreateIRewardConfig(FlatBufferBuilder builder, VectorOffset RewardNodeIdsOffset = default(VectorOffset), VectorOffset TreasureBoxIdsOffset = default(VectorOffset), VectorOffset CompleteRewardIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCompleteRewardIds(builder, CompleteRewardIdsOffset);
		AddTreasureBoxIds(builder, TreasureBoxIdsOffset);
		AddRewardNodeIds(builder, RewardNodeIdsOffset);
		AddNullMask(builder, NullMask);
		return EndIRewardConfig(builder);
	}

	public static void StartIRewardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRewardNodeIds(FlatBufferBuilder builder, VectorOffset rewardNodeIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rewardNodeIdsOffset.Value, 0);
	}

	public static VectorOffset CreateRewardNodeIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardNodeIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardNodeIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardNodeIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardNodeIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTreasureBoxIds(FlatBufferBuilder builder, VectorOffset treasureBoxIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, treasureBoxIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTreasureBoxIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTreasureBoxIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTreasureBoxIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTreasureBoxIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTreasureBoxIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCompleteRewardIds(FlatBufferBuilder builder, VectorOffset completeRewardIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, completeRewardIdsOffset.Value, 0);
	}

	public static VectorOffset CreateCompleteRewardIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteRewardIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteRewardIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteRewardIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCompleteRewardIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IRewardConfig> EndIRewardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRewardConfig>(builder.EndTable());
	}

	public IRewardConfigT UnPack()
	{
		IRewardConfigT rewardConfigT = new IRewardConfigT();
		UnPackTo(rewardConfigT);
		return rewardConfigT;
	}

	public void UnPackTo(IRewardConfigT _o)
	{
		_o.RewardNodeIds = new List<int>();
		for (int i = 0; i < RewardNodeIdsLength; i++)
		{
			_o.RewardNodeIds.Add(RewardNodeIds(i));
		}
		_o.TreasureBoxIds = new List<int>();
		for (int j = 0; j < TreasureBoxIdsLength; j++)
		{
			_o.TreasureBoxIds.Add(TreasureBoxIds(j));
		}
		_o.CompleteRewardIds = new List<int>();
		for (int k = 0; k < CompleteRewardIdsLength; k++)
		{
			_o.CompleteRewardIds.Add(CompleteRewardIds(k));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IRewardConfig> Pack(FlatBufferBuilder builder, IRewardConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset rewardNodeIdsOffset = default;
		if (_o.RewardNodeIds != null)
		{
			int[] data = _o.RewardNodeIds.ToArray();
			rewardNodeIdsOffset = CreateRewardNodeIdsVector(builder, data);
		}
		VectorOffset treasureBoxIdsOffset = default;
		if (_o.TreasureBoxIds != null)
		{
			int[] data2 = _o.TreasureBoxIds.ToArray();
			treasureBoxIdsOffset = CreateTreasureBoxIdsVector(builder, data2);
		}
		VectorOffset completeRewardIdsOffset = default;
		if (_o.CompleteRewardIds != null)
		{
			int[] data3 = _o.CompleteRewardIds.ToArray();
			completeRewardIdsOffset = CreateCompleteRewardIdsVector(builder, data3);
		}
		return CreateIRewardConfig(builder, rewardNodeIdsOffset, treasureBoxIdsOffset, completeRewardIdsOffset, _o.NullMask);
	}
}
