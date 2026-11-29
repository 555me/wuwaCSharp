using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckPlayerBattleAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBattleAttribute Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBattleAttribute.Player;
			}
			return (ETargetBattleAttribute)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHealthAttributeToTarget? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHealthAttributeToTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerBattleAttribute GetRootAsICheckPlayerBattleAttribute(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerBattleAttribute(_bb, default);
	}

	public static ICheckPlayerBattleAttribute GetRootAsICheckPlayerBattleAttribute(ByteBuffer _bb, ICheckPlayerBattleAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerBattleAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerBattleAttribute> CreateICheckPlayerBattleAttribute(FlatBufferBuilder builder, ETargetBattleAttribute Type = ETargetBattleAttribute.Player, Offset<IHealthAttributeToTarget> OptionOffset = default(Offset<IHealthAttributeToTarget>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddType(builder, Type);
		return EndICheckPlayerBattleAttribute(builder);
	}

	public static void StartICheckPlayerBattleAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetBattleAttribute type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IHealthAttributeToTarget> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionOffset.Value, 0);
	}

	public static Offset<ICheckPlayerBattleAttribute> EndICheckPlayerBattleAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerBattleAttribute>(builder.EndTable());
	}

	public ICheckPlayerBattleAttributeT UnPack()
	{
		ICheckPlayerBattleAttributeT checkPlayerBattleAttributeT = new ICheckPlayerBattleAttributeT();
		UnPackTo(checkPlayerBattleAttributeT);
		return checkPlayerBattleAttributeT;
	}

	public void UnPackTo(ICheckPlayerBattleAttributeT _o)
	{
		_o.Type = Type;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
	}

	public static Offset<ICheckPlayerBattleAttribute> Pack(FlatBufferBuilder builder, ICheckPlayerBattleAttributeT _o)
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
		Offset<IHealthAttributeToTarget> optionOffset = ((_o.Option == null) ? default(Offset<IHealthAttributeToTarget>) : IHealthAttributeToTarget.Pack(builder, _o.Option));
		return CreateICheckPlayerBattleAttribute(builder, _o.Type, optionOffset);
	}
}
