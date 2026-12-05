using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ISystemVarDefine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ESystemModuleName ModuleName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESystemModuleName.Common;
			}
			return (ESystemModuleName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CnName
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool Readonly
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HasArgs
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISystemVarDefine GetRootAsISystemVarDefine(ByteBuffer _bb)
	{
		return GetRootAsISystemVarDefine(_bb, default);
	}

	public static ISystemVarDefine GetRootAsISystemVarDefine(ByteBuffer _bb, ISystemVarDefine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemVarDefine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetCnNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCnNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ISystemVarDefine> CreateISystemVarDefine(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), StringOffset TypeOffset = default(StringOffset), ESystemModuleName ModuleName = ESystemModuleName.Common, StringOffset CnNameOffset = default(StringOffset), bool Readonly = false, bool HasArgs = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddCnName(builder, CnNameOffset);
		AddType(builder, TypeOffset);
		AddName(builder, NameOffset);
		AddHasArgs(builder, HasArgs);
		AddReadonly(builder, Readonly);
		AddModuleName(builder, ModuleName);
		return EndISystemVarDefine(builder);
	}

	public static void StartISystemVarDefine(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, typeOffset.Value, 0);
	}

	public static void AddModuleName(FlatBufferBuilder builder, ESystemModuleName moduleName)
	{
		builder.AddByte(2, (byte)moduleName, (byte)0);
	}

	public static void AddCnName(FlatBufferBuilder builder, StringOffset cnNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cnNameOffset.Value, 0);
	}

	public static void AddReadonly(FlatBufferBuilder builder, bool @readonly)
	{
		builder.AddBool(4, @readonly, false);
	}

	public static void AddHasArgs(FlatBufferBuilder builder, bool hasArgs)
	{
		builder.AddBool(5, hasArgs, false);
	}

	public static Offset<ISystemVarDefine> EndISystemVarDefine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemVarDefine>(builder.EndTable());
	}

	public ISystemVarDefineT UnPack()
	{
		ISystemVarDefineT systemVarDefineT = new ISystemVarDefineT();
		UnPackTo(systemVarDefineT);
		return systemVarDefineT;
	}

	public void UnPackTo(ISystemVarDefineT _o)
	{
		_o.Name = Name;
		_o.Type = Type;
		_o.ModuleName = ModuleName;
		_o.CnName = CnName;
		_o.Readonly = Readonly;
		_o.HasArgs = HasArgs;
	}

	public static Offset<ISystemVarDefine> Pack(FlatBufferBuilder builder, ISystemVarDefineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		StringOffset cnNameOffset = ((_o.CnName == null) ? default(StringOffset) : builder.CreateString(_o.CnName));
		return CreateISystemVarDefine(builder, nameOffset, typeOffset, _o.ModuleName, cnNameOffset, _o.Readonly, _o.HasArgs);
	}
}
