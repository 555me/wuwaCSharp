using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerSlideRailEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlideRailEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlideRailEndType.Player;
			}
			return (ESlideRailEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerSlideRailEnd GetRootAsIPlayerSlideRailEnd(ByteBuffer _bb)
	{
		return GetRootAsIPlayerSlideRailEnd(_bb, default);
	}

	public static IPlayerSlideRailEnd GetRootAsIPlayerSlideRailEnd(ByteBuffer _bb, IPlayerSlideRailEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerSlideRailEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerSlideRailEnd> CreateIPlayerSlideRailEnd(FlatBufferBuilder builder, ESlideRailEndType Type = ESlideRailEndType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerSlideRailEnd(builder);
	}

	public static void StartIPlayerSlideRailEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESlideRailEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerSlideRailEnd> EndIPlayerSlideRailEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerSlideRailEnd>(builder.EndTable());
	}

	public IPlayerSlideRailEndT UnPack()
	{
		IPlayerSlideRailEndT playerSlideRailEndT = new IPlayerSlideRailEndT();
		UnPackTo(playerSlideRailEndT);
		return playerSlideRailEndT;
	}

	public void UnPackTo(IPlayerSlideRailEndT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerSlideRailEnd> Pack(FlatBufferBuilder builder, IPlayerSlideRailEndT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerSlideRailEnd(builder, _o.Type);
	}
}
