using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarInterval : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarMinType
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

	public TVarRef VarMaxType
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

	public static IVarInterval GetRootAsIVarInterval(ByteBuffer _bb)
	{
		return GetRootAsIVarInterval(_bb, default);
	}

	public static IVarInterval GetRootAsIVarInterval(ByteBuffer _bb, IVarInterval obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarInterval __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarMin<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarMinAsIConstVarRef()
	{
		return this.VarMin<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarMinAsIGlobalVarRef()
	{
		return this.VarMin<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarMinAsIOtherVarRef()
	{
		return this.VarMin<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarMinAsISelfVarRef()
	{
		return this.VarMin<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarMinAsISystemVarRef()
	{
		return this.VarMin<ISystemVarRef>().Value;
	}

	public TTable? VarMax<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarMaxAsIConstVarRef()
	{
		return this.VarMax<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarMaxAsIGlobalVarRef()
	{
		return this.VarMax<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarMaxAsIOtherVarRef()
	{
		return this.VarMax<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarMaxAsISelfVarRef()
	{
		return this.VarMax<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarMaxAsISystemVarRef()
	{
		return this.VarMax<ISystemVarRef>().Value;
	}

	public static Offset<IVarInterval> CreateIVarInterval(FlatBufferBuilder builder, TVarRef VarMin_type = TVarRef.NONE, int VarMinOffset = 0, TVarRef VarMax_type = TVarRef.NONE, int VarMaxOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVarMax(builder, VarMaxOffset);
		AddVarMin(builder, VarMinOffset);
		AddVarMaxType(builder, VarMax_type);
		AddVarMinType(builder, VarMin_type);
		return EndIVarInterval(builder);
	}

	public static void StartIVarInterval(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddVarMinType(FlatBufferBuilder builder, TVarRef varMinType)
	{
		builder.AddByte(0, (byte)varMinType, (byte)0);
	}

	public static void AddVarMin(FlatBufferBuilder builder, int varMinOffset)
	{
		builder.AddOffset(1, varMinOffset, 0);
	}

	public static void AddVarMaxType(FlatBufferBuilder builder, TVarRef varMaxType)
	{
		builder.AddByte(2, (byte)varMaxType, (byte)0);
	}

	public static void AddVarMax(FlatBufferBuilder builder, int varMaxOffset)
	{
		builder.AddOffset(3, varMaxOffset, 0);
	}

	public static Offset<IVarInterval> EndIVarInterval(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarInterval>(builder.EndTable());
	}

	public IVarIntervalT UnPack()
	{
		IVarIntervalT varIntervalT = new IVarIntervalT();
		UnPackTo(varIntervalT);
		return varIntervalT;
	}

	public void UnPackTo(IVarIntervalT _o)
	{
		_o.VarMin = new TVarRefUnion();
		_o.VarMin.Type = VarMinType;
		switch (VarMinType)
		{
		case TVarRef.IConstVarRef:
			_o.VarMin.Value = (this.VarMin<IConstVarRef>().HasValue ? this.VarMin<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarMin.Value = (this.VarMin<IGlobalVarRef>().HasValue ? this.VarMin<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarMin.Value = (this.VarMin<IOtherVarRef>().HasValue ? this.VarMin<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarMin.Value = (this.VarMin<ISelfVarRef>().HasValue ? this.VarMin<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarMin.Value = (this.VarMin<ISystemVarRef>().HasValue ? this.VarMin<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.VarMax = new TVarRefUnion();
		_o.VarMax.Type = VarMaxType;
		switch (VarMaxType)
		{
		case TVarRef.IConstVarRef:
			_o.VarMax.Value = (this.VarMax<IConstVarRef>().HasValue ? this.VarMax<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarMax.Value = (this.VarMax<IGlobalVarRef>().HasValue ? this.VarMax<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarMax.Value = (this.VarMax<IOtherVarRef>().HasValue ? this.VarMax<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarMax.Value = (this.VarMax<ISelfVarRef>().HasValue ? this.VarMax<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarMax.Value = (this.VarMax<ISystemVarRef>().HasValue ? this.VarMax<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVarInterval> Pack(FlatBufferBuilder builder, IVarIntervalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef varMin_type = ((_o.VarMin != null) ? _o.VarMin.Type : TVarRef.NONE);
		int varMinOffset = ((_o.VarMin != null) ? TVarRefUnion.Pack(builder, _o.VarMin) : 0);
		TVarRef varMax_type = ((_o.VarMax != null) ? _o.VarMax.Type : TVarRef.NONE);
		int varMaxOffset = ((_o.VarMax != null) ? TVarRefUnion.Pack(builder, _o.VarMax) : 0);
		return CreateIVarInterval(builder, varMin_type, varMinOffset, varMax_type, varMaxOffset);
	}
}
