using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonCalculateVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef Var1Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Op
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

	public TVarRef Var2Type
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

	public TVarRef ResultType
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ICommonCalculateVar GetRootAsICommonCalculateVar(ByteBuffer _bb)
	{
		return GetRootAsICommonCalculateVar(_bb, default);
	}

	public static ICommonCalculateVar GetRootAsICommonCalculateVar(ByteBuffer _bb, ICommonCalculateVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonCalculateVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef Var1AsIConstVarRef()
	{
		return this.Var1<IConstVarRef>().Value;
	}

	public IGlobalVarRef Var1AsIGlobalVarRef()
	{
		return this.Var1<IGlobalVarRef>().Value;
	}

	public IOtherVarRef Var1AsIOtherVarRef()
	{
		return this.Var1<IOtherVarRef>().Value;
	}

	public ISelfVarRef Var1AsISelfVarRef()
	{
		return this.Var1<ISelfVarRef>().Value;
	}

	public ISystemVarRef Var1AsISystemVarRef()
	{
		return this.Var1<ISystemVarRef>().Value;
	}

	public Span<byte> GetOpBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetOpArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? Var2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef Var2AsIConstVarRef()
	{
		return this.Var2<IConstVarRef>().Value;
	}

	public IGlobalVarRef Var2AsIGlobalVarRef()
	{
		return this.Var2<IGlobalVarRef>().Value;
	}

	public IOtherVarRef Var2AsIOtherVarRef()
	{
		return this.Var2<IOtherVarRef>().Value;
	}

	public ISelfVarRef Var2AsISelfVarRef()
	{
		return this.Var2<ISelfVarRef>().Value;
	}

	public ISystemVarRef Var2AsISystemVarRef()
	{
		return this.Var2<ISystemVarRef>().Value;
	}

	public TTable? Result<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ResultAsIConstVarRef()
	{
		return this.Result<IConstVarRef>().Value;
	}

	public IGlobalVarRef ResultAsIGlobalVarRef()
	{
		return this.Result<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ResultAsIOtherVarRef()
	{
		return this.Result<IOtherVarRef>().Value;
	}

	public ISelfVarRef ResultAsISelfVarRef()
	{
		return this.Result<ISelfVarRef>().Value;
	}

	public ISystemVarRef ResultAsISystemVarRef()
	{
		return this.Result<ISystemVarRef>().Value;
	}

	public static Offset<ICommonCalculateVar> CreateICommonCalculateVar(FlatBufferBuilder builder, TVarRef Var1_type = TVarRef.NONE, int Var1Offset = 0, StringOffset OpOffset = default(StringOffset), TVarRef Var2_type = TVarRef.NONE, int Var2Offset = 0, TVarRef Result_type = TVarRef.NONE, int ResultOffset = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddResult(builder, ResultOffset);
		AddVar2(builder, Var2Offset);
		AddOp(builder, OpOffset);
		AddVar1(builder, Var1Offset);
		AddResultType(builder, Result_type);
		AddVar2Type(builder, Var2_type);
		AddVar1Type(builder, Var1_type);
		return EndICommonCalculateVar(builder);
	}

	public static void StartICommonCalculateVar(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddVar1Type(FlatBufferBuilder builder, TVarRef var1Type)
	{
		builder.AddByte(0, (byte)var1Type, (byte)0);
	}

	public static void AddVar1(FlatBufferBuilder builder, int var1Offset)
	{
		builder.AddOffset(1, var1Offset, 0);
	}

	public static void AddOp(FlatBufferBuilder builder, StringOffset opOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, opOffset.Value, 0);
	}

	public static void AddVar2Type(FlatBufferBuilder builder, TVarRef var2Type)
	{
		builder.AddByte(3, (byte)var2Type, (byte)0);
	}

	public static void AddVar2(FlatBufferBuilder builder, int var2Offset)
	{
		builder.AddOffset(4, var2Offset, 0);
	}

	public static void AddResultType(FlatBufferBuilder builder, TVarRef resultType)
	{
		builder.AddByte(5, (byte)resultType, (byte)0);
	}

	public static void AddResult(FlatBufferBuilder builder, int resultOffset)
	{
		builder.AddOffset(6, resultOffset, 0);
	}

	public static Offset<ICommonCalculateVar> EndICommonCalculateVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonCalculateVar>(builder.EndTable());
	}

	public ICommonCalculateVarT UnPack()
	{
		ICommonCalculateVarT commonCalculateVarT = new ICommonCalculateVarT();
		UnPackTo(commonCalculateVarT);
		return commonCalculateVarT;
	}

	public void UnPackTo(ICommonCalculateVarT _o)
	{
		_o.Var1 = new TVarRefUnion();
		_o.Var1.Type = Var1Type;
		switch (Var1Type)
		{
		case TVarRef.IConstVarRef:
			_o.Var1.Value = (this.Var1<IConstVarRef>().HasValue ? this.Var1<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var1.Value = (this.Var1<IGlobalVarRef>().HasValue ? this.Var1<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var1.Value = (this.Var1<IOtherVarRef>().HasValue ? this.Var1<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var1.Value = (this.Var1<ISelfVarRef>().HasValue ? this.Var1<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var1.Value = (this.Var1<ISystemVarRef>().HasValue ? this.Var1<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.Op = Op;
		_o.Var2 = new TVarRefUnion();
		_o.Var2.Type = Var2Type;
		switch (Var2Type)
		{
		case TVarRef.IConstVarRef:
			_o.Var2.Value = (this.Var2<IConstVarRef>().HasValue ? this.Var2<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var2.Value = (this.Var2<IGlobalVarRef>().HasValue ? this.Var2<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var2.Value = (this.Var2<IOtherVarRef>().HasValue ? this.Var2<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var2.Value = (this.Var2<ISelfVarRef>().HasValue ? this.Var2<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var2.Value = (this.Var2<ISystemVarRef>().HasValue ? this.Var2<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.Result = new TVarRefUnion();
		_o.Result.Type = ResultType;
		switch (ResultType)
		{
		case TVarRef.IConstVarRef:
			_o.Result.Value = (this.Result<IConstVarRef>().HasValue ? this.Result<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Result.Value = (this.Result<IGlobalVarRef>().HasValue ? this.Result<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Result.Value = (this.Result<IOtherVarRef>().HasValue ? this.Result<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Result.Value = (this.Result<ISelfVarRef>().HasValue ? this.Result<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Result.Value = (this.Result<ISystemVarRef>().HasValue ? this.Result<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICommonCalculateVar> Pack(FlatBufferBuilder builder, ICommonCalculateVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var1_type = ((_o.Var1 != null) ? _o.Var1.Type : TVarRef.NONE);
		int var1Offset = ((_o.Var1 != null) ? TVarRefUnion.Pack(builder, _o.Var1) : 0);
		StringOffset opOffset = ((_o.Op == null) ? default(StringOffset) : builder.CreateString(_o.Op));
		TVarRef var2_type = ((_o.Var2 != null) ? _o.Var2.Type : TVarRef.NONE);
		int var2Offset = ((_o.Var2 != null) ? TVarRefUnion.Pack(builder, _o.Var2) : 0);
		TVarRef result_type = ((_o.Result != null) ? _o.Result.Type : TVarRef.NONE);
		int resultOffset = ((_o.Result != null) ? TVarRefUnion.Pack(builder, _o.Result) : 0);
		return CreateICommonCalculateVar(builder, var1_type, var1Offset, opOffset, var2_type, var2Offset, result_type, resultOffset);
	}
}
