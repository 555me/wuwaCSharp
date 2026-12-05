using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopNewMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNewSplineStopTarget StopTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNewSplineStopTarget.NONE;
			}
			return (TNewSplineStopTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TStopNewMoveWithSplineType StopTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TStopNewMoveWithSplineType.NONE;
			}
			return (TStopNewMoveWithSplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStopNewMoveWithSpline GetRootAsIStopNewMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsIStopNewMoveWithSpline(_bb, default);
	}

	public static IStopNewMoveWithSpline GetRootAsIStopNewMoveWithSpline(ByteBuffer _bb, IStopNewMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopNewMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StopTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcNewSplineStopTarget StopTargetAsINpcNewSplineStopTarget()
	{
		return this.StopTarget<INpcNewSplineStopTarget>().Value;
	}

	public IPlayerNewSplineStopTarget StopTargetAsIPlayerNewSplineStopTarget()
	{
		return this.StopTarget<IPlayerNewSplineStopTarget>().Value;
	}

	public ISceneNewItemSplineStopTarget StopTargetAsISceneNewItemSplineStopTarget()
	{
		return this.StopTarget<ISceneNewItemSplineStopTarget>().Value;
	}

	public IVehicleNewSplineStopTarget StopTargetAsIVehicleNewSplineStopTarget()
	{
		return this.StopTarget<IVehicleNewSplineStopTarget>().Value;
	}

	public TTable? StopType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IStopNewMoveWithSplineAtCurrentPos StopTypeAsIStopNewMoveWithSplineAtCurrentPos()
	{
		return this.StopType<IStopNewMoveWithSplineAtCurrentPos>().Value;
	}

	public IStopNewMoveWithSplineAtEndPoint StopTypeAsIStopNewMoveWithSplineAtEndPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtEndPoint>().Value;
	}

	public IStopNewMoveWithSplineAtStartPoint StopTypeAsIStopNewMoveWithSplineAtStartPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtStartPoint>().Value;
	}

	public IStopNewMoveWithSplineAtTargetPoint StopTypeAsIStopNewMoveWithSplineAtTargetPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtTargetPoint>().Value;
	}

	public static Offset<IStopNewMoveWithSpline> CreateIStopNewMoveWithSpline(FlatBufferBuilder builder, TNewSplineStopTarget StopTarget_type = TNewSplineStopTarget.NONE, int StopTargetOffset = 0, TStopNewMoveWithSplineType StopType_type = TStopNewMoveWithSplineType.NONE, int StopTypeOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStopType(builder, StopTypeOffset);
		AddStopTarget(builder, StopTargetOffset);
		AddStopTypeType(builder, StopType_type);
		AddStopTargetType(builder, StopTarget_type);
		return EndIStopNewMoveWithSpline(builder);
	}

	public static void StartIStopNewMoveWithSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddStopTargetType(FlatBufferBuilder builder, TNewSplineStopTarget stopTargetType)
	{
		builder.AddByte(0, (byte)stopTargetType, (byte)0);
	}

	public static void AddStopTarget(FlatBufferBuilder builder, int stopTargetOffset)
	{
		builder.AddOffset(1, stopTargetOffset, 0);
	}

	public static void AddStopTypeType(FlatBufferBuilder builder, TStopNewMoveWithSplineType stopTypeType)
	{
		builder.AddByte(2, (byte)stopTypeType, (byte)0);
	}

	public static void AddStopType(FlatBufferBuilder builder, int stopTypeOffset)
	{
		builder.AddOffset(3, stopTypeOffset, 0);
	}

	public static Offset<IStopNewMoveWithSpline> EndIStopNewMoveWithSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopNewMoveWithSpline>(builder.EndTable());
	}

	public IStopNewMoveWithSplineT UnPack()
	{
		IStopNewMoveWithSplineT stopNewMoveWithSplineT = new IStopNewMoveWithSplineT();
		UnPackTo(stopNewMoveWithSplineT);
		return stopNewMoveWithSplineT;
	}

	public void UnPackTo(IStopNewMoveWithSplineT _o)
	{
		_o.StopTarget = new TNewSplineStopTargetUnion();
		_o.StopTarget.Type = StopTargetType;
		switch (StopTargetType)
		{
		case TNewSplineStopTarget.INpcNewSplineStopTarget:
			_o.StopTarget.Value = (this.StopTarget<INpcNewSplineStopTarget>().HasValue ? this.StopTarget<INpcNewSplineStopTarget>().Value.UnPack() : null);
			break;
		case TNewSplineStopTarget.IPlayerNewSplineStopTarget:
			_o.StopTarget.Value = (this.StopTarget<IPlayerNewSplineStopTarget>().HasValue ? this.StopTarget<IPlayerNewSplineStopTarget>().Value.UnPack() : null);
			break;
		case TNewSplineStopTarget.ISceneNewItemSplineStopTarget:
			_o.StopTarget.Value = (this.StopTarget<ISceneNewItemSplineStopTarget>().HasValue ? this.StopTarget<ISceneNewItemSplineStopTarget>().Value.UnPack() : null);
			break;
		case TNewSplineStopTarget.IVehicleNewSplineStopTarget:
			_o.StopTarget.Value = (this.StopTarget<IVehicleNewSplineStopTarget>().HasValue ? this.StopTarget<IVehicleNewSplineStopTarget>().Value.UnPack() : null);
			break;
		}
		_o.StopType = new TStopNewMoveWithSplineTypeUnion();
		_o.StopType.Type = StopTypeType;
		switch (StopTypeType)
		{
		case TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtCurrentPos:
			_o.StopType.Value = (this.StopType<IStopNewMoveWithSplineAtCurrentPos>().HasValue ? this.StopType<IStopNewMoveWithSplineAtCurrentPos>().Value.UnPack() : null);
			break;
		case TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtEndPoint:
			_o.StopType.Value = (this.StopType<IStopNewMoveWithSplineAtEndPoint>().HasValue ? this.StopType<IStopNewMoveWithSplineAtEndPoint>().Value.UnPack() : null);
			break;
		case TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtStartPoint:
			_o.StopType.Value = (this.StopType<IStopNewMoveWithSplineAtStartPoint>().HasValue ? this.StopType<IStopNewMoveWithSplineAtStartPoint>().Value.UnPack() : null);
			break;
		case TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtTargetPoint:
			_o.StopType.Value = (this.StopType<IStopNewMoveWithSplineAtTargetPoint>().HasValue ? this.StopType<IStopNewMoveWithSplineAtTargetPoint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IStopNewMoveWithSpline> Pack(FlatBufferBuilder builder, IStopNewMoveWithSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TNewSplineStopTarget stopTarget_type = ((_o.StopTarget != null) ? _o.StopTarget.Type : TNewSplineStopTarget.NONE);
		int stopTargetOffset = ((_o.StopTarget != null) ? TNewSplineStopTargetUnion.Pack(builder, _o.StopTarget) : 0);
		TStopNewMoveWithSplineType stopType_type = ((_o.StopType != null) ? _o.StopType.Type : TStopNewMoveWithSplineType.NONE);
		int stopTypeOffset = ((_o.StopType != null) ? TStopNewMoveWithSplineTypeUnion.Pack(builder, _o.StopType) : 0);
		return CreateIStopNewMoveWithSpline(builder, stopTarget_type, stopTargetOffset, stopType_type, stopTypeOffset);
	}
}
