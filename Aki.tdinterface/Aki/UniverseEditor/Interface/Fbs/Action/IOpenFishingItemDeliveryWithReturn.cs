using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenFishingItemDeliveryWithReturn : IFlatbufferObject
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

	public int PresetId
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

	public TVarRef ReturnVarType
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IOpenFishingItemDeliveryWithReturn GetRootAsIOpenFishingItemDeliveryWithReturn(ByteBuffer _bb)
	{
		return GetRootAsIOpenFishingItemDeliveryWithReturn(_bb, default);
	}

	public static IOpenFishingItemDeliveryWithReturn GetRootAsIOpenFishingItemDeliveryWithReturn(ByteBuffer _bb, IOpenFishingItemDeliveryWithReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenFishingItemDeliveryWithReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReturnVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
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

	public static Offset<IOpenFishingItemDeliveryWithReturn> CreateIOpenFishingItemDeliveryWithReturn(FlatBufferBuilder builder, ESystemType Type = ESystemType.Shop, int PresetId = 0, TVarRef ReturnVar_type = TVarRef.NONE, int ReturnVarOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddReturnVar(builder, ReturnVarOffset);
		AddPresetId(builder, PresetId);
		AddReturnVarType(builder, ReturnVar_type);
		AddType(builder, Type);
		return EndIOpenFishingItemDeliveryWithReturn(builder);
	}

	public static void StartIOpenFishingItemDeliveryWithReturn(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPresetId(FlatBufferBuilder builder, int presetId)
	{
		builder.AddInt(1, presetId, 0);
	}

	public static void AddReturnVarType(FlatBufferBuilder builder, TVarRef returnVarType)
	{
		builder.AddByte(2, (byte)returnVarType, (byte)0);
	}

	public static void AddReturnVar(FlatBufferBuilder builder, int returnVarOffset)
	{
		builder.AddOffset(3, returnVarOffset, 0);
	}

	public static Offset<IOpenFishingItemDeliveryWithReturn> EndIOpenFishingItemDeliveryWithReturn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenFishingItemDeliveryWithReturn>(builder.EndTable());
	}

	public IOpenFishingItemDeliveryWithReturnT UnPack()
	{
		IOpenFishingItemDeliveryWithReturnT openFishingItemDeliveryWithReturnT = new IOpenFishingItemDeliveryWithReturnT();
		UnPackTo(openFishingItemDeliveryWithReturnT);
		return openFishingItemDeliveryWithReturnT;
	}

	public void UnPackTo(IOpenFishingItemDeliveryWithReturnT _o)
	{
		_o.Type = Type;
		_o.PresetId = PresetId;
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

	public static Offset<IOpenFishingItemDeliveryWithReturn> Pack(FlatBufferBuilder builder, IOpenFishingItemDeliveryWithReturnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef returnVar_type = ((_o.ReturnVar != null) ? _o.ReturnVar.Type : TVarRef.NONE);
		int returnVarOffset = ((_o.ReturnVar != null) ? TVarRefUnion.Pack(builder, _o.ReturnVar) : 0);
		return CreateIOpenFishingItemDeliveryWithReturn(builder, _o.Type, _o.PresetId, returnVar_type, returnVarOffset);
	}
}
