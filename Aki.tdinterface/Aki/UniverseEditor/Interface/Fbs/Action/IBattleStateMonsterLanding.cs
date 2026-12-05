using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBattleStateMonsterLanding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleTagType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleTagType.BattleMonsterLanding;
			}
			return (ESetBattleTagType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBattleStateMonsterLanding GetRootAsIBattleStateMonsterLanding(ByteBuffer _bb)
	{
		return GetRootAsIBattleStateMonsterLanding(_bb, default);
	}

	public static IBattleStateMonsterLanding GetRootAsIBattleStateMonsterLanding(ByteBuffer _bb, IBattleStateMonsterLanding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBattleStateMonsterLanding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBattleStateMonsterLanding> CreateIBattleStateMonsterLanding(FlatBufferBuilder builder, ESetBattleTagType Type = ESetBattleTagType.BattleMonsterLanding)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBattleStateMonsterLanding(builder);
	}

	public static void StartIBattleStateMonsterLanding(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetBattleTagType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBattleStateMonsterLanding> EndIBattleStateMonsterLanding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBattleStateMonsterLanding>(builder.EndTable());
	}

	public IBattleStateMonsterLandingT UnPack()
	{
		IBattleStateMonsterLandingT battleStateMonsterLandingT = new IBattleStateMonsterLandingT();
		UnPackTo(battleStateMonsterLandingT);
		return battleStateMonsterLandingT;
	}

	public void UnPackTo(IBattleStateMonsterLandingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBattleStateMonsterLanding> Pack(FlatBufferBuilder builder, IBattleStateMonsterLandingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBattleStateMonsterLanding(builder, _o.Type);
	}
}
