using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatchConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMatchType.Player;
			}
			return (EEntityMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityMatchConfig GetRootAsIEntityMatchConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatchConfig(_bb, default);
	}

	public static IEntityMatchConfig GetRootAsIEntityMatchConfig(ByteBuffer _bb, IEntityMatchConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatchConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityMatchConfig> CreateIEntityMatchConfig(FlatBufferBuilder builder, EEntityMatchType Type = EEntityMatchType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEntityMatchConfig(builder);
	}

	public static void StartIEntityMatchConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityMatchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEntityMatchConfig> EndIEntityMatchConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityMatchConfig>(builder.EndTable());
	}

	public IEntityMatchConfigT UnPack()
	{
		IEntityMatchConfigT entityMatchConfigT = new IEntityMatchConfigT();
		UnPackTo(entityMatchConfigT);
		return entityMatchConfigT;
	}

	public void UnPackTo(IEntityMatchConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEntityMatchConfig> Pack(FlatBufferBuilder builder, IEntityMatchConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityMatchConfig(builder, _o.Type);
	}
}
