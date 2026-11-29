using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsPlayerHoldingHands : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsPlayerHoldingHands GetRootAsICheckIsPlayerHoldingHands(ByteBuffer _bb)
	{
		return GetRootAsICheckIsPlayerHoldingHands(_bb, default);
	}

	public static ICheckIsPlayerHoldingHands GetRootAsICheckIsPlayerHoldingHands(ByteBuffer _bb, ICheckIsPlayerHoldingHands obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsPlayerHoldingHands __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsPlayerHoldingHands> CreateICheckIsPlayerHoldingHands(FlatBufferBuilder builder, ECheckHoldingHandsCharacter Type = ECheckHoldingHandsCharacter.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckIsPlayerHoldingHands(builder);
	}

	public static void StartICheckIsPlayerHoldingHands(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckHoldingHandsCharacter type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckIsPlayerHoldingHands> EndICheckIsPlayerHoldingHands(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsPlayerHoldingHands>(builder.EndTable());
	}

	public ICheckIsPlayerHoldingHandsT UnPack()
	{
		ICheckIsPlayerHoldingHandsT checkIsPlayerHoldingHandsT = new ICheckIsPlayerHoldingHandsT();
		UnPackTo(checkIsPlayerHoldingHandsT);
		return checkIsPlayerHoldingHandsT;
	}

	public void UnPackTo(ICheckIsPlayerHoldingHandsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckIsPlayerHoldingHands> Pack(FlatBufferBuilder builder, ICheckIsPlayerHoldingHandsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsPlayerHoldingHands(builder, _o.Type);
	}
}
