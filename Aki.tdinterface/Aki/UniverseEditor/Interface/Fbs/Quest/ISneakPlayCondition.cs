using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISneakPlayCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Time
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISneakPlayCondition GetRootAsISneakPlayCondition(ByteBuffer _bb)
	{
		return GetRootAsISneakPlayCondition(_bb, default);
	}

	public static ISneakPlayCondition GetRootAsISneakPlayCondition(ByteBuffer _bb, ISneakPlayCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISneakPlayCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISneakPlayCondition> CreateISneakPlayCondition(FlatBufferBuilder builder, int Time = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTime(builder, Time);
		return EndISneakPlayCondition(builder);
	}

	public static void StartISneakPlayCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(0, time, 0);
	}

	public static Offset<ISneakPlayCondition> EndISneakPlayCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISneakPlayCondition>(builder.EndTable());
	}

	public ISneakPlayConditionT UnPack()
	{
		ISneakPlayConditionT sneakPlayConditionT = new ISneakPlayConditionT();
		UnPackTo(sneakPlayConditionT);
		return sneakPlayConditionT;
	}

	public void UnPackTo(ISneakPlayConditionT _o)
	{
		_o.Time = Time;
	}

	public static Offset<ISneakPlayCondition> Pack(FlatBufferBuilder builder, ISneakPlayConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISneakPlayCondition(builder, _o.Time);
	}
}
