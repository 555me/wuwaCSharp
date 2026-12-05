using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideWorldEntityAndLevelPlayGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHideType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return (EHideType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HideRangeEntitiesLength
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

	public int ExcludeEntitiesLength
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

	public int ExcludeLevelPlaysLength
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

	public int AppendEntitiesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AppendLevelPlaysLength
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IHideWorldEntityAndLevelPlayGroup GetRootAsIHideWorldEntityAndLevelPlayGroup(ByteBuffer _bb)
	{
		return GetRootAsIHideWorldEntityAndLevelPlayGroup(_bb, default);
	}

	public static IHideWorldEntityAndLevelPlayGroup GetRootAsIHideWorldEntityAndLevelPlayGroup(ByteBuffer _bb, IHideWorldEntityAndLevelPlayGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideWorldEntityAndLevelPlayGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int HideRangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHideRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetHideRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int ExcludeEntities(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetExcludeEntitiesArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int ExcludeLevelPlays(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeLevelPlaysBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetExcludeLevelPlaysArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public int AppendEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAppendEntitiesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetAppendEntitiesArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public int AppendLevelPlays(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAppendLevelPlaysBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetAppendLevelPlaysArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public static Offset<IHideWorldEntityAndLevelPlayGroup> CreateIHideWorldEntityAndLevelPlayGroup(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure, VectorOffset HideRangeEntitiesOffset = default(VectorOffset), VectorOffset ExcludeEntitiesOffset = default(VectorOffset), VectorOffset ExcludeLevelPlaysOffset = default(VectorOffset), VectorOffset AppendEntitiesOffset = default(VectorOffset), VectorOffset AppendLevelPlaysOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAppendLevelPlays(builder, AppendLevelPlaysOffset);
		AddAppendEntities(builder, AppendEntitiesOffset);
		AddExcludeLevelPlays(builder, ExcludeLevelPlaysOffset);
		AddExcludeEntities(builder, ExcludeEntitiesOffset);
		AddHideRangeEntities(builder, HideRangeEntitiesOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIHideWorldEntityAndLevelPlayGroup(builder);
	}

	public static void StartIHideWorldEntityAndLevelPlayGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHideRangeEntities(FlatBufferBuilder builder, VectorOffset hideRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hideRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateHideRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHideRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExcludeEntities(FlatBufferBuilder builder, VectorOffset excludeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, excludeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExcludeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExcludeLevelPlays(FlatBufferBuilder builder, VectorOffset excludeLevelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, excludeLevelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateExcludeLevelPlaysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeLevelPlaysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludeLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAppendEntities(FlatBufferBuilder builder, VectorOffset appendEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, appendEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateAppendEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAppendEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAppendLevelPlays(FlatBufferBuilder builder, VectorOffset appendLevelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, appendLevelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateAppendLevelPlaysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendLevelPlaysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAppendLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IHideWorldEntityAndLevelPlayGroup> EndIHideWorldEntityAndLevelPlayGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideWorldEntityAndLevelPlayGroup>(builder.EndTable());
	}

	public IHideWorldEntityAndLevelPlayGroupT UnPack()
	{
		IHideWorldEntityAndLevelPlayGroupT hideWorldEntityAndLevelPlayGroupT = new IHideWorldEntityAndLevelPlayGroupT();
		UnPackTo(hideWorldEntityAndLevelPlayGroupT);
		return hideWorldEntityAndLevelPlayGroupT;
	}

	public void UnPackTo(IHideWorldEntityAndLevelPlayGroupT _o)
	{
		_o.Type = Type;
		_o.HideRangeEntities = new List<int>();
		for (int i = 0; i < HideRangeEntitiesLength; i++)
		{
			_o.HideRangeEntities.Add(HideRangeEntities(i));
		}
		_o.ExcludeEntities = new List<int>();
		for (int j = 0; j < ExcludeEntitiesLength; j++)
		{
			_o.ExcludeEntities.Add(ExcludeEntities(j));
		}
		_o.ExcludeLevelPlays = new List<int>();
		for (int k = 0; k < ExcludeLevelPlaysLength; k++)
		{
			_o.ExcludeLevelPlays.Add(ExcludeLevelPlays(k));
		}
		_o.AppendEntities = new List<int>();
		for (int l = 0; l < AppendEntitiesLength; l++)
		{
			_o.AppendEntities.Add(AppendEntities(l));
		}
		_o.AppendLevelPlays = new List<int>();
		for (int m = 0; m < AppendLevelPlaysLength; m++)
		{
			_o.AppendLevelPlays.Add(AppendLevelPlays(m));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IHideWorldEntityAndLevelPlayGroup> Pack(FlatBufferBuilder builder, IHideWorldEntityAndLevelPlayGroupT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset hideRangeEntitiesOffset = default;
		if (_o.HideRangeEntities != null)
		{
			int[] data = _o.HideRangeEntities.ToArray();
			hideRangeEntitiesOffset = CreateHideRangeEntitiesVector(builder, data);
		}
		VectorOffset excludeEntitiesOffset = default;
		if (_o.ExcludeEntities != null)
		{
			int[] data2 = _o.ExcludeEntities.ToArray();
			excludeEntitiesOffset = CreateExcludeEntitiesVector(builder, data2);
		}
		VectorOffset excludeLevelPlaysOffset = default;
		if (_o.ExcludeLevelPlays != null)
		{
			int[] data3 = _o.ExcludeLevelPlays.ToArray();
			excludeLevelPlaysOffset = CreateExcludeLevelPlaysVector(builder, data3);
		}
		VectorOffset appendEntitiesOffset = default;
		if (_o.AppendEntities != null)
		{
			int[] data4 = _o.AppendEntities.ToArray();
			appendEntitiesOffset = CreateAppendEntitiesVector(builder, data4);
		}
		VectorOffset appendLevelPlaysOffset = default;
		if (_o.AppendLevelPlays != null)
		{
			int[] data5 = _o.AppendLevelPlays.ToArray();
			appendLevelPlaysOffset = CreateAppendLevelPlaysVector(builder, data5);
		}
		return CreateIHideWorldEntityAndLevelPlayGroup(builder, _o.Type, hideRangeEntitiesOffset, excludeEntitiesOffset, excludeLevelPlaysOffset, appendEntitiesOffset, appendLevelPlaysOffset, _o.NullMask);
	}
}
