using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoleTowerPrefabConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECreatePrefabType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECreatePrefabType.PrefabId;
			}
			return (ECreatePrefabType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTowerPrefabConfig GetRootAsIRoleTowerPrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerPrefabConfig(_bb, default);
	}

	public static IRoleTowerPrefabConfig GetRootAsIRoleTowerPrefabConfig(ByteBuffer _bb, IRoleTowerPrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerPrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerPrefabConfig> CreateIRoleTowerPrefabConfig(FlatBufferBuilder builder, ECreatePrefabType Type = ECreatePrefabType.PrefabId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerPrefabConfig(builder);
	}

	public static void StartIRoleTowerPrefabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECreatePrefabType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerPrefabConfig> EndIRoleTowerPrefabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerPrefabConfig>(builder.EndTable());
	}

	public IRoleTowerPrefabConfigT UnPack()
	{
		IRoleTowerPrefabConfigT roleTowerPrefabConfigT = new IRoleTowerPrefabConfigT();
		UnPackTo(roleTowerPrefabConfigT);
		return roleTowerPrefabConfigT;
	}

	public void UnPackTo(IRoleTowerPrefabConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerPrefabConfig> Pack(FlatBufferBuilder builder, IRoleTowerPrefabConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerPrefabConfig(builder, _o.Type);
	}
}
