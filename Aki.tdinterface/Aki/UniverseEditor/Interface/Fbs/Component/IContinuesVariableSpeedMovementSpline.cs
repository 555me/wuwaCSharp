using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IContinuesVariableSpeedMovementSpline : IFlatbufferObject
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

	public int TransitionSpeed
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

	public ITimePathConfig? EntireTimePathConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITimePathConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMoveCircleMode CircleMode
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMoveCircleMode.CloseLoop;
			}
			return (EMoveCircleMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IContinuesVariableSpeedMovementSpline GetRootAsIContinuesVariableSpeedMovementSpline(ByteBuffer _bb)
	{
		return GetRootAsIContinuesVariableSpeedMovementSpline(_bb, default);
	}

	public static IContinuesVariableSpeedMovementSpline GetRootAsIContinuesVariableSpeedMovementSpline(ByteBuffer _bb, IContinuesVariableSpeedMovementSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IContinuesVariableSpeedMovementSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IContinuesVariableSpeedSplinePoint? Points(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IContinuesVariableSpeedSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IContinuesVariableSpeedMovementSpline> CreateIContinuesVariableSpeedMovementSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, int TransitionSpeed = 0, Offset<ITimePathConfig> EntireTimePathConfigOffset = default(Offset<ITimePathConfig>), EMoveCircleMode CircleMode = EMoveCircleMode.CloseLoop, VectorOffset PointsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPoints(builder, PointsOffset);
		AddEntireTimePathConfig(builder, EntireTimePathConfigOffset);
		AddTransitionSpeed(builder, TransitionSpeed);
		AddNullMask(builder, NullMask);
		AddCircleMode(builder, CircleMode);
		AddType(builder, Type);
		return EndIContinuesVariableSpeedMovementSpline(builder);
	}

	public static void StartIContinuesVariableSpeedMovementSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTransitionSpeed(FlatBufferBuilder builder, int transitionSpeed)
	{
		builder.AddInt(1, transitionSpeed, 0);
	}

	public static void AddEntireTimePathConfig(FlatBufferBuilder builder, Offset<ITimePathConfig> entireTimePathConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entireTimePathConfigOffset.Value, 0);
	}

	public static void AddCircleMode(FlatBufferBuilder builder, EMoveCircleMode circleMode)
	{
		builder.AddByte(3, (byte)circleMode, (byte)0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<IContinuesVariableSpeedSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<IContinuesVariableSpeedSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IContinuesVariableSpeedSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IContinuesVariableSpeedSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IContinuesVariableSpeedSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IContinuesVariableSpeedSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IContinuesVariableSpeedMovementSpline> EndIContinuesVariableSpeedMovementSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IContinuesVariableSpeedMovementSpline>(builder.EndTable());
	}

	public IContinuesVariableSpeedMovementSplineT UnPack()
	{
		IContinuesVariableSpeedMovementSplineT continuesVariableSpeedMovementSplineT = new IContinuesVariableSpeedMovementSplineT();
		UnPackTo(continuesVariableSpeedMovementSplineT);
		return continuesVariableSpeedMovementSplineT;
	}

	public void UnPackTo(IContinuesVariableSpeedMovementSplineT _o)
	{
		_o.Type = Type;
		_o.TransitionSpeed = TransitionSpeed;
		_o.EntireTimePathConfig = (EntireTimePathConfig.HasValue ? EntireTimePathConfig.Value.UnPack() : null);
		_o.CircleMode = CircleMode;
		_o.Points = new List<IContinuesVariableSpeedSplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IContinuesVariableSpeedMovementSpline> Pack(FlatBufferBuilder builder, IContinuesVariableSpeedMovementSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITimePathConfig> entireTimePathConfigOffset = ((_o.EntireTimePathConfig == null) ? default(Offset<ITimePathConfig>) : ITimePathConfig.Pack(builder, _o.EntireTimePathConfig));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<IContinuesVariableSpeedSplinePoint>[] array = new Offset<IContinuesVariableSpeedSplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IContinuesVariableSpeedSplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateIContinuesVariableSpeedMovementSpline(builder, _o.Type, _o.TransitionSpeed, entireTimePathConfigOffset, _o.CircleMode, pointsOffset, _o.NullMask);
	}
}
