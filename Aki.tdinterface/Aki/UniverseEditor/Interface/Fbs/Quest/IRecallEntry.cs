using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallEntry : IFlatbufferObject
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

	public int IncludeGroupsLength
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

	public int ExcludeGroupsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecallEntry GetRootAsIRecallEntry(ByteBuffer _bb)
	{
		return GetRootAsIRecallEntry(_bb, default);
	}

	public static IRecallEntry GetRootAsIRecallEntry(ByteBuffer _bb, IRecallEntry obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallEntry __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int IncludeGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIncludeGroupsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetIncludeGroupsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int ExcludeGroups(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeGroupsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetExcludeGroupsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IRecallEntry> CreateIRecallEntry(FlatBufferBuilder builder, int RecallId = 0, VectorOffset IncludeGroupsOffset = default(VectorOffset), VectorOffset ExcludeGroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExcludeGroups(builder, ExcludeGroupsOffset);
		AddIncludeGroups(builder, IncludeGroupsOffset);
		AddRecallId(builder, RecallId);
		return EndIRecallEntry(builder);
	}

	public static void StartIRecallEntry(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRecallId(FlatBufferBuilder builder, int recallId)
	{
		builder.AddInt(0, recallId, 0);
	}

	public static void AddIncludeGroups(FlatBufferBuilder builder, VectorOffset includeGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, includeGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateIncludeGroupsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIncludeGroupsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIncludeGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIncludeGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIncludeGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExcludeGroups(FlatBufferBuilder builder, VectorOffset excludeGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, excludeGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateExcludeGroupsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeGroupsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludeGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallEntry> EndIRecallEntry(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallEntry>(builder.EndTable());
	}

	public IRecallEntryT UnPack()
	{
		IRecallEntryT recallEntryT = new IRecallEntryT();
		UnPackTo(recallEntryT);
		return recallEntryT;
	}

	public void UnPackTo(IRecallEntryT _o)
	{
		_o.RecallId = RecallId;
		_o.IncludeGroups = new List<int>();
		for (int i = 0; i < IncludeGroupsLength; i++)
		{
			_o.IncludeGroups.Add(IncludeGroups(i));
		}
		_o.ExcludeGroups = new List<int>();
		for (int j = 0; j < ExcludeGroupsLength; j++)
		{
			_o.ExcludeGroups.Add(ExcludeGroups(j));
		}
	}

	public static Offset<IRecallEntry> Pack(FlatBufferBuilder builder, IRecallEntryT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset includeGroupsOffset = default;
		if (_o.IncludeGroups != null)
		{
			int[] data = _o.IncludeGroups.ToArray();
			includeGroupsOffset = CreateIncludeGroupsVector(builder, data);
		}
		VectorOffset excludeGroupsOffset = default;
		if (_o.ExcludeGroups != null)
		{
			int[] data2 = _o.ExcludeGroups.ToArray();
			excludeGroupsOffset = CreateExcludeGroupsVector(builder, data2);
		}
		return CreateIRecallEntry(builder, _o.RecallId, includeGroupsOffset, excludeGroupsOffset);
	}
}
