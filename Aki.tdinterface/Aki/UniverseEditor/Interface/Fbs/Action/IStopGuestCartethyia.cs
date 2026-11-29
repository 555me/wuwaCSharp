using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopGuestCartethyia : IFlatbufferObject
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

	public static IStopGuestCartethyia GetRootAsIStopGuestCartethyia(ByteBuffer _bb)
	{
		return GetRootAsIStopGuestCartethyia(_bb, default);
	}

	public static IStopGuestCartethyia GetRootAsIStopGuestCartethyia(ByteBuffer _bb, IStopGuestCartethyia obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopGuestCartethyia __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopGuestCartethyia> CreateIStopGuestCartethyia(FlatBufferBuilder builder, EGuestUiAnimationType Type = EGuestUiAnimationType.GuestCartethyia)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStopGuestCartethyia(builder);
	}

	public static void StartIStopGuestCartethyia(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGuestUiAnimationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStopGuestCartethyia> EndIStopGuestCartethyia(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopGuestCartethyia>(builder.EndTable());
	}

	public IStopGuestCartethyiaT UnPack()
	{
		IStopGuestCartethyiaT stopGuestCartethyiaT = new IStopGuestCartethyiaT();
		UnPackTo(stopGuestCartethyiaT);
		return stopGuestCartethyiaT;
	}

	public void UnPackTo(IStopGuestCartethyiaT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStopGuestCartethyia> Pack(FlatBufferBuilder builder, IStopGuestCartethyiaT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStopGuestCartethyia(builder, _o.Type);
	}
}
