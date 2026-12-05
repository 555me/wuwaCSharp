using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerAirBubbleEnabled : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillConditionType.PlayerAirBubbleEnabled;
			}
			return (EExploreSkillConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnabled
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

	public static ICheckPlayerAirBubbleEnabled GetRootAsICheckPlayerAirBubbleEnabled(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerAirBubbleEnabled(_bb, default);
	}

	public static ICheckPlayerAirBubbleEnabled GetRootAsICheckPlayerAirBubbleEnabled(ByteBuffer _bb, ICheckPlayerAirBubbleEnabled obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerAirBubbleEnabled __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerAirBubbleEnabled> CreateICheckPlayerAirBubbleEnabled(FlatBufferBuilder builder, EExploreSkillConditionType Type = EExploreSkillConditionType.PlayerAirBubbleEnabled, bool IsEnabled = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsEnabled(builder, IsEnabled);
		AddType(builder, Type);
		return EndICheckPlayerAirBubbleEnabled(builder);
	}

	public static void StartICheckPlayerAirBubbleEnabled(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsEnabled(FlatBufferBuilder builder, bool isEnabled)
	{
		builder.AddBool(1, isEnabled, false);
	}

	public static Offset<ICheckPlayerAirBubbleEnabled> EndICheckPlayerAirBubbleEnabled(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerAirBubbleEnabled>(builder.EndTable());
	}

	public ICheckPlayerAirBubbleEnabledT UnPack()
	{
		ICheckPlayerAirBubbleEnabledT checkPlayerAirBubbleEnabledT = new ICheckPlayerAirBubbleEnabledT();
		UnPackTo(checkPlayerAirBubbleEnabledT);
		return checkPlayerAirBubbleEnabledT;
	}

	public void UnPackTo(ICheckPlayerAirBubbleEnabledT _o)
	{
		_o.Type = Type;
		_o.IsEnabled = IsEnabled;
	}

	public static Offset<ICheckPlayerAirBubbleEnabled> Pack(FlatBufferBuilder builder, ICheckPlayerAirBubbleEnabledT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerAirBubbleEnabled(builder, _o.Type, _o.IsEnabled);
	}
}
