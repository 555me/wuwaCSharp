using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenInfrastructureItemDeliveryWithReturn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TInfrastructureItemDeliveryOption DeliveryTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInfrastructureItemDeliveryOption.NONE;
			}
			return (TInfrastructureItemDeliveryOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ReturnVarType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenInfrastructureItemDeliveryWithReturn GetRootAsIOpenInfrastructureItemDeliveryWithReturn(ByteBuffer _bb)
	{
		return GetRootAsIOpenInfrastructureItemDeliveryWithReturn(_bb, default);
	}

	public static IOpenInfrastructureItemDeliveryWithReturn GetRootAsIOpenInfrastructureItemDeliveryWithReturn(ByteBuffer _bb, IOpenInfrastructureItemDeliveryWithReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenInfrastructureItemDeliveryWithReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DeliveryType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInfrastructureItemDeliveryObservatory DeliveryTypeAsIInfrastructureItemDeliveryObservatory()
	{
		return this.DeliveryType<IInfrastructureItemDeliveryObservatory>().Value;
	}

	public IInfrastructureItemDeliveryRoadBuild DeliveryTypeAsIInfrastructureItemDeliveryRoadBuild()
	{
		return this.DeliveryType<IInfrastructureItemDeliveryRoadBuild>().Value;
	}

	public TTable? ReturnVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReturnVarAsIConstVarRef()
	{
		return this.ReturnVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReturnVarAsIGlobalVarRef()
	{
		return this.ReturnVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReturnVarAsIOtherVarRef()
	{
		return this.ReturnVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReturnVarAsISelfVarRef()
	{
		return this.ReturnVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReturnVarAsISystemVarRef()
	{
		return this.ReturnVar<ISystemVarRef>().Value;
	}

	public static Offset<IOpenInfrastructureItemDeliveryWithReturn> CreateIOpenInfrastructureItemDeliveryWithReturn(FlatBufferBuilder builder, ESystemType Type = ESystemType.Shop, TInfrastructureItemDeliveryOption DeliveryType_type = TInfrastructureItemDeliveryOption.NONE, int DeliveryTypeOffset = 0, TVarRef ReturnVar_type = TVarRef.NONE, int ReturnVarOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddReturnVar(builder, ReturnVarOffset);
		AddDeliveryType(builder, DeliveryTypeOffset);
		AddReturnVarType(builder, ReturnVar_type);
		AddDeliveryTypeType(builder, DeliveryType_type);
		AddType(builder, Type);
		return EndIOpenInfrastructureItemDeliveryWithReturn(builder);
	}

	public static void StartIOpenInfrastructureItemDeliveryWithReturn(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDeliveryTypeType(FlatBufferBuilder builder, TInfrastructureItemDeliveryOption deliveryTypeType)
	{
		builder.AddByte(1, (byte)deliveryTypeType, (byte)0);
	}

	public static void AddDeliveryType(FlatBufferBuilder builder, int deliveryTypeOffset)
	{
		builder.AddOffset(2, deliveryTypeOffset, 0);
	}

	public static void AddReturnVarType(FlatBufferBuilder builder, TVarRef returnVarType)
	{
		builder.AddByte(3, (byte)returnVarType, (byte)0);
	}

	public static void AddReturnVar(FlatBufferBuilder builder, int returnVarOffset)
	{
		builder.AddOffset(4, returnVarOffset, 0);
	}

	public static Offset<IOpenInfrastructureItemDeliveryWithReturn> EndIOpenInfrastructureItemDeliveryWithReturn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenInfrastructureItemDeliveryWithReturn>(builder.EndTable());
	}

	public IOpenInfrastructureItemDeliveryWithReturnT UnPack()
	{
		IOpenInfrastructureItemDeliveryWithReturnT openInfrastructureItemDeliveryWithReturnT = new IOpenInfrastructureItemDeliveryWithReturnT();
		UnPackTo(openInfrastructureItemDeliveryWithReturnT);
		return openInfrastructureItemDeliveryWithReturnT;
	}

	public void UnPackTo(IOpenInfrastructureItemDeliveryWithReturnT _o)
	{
		_o.Type = Type;
		_o.DeliveryType = new TInfrastructureItemDeliveryOptionUnion();
		_o.DeliveryType.Type = DeliveryTypeType;
		switch (DeliveryTypeType)
		{
		case TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryObservatory:
			_o.DeliveryType.Value = (this.DeliveryType<IInfrastructureItemDeliveryObservatory>().HasValue ? this.DeliveryType<IInfrastructureItemDeliveryObservatory>().Value.UnPack() : null);
			break;
		case TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryRoadBuild:
			_o.DeliveryType.Value = (this.DeliveryType<IInfrastructureItemDeliveryRoadBuild>().HasValue ? this.DeliveryType<IInfrastructureItemDeliveryRoadBuild>().Value.UnPack() : null);
			break;
		}
		_o.ReturnVar = new TVarRefUnion();
		_o.ReturnVar.Type = ReturnVarType;
		switch (ReturnVarType)
		{
		case TVarRef.IConstVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IConstVarRef>().HasValue ? this.ReturnVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IGlobalVarRef>().HasValue ? this.ReturnVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IOtherVarRef>().HasValue ? this.ReturnVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<ISelfVarRef>().HasValue ? this.ReturnVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<ISystemVarRef>().HasValue ? this.ReturnVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOpenInfrastructureItemDeliveryWithReturn> Pack(FlatBufferBuilder builder, IOpenInfrastructureItemDeliveryWithReturnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TInfrastructureItemDeliveryOption deliveryType_type = ((_o.DeliveryType != null) ? _o.DeliveryType.Type : TInfrastructureItemDeliveryOption.NONE);
		int deliveryTypeOffset = ((_o.DeliveryType != null) ? TInfrastructureItemDeliveryOptionUnion.Pack(builder, _o.DeliveryType) : 0);
		TVarRef returnVar_type = ((_o.ReturnVar != null) ? _o.ReturnVar.Type : TVarRef.NONE);
		int returnVarOffset = ((_o.ReturnVar != null) ? TVarRefUnion.Pack(builder, _o.ReturnVar) : 0);
		return CreateIOpenInfrastructureItemDeliveryWithReturn(builder, _o.Type, deliveryType_type, deliveryTypeOffset, returnVar_type, returnVarOffset);
	}
}
