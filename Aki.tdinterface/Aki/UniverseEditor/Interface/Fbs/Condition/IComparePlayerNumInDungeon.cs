using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IComparePlayerNumInDungeon : IFlatbufferObject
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

	public ECompare CompareType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef CompareValueType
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

	public static IComparePlayerNumInDungeon GetRootAsIComparePlayerNumInDungeon(ByteBuffer _bb)
	{
		return GetRootAsIComparePlayerNumInDungeon(_bb, default);
	}

	public static IComparePlayerNumInDungeon GetRootAsIComparePlayerNumInDungeon(ByteBuffer _bb, IComparePlayerNumInDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComparePlayerNumInDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompareValue<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CompareValueAsIConstVarRef()
	{
		return this.CompareValue<IConstVarRef>().Value;
	}

	public IGlobalVarRef CompareValueAsIGlobalVarRef()
	{
		return this.CompareValue<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CompareValueAsIOtherVarRef()
	{
		return this.CompareValue<IOtherVarRef>().Value;
	}

	public ISelfVarRef CompareValueAsISelfVarRef()
	{
		return this.CompareValue<ISelfVarRef>().Value;
	}

	public ISystemVarRef CompareValueAsISystemVarRef()
	{
		return this.CompareValue<ISystemVarRef>().Value;
	}

	public static Offset<IComparePlayerNumInDungeon> CreateIComparePlayerNumInDungeon(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare CompareType = ECompare.Eq, TVarRef CompareValue_type = TVarRef.NONE, int CompareValueOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCompareValue(builder, CompareValueOffset);
		AddCompareValueType(builder, CompareValue_type);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndIComparePlayerNumInDungeon(builder);
	}

	public static void StartIComparePlayerNumInDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, ECompare compareType)
	{
		builder.AddByte(1, (byte)compareType, (byte)0);
	}

	public static void AddCompareValueType(FlatBufferBuilder builder, TVarRef compareValueType)
	{
		builder.AddByte(2, (byte)compareValueType, (byte)0);
	}

	public static void AddCompareValue(FlatBufferBuilder builder, int compareValueOffset)
	{
		builder.AddOffset(3, compareValueOffset, 0);
	}

	public static Offset<IComparePlayerNumInDungeon> EndIComparePlayerNumInDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IComparePlayerNumInDungeon>(builder.EndTable());
	}

	public IComparePlayerNumInDungeonT UnPack()
	{
		IComparePlayerNumInDungeonT comparePlayerNumInDungeonT = new IComparePlayerNumInDungeonT();
		UnPackTo(comparePlayerNumInDungeonT);
		return comparePlayerNumInDungeonT;
	}

	public void UnPackTo(IComparePlayerNumInDungeonT _o)
	{
		_o.Type = Type;
		_o.CompareType = CompareType;
		_o.CompareValue = new TVarRefUnion();
		_o.CompareValue.Type = CompareValueType;
		switch (CompareValueType)
		{
		case TVarRef.IConstVarRef:
			_o.CompareValue.Value = (this.CompareValue<IConstVarRef>().HasValue ? this.CompareValue<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.CompareValue.Value = (this.CompareValue<IGlobalVarRef>().HasValue ? this.CompareValue<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.CompareValue.Value = (this.CompareValue<IOtherVarRef>().HasValue ? this.CompareValue<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.CompareValue.Value = (this.CompareValue<ISelfVarRef>().HasValue ? this.CompareValue<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.CompareValue.Value = (this.CompareValue<ISystemVarRef>().HasValue ? this.CompareValue<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IComparePlayerNumInDungeon> Pack(FlatBufferBuilder builder, IComparePlayerNumInDungeonT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef compareValue_type = ((_o.CompareValue != null) ? _o.CompareValue.Type : TVarRef.NONE);
		int compareValueOffset = ((_o.CompareValue != null) ? TVarRefUnion.Pack(builder, _o.CompareValue) : 0);
		return CreateIComparePlayerNumInDungeon(builder, _o.Type, _o.CompareType, compareValue_type, compareValueOffset);
	}
}
