using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRandomPrefabConfig : IFlatbufferObject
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

	public int RandomPrefabId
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

	public static IRandomPrefabConfig GetRootAsIRandomPrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsIRandomPrefabConfig(_bb, default);
	}

	public static IRandomPrefabConfig GetRootAsIRandomPrefabConfig(ByteBuffer _bb, IRandomPrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomPrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRandomPrefabConfig> CreateIRandomPrefabConfig(FlatBufferBuilder builder, ECreatePrefabType Type = ECreatePrefabType.PrefabId, int RandomPrefabId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRandomPrefabId(builder, RandomPrefabId);
		AddType(builder, Type);
		return EndIRandomPrefabConfig(builder);
	}

	public static void StartIRandomPrefabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECreatePrefabType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRandomPrefabId(FlatBufferBuilder builder, int randomPrefabId)
	{
		builder.AddInt(1, randomPrefabId, 0);
	}

	public static Offset<IRandomPrefabConfig> EndIRandomPrefabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomPrefabConfig>(builder.EndTable());
	}

	public IRandomPrefabConfigT UnPack()
	{
		IRandomPrefabConfigT randomPrefabConfigT = new IRandomPrefabConfigT();
		UnPackTo(randomPrefabConfigT);
		return randomPrefabConfigT;
	}

	public void UnPackTo(IRandomPrefabConfigT _o)
	{
		_o.Type = Type;
		_o.RandomPrefabId = RandomPrefabId;
	}

	public static Offset<IRandomPrefabConfig> Pack(FlatBufferBuilder builder, IRandomPrefabConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRandomPrefabConfig(builder, _o.Type, _o.RandomPrefabId);
	}
}
