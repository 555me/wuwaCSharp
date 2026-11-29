using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarDefine : IFlatbufferObject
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

	public EVar Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarValue ValueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarAccess Access
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVarAccess.Private;
			}
			return (EVarAccess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsIgnoreOnRollBack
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

	public bool IsClient
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TVarValidateConfig ValidateConfigType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return TVarValidateConfig.NONE;
			}
			return (TVarValidateConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsClientEditable
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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

	public static IVarDefine GetRootAsIVarDefine(ByteBuffer _bb)
	{
		return GetRootAsIVarDefine(_bb, default);
	}

	public static IVarDefine GetRootAsIVarDefine(ByteBuffer _bb, IVarDefine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarDefine __assign(int _i, ByteBuffer _bb)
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

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue ValueAsBooleanValue()
	{
		return this.Value<BooleanValue>().Value;
	}

	public IntValue ValueAsIntValue()
	{
		return this.Value<IntValue>().Value;
	}

	public FloatValue ValueAsFloatValue()
	{
		return this.Value<FloatValue>().Value;
	}

	public StringValue ValueAsStringValue()
	{
		return this.Value<StringValue>().Value;
	}

	public QuestStateValue ValueAsQuestStateValue()
	{
		return this.Value<QuestStateValue>().Value;
	}

	public EntityValue ValueAsEntityValue()
	{
		return this.Value<EntityValue>().Value;
	}

	public QuestValue ValueAsQuestValue()
	{
		return this.Value<QuestValue>().Value;
	}

	public PrefabValue ValueAsPrefabValue()
	{
		return this.Value<PrefabValue>().Value;
	}

	public TransformValue ValueAsTransformValue()
	{
		return this.Value<TransformValue>().Value;
	}

	public TTable? ValidateConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVarBooleanValidateConfig ValidateConfigAsIVarBooleanValidateConfig()
	{
		return this.ValidateConfig<IVarBooleanValidateConfig>().Value;
	}

	public IVarEntityValidateConfig ValidateConfigAsIVarEntityValidateConfig()
	{
		return this.ValidateConfig<IVarEntityValidateConfig>().Value;
	}

	public IVarFloatValidateConfig ValidateConfigAsIVarFloatValidateConfig()
	{
		return this.ValidateConfig<IVarFloatValidateConfig>().Value;
	}

	public IVarIntValidateConfig ValidateConfigAsIVarIntValidateConfig()
	{
		return this.ValidateConfig<IVarIntValidateConfig>().Value;
	}

	public IVarPrefabValidateConfig ValidateConfigAsIVarPrefabValidateConfig()
	{
		return this.ValidateConfig<IVarPrefabValidateConfig>().Value;
	}

	public IVarQuestStateValidateConfig ValidateConfigAsIVarQuestStateValidateConfig()
	{
		return this.ValidateConfig<IVarQuestStateValidateConfig>().Value;
	}

	public IVarQuestValidateConfig ValidateConfigAsIVarQuestValidateConfig()
	{
		return this.ValidateConfig<IVarQuestValidateConfig>().Value;
	}

	public IVarStringValidateConfig ValidateConfigAsIVarStringValidateConfig()
	{
		return this.ValidateConfig<IVarStringValidateConfig>().Value;
	}

	public IVarTransformValidateConfig ValidateConfigAsIVarTransformValidateConfig()
	{
		return this.ValidateConfig<IVarTransformValidateConfig>().Value;
	}

	public static Offset<IVarDefine> CreateIVarDefine(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), EVar Type = EVar.Boolean, TVarValue Value_type = TVarValue.NONE, int ValueOffset = 0, EVarAccess Access = EVarAccess.Private, bool IsIgnoreOnRollBack = false, bool IsClient = false, TVarValidateConfig ValidateConfig_type = TVarValidateConfig.NONE, int ValidateConfigOffset = 0, bool IsClientEditable = false, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddValidateConfig(builder, ValidateConfigOffset);
		AddValue(builder, ValueOffset);
		AddName(builder, NameOffset);
		AddNullMask(builder, NullMask);
		AddIsClientEditable(builder, IsClientEditable);
		AddValidateConfigType(builder, ValidateConfig_type);
		AddIsClient(builder, IsClient);
		AddIsIgnoreOnRollBack(builder, IsIgnoreOnRollBack);
		AddAccess(builder, Access);
		AddValueType(builder, Value_type);
		AddType(builder, Type);
		return EndIVarDefine(builder);
	}

	public static void StartIVarDefine(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(1, (byte)type, (byte)0);
	}

	public static void AddValueType(FlatBufferBuilder builder, TVarValue valueType)
	{
		builder.AddByte(2, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(3, valueOffset, 0);
	}

	public static void AddAccess(FlatBufferBuilder builder, EVarAccess access)
	{
		builder.AddByte(4, (byte)access, (byte)0);
	}

	public static void AddIsIgnoreOnRollBack(FlatBufferBuilder builder, bool isIgnoreOnRollBack)
	{
		builder.AddBool(5, isIgnoreOnRollBack, false);
	}

	public static void AddIsClient(FlatBufferBuilder builder, bool isClient)
	{
		builder.AddBool(6, isClient, false);
	}

	public static void AddValidateConfigType(FlatBufferBuilder builder, TVarValidateConfig validateConfigType)
	{
		builder.AddByte(7, (byte)validateConfigType, (byte)0);
	}

	public static void AddValidateConfig(FlatBufferBuilder builder, int validateConfigOffset)
	{
		builder.AddOffset(8, validateConfigOffset, 0);
	}

	public static void AddIsClientEditable(FlatBufferBuilder builder, bool isClientEditable)
	{
		builder.AddBool(9, isClientEditable, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IVarDefine> EndIVarDefine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarDefine>(builder.EndTable());
	}

	public IVarDefineT UnPack()
	{
		IVarDefineT varDefineT = new IVarDefineT();
		UnPackTo(varDefineT);
		return varDefineT;
	}

	public void UnPackTo(IVarDefineT _o)
	{
		_o.Name = Name;
		_o.Type = Type;
		_o.Value = new TVarValueUnion();
		_o.Value.Type = ValueType;
		switch (ValueType)
		{
		case TVarValue.BooleanValue:
			_o.Value.Value = (this.Value<BooleanValue>().HasValue ? this.Value<BooleanValue>().Value.UnPack() : null);
			break;
		case TVarValue.IntValue:
			_o.Value.Value = (this.Value<IntValue>().HasValue ? this.Value<IntValue>().Value.UnPack() : null);
			break;
		case TVarValue.FloatValue:
			_o.Value.Value = (this.Value<FloatValue>().HasValue ? this.Value<FloatValue>().Value.UnPack() : null);
			break;
		case TVarValue.StringValue:
			_o.Value.Value = (this.Value<StringValue>().HasValue ? this.Value<StringValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestStateValue:
			_o.Value.Value = (this.Value<QuestStateValue>().HasValue ? this.Value<QuestStateValue>().Value.UnPack() : null);
			break;
		case TVarValue.EntityValue:
			_o.Value.Value = (this.Value<EntityValue>().HasValue ? this.Value<EntityValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestValue:
			_o.Value.Value = (this.Value<QuestValue>().HasValue ? this.Value<QuestValue>().Value.UnPack() : null);
			break;
		case TVarValue.PrefabValue:
			_o.Value.Value = (this.Value<PrefabValue>().HasValue ? this.Value<PrefabValue>().Value.UnPack() : null);
			break;
		case TVarValue.TransformValue:
			_o.Value.Value = (this.Value<TransformValue>().HasValue ? this.Value<TransformValue>().Value.UnPack() : null);
			break;
		}
		_o.Access = Access;
		_o.IsIgnoreOnRollBack = IsIgnoreOnRollBack;
		_o.IsClient = IsClient;
		_o.ValidateConfig = new TVarValidateConfigUnion();
		_o.ValidateConfig.Type = ValidateConfigType;
		switch (ValidateConfigType)
		{
		case TVarValidateConfig.IVarBooleanValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarBooleanValidateConfig>().HasValue ? this.ValidateConfig<IVarBooleanValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarEntityValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarEntityValidateConfig>().HasValue ? this.ValidateConfig<IVarEntityValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarFloatValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarFloatValidateConfig>().HasValue ? this.ValidateConfig<IVarFloatValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarIntValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarIntValidateConfig>().HasValue ? this.ValidateConfig<IVarIntValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarPrefabValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarPrefabValidateConfig>().HasValue ? this.ValidateConfig<IVarPrefabValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarQuestStateValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarQuestStateValidateConfig>().HasValue ? this.ValidateConfig<IVarQuestStateValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarQuestValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarQuestValidateConfig>().HasValue ? this.ValidateConfig<IVarQuestValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarStringValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarStringValidateConfig>().HasValue ? this.ValidateConfig<IVarStringValidateConfig>().Value.UnPack() : null);
			break;
		case TVarValidateConfig.IVarTransformValidateConfig:
			_o.ValidateConfig.Value = (this.ValidateConfig<IVarTransformValidateConfig>().HasValue ? this.ValidateConfig<IVarTransformValidateConfig>().Value.UnPack() : null);
			break;
		}
		_o.IsClientEditable = IsClientEditable;
		_o.NullMask = NullMask;
	}

	public static Offset<IVarDefine> Pack(FlatBufferBuilder builder, IVarDefineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		TVarValue value_type = ((_o.Value != null) ? _o.Value.Type : TVarValue.NONE);
		int valueOffset = ((_o.Value != null) ? TVarValueUnion.Pack(builder, _o.Value) : 0);
		TVarValidateConfig validateConfig_type = ((_o.ValidateConfig != null) ? _o.ValidateConfig.Type : TVarValidateConfig.NONE);
		int validateConfigOffset = ((_o.ValidateConfig != null) ? TVarValidateConfigUnion.Pack(builder, _o.ValidateConfig) : 0);
		return CreateIVarDefine(builder, nameOffset, _o.Type, value_type, valueOffset, _o.Access, _o.IsIgnoreOnRollBack, _o.IsClient, validateConfig_type, validateConfigOffset, _o.IsClientEditable, _o.NullMask);
	}
}
