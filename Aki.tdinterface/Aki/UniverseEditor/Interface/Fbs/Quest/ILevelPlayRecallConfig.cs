using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayRecallConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RecallId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RecallEntityListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayRecallConfig GetRootAsILevelPlayRecallConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayRecallConfig(_bb, default);
	}

	public static ILevelPlayRecallConfig GetRootAsILevelPlayRecallConfig(ByteBuffer _bb, ILevelPlayRecallConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayRecallConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RecallEntityList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecallEntityListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRecallEntityListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ILevelPlayRecallConfig> CreateILevelPlayRecallConfig(FlatBufferBuilder builder, int RecallId = 0, VectorOffset RecallEntityListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRecallEntityList(builder, RecallEntityListOffset);
		AddRecallId(builder, RecallId);
		return EndILevelPlayRecallConfig(builder);
	}

	public static void StartILevelPlayRecallConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRecallId(FlatBufferBuilder builder, int recallId)
	{
		builder.AddInt(0, recallId, 0);
	}

	public static void AddRecallEntityList(FlatBufferBuilder builder, VectorOffset recallEntityListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, recallEntityListOffset.Value, 0);
	}

	public static VectorOffset CreateRecallEntityListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecallEntityListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelPlayRecallConfig> EndILevelPlayRecallConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayRecallConfig>(builder.EndTable());
	}

	public ILevelPlayRecallConfigT UnPack()
	{
		ILevelPlayRecallConfigT levelPlayRecallConfigT = new ILevelPlayRecallConfigT();
		UnPackTo(levelPlayRecallConfigT);
		return levelPlayRecallConfigT;
	}

	public void UnPackTo(ILevelPlayRecallConfigT _o)
	{
		_o.RecallId = RecallId;
		_o.RecallEntityList = new List<int>();
		for (int i = 0; i < RecallEntityListLength; i++)
		{
			_o.RecallEntityList.Add(RecallEntityList(i));
		}
	}

	public static Offset<ILevelPlayRecallConfig> Pack(FlatBufferBuilder builder, ILevelPlayRecallConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset recallEntityListOffset = default;
		if (_o.RecallEntityList != null)
		{
			int[] data = _o.RecallEntityList.ToArray();
			recallEntityListOffset = CreateRecallEntityListVector(builder, data);
		}
		return CreateILevelPlayRecallConfig(builder, _o.RecallId, recallEntityListOffset);
	}
}
