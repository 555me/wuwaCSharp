using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IOccupationData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int NpcLength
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

	public int NpcConfigLength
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

	public int AreaLength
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

	public int AreaConfigLength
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

	public int SilentAreaLength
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

	public string ScreenResource
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TimeOccupation
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ClosedSegmentOccupation
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ClosedSegmentsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SeasonRotationLength
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IOccupationData GetRootAsIOccupationData(ByteBuffer _bb)
	{
		return GetRootAsIOccupationData(_bb, default);
	}

	public static IOccupationData GetRootAsIOccupationData(ByteBuffer _bb, IOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Npc(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IOccupationExportConfig? NpcConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IOccupationExportConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string Area(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IAreaExportData? AreaConfig(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IAreaExportData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISilentAreaExportData? SilentArea(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ISilentAreaExportData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetScreenResourceBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetScreenResourceArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetTimeOccupationBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTimeOccupationArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetClosedSegmentOccupationBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetClosedSegmentOccupationArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public string ClosedSegments(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SeasonRotation(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IOccupationData> CreateIOccupationData(FlatBufferBuilder builder, VectorOffset NpcOffset = default(VectorOffset), VectorOffset NpcConfigOffset = default(VectorOffset), VectorOffset AreaOffset = default(VectorOffset), VectorOffset AreaConfigOffset = default(VectorOffset), VectorOffset SilentAreaOffset = default(VectorOffset), StringOffset ScreenResourceOffset = default(StringOffset), StringOffset TimeOccupationOffset = default(StringOffset), StringOffset ClosedSegmentOccupationOffset = default(StringOffset), VectorOffset ClosedSegmentsOffset = default(VectorOffset), VectorOffset SeasonRotationOffset = default(VectorOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddSeasonRotation(builder, SeasonRotationOffset);
		AddClosedSegments(builder, ClosedSegmentsOffset);
		AddClosedSegmentOccupation(builder, ClosedSegmentOccupationOffset);
		AddTimeOccupation(builder, TimeOccupationOffset);
		AddScreenResource(builder, ScreenResourceOffset);
		AddSilentArea(builder, SilentAreaOffset);
		AddAreaConfig(builder, AreaConfigOffset);
		AddArea(builder, AreaOffset);
		AddNpcConfig(builder, NpcConfigOffset);
		AddNpc(builder, NpcOffset);
		return EndIOccupationData(builder);
	}

	public static void StartIOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddNpc(FlatBufferBuilder builder, VectorOffset npcOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, npcOffset.Value, 0);
	}

	public static VectorOffset CreateNpcVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNpcConfig(FlatBufferBuilder builder, VectorOffset npcConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, npcConfigOffset.Value, 0);
	}

	public static VectorOffset CreateNpcConfigVector(FlatBufferBuilder builder, Offset<IOccupationExportConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcConfigVectorBlock(FlatBufferBuilder builder, Offset<IOccupationExportConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IOccupationExportConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IOccupationExportConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IOccupationExportConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IOccupationExportConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddArea(FlatBufferBuilder builder, VectorOffset areaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, areaOffset.Value, 0);
	}

	public static VectorOffset CreateAreaVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAreaConfig(FlatBufferBuilder builder, VectorOffset areaConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, areaConfigOffset.Value, 0);
	}

	public static VectorOffset CreateAreaConfigVector(FlatBufferBuilder builder, Offset<IAreaExportData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaConfigVectorBlock(FlatBufferBuilder builder, Offset<IAreaExportData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAreaExportData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAreaExportData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAreaExportData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAreaExportData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSilentArea(FlatBufferBuilder builder, VectorOffset silentAreaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, silentAreaOffset.Value, 0);
	}

	public static VectorOffset CreateSilentAreaVector(FlatBufferBuilder builder, Offset<ISilentAreaExportData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentAreaVectorBlock(FlatBufferBuilder builder, Offset<ISilentAreaExportData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISilentAreaExportData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentAreaVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISilentAreaExportData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISilentAreaExportData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentAreaVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISilentAreaExportData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSilentAreaVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddScreenResource(FlatBufferBuilder builder, StringOffset screenResourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, screenResourceOffset.Value, 0);
	}

	public static void AddTimeOccupation(FlatBufferBuilder builder, StringOffset timeOccupationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, timeOccupationOffset.Value, 0);
	}

	public static void AddClosedSegmentOccupation(FlatBufferBuilder builder, StringOffset closedSegmentOccupationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, closedSegmentOccupationOffset.Value, 0);
	}

	public static void AddClosedSegments(FlatBufferBuilder builder, VectorOffset closedSegmentsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, closedSegmentsOffset.Value, 0);
	}

	public static VectorOffset CreateClosedSegmentsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClosedSegmentsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClosedSegmentsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClosedSegmentsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClosedSegmentsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSeasonRotation(FlatBufferBuilder builder, VectorOffset seasonRotationOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, seasonRotationOffset.Value, 0);
	}

	public static VectorOffset CreateSeasonRotationVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSeasonRotationVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSeasonRotationVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSeasonRotationVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSeasonRotationVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IOccupationData> EndIOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOccupationData>(builder.EndTable());
	}

	public IOccupationDataT UnPack()
	{
		IOccupationDataT occupationDataT = new IOccupationDataT();
		UnPackTo(occupationDataT);
		return occupationDataT;
	}

	public void UnPackTo(IOccupationDataT _o)
	{
		_o.Npc = new List<string>();
		for (int i = 0; i < NpcLength; i++)
		{
			_o.Npc.Add(Npc(i));
		}
		_o.NpcConfig = new List<IOccupationExportConfigT>();
		for (int j = 0; j < NpcConfigLength; j++)
		{
			_o.NpcConfig.Add(NpcConfig(j).HasValue ? NpcConfig(j).Value.UnPack() : null);
		}
		_o.Area = new List<string>();
		for (int k = 0; k < AreaLength; k++)
		{
			_o.Area.Add(Area(k));
		}
		_o.AreaConfig = new List<IAreaExportDataT>();
		for (int l = 0; l < AreaConfigLength; l++)
		{
			_o.AreaConfig.Add(AreaConfig(l).HasValue ? AreaConfig(l).Value.UnPack() : null);
		}
		_o.SilentArea = new List<ISilentAreaExportDataT>();
		for (int m = 0; m < SilentAreaLength; m++)
		{
			_o.SilentArea.Add(SilentArea(m).HasValue ? SilentArea(m).Value.UnPack() : null);
		}
		_o.ScreenResource = ScreenResource;
		_o.TimeOccupation = TimeOccupation;
		_o.ClosedSegmentOccupation = ClosedSegmentOccupation;
		_o.ClosedSegments = new List<string>();
		for (int n = 0; n < ClosedSegmentsLength; n++)
		{
			_o.ClosedSegments.Add(ClosedSegments(n));
		}
		_o.SeasonRotation = new List<string>();
		for (int num = 0; num < SeasonRotationLength; num++)
		{
			_o.SeasonRotation.Add(SeasonRotation(num));
		}
	}

	public static Offset<IOccupationData> Pack(FlatBufferBuilder builder, IOccupationDataT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset npcOffset = default;
		if (_o.Npc != null)
		{
			StringOffset[] array = new StringOffset[_o.Npc.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Npc[i]);
			}
			npcOffset = CreateNpcVector(builder, array);
		}
		VectorOffset npcConfigOffset = default;
		if (_o.NpcConfig != null)
		{
			Offset<IOccupationExportConfig>[] array2 = new Offset<IOccupationExportConfig>[_o.NpcConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IOccupationExportConfig.Pack(builder, _o.NpcConfig[j]);
			}
			npcConfigOffset = CreateNpcConfigVector(builder, array2);
		}
		VectorOffset areaOffset = default;
		if (_o.Area != null)
		{
			StringOffset[] array3 = new StringOffset[_o.Area.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.Area[k]);
			}
			areaOffset = CreateAreaVector(builder, array3);
		}
		VectorOffset areaConfigOffset = default;
		if (_o.AreaConfig != null)
		{
			Offset<IAreaExportData>[] array4 = new Offset<IAreaExportData>[_o.AreaConfig.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IAreaExportData.Pack(builder, _o.AreaConfig[l]);
			}
			areaConfigOffset = CreateAreaConfigVector(builder, array4);
		}
		VectorOffset silentAreaOffset = default;
		if (_o.SilentArea != null)
		{
			Offset<ISilentAreaExportData>[] array5 = new Offset<ISilentAreaExportData>[_o.SilentArea.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = ISilentAreaExportData.Pack(builder, _o.SilentArea[m]);
			}
			silentAreaOffset = CreateSilentAreaVector(builder, array5);
		}
		StringOffset screenResourceOffset = ((_o.ScreenResource == null) ? default(StringOffset) : builder.CreateString(_o.ScreenResource));
		StringOffset timeOccupationOffset = ((_o.TimeOccupation == null) ? default(StringOffset) : builder.CreateString(_o.TimeOccupation));
		StringOffset closedSegmentOccupationOffset = ((_o.ClosedSegmentOccupation == null) ? default(StringOffset) : builder.CreateString(_o.ClosedSegmentOccupation));
		VectorOffset closedSegmentsOffset = default;
		if (_o.ClosedSegments != null)
		{
			StringOffset[] array6 = new StringOffset[_o.ClosedSegments.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = builder.CreateString(_o.ClosedSegments[n]);
			}
			closedSegmentsOffset = CreateClosedSegmentsVector(builder, array6);
		}
		VectorOffset seasonRotationOffset = default;
		if (_o.SeasonRotation != null)
		{
			StringOffset[] array7 = new StringOffset[_o.SeasonRotation.Count];
			for (int num = 0; num < array7.Length; num++)
			{
				array7[num] = builder.CreateString(_o.SeasonRotation[num]);
			}
			seasonRotationOffset = CreateSeasonRotationVector(builder, array7);
		}
		return CreateIOccupationData(builder, npcOffset, npcConfigOffset, areaOffset, areaConfigOffset, silentAreaOffset, screenResourceOffset, timeOccupationOffset, closedSegmentOccupationOffset, closedSegmentsOffset, seasonRotationOffset);
	}
}
