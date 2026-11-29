using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaySpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineType.Common;
			}
			return (ESplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RoadZoneId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PcgRoadPathName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool NoEntry
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPavedWayConfig? PavedWayConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPavedWayConfig).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int PointsLength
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

	public int LastLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NextLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Opposite
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Width
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static IWaySpline GetRootAsIWaySpline(ByteBuffer _bb)
	{
		return GetRootAsIWaySpline(_bb, default);
	}

	public static IWaySpline GetRootAsIWaySpline(ByteBuffer _bb, IWaySpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaySpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPcgRoadPathNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPcgRoadPathNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public IWaySplinePoint? Points(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IWaySplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Last(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLastBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetLastArray()
	{
		return __p.__vector_as_array<int>(16);
	}

	public int Next(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNextBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetNextArray()
	{
		return __p.__vector_as_array<int>(18);
	}

	public static Offset<IWaySpline> CreateIWaySpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, int RoadZoneId = 0, StringOffset PcgRoadPathNameOffset = default(StringOffset), bool NoEntry = false, IPavedWayConfigT PavedWayConfig = null, VectorOffset PointsOffset = default(VectorOffset), VectorOffset LastOffset = default(VectorOffset), VectorOffset NextOffset = default(VectorOffset), int Opposite = 0, float Width = 0f, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddWidth(builder, Width);
		AddOpposite(builder, Opposite);
		AddNext(builder, NextOffset);
		AddLast(builder, LastOffset);
		AddPoints(builder, PointsOffset);
		AddPavedWayConfig(builder, IPavedWayConfig.Pack(builder, PavedWayConfig));
		AddPcgRoadPathName(builder, PcgRoadPathNameOffset);
		AddRoadZoneId(builder, RoadZoneId);
		AddNullMask(builder, NullMask);
		AddNoEntry(builder, NoEntry);
		AddType(builder, Type);
		return EndIWaySpline(builder);
	}

	public static void StartIWaySpline(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoadZoneId(FlatBufferBuilder builder, int roadZoneId)
	{
		builder.AddInt(1, roadZoneId, 0);
	}

	public static void AddPcgRoadPathName(FlatBufferBuilder builder, StringOffset pcgRoadPathNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pcgRoadPathNameOffset.Value, 0);
	}

	public static void AddNoEntry(FlatBufferBuilder builder, bool noEntry)
	{
		builder.AddBool(3, noEntry, false);
	}

	public static void AddPavedWayConfig(FlatBufferBuilder builder, Offset<IPavedWayConfig> pavedWayConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(4, pavedWayConfigOffset.Value, 0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<IWaySplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<IWaySplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWaySplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWaySplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWaySplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWaySplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLast(FlatBufferBuilder builder, VectorOffset lastOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, lastOffset.Value, 0);
	}

	public static VectorOffset CreateLastVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLastVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLastVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLastVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLastVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNext(FlatBufferBuilder builder, VectorOffset nextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, nextOffset.Value, 0);
	}

	public static VectorOffset CreateNextVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNextVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNextVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNextVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNextVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOpposite(FlatBufferBuilder builder, int opposite)
	{
		builder.AddInt(8, opposite, 0);
	}

	public static void AddWidth(FlatBufferBuilder builder, float width)
	{
		builder.AddFloat(9, width, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IWaySpline> EndIWaySpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaySpline>(builder.EndTable());
	}

	public IWaySplineT UnPack()
	{
		IWaySplineT waySplineT = new IWaySplineT();
		UnPackTo(waySplineT);
		return waySplineT;
	}

	public void UnPackTo(IWaySplineT _o)
	{
		_o.Type = Type;
		_o.RoadZoneId = RoadZoneId;
		_o.PcgRoadPathName = PcgRoadPathName;
		_o.NoEntry = NoEntry;
		_o.PavedWayConfig = (PavedWayConfig.HasValue ? PavedWayConfig.Value.UnPack() : null);
		_o.Points = new List<IWaySplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
		_o.Last = new List<int>();
		for (int j = 0; j < LastLength; j++)
		{
			_o.Last.Add(Last(j));
		}
		_o.Next = new List<int>();
		for (int k = 0; k < NextLength; k++)
		{
			_o.Next.Add(Next(k));
		}
		_o.Opposite = Opposite;
		_o.Width = Width;
		_o.NullMask = NullMask;
	}

	public static Offset<IWaySpline> Pack(FlatBufferBuilder builder, IWaySplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pcgRoadPathNameOffset = ((_o.PcgRoadPathName == null) ? default(StringOffset) : builder.CreateString(_o.PcgRoadPathName));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<IWaySplinePoint>[] array = new Offset<IWaySplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IWaySplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		VectorOffset lastOffset = default;
		if (_o.Last != null)
		{
			int[] data = _o.Last.ToArray();
			lastOffset = CreateLastVector(builder, data);
		}
		VectorOffset nextOffset = default;
		if (_o.Next != null)
		{
			int[] data2 = _o.Next.ToArray();
			nextOffset = CreateNextVector(builder, data2);
		}
		return CreateIWaySpline(builder, _o.Type, _o.RoadZoneId, pcgRoadPathNameOffset, _o.NoEntry, _o.PavedWayConfig, pointsOffset, lastOffset, nextOffset, _o.Opposite, _o.Width, _o.NullMask);
	}
}
