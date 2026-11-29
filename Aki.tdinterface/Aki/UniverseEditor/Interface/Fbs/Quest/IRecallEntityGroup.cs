using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallEntityGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Index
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

	public string Source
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

	public int LevelId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntitiesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecallEntityGroup GetRootAsIRecallEntityGroup(ByteBuffer _bb)
	{
		return GetRootAsIRecallEntityGroup(_bb, default);
	}

	public static IRecallEntityGroup GetRootAsIRecallEntityGroup(ByteBuffer _bb, IRecallEntityGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallEntityGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSourceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSourceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int Entities(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntitiesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntitiesArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IRecallEntityGroup> CreateIRecallEntityGroup(FlatBufferBuilder builder, int Index = 0, StringOffset SourceOffset = default(StringOffset), int LevelId = 0, VectorOffset EntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntities(builder, EntitiesOffset);
		AddLevelId(builder, LevelId);
		AddSource(builder, SourceOffset);
		AddIndex(builder, Index);
		return EndIRecallEntityGroup(builder);
	}

	public static void StartIRecallEntityGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(0, index, 0);
	}

	public static void AddSource(FlatBufferBuilder builder, StringOffset sourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sourceOffset.Value, 0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(2, levelId, 0);
	}

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallEntityGroup> EndIRecallEntityGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallEntityGroup>(builder.EndTable());
	}

	public IRecallEntityGroupT UnPack()
	{
		IRecallEntityGroupT recallEntityGroupT = new IRecallEntityGroupT();
		UnPackTo(recallEntityGroupT);
		return recallEntityGroupT;
	}

	public void UnPackTo(IRecallEntityGroupT _o)
	{
		_o.Index = Index;
		_o.Source = Source;
		_o.LevelId = LevelId;
		_o.Entities = new List<int>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i));
		}
	}

	public static Offset<IRecallEntityGroup> Pack(FlatBufferBuilder builder, IRecallEntityGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sourceOffset = ((_o.Source == null) ? default(StringOffset) : builder.CreateString(_o.Source));
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			int[] data = _o.Entities.ToArray();
			entitiesOffset = CreateEntitiesVector(builder, data);
		}
		return CreateIRecallEntityGroup(builder, _o.Index, sourceOffset, _o.LevelId, entitiesOffset);
	}
}
