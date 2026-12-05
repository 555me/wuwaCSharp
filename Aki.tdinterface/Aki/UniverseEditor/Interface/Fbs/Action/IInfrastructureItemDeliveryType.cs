using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInfrastructureItemDeliveryType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInfrastructureItemDeliveryType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInfrastructureItemDeliveryType.Observatory;
			}
			return (EInfrastructureItemDeliveryType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInfrastructureItemDeliveryType GetRootAsIInfrastructureItemDeliveryType(ByteBuffer _bb)
	{
		return GetRootAsIInfrastructureItemDeliveryType(_bb, default);
	}

	public static IInfrastructureItemDeliveryType GetRootAsIInfrastructureItemDeliveryType(ByteBuffer _bb, IInfrastructureItemDeliveryType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInfrastructureItemDeliveryType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInfrastructureItemDeliveryType> CreateIInfrastructureItemDeliveryType(FlatBufferBuilder builder, EInfrastructureItemDeliveryType Type = EInfrastructureItemDeliveryType.Observatory)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInfrastructureItemDeliveryType(builder);
	}

	public static void StartIInfrastructureItemDeliveryType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInfrastructureItemDeliveryType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInfrastructureItemDeliveryType> EndIInfrastructureItemDeliveryType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInfrastructureItemDeliveryType>(builder.EndTable());
	}

	public IInfrastructureItemDeliveryTypeT UnPack()
	{
		IInfrastructureItemDeliveryTypeT infrastructureItemDeliveryTypeT = new IInfrastructureItemDeliveryTypeT();
		UnPackTo(infrastructureItemDeliveryTypeT);
		return infrastructureItemDeliveryTypeT;
	}

	public void UnPackTo(IInfrastructureItemDeliveryTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInfrastructureItemDeliveryType> Pack(FlatBufferBuilder builder, IInfrastructureItemDeliveryTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInfrastructureItemDeliveryType(builder, _o.Type);
	}
}
