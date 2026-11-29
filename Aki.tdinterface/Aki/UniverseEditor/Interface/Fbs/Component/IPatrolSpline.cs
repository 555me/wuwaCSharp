using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolSpline : IFlatbufferObject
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

	public TPatrolCycleOption CycleOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPatrolCycleOption.NONE;
			}
			return (TPatrolCycleOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsNavigation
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

	public float TurnSpeed
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsFloating
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PositionRefreshConfigsLength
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

	public IPatrolRange? PatrolRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IPatrolRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IPatrolSpline GetRootAsIPatrolSpline(ByteBuffer _bb)
	{
		return GetRootAsIPatrolSpline(_bb, default);
	}

	public static IPatrolSpline GetRootAsIPatrolSpline(ByteBuffer _bb, IPatrolSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CycleOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPatrolCycleLooply CycleOptionAsIPatrolCycleLooply()
	{
		return this.CycleOption<IPatrolCycleLooply>().Value;
	}

	public IPatrolCycleOncely CycleOptionAsIPatrolCycleOncely()
	{
		return this.CycleOption<IPatrolCycleOncely>().Value;
	}

	public IPatrolPositionRefreshConfig? PositionRefreshConfigs(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IPatrolPositionRefreshConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPatrolSplinePoint? Points(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IPatrolSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPatrolSpline> CreateIPatrolSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, TPatrolCycleOption CycleOption_type = TPatrolCycleOption.NONE, int CycleOptionOffset = 0, bool IsNavigation = false, float TurnSpeed = 0f, bool IsFloating = false, VectorOffset PositionRefreshConfigsOffset = default(VectorOffset), VectorOffset PointsOffset = default(VectorOffset), Offset<IPatrolRange> PatrolRangeOffset = default(Offset<IPatrolRange>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddPatrolRange(builder, PatrolRangeOffset);
		AddPoints(builder, PointsOffset);
		AddPositionRefreshConfigs(builder, PositionRefreshConfigsOffset);
		AddTurnSpeed(builder, TurnSpeed);
		AddCycleOption(builder, CycleOptionOffset);
		AddNullMask(builder, NullMask);
		AddIsFloating(builder, IsFloating);
		AddIsNavigation(builder, IsNavigation);
		AddCycleOptionType(builder, CycleOption_type);
		AddType(builder, Type);
		return EndIPatrolSpline(builder);
	}

	public static void StartIPatrolSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCycleOptionType(FlatBufferBuilder builder, TPatrolCycleOption cycleOptionType)
	{
		builder.AddByte(1, (byte)cycleOptionType, (byte)0);
	}

	public static void AddCycleOption(FlatBufferBuilder builder, int cycleOptionOffset)
	{
		builder.AddOffset(2, cycleOptionOffset, 0);
	}

	public static void AddIsNavigation(FlatBufferBuilder builder, bool isNavigation)
	{
		builder.AddBool(3, isNavigation, false);
	}

	public static void AddTurnSpeed(FlatBufferBuilder builder, float turnSpeed)
	{
		builder.AddFloat(4, turnSpeed, 0.0);
	}

	public static void AddIsFloating(FlatBufferBuilder builder, bool isFloating)
	{
		builder.AddBool(5, isFloating, false);
	}

	public static void AddPositionRefreshConfigs(FlatBufferBuilder builder, VectorOffset positionRefreshConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, positionRefreshConfigsOffset.Value, 0);
	}

	public static VectorOffset CreatePositionRefreshConfigsVector(FlatBufferBuilder builder, Offset<IPatrolPositionRefreshConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionRefreshConfigsVectorBlock(FlatBufferBuilder builder, Offset<IPatrolPositionRefreshConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPatrolPositionRefreshConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionRefreshConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPatrolPositionRefreshConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPatrolPositionRefreshConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionRefreshConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPatrolPositionRefreshConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPositionRefreshConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<IPatrolSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<IPatrolSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPatrolSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPatrolSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPatrolSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPatrolSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPatrolRange(FlatBufferBuilder builder, Offset<IPatrolRange> patrolRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, patrolRangeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IPatrolSpline> EndIPatrolSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolSpline>(builder.EndTable());
	}

	public IPatrolSplineT UnPack()
	{
		IPatrolSplineT patrolSplineT = new IPatrolSplineT();
		UnPackTo(patrolSplineT);
		return patrolSplineT;
	}

	public void UnPackTo(IPatrolSplineT _o)
	{
		_o.Type = Type;
		_o.CycleOption = new TPatrolCycleOptionUnion();
		_o.CycleOption.Type = CycleOptionType;
		switch (CycleOptionType)
		{
		case TPatrolCycleOption.IPatrolCycleLooply:
			_o.CycleOption.Value = (this.CycleOption<IPatrolCycleLooply>().HasValue ? this.CycleOption<IPatrolCycleLooply>().Value.UnPack() : null);
			break;
		case TPatrolCycleOption.IPatrolCycleOncely:
			_o.CycleOption.Value = (this.CycleOption<IPatrolCycleOncely>().HasValue ? this.CycleOption<IPatrolCycleOncely>().Value.UnPack() : null);
			break;
		}
		_o.IsNavigation = IsNavigation;
		_o.TurnSpeed = TurnSpeed;
		_o.IsFloating = IsFloating;
		_o.PositionRefreshConfigs = new List<IPatrolPositionRefreshConfigT>();
		for (int i = 0; i < PositionRefreshConfigsLength; i++)
		{
			_o.PositionRefreshConfigs.Add(PositionRefreshConfigs(i).HasValue ? PositionRefreshConfigs(i).Value.UnPack() : null);
		}
		_o.Points = new List<IPatrolSplinePointT>();
		for (int j = 0; j < PointsLength; j++)
		{
			_o.Points.Add(Points(j).HasValue ? Points(j).Value.UnPack() : null);
		}
		_o.PatrolRange = (PatrolRange.HasValue ? PatrolRange.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPatrolSpline> Pack(FlatBufferBuilder builder, IPatrolSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPatrolCycleOption cycleOption_type = ((_o.CycleOption != null) ? _o.CycleOption.Type : TPatrolCycleOption.NONE);
		int cycleOptionOffset = ((_o.CycleOption != null) ? TPatrolCycleOptionUnion.Pack(builder, _o.CycleOption) : 0);
		VectorOffset positionRefreshConfigsOffset = default;
		if (_o.PositionRefreshConfigs != null)
		{
			Offset<IPatrolPositionRefreshConfig>[] array = new Offset<IPatrolPositionRefreshConfig>[_o.PositionRefreshConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPatrolPositionRefreshConfig.Pack(builder, _o.PositionRefreshConfigs[i]);
			}
			positionRefreshConfigsOffset = CreatePositionRefreshConfigsVector(builder, array);
		}
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<IPatrolSplinePoint>[] array2 = new Offset<IPatrolSplinePoint>[_o.Points.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IPatrolSplinePoint.Pack(builder, _o.Points[j]);
			}
			pointsOffset = CreatePointsVector(builder, array2);
		}
		Offset<IPatrolRange> patrolRangeOffset = ((_o.PatrolRange == null) ? default(Offset<IPatrolRange>) : IPatrolRange.Pack(builder, _o.PatrolRange));
		return CreateIPatrolSpline(builder, _o.Type, cycleOption_type, cycleOptionOffset, _o.IsNavigation, _o.TurnSpeed, _o.IsFloating, positionRefreshConfigsOffset, pointsOffset, patrolRangeOffset, _o.NullMask);
	}
}
