using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPetalGrabRoleMotionInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoleMotionInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoleMotionInteractType.PetalGrab;
			}
			return (ERoleMotionInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPetalGrabHandType HandOption
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPetalGrabHandType.LeftHand;
			}
			return (EPetalGrabHandType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPosAndRot? GrabPointOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GrabEventsLength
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

	public int NextPointEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FlightSplineId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TSplineMovePattern FlightSplineMovePatternType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TSplineMovePattern.NONE;
			}
			return (TSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IPetalGrabRoleMotionInteract GetRootAsIPetalGrabRoleMotionInteract(ByteBuffer _bb)
	{
		return GetRootAsIPetalGrabRoleMotionInteract(_bb, default);
	}

	public static IPetalGrabRoleMotionInteract GetRootAsIPetalGrabRoleMotionInteract(ByteBuffer _bb, IPetalGrabRoleMotionInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPetalGrabRoleMotionInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPetalGrabEvent? GrabEvents(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPetalGrabEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? FlightSplineMovePattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirPassageMove FlightSplineMovePatternAsIAirPassageMove()
	{
		return this.FlightSplineMovePattern<IAirPassageMove>().Value;
	}

	public IMechaAirPassageMove FlightSplineMovePatternAsIMechaAirPassageMove()
	{
		return this.FlightSplineMovePattern<IMechaAirPassageMove>().Value;
	}

	public IMotorcycleTrack FlightSplineMovePatternAsIMotorcycleTrack()
	{
		return this.FlightSplineMovePattern<IMotorcycleTrack>().Value;
	}

	public IPathLineMove FlightSplineMovePatternAsIPathLineMove()
	{
		return this.FlightSplineMovePattern<IPathLineMove>().Value;
	}

	public IPetalGrabMove FlightSplineMovePatternAsIPetalGrabMove()
	{
		return this.FlightSplineMovePattern<IPetalGrabMove>().Value;
	}

	public IRacingTrackMove FlightSplineMovePatternAsIRacingTrackMove()
	{
		return this.FlightSplineMovePattern<IRacingTrackMove>().Value;
	}

	public ISlideTrackMove FlightSplineMovePatternAsISlideTrackMove()
	{
		return this.FlightSplineMovePattern<ISlideTrackMove>().Value;
	}

	public static Offset<IPetalGrabRoleMotionInteract> CreateIPetalGrabRoleMotionInteract(FlatBufferBuilder builder, ERoleMotionInteractType Type = ERoleMotionInteractType.PetalGrab, EPetalGrabHandType HandOption = EPetalGrabHandType.LeftHand, Offset<IPosAndRot> GrabPointOffsetOffset = default(Offset<IPosAndRot>), VectorOffset GrabEventsOffset = default(VectorOffset), int NextPointEntityId = 0, int FlightSplineId = 0, TSplineMovePattern FlightSplineMovePattern_type = TSplineMovePattern.NONE, int FlightSplineMovePatternOffset = 0, byte NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddFlightSplineMovePattern(builder, FlightSplineMovePatternOffset);
		AddFlightSplineId(builder, FlightSplineId);
		AddNextPointEntityId(builder, NextPointEntityId);
		AddGrabEvents(builder, GrabEventsOffset);
		AddGrabPointOffset(builder, GrabPointOffsetOffset);
		AddNullMask(builder, NullMask);
		AddFlightSplineMovePatternType(builder, FlightSplineMovePattern_type);
		AddHandOption(builder, HandOption);
		AddType(builder, Type);
		return EndIPetalGrabRoleMotionInteract(builder);
	}

	public static void StartIPetalGrabRoleMotionInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleMotionInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHandOption(FlatBufferBuilder builder, EPetalGrabHandType handOption)
	{
		builder.AddByte(1, (byte)handOption, (byte)0);
	}

	public static void AddGrabPointOffset(FlatBufferBuilder builder, Offset<IPosAndRot> grabPointOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, grabPointOffsetOffset.Value, 0);
	}

	public static void AddGrabEvents(FlatBufferBuilder builder, VectorOffset grabEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, grabEventsOffset.Value, 0);
	}

	public static VectorOffset CreateGrabEventsVector(FlatBufferBuilder builder, Offset<IPetalGrabEvent>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGrabEventsVectorBlock(FlatBufferBuilder builder, Offset<IPetalGrabEvent>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPetalGrabEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGrabEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPetalGrabEvent>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPetalGrabEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGrabEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPetalGrabEvent>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGrabEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNextPointEntityId(FlatBufferBuilder builder, int nextPointEntityId)
	{
		builder.AddInt(4, nextPointEntityId, 0);
	}

	public static void AddFlightSplineId(FlatBufferBuilder builder, int flightSplineId)
	{
		builder.AddInt(5, flightSplineId, 0);
	}

	public static void AddFlightSplineMovePatternType(FlatBufferBuilder builder, TSplineMovePattern flightSplineMovePatternType)
	{
		builder.AddByte(6, (byte)flightSplineMovePatternType, (byte)0);
	}

	public static void AddFlightSplineMovePattern(FlatBufferBuilder builder, int flightSplineMovePatternOffset)
	{
		builder.AddOffset(7, flightSplineMovePatternOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IPetalGrabRoleMotionInteract> EndIPetalGrabRoleMotionInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPetalGrabRoleMotionInteract>(builder.EndTable());
	}

	public IPetalGrabRoleMotionInteractT UnPack()
	{
		IPetalGrabRoleMotionInteractT petalGrabRoleMotionInteractT = new IPetalGrabRoleMotionInteractT();
		UnPackTo(petalGrabRoleMotionInteractT);
		return petalGrabRoleMotionInteractT;
	}

	public void UnPackTo(IPetalGrabRoleMotionInteractT _o)
	{
		_o.Type = Type;
		_o.HandOption = HandOption;
		_o.GrabPointOffset = (GrabPointOffset.HasValue ? GrabPointOffset.Value.UnPack() : null);
		_o.GrabEvents = new List<IPetalGrabEventT>();
		for (int i = 0; i < GrabEventsLength; i++)
		{
			_o.GrabEvents.Add(GrabEvents(i).HasValue ? GrabEvents(i).Value.UnPack() : null);
		}
		_o.NextPointEntityId = NextPointEntityId;
		_o.FlightSplineId = FlightSplineId;
		_o.FlightSplineMovePattern = new TSplineMovePatternUnion();
		_o.FlightSplineMovePattern.Type = FlightSplineMovePatternType;
		switch (FlightSplineMovePatternType)
		{
		case TSplineMovePattern.IAirPassageMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IAirPassageMove>().HasValue ? this.FlightSplineMovePattern<IAirPassageMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IMechaAirPassageMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IMechaAirPassageMove>().HasValue ? this.FlightSplineMovePattern<IMechaAirPassageMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IMotorcycleTrack:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IMotorcycleTrack>().HasValue ? this.FlightSplineMovePattern<IMotorcycleTrack>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IPathLineMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IPathLineMove>().HasValue ? this.FlightSplineMovePattern<IPathLineMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IPetalGrabMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IPetalGrabMove>().HasValue ? this.FlightSplineMovePattern<IPetalGrabMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IRacingTrackMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<IRacingTrackMove>().HasValue ? this.FlightSplineMovePattern<IRacingTrackMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.ISlideTrackMove:
			_o.FlightSplineMovePattern.Value = (this.FlightSplineMovePattern<ISlideTrackMove>().HasValue ? this.FlightSplineMovePattern<ISlideTrackMove>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPetalGrabRoleMotionInteract> Pack(FlatBufferBuilder builder, IPetalGrabRoleMotionInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosAndRot> grabPointOffsetOffset = ((_o.GrabPointOffset == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.GrabPointOffset));
		VectorOffset grabEventsOffset = default;
		if (_o.GrabEvents != null)
		{
			Offset<IPetalGrabEvent>[] array = new Offset<IPetalGrabEvent>[_o.GrabEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPetalGrabEvent.Pack(builder, _o.GrabEvents[i]);
			}
			grabEventsOffset = CreateGrabEventsVector(builder, array);
		}
		TSplineMovePattern flightSplineMovePattern_type = ((_o.FlightSplineMovePattern != null) ? _o.FlightSplineMovePattern.Type : TSplineMovePattern.NONE);
		int flightSplineMovePatternOffset = ((_o.FlightSplineMovePattern != null) ? TSplineMovePatternUnion.Pack(builder, _o.FlightSplineMovePattern) : 0);
		return CreateIPetalGrabRoleMotionInteract(builder, _o.Type, _o.HandOption, grabPointOffsetOffset, grabEventsOffset, _o.NextPointEntityId, _o.FlightSplineId, flightSplineMovePattern_type, flightSplineMovePatternOffset, _o.NullMask);
	}
}
