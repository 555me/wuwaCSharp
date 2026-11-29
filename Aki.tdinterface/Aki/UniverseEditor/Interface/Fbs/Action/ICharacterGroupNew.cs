using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterGroupNew : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharacterId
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

	public bool IsAiCharacter
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterGroupNew GetRootAsICharacterGroupNew(ByteBuffer _bb)
	{
		return GetRootAsICharacterGroupNew(_bb, default);
	}

	public static ICharacterGroupNew GetRootAsICharacterGroupNew(ByteBuffer _bb, ICharacterGroupNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterGroupNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterGroupNew> CreateICharacterGroupNew(FlatBufferBuilder builder, int CharacterId = 0, bool IsAiCharacter = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCharacterId(builder, CharacterId);
		AddIsAiCharacter(builder, IsAiCharacter);
		return EndICharacterGroupNew(builder);
	}

	public static void StartICharacterGroupNew(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCharacterId(FlatBufferBuilder builder, int characterId)
	{
		builder.AddInt(0, characterId, 0);
	}

	public static void AddIsAiCharacter(FlatBufferBuilder builder, bool isAiCharacter)
	{
		builder.AddBool(1, isAiCharacter, false);
	}

	public static Offset<ICharacterGroupNew> EndICharacterGroupNew(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterGroupNew>(builder.EndTable());
	}

	public ICharacterGroupNewT UnPack()
	{
		ICharacterGroupNewT characterGroupNewT = new ICharacterGroupNewT();
		UnPackTo(characterGroupNewT);
		return characterGroupNewT;
	}

	public void UnPackTo(ICharacterGroupNewT _o)
	{
		_o.CharacterId = CharacterId;
		_o.IsAiCharacter = IsAiCharacter;
	}

	public static Offset<ICharacterGroupNew> Pack(FlatBufferBuilder builder, ICharacterGroupNewT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICharacterGroupNew(builder, _o.CharacterId, _o.IsAiCharacter);
	}
}
