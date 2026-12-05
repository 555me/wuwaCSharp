using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallEntityList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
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

	public int EntityListLength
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

	public static IRecallEntityList GetRootAsIRecallEntityList(ByteBuffer _bb)
	{
		return GetRootAsIRecallEntityList(_bb, default);
	}

	public static IRecallEntityList GetRootAsIRecallEntityList(ByteBuffer _bb, IRecallEntityList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallEntityList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntityListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IRecallEntityList> CreateIRecallEntityList(FlatBufferBuilder builder, int LevelId = 0, VectorOffset EntityListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityList(builder, EntityListOffset);
		AddLevelId(builder, LevelId);
		return EndIRecallEntityList(builder);
	}

	public static void StartIRecallEntityList(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddEntityList(FlatBufferBuilder builder, VectorOffset entityListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityListOffset.Value, 0);
	}

	public static VectorOffset CreateEntityListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallEntityList> EndIRecallEntityList(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallEntityList>(builder.EndTable());
	}

	public IRecallEntityListT UnPack()
	{
		IRecallEntityListT recallEntityListT = new IRecallEntityListT();
		UnPackTo(recallEntityListT);
		return recallEntityListT;
	}

	public void UnPackTo(IRecallEntityListT _o)
	{
		_o.LevelId = LevelId;
		_o.EntityList = new List<int>();
		for (int i = 0; i < EntityListLength; i++)
		{
			_o.EntityList.Add(EntityList(i));
		}
	}

	public static Offset<IRecallEntityList> Pack(FlatBufferBuilder builder, IRecallEntityListT _o)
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
		VectorOffset entityListOffset = default;
		if (_o.EntityList != null)
		{
			int[] data = _o.EntityList.ToArray();
			entityListOffset = CreateEntityListVector(builder, data);
		}
		return CreateIRecallEntityList(builder, _o.LevelId, entityListOffset);
	}
}
