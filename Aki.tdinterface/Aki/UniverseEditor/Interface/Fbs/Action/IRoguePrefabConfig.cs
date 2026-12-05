using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoguePrefabConfig : IFlatbufferObject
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

	public int Index
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoguePrefabConfig GetRootAsIRoguePrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsIRoguePrefabConfig(_bb, default);
	}

	public static IRoguePrefabConfig GetRootAsIRoguePrefabConfig(ByteBuffer _bb, IRoguePrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoguePrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoguePrefabConfig> CreateIRoguePrefabConfig(FlatBufferBuilder builder, ECreatePrefabType Type = ECreatePrefabType.PrefabId, int Index = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, Index);
		AddType(builder, Type);
		return EndIRoguePrefabConfig(builder);
	}

	public static void StartIRoguePrefabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECreatePrefabType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(1, index, 0);
	}

	public static Offset<IRoguePrefabConfig> EndIRoguePrefabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoguePrefabConfig>(builder.EndTable());
	}

	public IRoguePrefabConfigT UnPack()
	{
		IRoguePrefabConfigT roguePrefabConfigT = new IRoguePrefabConfigT();
		UnPackTo(roguePrefabConfigT);
		return roguePrefabConfigT;
	}

	public void UnPackTo(IRoguePrefabConfigT _o)
	{
		_o.Type = Type;
		_o.Index = Index;
	}

	public static Offset<IRoguePrefabConfig> Pack(FlatBufferBuilder builder, IRoguePrefabConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoguePrefabConfig(builder, _o.Type, _o.Index);
	}
}
