using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadResourcePhantomCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERemovePreloadResourceObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return (ERemovePreloadResourceObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public IDelayRemoveAfterSkillFinish? DelayReMove
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDelayRemoveAfterSkillFinish).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemovePreloadResourcePhantomCharacter GetRootAsIRemovePreloadResourcePhantomCharacter(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadResourcePhantomCharacter(_bb, default);
	}

	public static IRemovePreloadResourcePhantomCharacter GetRootAsIRemovePreloadResourcePhantomCharacter(ByteBuffer _bb, IRemovePreloadResourcePhantomCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadResourcePhantomCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemovePreloadResourcePhantomCharacter> CreateIRemovePreloadResourcePhantomCharacter(FlatBufferBuilder builder, ERemovePreloadResourceObjectType Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter, int Id = 0, Offset<IDelayRemoveAfterSkillFinish> DelayReMoveOffset = default(Offset<IDelayRemoveAfterSkillFinish>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDelayReMove(builder, DelayReMoveOffset);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIRemovePreloadResourcePhantomCharacter(builder);
	}

	public static void StartIRemovePreloadResourcePhantomCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddDelayReMove(FlatBufferBuilder builder, Offset<IDelayRemoveAfterSkillFinish> delayReMoveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, delayReMoveOffset.Value, 0);
	}

	public static Offset<IRemovePreloadResourcePhantomCharacter> EndIRemovePreloadResourcePhantomCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadResourcePhantomCharacter>(builder.EndTable());
	}

	public IRemovePreloadResourcePhantomCharacterT UnPack()
	{
		IRemovePreloadResourcePhantomCharacterT removePreloadResourcePhantomCharacterT = new IRemovePreloadResourcePhantomCharacterT();
		UnPackTo(removePreloadResourcePhantomCharacterT);
		return removePreloadResourcePhantomCharacterT;
	}

	public void UnPackTo(IRemovePreloadResourcePhantomCharacterT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.DelayReMove = (DelayReMove.HasValue ? DelayReMove.Value.UnPack() : null);
	}

	public static Offset<IRemovePreloadResourcePhantomCharacter> Pack(FlatBufferBuilder builder, IRemovePreloadResourcePhantomCharacterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDelayRemoveAfterSkillFinish> delayReMoveOffset = ((_o.DelayReMove == null) ? default(Offset<IDelayRemoveAfterSkillFinish>) : IDelayRemoveAfterSkillFinish.Pack(builder, _o.DelayReMove));
		return CreateIRemovePreloadResourcePhantomCharacter(builder, _o.Type, _o.Id, delayReMoveOffset);
	}
}
