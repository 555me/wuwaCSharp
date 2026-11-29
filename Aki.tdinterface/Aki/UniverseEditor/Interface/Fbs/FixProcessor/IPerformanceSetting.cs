using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public struct IPerformanceSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Author
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Note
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

	public bool EnableOptimize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RangeEntitiesLength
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

	public IHighPerformanceMode? Mode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHighPerformanceMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformanceSetting GetRootAsIPerformanceSetting(ByteBuffer _bb)
	{
		return GetRootAsIPerformanceSetting(_bb, default);
	}

	public static IPerformanceSetting GetRootAsIPerformanceSetting(ByteBuffer _bb, IPerformanceSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformanceSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAuthorBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetAuthorArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetNoteBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNoteArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IPerformanceSetting> CreateIPerformanceSetting(FlatBufferBuilder builder, StringOffset AuthorOffset = default(StringOffset), StringOffset NoteOffset = default(StringOffset), bool EnableOptimize = false, VectorOffset RangeEntitiesOffset = default(VectorOffset), Offset<IHighPerformanceMode> ModeOffset = default(Offset<IHighPerformanceMode>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMode(builder, ModeOffset);
		AddRangeEntities(builder, RangeEntitiesOffset);
		AddNote(builder, NoteOffset);
		AddAuthor(builder, AuthorOffset);
		AddEnableOptimize(builder, EnableOptimize);
		return EndIPerformanceSetting(builder);
	}

	public static void StartIPerformanceSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddAuthor(FlatBufferBuilder builder, StringOffset authorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, authorOffset.Value, 0);
	}

	public static void AddNote(FlatBufferBuilder builder, StringOffset noteOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, noteOffset.Value, 0);
	}

	public static void AddEnableOptimize(FlatBufferBuilder builder, bool enableOptimize)
	{
		builder.AddBool(2, enableOptimize, false);
	}

	public static void AddRangeEntities(FlatBufferBuilder builder, VectorOffset rangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMode(FlatBufferBuilder builder, Offset<IHighPerformanceMode> modeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, modeOffset.Value, 0);
	}

	public static Offset<IPerformanceSetting> EndIPerformanceSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformanceSetting>(builder.EndTable());
	}

	public IPerformanceSettingT UnPack()
	{
		IPerformanceSettingT performanceSettingT = new IPerformanceSettingT();
		UnPackTo(performanceSettingT);
		return performanceSettingT;
	}

	public void UnPackTo(IPerformanceSettingT _o)
	{
		_o.Author = Author;
		_o.Note = Note;
		_o.EnableOptimize = EnableOptimize;
		_o.RangeEntities = new List<int>();
		for (int i = 0; i < RangeEntitiesLength; i++)
		{
			_o.RangeEntities.Add(RangeEntities(i));
		}
		_o.Mode = (Mode.HasValue ? Mode.Value.UnPack() : null);
	}

	public static Offset<IPerformanceSetting> Pack(FlatBufferBuilder builder, IPerformanceSettingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset authorOffset = ((_o.Author == null) ? default(StringOffset) : builder.CreateString(_o.Author));
		StringOffset noteOffset = ((_o.Note == null) ? default(StringOffset) : builder.CreateString(_o.Note));
		VectorOffset rangeEntitiesOffset = default;
		if (_o.RangeEntities != null)
		{
			int[] data = _o.RangeEntities.ToArray();
			rangeEntitiesOffset = CreateRangeEntitiesVector(builder, data);
		}
		Offset<IHighPerformanceMode> modeOffset = ((_o.Mode == null) ? default(Offset<IHighPerformanceMode>) : IHighPerformanceMode.Pack(builder, _o.Mode));
		return CreateIPerformanceSetting(builder, authorOffset, noteOffset, _o.EnableOptimize, rangeEntitiesOffset, modeOffset);
	}
}
