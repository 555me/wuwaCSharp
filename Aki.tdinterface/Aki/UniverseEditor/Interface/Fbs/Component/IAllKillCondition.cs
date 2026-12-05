using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAllKillCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return (ESpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAllKillCondition GetRootAsIAllKillCondition(ByteBuffer _bb)
	{
		return GetRootAsIAllKillCondition(_bb, default);
	}

	public static IAllKillCondition GetRootAsIAllKillCondition(ByteBuffer _bb, IAllKillCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAllKillCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAllKillCondition> CreateIAllKillCondition(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition Type = ESpawnMonsterCompleteCondition.AllKill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAllKillCondition(builder);
	}

	public static void StartIAllKillCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAllKillCondition> EndIAllKillCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAllKillCondition>(builder.EndTable());
	}

	public IAllKillConditionT UnPack()
	{
		IAllKillConditionT allKillConditionT = new IAllKillConditionT();
		UnPackTo(allKillConditionT);
		return allKillConditionT;
	}

	public void UnPackTo(IAllKillConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAllKillCondition> Pack(FlatBufferBuilder builder, IAllKillConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAllKillCondition(builder, _o.Type);
	}
}
