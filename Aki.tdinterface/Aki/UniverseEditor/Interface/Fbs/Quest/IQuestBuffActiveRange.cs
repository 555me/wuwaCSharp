using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestBuffActiveRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IQuestBuffActiveCenterRange? QuestBuffActiveCenterRange
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestBuffActiveCenterRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int QuestBuffActiveRangeEntitiesLength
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

	public int QuestBuffActiveRangeAreaIdsLength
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

	public static IQuestBuffActiveRange GetRootAsIQuestBuffActiveRange(ByteBuffer _bb)
	{
		return GetRootAsIQuestBuffActiveRange(_bb, default);
	}

	public static IQuestBuffActiveRange GetRootAsIQuestBuffActiveRange(ByteBuffer _bb, IQuestBuffActiveRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestBuffActiveRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QuestBuffActiveRangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestBuffActiveRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetQuestBuffActiveRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int QuestBuffActiveRangeAreaIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestBuffActiveRangeAreaIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetQuestBuffActiveRangeAreaIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IQuestBuffActiveRange> CreateIQuestBuffActiveRange(FlatBufferBuilder builder, Offset<IQuestBuffActiveCenterRange> QuestBuffActiveCenterRangeOffset = default(Offset<IQuestBuffActiveCenterRange>), VectorOffset QuestBuffActiveRangeEntitiesOffset = default(VectorOffset), VectorOffset QuestBuffActiveRangeAreaIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddQuestBuffActiveRangeAreaIds(builder, QuestBuffActiveRangeAreaIdsOffset);
		AddQuestBuffActiveRangeEntities(builder, QuestBuffActiveRangeEntitiesOffset);
		AddQuestBuffActiveCenterRange(builder, QuestBuffActiveCenterRangeOffset);
		AddNullMask(builder, NullMask);
		return EndIQuestBuffActiveRange(builder);
	}

	public static void StartIQuestBuffActiveRange(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddQuestBuffActiveCenterRange(FlatBufferBuilder builder, Offset<IQuestBuffActiveCenterRange> questBuffActiveCenterRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, questBuffActiveCenterRangeOffset.Value, 0);
	}

	public static void AddQuestBuffActiveRangeEntities(FlatBufferBuilder builder, VectorOffset questBuffActiveRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, questBuffActiveRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateQuestBuffActiveRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestBuffActiveRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddQuestBuffActiveRangeAreaIds(FlatBufferBuilder builder, VectorOffset questBuffActiveRangeAreaIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, questBuffActiveRangeAreaIdsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestBuffActiveRangeAreaIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeAreaIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeAreaIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestBuffActiveRangeAreaIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestBuffActiveRangeAreaIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IQuestBuffActiveRange> EndIQuestBuffActiveRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestBuffActiveRange>(builder.EndTable());
	}

	public IQuestBuffActiveRangeT UnPack()
	{
		IQuestBuffActiveRangeT questBuffActiveRangeT = new IQuestBuffActiveRangeT();
		UnPackTo(questBuffActiveRangeT);
		return questBuffActiveRangeT;
	}

	public void UnPackTo(IQuestBuffActiveRangeT _o)
	{
		_o.QuestBuffActiveCenterRange = (QuestBuffActiveCenterRange.HasValue ? QuestBuffActiveCenterRange.Value.UnPack() : null);
		_o.QuestBuffActiveRangeEntities = new List<int>();
		for (int i = 0; i < QuestBuffActiveRangeEntitiesLength; i++)
		{
			_o.QuestBuffActiveRangeEntities.Add(QuestBuffActiveRangeEntities(i));
		}
		_o.QuestBuffActiveRangeAreaIds = new List<int>();
		for (int j = 0; j < QuestBuffActiveRangeAreaIdsLength; j++)
		{
			_o.QuestBuffActiveRangeAreaIds.Add(QuestBuffActiveRangeAreaIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestBuffActiveRange> Pack(FlatBufferBuilder builder, IQuestBuffActiveRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IQuestBuffActiveCenterRange> questBuffActiveCenterRangeOffset = ((_o.QuestBuffActiveCenterRange == null) ? default(Offset<IQuestBuffActiveCenterRange>) : IQuestBuffActiveCenterRange.Pack(builder, _o.QuestBuffActiveCenterRange));
		VectorOffset questBuffActiveRangeEntitiesOffset = default;
		if (_o.QuestBuffActiveRangeEntities != null)
		{
			int[] data = _o.QuestBuffActiveRangeEntities.ToArray();
			questBuffActiveRangeEntitiesOffset = CreateQuestBuffActiveRangeEntitiesVector(builder, data);
		}
		VectorOffset questBuffActiveRangeAreaIdsOffset = default;
		if (_o.QuestBuffActiveRangeAreaIds != null)
		{
			int[] data2 = _o.QuestBuffActiveRangeAreaIds.ToArray();
			questBuffActiveRangeAreaIdsOffset = CreateQuestBuffActiveRangeAreaIdsVector(builder, data2);
		}
		return CreateIQuestBuffActiveRange(builder, questBuffActiveCenterRangeOffset, questBuffActiveRangeEntitiesOffset, questBuffActiveRangeAreaIdsOffset, _o.NullMask);
	}
}
