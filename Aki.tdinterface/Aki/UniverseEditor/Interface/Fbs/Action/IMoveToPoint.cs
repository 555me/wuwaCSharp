using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return (EMoveSceneItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Point
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TMoveToPointType MoveMotionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TMoveToPointType.NONE;
			}
			return (TMoveToPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveToPoint GetRootAsIMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIMoveToPoint(_bb, default);
	}

	public static IMoveToPoint GetRootAsIMoveToPoint(ByteBuffer _bb, IMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUniformMotion MoveMotionAsIUniformMotion()
	{
		return this.MoveMotion<IUniformMotion>().Value;
	}

	public IVariableMotion MoveMotionAsIVariableMotion()
	{
		return this.MoveMotion<IVariableMotion>().Value;
	}

	public static Offset<IMoveToPoint> CreateIMoveToPoint(FlatBufferBuilder builder, EMoveSceneItemType Type = EMoveSceneItemType.MoveToPoint, Offset<IVectorInfo> PointOffset = default(Offset<IVectorInfo>), float Time = 0f, TMoveToPointType MoveMotion_type = TMoveToPointType.NONE, int MoveMotionOffset = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMoveMotion(builder, MoveMotionOffset);
		AddTime(builder, Time);
		AddPoint(builder, PointOffset);
		AddMoveMotionType(builder, MoveMotion_type);
		AddType(builder, Type);
		return EndIMoveToPoint(builder);
	}

	public static void StartIMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveSceneItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPoint(FlatBufferBuilder builder, Offset<IVectorInfo> pointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointOffset.Value, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(2, time, 0.0);
	}

	public static void AddMoveMotionType(FlatBufferBuilder builder, TMoveToPointType moveMotionType)
	{
		builder.AddByte(3, (byte)moveMotionType, (byte)0);
	}

	public static void AddMoveMotion(FlatBufferBuilder builder, int moveMotionOffset)
	{
		builder.AddOffset(4, moveMotionOffset, 0);
	}

	public static Offset<IMoveToPoint> EndIMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveToPoint>(builder.EndTable());
	}

	public IMoveToPointT UnPack()
	{
		IMoveToPointT moveToPointT = new IMoveToPointT();
		UnPackTo(moveToPointT);
		return moveToPointT;
	}

	public void UnPackTo(IMoveToPointT _o)
	{
		_o.Type = Type;
		_o.Point = (Point.HasValue ? Point.Value.UnPack() : null);
		_o.Time = Time;
		_o.MoveMotion = new TMoveToPointTypeUnion();
		_o.MoveMotion.Type = MoveMotionType;
		switch (MoveMotionType)
		{
		case TMoveToPointType.IUniformMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IUniformMotion>().HasValue ? this.MoveMotion<IUniformMotion>().Value.UnPack() : null);
			break;
		case TMoveToPointType.IVariableMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IVariableMotion>().HasValue ? this.MoveMotion<IVariableMotion>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMoveToPoint> Pack(FlatBufferBuilder builder, IMoveToPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> pointOffset = ((_o.Point == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Point));
		TMoveToPointType moveMotion_type = ((_o.MoveMotion != null) ? _o.MoveMotion.Type : TMoveToPointType.NONE);
		int moveMotionOffset = ((_o.MoveMotion != null) ? TMoveToPointTypeUnion.Pack(builder, _o.MoveMotion) : 0);
		return CreateIMoveToPoint(builder, _o.Type, pointOffset, _o.Time, moveMotion_type, moveMotionOffset);
	}
}
