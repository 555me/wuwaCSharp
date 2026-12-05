using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBattleSettlement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicSettlementType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicSettlementType.Battle;
			}
			return (EDynamicSettlementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GamePlayCue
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

	public EBattleSettlementBgmType BgmType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBattleSettlementBgmType.BattleSoundWave;
			}
			return (EBattleSettlementBgmType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBattleSettlement GetRootAsIBattleSettlement(ByteBuffer _bb)
	{
		return GetRootAsIBattleSettlement(_bb, default);
	}

	public static IBattleSettlement GetRootAsIBattleSettlement(ByteBuffer _bb, IBattleSettlement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBattleSettlement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBattleSettlement> CreateIBattleSettlement(FlatBufferBuilder builder, EDynamicSettlementType Type = EDynamicSettlementType.Battle, int GamePlayCue = 0, EBattleSettlementBgmType BgmType = EBattleSettlementBgmType.BattleSoundWave, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGamePlayCue(builder, GamePlayCue);
		AddNullMask(builder, NullMask);
		AddBgmType(builder, BgmType);
		AddType(builder, Type);
		return EndIBattleSettlement(builder);
	}

	public static void StartIBattleSettlement(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicSettlementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGamePlayCue(FlatBufferBuilder builder, int gamePlayCue)
	{
		builder.AddInt(1, gamePlayCue, 0);
	}

	public static void AddBgmType(FlatBufferBuilder builder, EBattleSettlementBgmType bgmType)
	{
		builder.AddByte(2, (byte)bgmType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IBattleSettlement> EndIBattleSettlement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBattleSettlement>(builder.EndTable());
	}

	public IBattleSettlementT UnPack()
	{
		IBattleSettlementT battleSettlementT = new IBattleSettlementT();
		UnPackTo(battleSettlementT);
		return battleSettlementT;
	}

	public void UnPackTo(IBattleSettlementT _o)
	{
		_o.Type = Type;
		_o.GamePlayCue = GamePlayCue;
		_o.BgmType = BgmType;
		_o.NullMask = NullMask;
	}

	public static Offset<IBattleSettlement> Pack(FlatBufferBuilder builder, IBattleSettlementT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBattleSettlement(builder, _o.Type, _o.GamePlayCue, _o.BgmType, _o.NullMask);
	}
}
