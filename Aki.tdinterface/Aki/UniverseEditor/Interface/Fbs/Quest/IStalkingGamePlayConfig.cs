using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IStalkingGamePlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialGamePlayConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return (ESpecialGamePlayConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStalkingGamePlayConfig GetRootAsIStalkingGamePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIStalkingGamePlayConfig(_bb, default);
	}

	public static IStalkingGamePlayConfig GetRootAsIStalkingGamePlayConfig(ByteBuffer _bb, IStalkingGamePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStalkingGamePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStalkingGamePlayConfig> CreateIStalkingGamePlayConfig(FlatBufferBuilder builder, ESpecialGamePlayConfigType Type = ESpecialGamePlayConfigType.Stalking)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStalkingGamePlayConfig(builder);
	}

	public static void StartIStalkingGamePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialGamePlayConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStalkingGamePlayConfig> EndIStalkingGamePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStalkingGamePlayConfig>(builder.EndTable());
	}

	public IStalkingGamePlayConfigT UnPack()
	{
		IStalkingGamePlayConfigT stalkingGamePlayConfigT = new IStalkingGamePlayConfigT();
		UnPackTo(stalkingGamePlayConfigT);
		return stalkingGamePlayConfigT;
	}

	public void UnPackTo(IStalkingGamePlayConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStalkingGamePlayConfig> Pack(FlatBufferBuilder builder, IStalkingGamePlayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStalkingGamePlayConfig(builder, _o.Type);
	}
}
