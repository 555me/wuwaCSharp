using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerCanJoinRogue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckPlayerCanJoinActivityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckPlayerCanJoinActivityType.Rogue;
			}
			return (ECheckPlayerCanJoinActivityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool CanJoin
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

	public ERogueThemeType RogueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERogueThemeType.ZhongQu;
			}
			return (ERogueThemeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerCanJoinRogue GetRootAsICheckPlayerCanJoinRogue(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerCanJoinRogue(_bb, default);
	}

	public static ICheckPlayerCanJoinRogue GetRootAsICheckPlayerCanJoinRogue(ByteBuffer _bb, ICheckPlayerCanJoinRogue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerCanJoinRogue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerCanJoinRogue> CreateICheckPlayerCanJoinRogue(FlatBufferBuilder builder, ECheckPlayerCanJoinActivityType Type = ECheckPlayerCanJoinActivityType.Rogue, bool CanJoin = false, ERogueThemeType RogueType = ERogueThemeType.ZhongQu)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRogueType(builder, RogueType);
		AddCanJoin(builder, CanJoin);
		AddType(builder, Type);
		return EndICheckPlayerCanJoinRogue(builder);
	}

	public static void StartICheckPlayerCanJoinRogue(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckPlayerCanJoinActivityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCanJoin(FlatBufferBuilder builder, bool canJoin)
	{
		builder.AddBool(1, canJoin, false);
	}

	public static void AddRogueType(FlatBufferBuilder builder, ERogueThemeType rogueType)
	{
		builder.AddByte(2, (byte)rogueType, (byte)0);
	}

	public static Offset<ICheckPlayerCanJoinRogue> EndICheckPlayerCanJoinRogue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerCanJoinRogue>(builder.EndTable());
	}

	public ICheckPlayerCanJoinRogueT UnPack()
	{
		ICheckPlayerCanJoinRogueT checkPlayerCanJoinRogueT = new ICheckPlayerCanJoinRogueT();
		UnPackTo(checkPlayerCanJoinRogueT);
		return checkPlayerCanJoinRogueT;
	}

	public void UnPackTo(ICheckPlayerCanJoinRogueT _o)
	{
		_o.Type = Type;
		_o.CanJoin = CanJoin;
		_o.RogueType = RogueType;
	}

	public static Offset<ICheckPlayerCanJoinRogue> Pack(FlatBufferBuilder builder, ICheckPlayerCanJoinRogueT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerCanJoinRogue(builder, _o.Type, _o.CanJoin, _o.RogueType);
	}
}
