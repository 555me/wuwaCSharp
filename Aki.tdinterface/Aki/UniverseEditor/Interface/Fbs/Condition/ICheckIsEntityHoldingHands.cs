using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsEntityHoldingHands : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckHoldingHandsCharacter Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckHoldingHandsCharacter.Player;
			}
			return (ECheckHoldingHandsCharacter)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public static ICheckIsEntityHoldingHands GetRootAsICheckIsEntityHoldingHands(ByteBuffer _bb)
	{
		return GetRootAsICheckIsEntityHoldingHands(_bb, default);
	}

	public static ICheckIsEntityHoldingHands GetRootAsICheckIsEntityHoldingHands(ByteBuffer _bb, ICheckIsEntityHoldingHands obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsEntityHoldingHands __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsEntityHoldingHands> CreateICheckIsEntityHoldingHands(FlatBufferBuilder builder, ECheckHoldingHandsCharacter Type = ECheckHoldingHandsCharacter.Player, int EntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndICheckIsEntityHoldingHands(builder);
	}

	public static void StartICheckIsEntityHoldingHands(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckHoldingHandsCharacter type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static Offset<ICheckIsEntityHoldingHands> EndICheckIsEntityHoldingHands(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsEntityHoldingHands>(builder.EndTable());
	}

	public ICheckIsEntityHoldingHandsT UnPack()
	{
		ICheckIsEntityHoldingHandsT checkIsEntityHoldingHandsT = new ICheckIsEntityHoldingHandsT();
		UnPackTo(checkIsEntityHoldingHandsT);
		return checkIsEntityHoldingHandsT;
	}

	public void UnPackTo(ICheckIsEntityHoldingHandsT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
	}

	public static Offset<ICheckIsEntityHoldingHands> Pack(FlatBufferBuilder builder, ICheckIsEntityHoldingHandsT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsEntityHoldingHands(builder, _o.Type, _o.EntityId);
	}
}
