using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcRideLiftLeaveOnArrivalMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcLiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			}
			return (EPasserbyNpcLiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LiftEntityId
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

	public IPasserbyNpcLiftStopExitTiming? ExitTiming
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcLiftStopExitTiming).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FloorSplinesLength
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

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(_bb, default);
	}

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(ByteBuffer _bb, IPasserbyNpcRideLiftLeaveOnArrivalMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcRideLiftLeaveOnArrivalMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPasserbyNpcFloorSpline? FloorSplines(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPasserbyNpcFloorSpline).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPasserbyNpcRideLiftLeaveOnArrivalMove> CreateIPasserbyNpcRideLiftLeaveOnArrivalMove(FlatBufferBuilder builder, EPasserbyNpcLiftMoveType Type = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival, int LiftEntityId = 0, Offset<IPasserbyNpcLiftStopExitTiming> ExitTimingOffset = default(Offset<IPasserbyNpcLiftStopExitTiming>), VectorOffset FloorSplinesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFloorSplines(builder, FloorSplinesOffset);
		AddExitTiming(builder, ExitTimingOffset);
		AddLiftEntityId(builder, LiftEntityId);
		AddType(builder, Type);
		return EndIPasserbyNpcRideLiftLeaveOnArrivalMove(builder);
	}

	public static void StartIPasserbyNpcRideLiftLeaveOnArrivalMove(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcLiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLiftEntityId(FlatBufferBuilder builder, int liftEntityId)
	{
		builder.AddInt(1, liftEntityId, 0);
	}

	public static void AddExitTiming(FlatBufferBuilder builder, Offset<IPasserbyNpcLiftStopExitTiming> exitTimingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exitTimingOffset.Value, 0);
	}

	public static void AddFloorSplines(FlatBufferBuilder builder, VectorOffset floorSplinesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, floorSplinesOffset.Value, 0);
	}

	public static VectorOffset CreateFloorSplinesVector(FlatBufferBuilder builder, Offset<IPasserbyNpcFloorSpline>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorSplinesVectorBlock(FlatBufferBuilder builder, Offset<IPasserbyNpcFloorSpline>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPasserbyNpcFloorSpline>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorSplinesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPasserbyNpcFloorSpline>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPasserbyNpcFloorSpline>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorSplinesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPasserbyNpcFloorSpline>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFloorSplinesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPasserbyNpcRideLiftLeaveOnArrivalMove> EndIPasserbyNpcRideLiftLeaveOnArrivalMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcRideLiftLeaveOnArrivalMove>(builder.EndTable());
	}

	public IPasserbyNpcRideLiftLeaveOnArrivalMoveT UnPack()
	{
		IPasserbyNpcRideLiftLeaveOnArrivalMoveT passerbyNpcRideLiftLeaveOnArrivalMoveT = new IPasserbyNpcRideLiftLeaveOnArrivalMoveT();
		UnPackTo(passerbyNpcRideLiftLeaveOnArrivalMoveT);
		return passerbyNpcRideLiftLeaveOnArrivalMoveT;
	}

	public void UnPackTo(IPasserbyNpcRideLiftLeaveOnArrivalMoveT _o)
	{
		_o.Type = Type;
		_o.LiftEntityId = LiftEntityId;
		_o.ExitTiming = (ExitTiming.HasValue ? ExitTiming.Value.UnPack() : null);
		_o.FloorSplines = new List<IPasserbyNpcFloorSplineT>();
		for (int i = 0; i < FloorSplinesLength; i++)
		{
			_o.FloorSplines.Add(FloorSplines(i).HasValue ? FloorSplines(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPasserbyNpcRideLiftLeaveOnArrivalMove> Pack(FlatBufferBuilder builder, IPasserbyNpcRideLiftLeaveOnArrivalMoveT _o)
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
		Offset<IPasserbyNpcLiftStopExitTiming> exitTimingOffset = ((_o.ExitTiming == null) ? default(Offset<IPasserbyNpcLiftStopExitTiming>) : IPasserbyNpcLiftStopExitTiming.Pack(builder, _o.ExitTiming));
		VectorOffset floorSplinesOffset = default;
		if (_o.FloorSplines != null)
		{
			Offset<IPasserbyNpcFloorSpline>[] array = new Offset<IPasserbyNpcFloorSpline>[_o.FloorSplines.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPasserbyNpcFloorSpline.Pack(builder, _o.FloorSplines[i]);
			}
			floorSplinesOffset = CreateFloorSplinesVector(builder, array);
		}
		return CreateIPasserbyNpcRideLiftLeaveOnArrivalMove(builder, _o.Type, _o.LiftEntityId, exitTimingOffset, floorSplinesOffset);
	}
}
