using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerHandInHandInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHandInHandInitiatorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHandInHandInitiatorType.Player;
			}
			return (EHandInHandInitiatorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerHandInHandInitiator GetRootAsIPlayerHandInHandInitiator(ByteBuffer _bb)
	{
		return GetRootAsIPlayerHandInHandInitiator(_bb, default);
	}

	public static IPlayerHandInHandInitiator GetRootAsIPlayerHandInHandInitiator(ByteBuffer _bb, IPlayerHandInHandInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerHandInHandInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerHandInHandInitiator> CreateIPlayerHandInHandInitiator(FlatBufferBuilder builder, EHandInHandInitiatorType Type = EHandInHandInitiatorType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerHandInHandInitiator(builder);
	}

	public static void StartIPlayerHandInHandInitiator(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHandInHandInitiatorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerHandInHandInitiator> EndIPlayerHandInHandInitiator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerHandInHandInitiator>(builder.EndTable());
	}

	public IPlayerHandInHandInitiatorT UnPack()
	{
		IPlayerHandInHandInitiatorT playerHandInHandInitiatorT = new IPlayerHandInHandInitiatorT();
		UnPackTo(playerHandInHandInitiatorT);
		return playerHandInHandInitiatorT;
	}

	public void UnPackTo(IPlayerHandInHandInitiatorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerHandInHandInitiator> Pack(FlatBufferBuilder builder, IPlayerHandInHandInitiatorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerHandInHandInitiator(builder, _o.Type);
	}
}
