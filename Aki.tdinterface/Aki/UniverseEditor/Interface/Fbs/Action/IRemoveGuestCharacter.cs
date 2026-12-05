using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveGuestCharacter : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveGuestCharacter GetRootAsIRemoveGuestCharacter(ByteBuffer _bb)
	{
		return GetRootAsIRemoveGuestCharacter(_bb, default);
	}

	public static IRemoveGuestCharacter GetRootAsIRemoveGuestCharacter(ByteBuffer _bb, IRemoveGuestCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveGuestCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemoveGuestCharacter> CreateIRemoveGuestCharacter(FlatBufferBuilder builder, int GuestCharacterId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddGuestCharacterId(builder, GuestCharacterId);
		return EndIRemoveGuestCharacter(builder);
	}

	public static void StartIRemoveGuestCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddGuestCharacterId(FlatBufferBuilder builder, int guestCharacterId)
	{
		builder.AddInt(0, guestCharacterId, 0);
	}

	public static Offset<IRemoveGuestCharacter> EndIRemoveGuestCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveGuestCharacter>(builder.EndTable());
	}

	public IRemoveGuestCharacterT UnPack()
	{
		IRemoveGuestCharacterT removeGuestCharacterT = new IRemoveGuestCharacterT();
		UnPackTo(removeGuestCharacterT);
		return removeGuestCharacterT;
	}

	public void UnPackTo(IRemoveGuestCharacterT _o)
	{
		_o.GuestCharacterId = GuestCharacterId;
	}

	public static Offset<IRemoveGuestCharacter> Pack(FlatBufferBuilder builder, IRemoveGuestCharacterT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRemoveGuestCharacter(builder, _o.GuestCharacterId);
	}
}
