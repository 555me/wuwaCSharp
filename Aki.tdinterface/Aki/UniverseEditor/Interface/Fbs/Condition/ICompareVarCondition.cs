using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareVarCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef Var1Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef Var2Type
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICompareVarCondition GetRootAsICompareVarCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareVarCondition(_bb, default);
	}

	public static ICompareVarCondition GetRootAsICompareVarCondition(ByteBuffer _bb, ICompareVarCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareVarCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public TTable? Var2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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

	public static Offset<ICompareVarCondition> CreateICompareVarCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TVarRef Var1_type = TVarRef.NONE, int Var1Offset = 0, ECompare Compare = ECompare.Eq, TVarRef Var2_type = TVarRef.NONE, int Var2Offset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddVar2(builder, Var2Offset);
		AddVar1(builder, Var1Offset);
		AddVar2Type(builder, Var2_type);
		AddCompare(builder, Compare);
		AddVar1Type(builder, Var1_type);
		AddType(builder, Type);
		return EndICompareVarCondition(builder);
	}

	public static void StartICompareVarCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVar1Type(FlatBufferBuilder builder, TVarRef var1Type)
	{
		builder.AddByte(1, (byte)var1Type, (byte)0);
	}

	public static void AddVar1(FlatBufferBuilder builder, int var1Offset)
	{
		builder.AddOffset(2, var1Offset, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static void AddVar2Type(FlatBufferBuilder builder, TVarRef var2Type)
	{
		builder.AddByte(4, (byte)var2Type, (byte)0);
	}

	public static void AddVar2(FlatBufferBuilder builder, int var2Offset)
	{
		builder.AddOffset(5, var2Offset, 0);
	}

	public static Offset<ICompareVarCondition> EndICompareVarCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareVarCondition>(builder.EndTable());
	}

	public ICompareVarConditionT UnPack()
	{
		ICompareVarConditionT compareVarConditionT = new ICompareVarConditionT();
		UnPackTo(compareVarConditionT);
		return compareVarConditionT;
	}

	public void UnPackTo(ICompareVarConditionT _o)
	{
		_o.Type = Type;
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
		_o.Compare = Compare;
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
	}

	public static Offset<ICompareVarCondition> Pack(FlatBufferBuilder builder, ICompareVarConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var1_type = ((_o.Var1 != null) ? _o.Var1.Type : TVarRef.NONE);
		int var1Offset = ((_o.Var1 != null) ? TVarRefUnion.Pack(builder, _o.Var1) : 0);
		TVarRef var2_type = ((_o.Var2 != null) ? _o.Var2.Type : TVarRef.NONE);
		int var2Offset = ((_o.Var2 != null) ? TVarRefUnion.Pack(builder, _o.Var2) : 0);
		return CreateICompareVarCondition(builder, _o.Type, var1_type, var1Offset, _o.Compare, var2_type, var2Offset);
	}
}
