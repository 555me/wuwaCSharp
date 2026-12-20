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
}
