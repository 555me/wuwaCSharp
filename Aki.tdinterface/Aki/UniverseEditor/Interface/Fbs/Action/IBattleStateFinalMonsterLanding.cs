using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBattleStateFinalMonsterLanding : IFlatbufferObject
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

	public static IBattleStateFinalMonsterLanding GetRootAsIBattleStateFinalMonsterLanding(ByteBuffer _bb)
	{
		return GetRootAsIBattleStateFinalMonsterLanding(_bb, default);
	}

	public static IBattleStateFinalMonsterLanding GetRootAsIBattleStateFinalMonsterLanding(ByteBuffer _bb, IBattleStateFinalMonsterLanding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBattleStateFinalMonsterLanding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBattleStateFinalMonsterLanding> CreateIBattleStateFinalMonsterLanding(FlatBufferBuilder builder, ESetBattleTagType Type = ESetBattleTagType.BattleMonsterLanding)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBattleStateFinalMonsterLanding(builder);
	}

	public static void StartIBattleStateFinalMonsterLanding(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetBattleTagType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBattleStateFinalMonsterLanding> EndIBattleStateFinalMonsterLanding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBattleStateFinalMonsterLanding>(builder.EndTable());
	}

	public IBattleStateFinalMonsterLandingT UnPack()
	{
		IBattleStateFinalMonsterLandingT battleStateFinalMonsterLandingT = new IBattleStateFinalMonsterLandingT();
		UnPackTo(battleStateFinalMonsterLandingT);
		return battleStateFinalMonsterLandingT;
	}

	public void UnPackTo(IBattleStateFinalMonsterLandingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBattleStateFinalMonsterLanding> Pack(FlatBufferBuilder builder, IBattleStateFinalMonsterLandingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBattleStateFinalMonsterLanding(builder, _o.Type);
	}
}
