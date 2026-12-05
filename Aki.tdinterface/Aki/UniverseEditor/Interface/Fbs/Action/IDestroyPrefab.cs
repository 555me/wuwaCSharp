using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyPrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarNameType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroyPrefab GetRootAsIDestroyPrefab(ByteBuffer _bb)
	{
		return GetRootAsIDestroyPrefab(_bb, default);
	}

	public static IDestroyPrefab GetRootAsIDestroyPrefab(ByteBuffer _bb, IDestroyPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarName<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarNameAsIConstVarRef()
	{
		return this.VarName<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarNameAsIGlobalVarRef()
	{
		return this.VarName<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarNameAsIOtherVarRef()
	{
		return this.VarName<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarNameAsISelfVarRef()
	{
		return this.VarName<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarNameAsISystemVarRef()
	{
		return this.VarName<ISystemVarRef>().Value;
	}

	public static Offset<IDestroyPrefab> CreateIDestroyPrefab(FlatBufferBuilder builder, TVarRef VarName_type = TVarRef.NONE, int VarNameOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVarName(builder, VarNameOffset);
		AddVarNameType(builder, VarName_type);
		return EndIDestroyPrefab(builder);
	}

	public static void StartIDestroyPrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddVarNameType(FlatBufferBuilder builder, TVarRef varNameType)
	{
		builder.AddByte(0, (byte)varNameType, (byte)0);
	}

	public static void AddVarName(FlatBufferBuilder builder, int varNameOffset)
	{
		builder.AddOffset(1, varNameOffset, 0);
	}

	public static Offset<IDestroyPrefab> EndIDestroyPrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyPrefab>(builder.EndTable());
	}

	public IDestroyPrefabT UnPack()
	{
		IDestroyPrefabT destroyPrefabT = new IDestroyPrefabT();
		UnPackTo(destroyPrefabT);
		return destroyPrefabT;
	}

	public void UnPackTo(IDestroyPrefabT _o)
	{
		_o.VarName = new TVarRefUnion();
		_o.VarName.Type = VarNameType;
		switch (VarNameType)
		{
		case TVarRef.IConstVarRef:
			_o.VarName.Value = (this.VarName<IConstVarRef>().HasValue ? this.VarName<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarName.Value = (this.VarName<IGlobalVarRef>().HasValue ? this.VarName<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarName.Value = (this.VarName<IOtherVarRef>().HasValue ? this.VarName<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarName.Value = (this.VarName<ISelfVarRef>().HasValue ? this.VarName<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarName.Value = (this.VarName<ISystemVarRef>().HasValue ? this.VarName<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDestroyPrefab> Pack(FlatBufferBuilder builder, IDestroyPrefabT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef varName_type = ((_o.VarName != null) ? _o.VarName.Type : TVarRef.NONE);
		int varNameOffset = ((_o.VarName != null) ? TVarRefUnion.Pack(builder, _o.VarName) : 0);
		return CreateIDestroyPrefab(builder, varName_type, varNameOffset);
	}
}
