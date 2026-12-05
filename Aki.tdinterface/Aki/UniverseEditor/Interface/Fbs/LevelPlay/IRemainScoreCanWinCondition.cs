using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRemainScoreCanWinCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillConditionType.RemainScoreGe;
			}
			return (EDartSkillConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemainScoreCanWinCondition GetRootAsIRemainScoreCanWinCondition(ByteBuffer _bb)
	{
		return GetRootAsIRemainScoreCanWinCondition(_bb, default);
	}

	public static IRemainScoreCanWinCondition GetRootAsIRemainScoreCanWinCondition(ByteBuffer _bb, IRemainScoreCanWinCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemainScoreCanWinCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemainScoreCanWinCondition> CreateIRemainScoreCanWinCondition(FlatBufferBuilder builder, EDartSkillConditionType Type = EDartSkillConditionType.RemainScoreGe)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRemainScoreCanWinCondition(builder);
	}

	public static void StartIRemainScoreCanWinCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRemainScoreCanWinCondition> EndIRemainScoreCanWinCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemainScoreCanWinCondition>(builder.EndTable());
	}

	public IRemainScoreCanWinConditionT UnPack()
	{
		IRemainScoreCanWinConditionT remainScoreCanWinConditionT = new IRemainScoreCanWinConditionT();
		UnPackTo(remainScoreCanWinConditionT);
		return remainScoreCanWinConditionT;
	}

	public void UnPackTo(IRemainScoreCanWinConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRemainScoreCanWinCondition> Pack(FlatBufferBuilder builder, IRemainScoreCanWinConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRemainScoreCanWinCondition(builder, _o.Type);
	}
}
