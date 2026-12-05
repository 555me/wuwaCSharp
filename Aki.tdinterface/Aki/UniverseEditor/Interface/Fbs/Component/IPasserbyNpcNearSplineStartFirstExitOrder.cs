using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcNearSplineStartFirstExitOrder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcExitOrderType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcExitOrderType.NearSplineStartFirst;
			}
			return (EPasserbyNpcExitOrderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcNearSplineStartFirstExitOrder GetRootAsIPasserbyNpcNearSplineStartFirstExitOrder(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcNearSplineStartFirstExitOrder(_bb, default);
	}

	public static IPasserbyNpcNearSplineStartFirstExitOrder GetRootAsIPasserbyNpcNearSplineStartFirstExitOrder(ByteBuffer _bb, IPasserbyNpcNearSplineStartFirstExitOrder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcNearSplineStartFirstExitOrder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcNearSplineStartFirstExitOrder> CreateIPasserbyNpcNearSplineStartFirstExitOrder(FlatBufferBuilder builder, EPasserbyNpcExitOrderType Type = EPasserbyNpcExitOrderType.NearSplineStartFirst)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcNearSplineStartFirstExitOrder(builder);
	}

	public static void StartIPasserbyNpcNearSplineStartFirstExitOrder(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcExitOrderType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcNearSplineStartFirstExitOrder> EndIPasserbyNpcNearSplineStartFirstExitOrder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcNearSplineStartFirstExitOrder>(builder.EndTable());
	}

	public IPasserbyNpcNearSplineStartFirstExitOrderT UnPack()
	{
		IPasserbyNpcNearSplineStartFirstExitOrderT passerbyNpcNearSplineStartFirstExitOrderT = new IPasserbyNpcNearSplineStartFirstExitOrderT();
		UnPackTo(passerbyNpcNearSplineStartFirstExitOrderT);
		return passerbyNpcNearSplineStartFirstExitOrderT;
	}

	public void UnPackTo(IPasserbyNpcNearSplineStartFirstExitOrderT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcNearSplineStartFirstExitOrder> Pack(FlatBufferBuilder builder, IPasserbyNpcNearSplineStartFirstExitOrderT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcNearSplineStartFirstExitOrder(builder, _o.Type);
	}
}
