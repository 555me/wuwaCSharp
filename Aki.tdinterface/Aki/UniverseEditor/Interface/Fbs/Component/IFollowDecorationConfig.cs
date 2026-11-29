using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowDecorationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowDecorationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowDecorationType.Chair;
			}
			return (EFollowDecorationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowDecorationConfig GetRootAsIFollowDecorationConfig(ByteBuffer _bb)
	{
		return GetRootAsIFollowDecorationConfig(_bb, default);
	}

	public static IFollowDecorationConfig GetRootAsIFollowDecorationConfig(ByteBuffer _bb, IFollowDecorationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowDecorationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowDecorationConfig> CreateIFollowDecorationConfig(FlatBufferBuilder builder, EFollowDecorationType Type = EFollowDecorationType.Chair)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowDecorationConfig(builder);
	}

	public static void StartIFollowDecorationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowDecorationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowDecorationConfig> EndIFollowDecorationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowDecorationConfig>(builder.EndTable());
	}

	public IFollowDecorationConfigT UnPack()
	{
		IFollowDecorationConfigT followDecorationConfigT = new IFollowDecorationConfigT();
		UnPackTo(followDecorationConfigT);
		return followDecorationConfigT;
	}

	public void UnPackTo(IFollowDecorationConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowDecorationConfig> Pack(FlatBufferBuilder builder, IFollowDecorationConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowDecorationConfig(builder, _o.Type);
	}
}
