using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCalabashDevelopRewardCondition : IFlatbufferObject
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

	public int MonsterId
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

	public ECalabashDevelop Develop
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECalabashDevelop.None;
			}
			return (ECalabashDevelop)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckCalabashDevelopRewardCondition GetRootAsICheckCalabashDevelopRewardCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckCalabashDevelopRewardCondition(_bb, default);
	}

	public static ICheckCalabashDevelopRewardCondition GetRootAsICheckCalabashDevelopRewardCondition(ByteBuffer _bb, ICheckCalabashDevelopRewardCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCalabashDevelopRewardCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckCalabashDevelopRewardCondition> CreateICheckCalabashDevelopRewardCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int MonsterId = 0, ECalabashDevelop Develop = ECalabashDevelop.None)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMonsterId(builder, MonsterId);
		AddDevelop(builder, Develop);
		AddType(builder, Type);
		return EndICheckCalabashDevelopRewardCondition(builder);
	}

	public static void StartICheckCalabashDevelopRewardCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMonsterId(FlatBufferBuilder builder, int monsterId)
	{
		builder.AddInt(1, monsterId, 0);
	}

	public static void AddDevelop(FlatBufferBuilder builder, ECalabashDevelop develop)
	{
		builder.AddByte(2, (byte)develop, (byte)0);
	}

	public static Offset<ICheckCalabashDevelopRewardCondition> EndICheckCalabashDevelopRewardCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCalabashDevelopRewardCondition>(builder.EndTable());
	}

	public ICheckCalabashDevelopRewardConditionT UnPack()
	{
		ICheckCalabashDevelopRewardConditionT checkCalabashDevelopRewardConditionT = new ICheckCalabashDevelopRewardConditionT();
		UnPackTo(checkCalabashDevelopRewardConditionT);
		return checkCalabashDevelopRewardConditionT;
	}

	public void UnPackTo(ICheckCalabashDevelopRewardConditionT _o)
	{
		_o.Type = Type;
		_o.MonsterId = MonsterId;
		_o.Develop = Develop;
	}

	public static Offset<ICheckCalabashDevelopRewardCondition> Pack(FlatBufferBuilder builder, ICheckCalabashDevelopRewardConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckCalabashDevelopRewardCondition(builder, _o.Type, _o.MonsterId, _o.Develop);
	}
}
