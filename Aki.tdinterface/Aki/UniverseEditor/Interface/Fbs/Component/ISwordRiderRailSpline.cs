using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISwordRiderRailSpline : IFlatbufferObject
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

	public ESwordRiderRailWall WallType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESwordRiderRailWall.Inner;
			}
			return (ESwordRiderRailWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string PathEffect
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

	public int PointsLength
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

	public static ISwordRiderRailSpline GetRootAsISwordRiderRailSpline(ByteBuffer _bb)
	{
		return GetRootAsISwordRiderRailSpline(_bb, default);
	}

	public static ISwordRiderRailSpline GetRootAsISwordRiderRailSpline(ByteBuffer _bb, ISwordRiderRailSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwordRiderRailSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathEffectBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPathEffectArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public ISwordRiderRailSplinePoint? Points(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ISwordRiderRailSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISwordRiderRailSpline> CreateISwordRiderRailSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, ESwordRiderRailWall WallType = ESwordRiderRailWall.Inner, StringOffset PathEffectOffset = default(StringOffset), VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPoints(builder, PointsOffset);
		AddPathEffect(builder, PathEffectOffset);
		AddWallType(builder, WallType);
		AddType(builder, Type);
		return EndISwordRiderRailSpline(builder);
	}

	public static void StartISwordRiderRailSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWallType(FlatBufferBuilder builder, ESwordRiderRailWall wallType)
	{
		builder.AddByte(1, (byte)wallType, (byte)0);
	}

	public static void AddPathEffect(FlatBufferBuilder builder, StringOffset pathEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pathEffectOffset.Value, 0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<ISwordRiderRailSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<ISwordRiderRailSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISwordRiderRailSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISwordRiderRailSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISwordRiderRailSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISwordRiderRailSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISwordRiderRailSpline> EndISwordRiderRailSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwordRiderRailSpline>(builder.EndTable());
	}

	public ISwordRiderRailSplineT UnPack()
	{
		ISwordRiderRailSplineT swordRiderRailSplineT = new ISwordRiderRailSplineT();
		UnPackTo(swordRiderRailSplineT);
		return swordRiderRailSplineT;
	}

	public void UnPackTo(ISwordRiderRailSplineT _o)
	{
		_o.Type = Type;
		_o.WallType = WallType;
		_o.PathEffect = PathEffect;
		_o.Points = new List<ISwordRiderRailSplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISwordRiderRailSpline> Pack(FlatBufferBuilder builder, ISwordRiderRailSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathEffectOffset = ((_o.PathEffect == null) ? default(StringOffset) : builder.CreateString(_o.PathEffect));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<ISwordRiderRailSplinePoint>[] array = new Offset<ISwordRiderRailSplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISwordRiderRailSplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateISwordRiderRailSpline(builder, _o.Type, _o.WallType, pathEffectOffset, pointsOffset);
	}
}
