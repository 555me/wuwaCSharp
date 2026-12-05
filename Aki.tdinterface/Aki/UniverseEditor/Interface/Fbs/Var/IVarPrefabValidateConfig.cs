using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarPrefabValidateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVarPrefabValidateConfig GetRootAsIVarPrefabValidateConfig(ByteBuffer _bb)
	{
		return GetRootAsIVarPrefabValidateConfig(_bb, default);
	}

	public static IVarPrefabValidateConfig GetRootAsIVarPrefabValidateConfig(ByteBuffer _bb, IVarPrefabValidateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarPrefabValidateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVarPrefabValidateConfig> CreateIVarPrefabValidateConfig(FlatBufferBuilder builder, EVar Type = EVar.Boolean)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVarPrefabValidateConfig(builder);
	}

	public static void StartIVarPrefabValidateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVarPrefabValidateConfig> EndIVarPrefabValidateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarPrefabValidateConfig>(builder.EndTable());
	}

	public IVarPrefabValidateConfigT UnPack()
	{
		IVarPrefabValidateConfigT varPrefabValidateConfigT = new IVarPrefabValidateConfigT();
		UnPackTo(varPrefabValidateConfigT);
		return varPrefabValidateConfigT;
	}

	public void UnPackTo(IVarPrefabValidateConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVarPrefabValidateConfig> Pack(FlatBufferBuilder builder, IVarPrefabValidateConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVarPrefabValidateConfig(builder, _o.Type);
	}
}
