using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarEntityValidateConfig : IFlatbufferObject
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

	public static IVarEntityValidateConfig GetRootAsIVarEntityValidateConfig(ByteBuffer _bb)
	{
		return GetRootAsIVarEntityValidateConfig(_bb, default);
	}

	public static IVarEntityValidateConfig GetRootAsIVarEntityValidateConfig(ByteBuffer _bb, IVarEntityValidateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarEntityValidateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVarEntityValidateConfig> CreateIVarEntityValidateConfig(FlatBufferBuilder builder, EVar Type = EVar.Boolean)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVarEntityValidateConfig(builder);
	}

	public static void StartIVarEntityValidateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVarEntityValidateConfig> EndIVarEntityValidateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarEntityValidateConfig>(builder.EndTable());
	}

	public IVarEntityValidateConfigT UnPack()
	{
		IVarEntityValidateConfigT varEntityValidateConfigT = new IVarEntityValidateConfigT();
		UnPackTo(varEntityValidateConfigT);
		return varEntityValidateConfigT;
	}

	public void UnPackTo(IVarEntityValidateConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVarEntityValidateConfig> Pack(FlatBufferBuilder builder, IVarEntityValidateConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVarEntityValidateConfig(builder, _o.Type);
	}
}
