using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirPassageSpline : IFlatbufferObject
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

	public string MiddleLineEffect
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

	public string TailCircleEffect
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

	public string MiddleCircleEffect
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

	public string MiddleCircleOverlyingEffect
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

	public float MiddleCircleSpace
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MiddleCircleRadius
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MovableRadius
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Resistance
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SpeedLimit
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

	public float SprintSpeedLimit
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int PointsLength
	{
		get
		{
			int num = __p.__offset(26);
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

	public static IAirPassageSpline GetRootAsIAirPassageSpline(ByteBuffer _bb)
	{
		return GetRootAsIAirPassageSpline(_bb, default);
	}

	public static IAirPassageSpline GetRootAsIAirPassageSpline(ByteBuffer _bb, IAirPassageSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirPassageSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMiddleLineEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMiddleLineEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTailCircleEffectBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTailCircleEffectArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetMiddleCircleEffectBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMiddleCircleEffectArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetMiddleCircleOverlyingEffectBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMiddleCircleOverlyingEffectArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public ICommonSplinePoint? Points(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAirPassageSpline> CreateIAirPassageSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, StringOffset MiddleLineEffectOffset = default(StringOffset), StringOffset TailCircleEffectOffset = default(StringOffset), StringOffset MiddleCircleEffectOffset = default(StringOffset), StringOffset MiddleCircleOverlyingEffectOffset = default(StringOffset), float MiddleCircleSpace = 0f, float MiddleCircleRadius = 0f, float MovableRadius = 0f, float Resistance = 0f, float SpeedLimit = 0f, float SprintSpeedLimit = 0f, VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddPoints(builder, PointsOffset);
		AddSprintSpeedLimit(builder, SprintSpeedLimit);
		AddSpeedLimit(builder, SpeedLimit);
		AddResistance(builder, Resistance);
		AddMovableRadius(builder, MovableRadius);
		AddMiddleCircleRadius(builder, MiddleCircleRadius);
		AddMiddleCircleSpace(builder, MiddleCircleSpace);
		AddMiddleCircleOverlyingEffect(builder, MiddleCircleOverlyingEffectOffset);
		AddMiddleCircleEffect(builder, MiddleCircleEffectOffset);
		AddTailCircleEffect(builder, TailCircleEffectOffset);
		AddMiddleLineEffect(builder, MiddleLineEffectOffset);
		AddType(builder, Type);
		return EndIAirPassageSpline(builder);
	}

	public static void StartIAirPassageSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMiddleLineEffect(FlatBufferBuilder builder, StringOffset middleLineEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, middleLineEffectOffset.Value, 0);
	}

	public static void AddTailCircleEffect(FlatBufferBuilder builder, StringOffset tailCircleEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tailCircleEffectOffset.Value, 0);
	}

	public static void AddMiddleCircleEffect(FlatBufferBuilder builder, StringOffset middleCircleEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, middleCircleEffectOffset.Value, 0);
	}

	public static void AddMiddleCircleOverlyingEffect(FlatBufferBuilder builder, StringOffset middleCircleOverlyingEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, middleCircleOverlyingEffectOffset.Value, 0);
	}

	public static void AddMiddleCircleSpace(FlatBufferBuilder builder, float middleCircleSpace)
	{
		builder.AddFloat(5, middleCircleSpace, 0.0);
	}

	public static void AddMiddleCircleRadius(FlatBufferBuilder builder, float middleCircleRadius)
	{
		builder.AddFloat(6, middleCircleRadius, 0.0);
	}

	public static void AddMovableRadius(FlatBufferBuilder builder, float movableRadius)
	{
		builder.AddFloat(7, movableRadius, 0.0);
	}

	public static void AddResistance(FlatBufferBuilder builder, float resistance)
	{
		builder.AddFloat(8, resistance, 0.0);
	}

	public static void AddSpeedLimit(FlatBufferBuilder builder, float speedLimit)
	{
		builder.AddFloat(9, speedLimit, 0.0);
	}

	public static void AddSprintSpeedLimit(FlatBufferBuilder builder, float sprintSpeedLimit)
	{
		builder.AddFloat(10, sprintSpeedLimit, 0.0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<ICommonSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<ICommonSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAirPassageSpline> EndIAirPassageSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirPassageSpline>(builder.EndTable());
	}

	public IAirPassageSplineT UnPack()
	{
		IAirPassageSplineT airPassageSplineT = new IAirPassageSplineT();
		UnPackTo(airPassageSplineT);
		return airPassageSplineT;
	}

	public void UnPackTo(IAirPassageSplineT _o)
	{
		_o.Type = Type;
		_o.MiddleLineEffect = MiddleLineEffect;
		_o.TailCircleEffect = TailCircleEffect;
		_o.MiddleCircleEffect = MiddleCircleEffect;
		_o.MiddleCircleOverlyingEffect = MiddleCircleOverlyingEffect;
		_o.MiddleCircleSpace = MiddleCircleSpace;
		_o.MiddleCircleRadius = MiddleCircleRadius;
		_o.MovableRadius = MovableRadius;
		_o.Resistance = Resistance;
		_o.SpeedLimit = SpeedLimit;
		_o.SprintSpeedLimit = SprintSpeedLimit;
		_o.Points = new List<ICommonSplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
	}

	public static Offset<IAirPassageSpline> Pack(FlatBufferBuilder builder, IAirPassageSplineT _o)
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
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset middleLineEffectOffset = ((_o.MiddleLineEffect == null) ? default(StringOffset) : builder.CreateString(_o.MiddleLineEffect));
		StringOffset tailCircleEffectOffset = ((_o.TailCircleEffect == null) ? default(StringOffset) : builder.CreateString(_o.TailCircleEffect));
		StringOffset middleCircleEffectOffset = ((_o.MiddleCircleEffect == null) ? default(StringOffset) : builder.CreateString(_o.MiddleCircleEffect));
		StringOffset middleCircleOverlyingEffectOffset = ((_o.MiddleCircleOverlyingEffect == null) ? default(StringOffset) : builder.CreateString(_o.MiddleCircleOverlyingEffect));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<ICommonSplinePoint>[] array = new Offset<ICommonSplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICommonSplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateIAirPassageSpline(builder, _o.Type, middleLineEffectOffset, tailCircleEffectOffset, middleCircleEffectOffset, middleCircleOverlyingEffectOffset, _o.MiddleCircleSpace, _o.MiddleCircleRadius, _o.MovableRadius, _o.Resistance, _o.SpeedLimit, _o.SprintSpeedLimit, pointsOffset);
	}
}
