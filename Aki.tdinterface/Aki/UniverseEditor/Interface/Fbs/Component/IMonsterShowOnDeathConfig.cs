using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterShowOnDeathConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterShowOnDeathType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterShowOnDeathType.Effect;
			}
			return (EMonsterShowOnDeathType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterShowOnDeathConfig GetRootAsIMonsterShowOnDeathConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterShowOnDeathConfig(_bb, default);
	}

	public static IMonsterShowOnDeathConfig GetRootAsIMonsterShowOnDeathConfig(ByteBuffer _bb, IMonsterShowOnDeathConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterShowOnDeathConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterShowOnDeathConfig> CreateIMonsterShowOnDeathConfig(FlatBufferBuilder builder, EMonsterShowOnDeathType Type = EMonsterShowOnDeathType.Effect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMonsterShowOnDeathConfig(builder);
	}

	public static void StartIMonsterShowOnDeathConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterShowOnDeathType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMonsterShowOnDeathConfig> EndIMonsterShowOnDeathConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterShowOnDeathConfig>(builder.EndTable());
	}

	public IMonsterShowOnDeathConfigT UnPack()
	{
		IMonsterShowOnDeathConfigT monsterShowOnDeathConfigT = new IMonsterShowOnDeathConfigT();
		UnPackTo(monsterShowOnDeathConfigT);
		return monsterShowOnDeathConfigT;
	}

	public void UnPackTo(IMonsterShowOnDeathConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMonsterShowOnDeathConfig> Pack(FlatBufferBuilder builder, IMonsterShowOnDeathConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterShowOnDeathConfig(builder, _o.Type);
	}
}
