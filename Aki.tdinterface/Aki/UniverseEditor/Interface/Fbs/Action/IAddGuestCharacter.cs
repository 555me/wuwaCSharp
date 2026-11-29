using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddGuestCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GuestCharacterId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IActiveRange? ActiveRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActiveRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAddGuestCharacter GetRootAsIAddGuestCharacter(ByteBuffer _bb)
	{
		return GetRootAsIAddGuestCharacter(_bb, default);
	}

	public static IAddGuestCharacter GetRootAsIAddGuestCharacter(ByteBuffer _bb, IAddGuestCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddGuestCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddGuestCharacter> CreateIAddGuestCharacter(FlatBufferBuilder builder, int GuestCharacterId = 0, Offset<IActiveRange> ActiveRangeOffset = default(Offset<IActiveRange>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActiveRange(builder, ActiveRangeOffset);
		AddGuestCharacterId(builder, GuestCharacterId);
		return EndIAddGuestCharacter(builder);
	}

	public static void StartIAddGuestCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGuestCharacterId(FlatBufferBuilder builder, int guestCharacterId)
	{
		builder.AddInt(0, guestCharacterId, 0);
	}

	public static void AddActiveRange(FlatBufferBuilder builder, Offset<IActiveRange> activeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, activeRangeOffset.Value, 0);
	}

	public static Offset<IAddGuestCharacter> EndIAddGuestCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddGuestCharacter>(builder.EndTable());
	}

	public IAddGuestCharacterT UnPack()
	{
		IAddGuestCharacterT addGuestCharacterT = new IAddGuestCharacterT();
		UnPackTo(addGuestCharacterT);
		return addGuestCharacterT;
	}

	public void UnPackTo(IAddGuestCharacterT _o)
	{
		_o.GuestCharacterId = GuestCharacterId;
		_o.ActiveRange = (ActiveRange.HasValue ? ActiveRange.Value.UnPack() : null);
	}

	public static Offset<IAddGuestCharacter> Pack(FlatBufferBuilder builder, IAddGuestCharacterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActiveRange> activeRangeOffset = ((_o.ActiveRange == null) ? default(Offset<IActiveRange>) : IActiveRange.Pack(builder, _o.ActiveRange));
		return CreateIAddGuestCharacter(builder, _o.GuestCharacterId, activeRangeOffset);
	}
}
