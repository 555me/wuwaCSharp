using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestRecallConfig : IFlatbufferObject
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

	public static IQuestRecallConfig GetRootAsIQuestRecallConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestRecallConfig(_bb, default);
	}

	public static IQuestRecallConfig GetRootAsIQuestRecallConfig(ByteBuffer _bb, IQuestRecallConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestRecallConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRecallEntityList? RecallEntityList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRecallEntityList).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestRecallConfig> CreateIQuestRecallConfig(FlatBufferBuilder builder, int RecallId = 0, VectorOffset RecallEntityListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRecallEntityList(builder, RecallEntityListOffset);
		AddRecallId(builder, RecallId);
		return EndIQuestRecallConfig(builder);
	}

	public static void StartIQuestRecallConfig(FlatBufferBuilder builder)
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

	public static VectorOffset CreateRecallEntityListVector(FlatBufferBuilder builder, Offset<IRecallEntityList>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, Offset<IRecallEntityList>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRecallEntityList>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRecallEntityList>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRecallEntityList>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallEntityListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRecallEntityList>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecallEntityListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IQuestRecallConfig> EndIQuestRecallConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestRecallConfig>(builder.EndTable());
	}

	public IQuestRecallConfigT UnPack()
	{
		IQuestRecallConfigT questRecallConfigT = new IQuestRecallConfigT();
		UnPackTo(questRecallConfigT);
		return questRecallConfigT;
	}

	public void UnPackTo(IQuestRecallConfigT _o)
	{
		_o.RecallId = RecallId;
		_o.RecallEntityList = new List<IRecallEntityListT>();
		for (int i = 0; i < RecallEntityListLength; i++)
		{
			_o.RecallEntityList.Add(RecallEntityList(i).HasValue ? RecallEntityList(i).Value.UnPack() : null);
		}
	}

	public static Offset<IQuestRecallConfig> Pack(FlatBufferBuilder builder, IQuestRecallConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset recallEntityListOffset = default;
		if (_o.RecallEntityList != null)
		{
			Offset<IRecallEntityList>[] array = new Offset<IRecallEntityList>[_o.RecallEntityList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRecallEntityList.Pack(builder, _o.RecallEntityList[i]);
			}
			recallEntityListOffset = CreateRecallEntityListVector(builder, array);
		}
		return CreateIQuestRecallConfig(builder, _o.RecallId, recallEntityListOffset);
	}
}
