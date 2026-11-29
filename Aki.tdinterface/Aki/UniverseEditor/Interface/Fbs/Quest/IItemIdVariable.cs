using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IItemIdVariable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHandInItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHandInItemType.ItemIds;
			}
			return (EHandInItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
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

	public int ItemId
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IItemIdVariable GetRootAsIItemIdVariable(ByteBuffer _bb)
	{
		return GetRootAsIItemIdVariable(_bb, default);
	}

	public static IItemIdVariable GetRootAsIItemIdVariable(ByteBuffer _bb, IItemIdVariable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemIdVariable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public static Offset<IItemIdVariable> CreateIItemIdVariable(FlatBufferBuilder builder, EHandInItemType Type = EHandInItemType.ItemIds, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, int ItemId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddItemId(builder, ItemId);
		AddVar(builder, VarOffset);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIItemIdVariable(builder);
	}

	public static void StartIItemIdVariable(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EHandInItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(3, itemId, 0);
	}

	public static Offset<IItemIdVariable> EndIItemIdVariable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemIdVariable>(builder.EndTable());
	}

	public IItemIdVariableT UnPack()
	{
		IItemIdVariableT itemIdVariableT = new IItemIdVariableT();
		UnPackTo(itemIdVariableT);
		return itemIdVariableT;
	}

	public void UnPackTo(IItemIdVariableT _o)
	{
		_o.Type = Type;
		_o.Var = new TVarRefUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TVarRef.IConstVarRef:
			_o.Var.Value = (this.Var<IConstVarRef>().HasValue ? this.Var<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var.Value = (this.Var<IGlobalVarRef>().HasValue ? this.Var<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var.Value = (this.Var<IOtherVarRef>().HasValue ? this.Var<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var.Value = (this.Var<ISelfVarRef>().HasValue ? this.Var<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var.Value = (this.Var<ISystemVarRef>().HasValue ? this.Var<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.ItemId = ItemId;
	}

	public static Offset<IItemIdVariable> Pack(FlatBufferBuilder builder, IItemIdVariableT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		return CreateIItemIdVariable(builder, _o.Type, var_type, varOffset, _o.ItemId);
	}
}
