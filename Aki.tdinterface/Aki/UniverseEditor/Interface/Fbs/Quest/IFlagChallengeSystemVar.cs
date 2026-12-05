using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFlagChallengeSystemVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFlagChallengeSystemVarType VarType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFlagChallengeSystemVarType.IsCompleted;
			}
			return (EFlagChallengeSystemVarType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarRefType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlagChallengeSystemVar GetRootAsIFlagChallengeSystemVar(ByteBuffer _bb)
	{
		return GetRootAsIFlagChallengeSystemVar(_bb, default);
	}

	public static IFlagChallengeSystemVar GetRootAsIFlagChallengeSystemVar(ByteBuffer _bb, IFlagChallengeSystemVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlagChallengeSystemVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IFlagChallengeSystemVar> CreateIFlagChallengeSystemVar(FlatBufferBuilder builder, EFlagChallengeSystemVarType VarType = EFlagChallengeSystemVarType.IsCompleted, TVarRef VarRef_type = TVarRef.NONE, int VarRefOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddVarRef(builder, VarRefOffset);
		AddVarRefType(builder, VarRef_type);
		AddVarType(builder, VarType);
		return EndIFlagChallengeSystemVar(builder);
	}

	public static void StartIFlagChallengeSystemVar(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddVarType(FlatBufferBuilder builder, EFlagChallengeSystemVarType varType)
	{
		builder.AddByte(0, (byte)varType, (byte)0);
	}

	public static void AddVarRefType(FlatBufferBuilder builder, TVarRef varRefType)
	{
		builder.AddByte(1, (byte)varRefType, (byte)0);
	}

	public static void AddVarRef(FlatBufferBuilder builder, int varRefOffset)
	{
		builder.AddOffset(2, varRefOffset, 0);
	}

	public static Offset<IFlagChallengeSystemVar> EndIFlagChallengeSystemVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlagChallengeSystemVar>(builder.EndTable());
	}

	public IFlagChallengeSystemVarT UnPack()
	{
		IFlagChallengeSystemVarT flagChallengeSystemVarT = new IFlagChallengeSystemVarT();
		UnPackTo(flagChallengeSystemVarT);
		return flagChallengeSystemVarT;
	}

	public void UnPackTo(IFlagChallengeSystemVarT _o)
	{
		_o.VarType = VarType;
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

	public static Offset<IFlagChallengeSystemVar> Pack(FlatBufferBuilder builder, IFlagChallengeSystemVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef varRef_type = ((_o.VarRef != null) ? _o.VarRef.Type : TVarRef.NONE);
		int varRefOffset = ((_o.VarRef != null) ? TVarRefUnion.Pack(builder, _o.VarRef) : 0);
		return CreateIFlagChallengeSystemVar(builder, _o.VarType, varRef_type, varRefOffset);
	}
}
