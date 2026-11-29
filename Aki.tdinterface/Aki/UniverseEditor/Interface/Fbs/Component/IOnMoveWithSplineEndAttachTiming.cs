using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnMoveWithSplineEndAttachTiming : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachTimingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachTimingType.Default;
			}
			return (EAttachTimingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOnMoveWithSplineEndAttachTiming GetRootAsIOnMoveWithSplineEndAttachTiming(ByteBuffer _bb)
	{
		return GetRootAsIOnMoveWithSplineEndAttachTiming(_bb, default);
	}

	public static IOnMoveWithSplineEndAttachTiming GetRootAsIOnMoveWithSplineEndAttachTiming(ByteBuffer _bb, IOnMoveWithSplineEndAttachTiming obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnMoveWithSplineEndAttachTiming __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnMoveWithSplineEndAttachTiming> CreateIOnMoveWithSplineEndAttachTiming(FlatBufferBuilder builder, EAttachTimingType Type = EAttachTimingType.Default, int SplineEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSplineEntityId(builder, SplineEntityId);
		AddType(builder, Type);
		return EndIOnMoveWithSplineEndAttachTiming(builder);
	}

	public static void StartIOnMoveWithSplineEndAttachTiming(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachTimingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static Offset<IOnMoveWithSplineEndAttachTiming> EndIOnMoveWithSplineEndAttachTiming(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnMoveWithSplineEndAttachTiming>(builder.EndTable());
	}

	public IOnMoveWithSplineEndAttachTimingT UnPack()
	{
		IOnMoveWithSplineEndAttachTimingT onMoveWithSplineEndAttachTimingT = new IOnMoveWithSplineEndAttachTimingT();
		UnPackTo(onMoveWithSplineEndAttachTimingT);
		return onMoveWithSplineEndAttachTimingT;
	}

	public void UnPackTo(IOnMoveWithSplineEndAttachTimingT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
	}

	public static Offset<IOnMoveWithSplineEndAttachTiming> Pack(FlatBufferBuilder builder, IOnMoveWithSplineEndAttachTimingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnMoveWithSplineEndAttachTiming(builder, _o.Type, _o.SplineEntityId);
	}
}
