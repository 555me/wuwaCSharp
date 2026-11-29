using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IExploreSkillCondition : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillCondition GetRootAsIExploreSkillCondition(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillCondition(_bb, default);
	}

	public static IExploreSkillCondition GetRootAsIExploreSkillCondition(ByteBuffer _bb, IExploreSkillCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillCondition> CreateIExploreSkillCondition(FlatBufferBuilder builder, EExploreSkillConditionType Type = EExploreSkillConditionType.PlayerAirBubbleEnabled)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExploreSkillCondition(builder);
	}

	public static void StartIExploreSkillCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExploreSkillCondition> EndIExploreSkillCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillCondition>(builder.EndTable());
	}

	public IExploreSkillConditionT UnPack()
	{
		IExploreSkillConditionT exploreSkillConditionT = new IExploreSkillConditionT();
		UnPackTo(exploreSkillConditionT);
		return exploreSkillConditionT;
	}

	public void UnPackTo(IExploreSkillConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExploreSkillCondition> Pack(FlatBufferBuilder builder, IExploreSkillConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreSkillCondition(builder, _o.Type);
	}
}
