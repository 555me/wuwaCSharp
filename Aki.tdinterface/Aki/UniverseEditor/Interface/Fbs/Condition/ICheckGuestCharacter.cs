using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckGuestCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GuestCharacterId
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ICheckGuestCharacter GetRootAsICheckGuestCharacter(ByteBuffer _bb)
	{
		return GetRootAsICheckGuestCharacter(_bb, default);
	}

	public static ICheckGuestCharacter GetRootAsICheckGuestCharacter(ByteBuffer _bb, ICheckGuestCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckGuestCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckGuestCharacter> CreateICheckGuestCharacter(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int GuestCharacterId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGuestCharacterId(builder, GuestCharacterId);
		AddType(builder, Type);
		return EndICheckGuestCharacter(builder);
	}

	public static void StartICheckGuestCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGuestCharacterId(FlatBufferBuilder builder, int guestCharacterId)
	{
		builder.AddInt(1, guestCharacterId, 0);
	}

	public static Offset<ICheckGuestCharacter> EndICheckGuestCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckGuestCharacter>(builder.EndTable());
	}

	public ICheckGuestCharacterT UnPack()
	{
		ICheckGuestCharacterT checkGuestCharacterT = new ICheckGuestCharacterT();
		UnPackTo(checkGuestCharacterT);
		return checkGuestCharacterT;
	}

	public void UnPackTo(ICheckGuestCharacterT _o)
	{
		_o.Type = Type;
		_o.GuestCharacterId = GuestCharacterId;
	}

	public static Offset<ICheckGuestCharacter> Pack(FlatBufferBuilder builder, ICheckGuestCharacterT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckGuestCharacter(builder, _o.Type, _o.GuestCharacterId);
	}
}
