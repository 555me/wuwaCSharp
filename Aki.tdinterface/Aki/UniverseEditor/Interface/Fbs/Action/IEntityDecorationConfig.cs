using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityDecorationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityDecorationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityDecorationType.Add;
			}
			return (EEntityDecorationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityDecorationConfig GetRootAsIEntityDecorationConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityDecorationConfig(_bb, default);
	}

	public static IEntityDecorationConfig GetRootAsIEntityDecorationConfig(ByteBuffer _bb, IEntityDecorationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDecorationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityDecorationConfig> CreateIEntityDecorationConfig(FlatBufferBuilder builder, EEntityDecorationType Type = EEntityDecorationType.Add)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEntityDecorationConfig(builder);
	}

	public static void StartIEntityDecorationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityDecorationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEntityDecorationConfig> EndIEntityDecorationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDecorationConfig>(builder.EndTable());
	}

	public IEntityDecorationConfigT UnPack()
	{
		IEntityDecorationConfigT entityDecorationConfigT = new IEntityDecorationConfigT();
		UnPackTo(entityDecorationConfigT);
		return entityDecorationConfigT;
	}

	public void UnPackTo(IEntityDecorationConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEntityDecorationConfig> Pack(FlatBufferBuilder builder, IEntityDecorationConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityDecorationConfig(builder, _o.Type);
	}
}
