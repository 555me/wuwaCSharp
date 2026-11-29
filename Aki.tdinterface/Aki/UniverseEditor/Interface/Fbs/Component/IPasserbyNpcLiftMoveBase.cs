using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcLiftMoveBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcLiftMoveBase GetRootAsIPasserbyNpcLiftMoveBase(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcLiftMoveBase(_bb, default);
	}

	public static IPasserbyNpcLiftMoveBase GetRootAsIPasserbyNpcLiftMoveBase(ByteBuffer _bb, IPasserbyNpcLiftMoveBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcLiftMoveBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcLiftMoveBase> CreateIPasserbyNpcLiftMoveBase(FlatBufferBuilder builder, EPasserbyNpcLiftMoveType Type = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcLiftMoveBase(builder);
	}

	public static void StartIPasserbyNpcLiftMoveBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcLiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcLiftMoveBase> EndIPasserbyNpcLiftMoveBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcLiftMoveBase>(builder.EndTable());
	}

	public IPasserbyNpcLiftMoveBaseT UnPack()
	{
		IPasserbyNpcLiftMoveBaseT passerbyNpcLiftMoveBaseT = new IPasserbyNpcLiftMoveBaseT();
		UnPackTo(passerbyNpcLiftMoveBaseT);
		return passerbyNpcLiftMoveBaseT;
	}

	public void UnPackTo(IPasserbyNpcLiftMoveBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcLiftMoveBase> Pack(FlatBufferBuilder builder, IPasserbyNpcLiftMoveBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcLiftMoveBase(builder, _o.Type);
	}
}
