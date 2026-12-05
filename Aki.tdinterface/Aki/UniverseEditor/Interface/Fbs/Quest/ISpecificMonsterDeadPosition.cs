using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISpecificMonsterDeadPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecificDeadMonsterType MonsterType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecificDeadMonsterType.LastDead;
			}
			return (ESpecificDeadMonsterType)__p.bb.Get(num + __p.bb_pos);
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

	public bool IsIgnoreRot
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpecificMonsterDeadPosition GetRootAsISpecificMonsterDeadPosition(ByteBuffer _bb)
	{
		return GetRootAsISpecificMonsterDeadPosition(_bb, default);
	}

	public static ISpecificMonsterDeadPosition GetRootAsISpecificMonsterDeadPosition(ByteBuffer _bb, ISpecificMonsterDeadPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecificMonsterDeadPosition __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ISpecificMonsterDeadPosition> CreateISpecificMonsterDeadPosition(FlatBufferBuilder builder, ESpecificDeadMonsterType MonsterType = ESpecificDeadMonsterType.LastDead, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, bool IsIgnoreRot = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddVar(builder, VarOffset);
		AddNullMask(builder, NullMask);
		AddIsIgnoreRot(builder, IsIgnoreRot);
		AddVarType(builder, Var_type);
		AddMonsterType(builder, MonsterType);
		return EndISpecificMonsterDeadPosition(builder);
	}

	public static void StartISpecificMonsterDeadPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMonsterType(FlatBufferBuilder builder, ESpecificDeadMonsterType monsterType)
	{
		builder.AddByte(0, (byte)monsterType, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddIsIgnoreRot(FlatBufferBuilder builder, bool isIgnoreRot)
	{
		builder.AddBool(3, isIgnoreRot, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISpecificMonsterDeadPosition> EndISpecificMonsterDeadPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecificMonsterDeadPosition>(builder.EndTable());
	}

	public ISpecificMonsterDeadPositionT UnPack()
	{
		ISpecificMonsterDeadPositionT specificMonsterDeadPositionT = new ISpecificMonsterDeadPositionT();
		UnPackTo(specificMonsterDeadPositionT);
		return specificMonsterDeadPositionT;
	}

	public void UnPackTo(ISpecificMonsterDeadPositionT _o)
	{
		_o.MonsterType = MonsterType;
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
		_o.IsIgnoreRot = IsIgnoreRot;
		_o.NullMask = NullMask;
	}

	public static Offset<ISpecificMonsterDeadPosition> Pack(FlatBufferBuilder builder, ISpecificMonsterDeadPositionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		return CreateISpecificMonsterDeadPosition(builder, _o.MonsterType, var_type, varOffset, _o.IsIgnoreRot, _o.NullMask);
	}
}
