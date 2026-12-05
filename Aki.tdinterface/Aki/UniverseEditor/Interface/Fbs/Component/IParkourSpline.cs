using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IParkourSpline : IFlatbufferObject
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

	public bool IsRequireToEnd
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CheckPointsRequire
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

	public string CheckPointResource
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CheckPointsDestroyRes
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string StartResource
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

	public string EndResource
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

	public int PointsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IParkourSpline GetRootAsIParkourSpline(ByteBuffer _bb)
	{
		return GetRootAsIParkourSpline(_bb, default);
	}

	public static IParkourSpline GetRootAsIParkourSpline(ByteBuffer _bb, IParkourSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParkourSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCheckPointResourceBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCheckPointResourceArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetCheckPointsDestroyResBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCheckPointsDestroyResArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetStartResourceBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetStartResourceArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetEndResourceBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetEndResourceArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public IParkourSplinePoint? Points(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IParkourSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IParkourSpline> CreateIParkourSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, bool IsRequireToEnd = false, int CheckPointsRequire = 0, StringOffset CheckPointResourceOffset = default(StringOffset), StringOffset CheckPointsDestroyResOffset = default(StringOffset), StringOffset StartResourceOffset = default(StringOffset), StringOffset EndResourceOffset = default(StringOffset), VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddPoints(builder, PointsOffset);
		AddEndResource(builder, EndResourceOffset);
		AddStartResource(builder, StartResourceOffset);
		AddCheckPointsDestroyRes(builder, CheckPointsDestroyResOffset);
		AddCheckPointResource(builder, CheckPointResourceOffset);
		AddCheckPointsRequire(builder, CheckPointsRequire);
		AddIsRequireToEnd(builder, IsRequireToEnd);
		AddType(builder, Type);
		return EndIParkourSpline(builder);
	}

	public static void StartIParkourSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsRequireToEnd(FlatBufferBuilder builder, bool isRequireToEnd)
	{
		builder.AddBool(1, isRequireToEnd, false);
	}

	public static void AddCheckPointsRequire(FlatBufferBuilder builder, int checkPointsRequire)
	{
		builder.AddInt(2, checkPointsRequire, 0);
	}

	public static void AddCheckPointResource(FlatBufferBuilder builder, StringOffset checkPointResourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, checkPointResourceOffset.Value, 0);
	}

	public static void AddCheckPointsDestroyRes(FlatBufferBuilder builder, StringOffset checkPointsDestroyResOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, checkPointsDestroyResOffset.Value, 0);
	}

	public static void AddStartResource(FlatBufferBuilder builder, StringOffset startResourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, startResourceOffset.Value, 0);
	}

	public static void AddEndResource(FlatBufferBuilder builder, StringOffset endResourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, endResourceOffset.Value, 0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<IParkourSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<IParkourSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IParkourSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IParkourSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IParkourSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IParkourSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IParkourSpline> EndIParkourSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParkourSpline>(builder.EndTable());
	}

	public IParkourSplineT UnPack()
	{
		IParkourSplineT parkourSplineT = new IParkourSplineT();
		UnPackTo(parkourSplineT);
		return parkourSplineT;
	}

	public void UnPackTo(IParkourSplineT _o)
	{
		_o.Type = Type;
		_o.IsRequireToEnd = IsRequireToEnd;
		_o.CheckPointsRequire = CheckPointsRequire;
		_o.CheckPointResource = CheckPointResource;
		_o.CheckPointsDestroyRes = CheckPointsDestroyRes;
		_o.StartResource = StartResource;
		_o.EndResource = EndResource;
		_o.Points = new List<IParkourSplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
	}

	public static Offset<IParkourSpline> Pack(FlatBufferBuilder builder, IParkourSplineT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset checkPointResourceOffset = ((_o.CheckPointResource == null) ? default(StringOffset) : builder.CreateString(_o.CheckPointResource));
		StringOffset checkPointsDestroyResOffset = ((_o.CheckPointsDestroyRes == null) ? default(StringOffset) : builder.CreateString(_o.CheckPointsDestroyRes));
		StringOffset startResourceOffset = ((_o.StartResource == null) ? default(StringOffset) : builder.CreateString(_o.StartResource));
		StringOffset endResourceOffset = ((_o.EndResource == null) ? default(StringOffset) : builder.CreateString(_o.EndResource));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<IParkourSplinePoint>[] array = new Offset<IParkourSplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IParkourSplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateIParkourSpline(builder, _o.Type, _o.IsRequireToEnd, _o.CheckPointsRequire, checkPointResourceOffset, checkPointsDestroyResOffset, startResourceOffset, endResourceOffset, pointsOffset);
	}
}
