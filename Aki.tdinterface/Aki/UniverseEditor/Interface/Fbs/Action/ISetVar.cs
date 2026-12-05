using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarLeftType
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

	public TVarRef VarRightType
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

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb)
	{
		return GetRootAsISetVar(_bb, default);
	}

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb, ISetVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarLeft<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarLeftAsIConstVarRef()
	{
		return this.VarLeft<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarLeftAsIGlobalVarRef()
	{
		return this.VarLeft<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarLeftAsIOtherVarRef()
	{
		return this.VarLeft<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarLeftAsISelfVarRef()
	{
		return this.VarLeft<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarLeftAsISystemVarRef()
	{
		return this.VarLeft<ISystemVarRef>().Value;
	}

	public TTable? VarRight<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarRightAsIConstVarRef()
	{
		return this.VarRight<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarRightAsIGlobalVarRef()
	{
		return this.VarRight<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarRightAsIOtherVarRef()
	{
		return this.VarRight<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarRightAsISelfVarRef()
	{
		return this.VarRight<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarRightAsISystemVarRef()
	{
		return this.VarRight<ISystemVarRef>().Value;
	}

	public static Offset<ISetVar> CreateISetVar(FlatBufferBuilder builder, TVarRef VarLeft_type = TVarRef.NONE, int VarLeftOffset = 0, TVarRef VarRight_type = TVarRef.NONE, int VarRightOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVarRight(builder, VarRightOffset);
		AddVarLeft(builder, VarLeftOffset);
		AddVarRightType(builder, VarRight_type);
		AddVarLeftType(builder, VarLeft_type);
		return EndISetVar(builder);
	}

	public static void StartISetVar(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddVarLeftType(FlatBufferBuilder builder, TVarRef varLeftType)
	{
		builder.AddByte(0, (byte)varLeftType, (byte)0);
	}

	public static void AddVarLeft(FlatBufferBuilder builder, int varLeftOffset)
	{
		builder.AddOffset(1, varLeftOffset, 0);
	}

	public static void AddVarRightType(FlatBufferBuilder builder, TVarRef varRightType)
	{
		builder.AddByte(2, (byte)varRightType, (byte)0);
	}

	public static void AddVarRight(FlatBufferBuilder builder, int varRightOffset)
	{
		builder.AddOffset(3, varRightOffset, 0);
	}

	public static Offset<ISetVar> EndISetVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetVar>(builder.EndTable());
	}

	public ISetVarT UnPack()
	{
		ISetVarT setVarT = new ISetVarT();
		UnPackTo(setVarT);
		return setVarT;
	}

	public void UnPackTo(ISetVarT _o)
	{
		_o.VarLeft = new TVarRefUnion();
		_o.VarLeft.Type = VarLeftType;
		switch (VarLeftType)
		{
		case TVarRef.IConstVarRef:
			_o.VarLeft.Value = (this.VarLeft<IConstVarRef>().HasValue ? this.VarLeft<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarLeft.Value = (this.VarLeft<IGlobalVarRef>().HasValue ? this.VarLeft<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarLeft.Value = (this.VarLeft<IOtherVarRef>().HasValue ? this.VarLeft<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarLeft.Value = (this.VarLeft<ISelfVarRef>().HasValue ? this.VarLeft<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarLeft.Value = (this.VarLeft<ISystemVarRef>().HasValue ? this.VarLeft<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.VarRight = new TVarRefUnion();
		_o.VarRight.Type = VarRightType;
		switch (VarRightType)
		{
		case TVarRef.IConstVarRef:
			_o.VarRight.Value = (this.VarRight<IConstVarRef>().HasValue ? this.VarRight<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarRight.Value = (this.VarRight<IGlobalVarRef>().HasValue ? this.VarRight<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarRight.Value = (this.VarRight<IOtherVarRef>().HasValue ? this.VarRight<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarRight.Value = (this.VarRight<ISelfVarRef>().HasValue ? this.VarRight<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarRight.Value = (this.VarRight<ISystemVarRef>().HasValue ? this.VarRight<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetVar> Pack(FlatBufferBuilder builder, ISetVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef varLeft_type = ((_o.VarLeft != null) ? _o.VarLeft.Type : TVarRef.NONE);
		int varLeftOffset = ((_o.VarLeft != null) ? TVarRefUnion.Pack(builder, _o.VarLeft) : 0);
		TVarRef varRight_type = ((_o.VarRight != null) ? _o.VarRight.Type : TVarRef.NONE);
		int varRightOffset = ((_o.VarRight != null) ? TVarRefUnion.Pack(builder, _o.VarRight) : 0);
		return CreateISetVar(builder, varLeft_type, varLeftOffset, varRight_type, varRightOffset);
	}
}
