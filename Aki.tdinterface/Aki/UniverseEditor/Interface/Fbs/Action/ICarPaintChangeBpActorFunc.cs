using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICarPaintChangeBpActorFunc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBpActorFuncType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBpActorFuncType.CarPaintChange;
			}
			return (EBpActorFuncType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorRef? BpActor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICarPaintChangeBpActorFunc GetRootAsICarPaintChangeBpActorFunc(ByteBuffer _bb)
	{
		return GetRootAsICarPaintChangeBpActorFunc(_bb, default);
	}

	public static ICarPaintChangeBpActorFunc GetRootAsICarPaintChangeBpActorFunc(ByteBuffer _bb, ICarPaintChangeBpActorFunc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICarPaintChangeBpActorFunc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICarPaintChangeBpActorFunc> CreateICarPaintChangeBpActorFunc(FlatBufferBuilder builder, EBpActorFuncType Type = EBpActorFuncType.CarPaintChange, Offset<IActorRef> BpActorOffset = default(Offset<IActorRef>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBpActor(builder, BpActorOffset);
		AddType(builder, Type);
		return EndICarPaintChangeBpActorFunc(builder);
	}

	public static void StartICarPaintChangeBpActorFunc(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBpActorFuncType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBpActor(FlatBufferBuilder builder, Offset<IActorRef> bpActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bpActorOffset.Value, 0);
	}

	public static Offset<ICarPaintChangeBpActorFunc> EndICarPaintChangeBpActorFunc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICarPaintChangeBpActorFunc>(builder.EndTable());
	}

	public ICarPaintChangeBpActorFuncT UnPack()
	{
		ICarPaintChangeBpActorFuncT carPaintChangeBpActorFuncT = new ICarPaintChangeBpActorFuncT();
		UnPackTo(carPaintChangeBpActorFuncT);
		return carPaintChangeBpActorFuncT;
	}

	public void UnPackTo(ICarPaintChangeBpActorFuncT _o)
	{
		_o.Type = Type;
		_o.BpActor = (BpActor.HasValue ? BpActor.Value.UnPack() : null);
	}

	public static Offset<ICarPaintChangeBpActorFunc> Pack(FlatBufferBuilder builder, ICarPaintChangeBpActorFuncT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> bpActorOffset = ((_o.BpActor == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.BpActor));
		return CreateICarPaintChangeBpActorFunc(builder, _o.Type, bpActorOffset);
	}
}
