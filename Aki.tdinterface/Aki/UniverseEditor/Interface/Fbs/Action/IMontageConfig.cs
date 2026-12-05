using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMontageConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMontageConfigType.Asset;
			}
			return (EMontageConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMontageConfig GetRootAsIMontageConfig(ByteBuffer _bb)
	{
		return GetRootAsIMontageConfig(_bb, default);
	}

	public static IMontageConfig GetRootAsIMontageConfig(ByteBuffer _bb, IMontageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMontageConfig> CreateIMontageConfig(FlatBufferBuilder builder, EMontageConfigType Type = EMontageConfigType.Asset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMontageConfig(builder);
	}

	public static void StartIMontageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMontageConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMontageConfig> EndIMontageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageConfig>(builder.EndTable());
	}

	public IMontageConfigT UnPack()
	{
		IMontageConfigT montageConfigT = new IMontageConfigT();
		UnPackTo(montageConfigT);
		return montageConfigT;
	}

	public void UnPackTo(IMontageConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMontageConfig> Pack(FlatBufferBuilder builder, IMontageConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMontageConfig(builder, _o.Type);
	}
}
