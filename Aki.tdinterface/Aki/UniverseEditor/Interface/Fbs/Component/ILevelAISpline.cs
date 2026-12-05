using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAISpline : IFlatbufferObject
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

	public int EntityId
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

	public ILevelAiCycleLooply? CycleOption
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelAiCycleLooply).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool UsePathFinding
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

	public bool IsPassEveryKeyPoint
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ILevelAISpline GetRootAsILevelAISpline(ByteBuffer _bb)
	{
		return GetRootAsILevelAISpline(_bb, default);
	}

	public static ILevelAISpline GetRootAsILevelAISpline(ByteBuffer _bb, ILevelAISpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAISpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelAISplinePoint? Points(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelAISplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelAISpline> CreateILevelAISpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, int EntityId = 0, Offset<ILevelAiCycleLooply> CycleOptionOffset = default(Offset<ILevelAiCycleLooply>), bool UsePathFinding = false, bool IsPassEveryKeyPoint = false, VectorOffset PointsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPoints(builder, PointsOffset);
		AddCycleOption(builder, CycleOptionOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddIsPassEveryKeyPoint(builder, IsPassEveryKeyPoint);
		AddUsePathFinding(builder, UsePathFinding);
		AddType(builder, Type);
		return EndILevelAISpline(builder);
	}

	public static void StartILevelAISpline(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddCycleOption(FlatBufferBuilder builder, Offset<ILevelAiCycleLooply> cycleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cycleOptionOffset.Value, 0);
	}

	public static void AddUsePathFinding(FlatBufferBuilder builder, bool usePathFinding)
	{
		builder.AddBool(3, usePathFinding, false);
	}

	public static void AddIsPassEveryKeyPoint(FlatBufferBuilder builder, bool isPassEveryKeyPoint)
	{
		builder.AddBool(4, isPassEveryKeyPoint, false);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<ILevelAISplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<ILevelAISplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelAISplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelAISplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelAISplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelAISplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ILevelAISpline> EndILevelAISpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAISpline>(builder.EndTable());
	}

	public ILevelAISplineT UnPack()
	{
		ILevelAISplineT levelAISplineT = new ILevelAISplineT();
		UnPackTo(levelAISplineT);
		return levelAISplineT;
	}

	public void UnPackTo(ILevelAISplineT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.CycleOption = (CycleOption.HasValue ? CycleOption.Value.UnPack() : null);
		_o.UsePathFinding = UsePathFinding;
		_o.IsPassEveryKeyPoint = IsPassEveryKeyPoint;
		_o.Points = new List<ILevelAISplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelAISpline> Pack(FlatBufferBuilder builder, ILevelAISplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILevelAiCycleLooply> cycleOptionOffset = ((_o.CycleOption == null) ? default(Offset<ILevelAiCycleLooply>) : ILevelAiCycleLooply.Pack(builder, _o.CycleOption));
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<ILevelAISplinePoint>[] array = new Offset<ILevelAISplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelAISplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateILevelAISpline(builder, _o.Type, _o.EntityId, cycleOptionOffset, _o.UsePathFinding, _o.IsPassEveryKeyPoint, pointsOffset, _o.NullMask);
	}
}
