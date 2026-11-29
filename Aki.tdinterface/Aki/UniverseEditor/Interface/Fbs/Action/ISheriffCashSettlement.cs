using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffCashSettlement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidMainText
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidSubText
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TVarRef VarRefType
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

	public static ISheriffCashSettlement GetRootAsISheriffCashSettlement(ByteBuffer _bb)
	{
		return GetRootAsISheriffCashSettlement(_bb, default);
	}

	public static ISheriffCashSettlement GetRootAsISheriffCashSettlement(ByteBuffer _bb, ISheriffCashSettlement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffCashSettlement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMainTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidMainTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTidSubTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidSubTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? VarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarRefAsIConstVarRef()
	{
		return this.VarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarRefAsIGlobalVarRef()
	{
		return this.VarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarRefAsIOtherVarRef()
	{
		return this.VarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarRefAsISelfVarRef()
	{
		return this.VarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarRefAsISystemVarRef()
	{
		return this.VarRef<ISystemVarRef>().Value;
	}

	public static Offset<ISheriffCashSettlement> CreateISheriffCashSettlement(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset TidMainTextOffset = default(StringOffset), StringOffset TidSubTextOffset = default(StringOffset), TVarRef VarRef_type = TVarRef.NONE, int VarRefOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddVarRef(builder, VarRefOffset);
		AddTidSubText(builder, TidSubTextOffset);
		AddTidMainText(builder, TidMainTextOffset);
		AddVarRefType(builder, VarRef_type);
		AddType(builder, Type);
		return EndISheriffCashSettlement(builder);
	}

	public static void StartISheriffCashSettlement(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidMainText(FlatBufferBuilder builder, StringOffset tidMainTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidMainTextOffset.Value, 0);
	}

	public static void AddTidSubText(FlatBufferBuilder builder, StringOffset tidSubTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidSubTextOffset.Value, 0);
	}

	public static void AddVarRefType(FlatBufferBuilder builder, TVarRef varRefType)
	{
		builder.AddByte(3, (byte)varRefType, (byte)0);
	}

	public static void AddVarRef(FlatBufferBuilder builder, int varRefOffset)
	{
		builder.AddOffset(4, varRefOffset, 0);
	}

	public static Offset<ISheriffCashSettlement> EndISheriffCashSettlement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffCashSettlement>(builder.EndTable());
	}

	public ISheriffCashSettlementT UnPack()
	{
		ISheriffCashSettlementT sheriffCashSettlementT = new ISheriffCashSettlementT();
		UnPackTo(sheriffCashSettlementT);
		return sheriffCashSettlementT;
	}

	public void UnPackTo(ISheriffCashSettlementT _o)
	{
		_o.Type = Type;
		_o.TidMainText = TidMainText;
		_o.TidSubText = TidSubText;
		_o.VarRef = new TVarRefUnion();
		_o.VarRef.Type = VarRefType;
		switch (VarRefType)
		{
		case TVarRef.IConstVarRef:
			_o.VarRef.Value = (this.VarRef<IConstVarRef>().HasValue ? this.VarRef<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarRef.Value = (this.VarRef<IGlobalVarRef>().HasValue ? this.VarRef<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarRef.Value = (this.VarRef<IOtherVarRef>().HasValue ? this.VarRef<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarRef.Value = (this.VarRef<ISelfVarRef>().HasValue ? this.VarRef<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarRef.Value = (this.VarRef<ISystemVarRef>().HasValue ? this.VarRef<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISheriffCashSettlement> Pack(FlatBufferBuilder builder, ISheriffCashSettlementT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidMainTextOffset = ((_o.TidMainText == null) ? default(StringOffset) : builder.CreateString(_o.TidMainText));
		StringOffset tidSubTextOffset = ((_o.TidSubText == null) ? default(StringOffset) : builder.CreateString(_o.TidSubText));
		TVarRef varRef_type = ((_o.VarRef != null) ? _o.VarRef.Type : TVarRef.NONE);
		int varRefOffset = ((_o.VarRef != null) ? TVarRefUnion.Pack(builder, _o.VarRef) : 0);
		return CreateISheriffCashSettlement(builder, _o.Type, tidMainTextOffset, tidSubTextOffset, varRef_type, varRefOffset);
	}
}
