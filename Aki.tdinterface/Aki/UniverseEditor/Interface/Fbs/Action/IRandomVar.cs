using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRandomVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef LeftVarType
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

	public TVarRef RightVarType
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

	public TVarRef ResultType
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

	public static IRandomVar GetRootAsIRandomVar(ByteBuffer _bb)
	{
		return GetRootAsIRandomVar(_bb, default);
	}

	public static IRandomVar GetRootAsIRandomVar(ByteBuffer _bb, IRandomVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LeftVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef LeftVarAsIConstVarRef()
	{
		return this.LeftVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef LeftVarAsIGlobalVarRef()
	{
		return this.LeftVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef LeftVarAsIOtherVarRef()
	{
		return this.LeftVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef LeftVarAsISelfVarRef()
	{
		return this.LeftVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef LeftVarAsISystemVarRef()
	{
		return this.LeftVar<ISystemVarRef>().Value;
	}

	public TTable? RightVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef RightVarAsIConstVarRef()
	{
		return this.RightVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef RightVarAsIGlobalVarRef()
	{
		return this.RightVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef RightVarAsIOtherVarRef()
	{
		return this.RightVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef RightVarAsISelfVarRef()
	{
		return this.RightVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef RightVarAsISystemVarRef()
	{
		return this.RightVar<ISystemVarRef>().Value;
	}

	public TTable? Result<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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

	public static Offset<IRandomVar> CreateIRandomVar(FlatBufferBuilder builder, TVarRef LeftVar_type = TVarRef.NONE, int LeftVarOffset = 0, TVarRef RightVar_type = TVarRef.NONE, int RightVarOffset = 0, TVarRef Result_type = TVarRef.NONE, int ResultOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddResult(builder, ResultOffset);
		AddRightVar(builder, RightVarOffset);
		AddLeftVar(builder, LeftVarOffset);
		AddResultType(builder, Result_type);
		AddRightVarType(builder, RightVar_type);
		AddLeftVarType(builder, LeftVar_type);
		return EndIRandomVar(builder);
	}

	public static void StartIRandomVar(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddLeftVarType(FlatBufferBuilder builder, TVarRef leftVarType)
	{
		builder.AddByte(0, (byte)leftVarType, (byte)0);
	}

	public static void AddLeftVar(FlatBufferBuilder builder, int leftVarOffset)
	{
		builder.AddOffset(1, leftVarOffset, 0);
	}

	public static void AddRightVarType(FlatBufferBuilder builder, TVarRef rightVarType)
	{
		builder.AddByte(2, (byte)rightVarType, (byte)0);
	}

	public static void AddRightVar(FlatBufferBuilder builder, int rightVarOffset)
	{
		builder.AddOffset(3, rightVarOffset, 0);
	}

	public static void AddResultType(FlatBufferBuilder builder, TVarRef resultType)
	{
		builder.AddByte(4, (byte)resultType, (byte)0);
	}

	public static void AddResult(FlatBufferBuilder builder, int resultOffset)
	{
		builder.AddOffset(5, resultOffset, 0);
	}

	public static Offset<IRandomVar> EndIRandomVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomVar>(builder.EndTable());
	}

	public IRandomVarT UnPack()
	{
		IRandomVarT randomVarT = new IRandomVarT();
		UnPackTo(randomVarT);
		return randomVarT;
	}

	public void UnPackTo(IRandomVarT _o)
	{
		_o.LeftVar = new TVarRefUnion();
		_o.LeftVar.Type = LeftVarType;
		switch (LeftVarType)
		{
		case TVarRef.IConstVarRef:
			_o.LeftVar.Value = (this.LeftVar<IConstVarRef>().HasValue ? this.LeftVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.LeftVar.Value = (this.LeftVar<IGlobalVarRef>().HasValue ? this.LeftVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.LeftVar.Value = (this.LeftVar<IOtherVarRef>().HasValue ? this.LeftVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.LeftVar.Value = (this.LeftVar<ISelfVarRef>().HasValue ? this.LeftVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.LeftVar.Value = (this.LeftVar<ISystemVarRef>().HasValue ? this.LeftVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.RightVar = new TVarRefUnion();
		_o.RightVar.Type = RightVarType;
		switch (RightVarType)
		{
		case TVarRef.IConstVarRef:
			_o.RightVar.Value = (this.RightVar<IConstVarRef>().HasValue ? this.RightVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.RightVar.Value = (this.RightVar<IGlobalVarRef>().HasValue ? this.RightVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.RightVar.Value = (this.RightVar<IOtherVarRef>().HasValue ? this.RightVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.RightVar.Value = (this.RightVar<ISelfVarRef>().HasValue ? this.RightVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.RightVar.Value = (this.RightVar<ISystemVarRef>().HasValue ? this.RightVar<ISystemVarRef>().Value.UnPack() : null);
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

	public static Offset<IRandomVar> Pack(FlatBufferBuilder builder, IRandomVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef leftVar_type = ((_o.LeftVar != null) ? _o.LeftVar.Type : TVarRef.NONE);
		int leftVarOffset = ((_o.LeftVar != null) ? TVarRefUnion.Pack(builder, _o.LeftVar) : 0);
		TVarRef rightVar_type = ((_o.RightVar != null) ? _o.RightVar.Type : TVarRef.NONE);
		int rightVarOffset = ((_o.RightVar != null) ? TVarRefUnion.Pack(builder, _o.RightVar) : 0);
		TVarRef result_type = ((_o.Result != null) ? _o.Result.Type : TVarRef.NONE);
		int resultOffset = ((_o.Result != null) ? TVarRefUnion.Pack(builder, _o.Result) : 0);
		return CreateIRandomVar(builder, leftVar_type, leftVarOffset, rightVar_type, rightVarOffset, result_type, resultOffset);
	}
}
