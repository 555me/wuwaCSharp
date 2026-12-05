using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayGuestCartethyia : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGuestUiAnimationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGuestUiAnimationType.GuestCartethyia;
			}
			return (EGuestUiAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayGuestCartethyia GetRootAsIPlayGuestCartethyia(ByteBuffer _bb)
	{
		return GetRootAsIPlayGuestCartethyia(_bb, default);
	}

	public static IPlayGuestCartethyia GetRootAsIPlayGuestCartethyia(ByteBuffer _bb, IPlayGuestCartethyia obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayGuestCartethyia __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayGuestCartethyia> CreateIPlayGuestCartethyia(FlatBufferBuilder builder, EGuestUiAnimationType Type = EGuestUiAnimationType.GuestCartethyia)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayGuestCartethyia(builder);
	}

	public static void StartIPlayGuestCartethyia(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGuestUiAnimationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayGuestCartethyia> EndIPlayGuestCartethyia(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayGuestCartethyia>(builder.EndTable());
	}

	public IPlayGuestCartethyiaT UnPack()
	{
		IPlayGuestCartethyiaT playGuestCartethyiaT = new IPlayGuestCartethyiaT();
		UnPackTo(playGuestCartethyiaT);
		return playGuestCartethyiaT;
	}

	public void UnPackTo(IPlayGuestCartethyiaT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayGuestCartethyia> Pack(FlatBufferBuilder builder, IPlayGuestCartethyiaT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayGuestCartethyia(builder, _o.Type);
	}
}
