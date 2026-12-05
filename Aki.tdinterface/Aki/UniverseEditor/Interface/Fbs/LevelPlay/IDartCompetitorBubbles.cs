using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartCompetitorBubbles : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBubbleIndex? PlayerRoundScoreOver150
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBubbleIndex? CompetitorRoundScoreOver150
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBubbleIndex? CompetitorRoundScore100To149
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBubbleIndex? CompetitorHitZeroScore
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartCompetitorBubbles GetRootAsIDartCompetitorBubbles(ByteBuffer _bb)
	{
		return GetRootAsIDartCompetitorBubbles(_bb, default);
	}

	public static IDartCompetitorBubbles GetRootAsIDartCompetitorBubbles(ByteBuffer _bb, IDartCompetitorBubbles obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartCompetitorBubbles __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartCompetitorBubbles> CreateIDartCompetitorBubbles(FlatBufferBuilder builder, Offset<IBubbleIndex> PlayerRoundScoreOver150Offset = default(Offset<IBubbleIndex>), Offset<IBubbleIndex> CompetitorRoundScoreOver150Offset = default(Offset<IBubbleIndex>), Offset<IBubbleIndex> CompetitorRoundScore100To149Offset = default(Offset<IBubbleIndex>), Offset<IBubbleIndex> CompetitorHitZeroScoreOffset = default(Offset<IBubbleIndex>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCompetitorHitZeroScore(builder, CompetitorHitZeroScoreOffset);
		AddCompetitorRoundScore100To149(builder, CompetitorRoundScore100To149Offset);
		AddCompetitorRoundScoreOver150(builder, CompetitorRoundScoreOver150Offset);
		AddPlayerRoundScoreOver150(builder, PlayerRoundScoreOver150Offset);
		return EndIDartCompetitorBubbles(builder);
	}

	public static void StartIDartCompetitorBubbles(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPlayerRoundScoreOver150(FlatBufferBuilder builder, Offset<IBubbleIndex> playerRoundScoreOver150Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, playerRoundScoreOver150Offset.Value, 0);
	}

	public static void AddCompetitorRoundScoreOver150(FlatBufferBuilder builder, Offset<IBubbleIndex> competitorRoundScoreOver150Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, competitorRoundScoreOver150Offset.Value, 0);
	}

	public static void AddCompetitorRoundScore100To149(FlatBufferBuilder builder, Offset<IBubbleIndex> competitorRoundScore100To149Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, competitorRoundScore100To149Offset.Value, 0);
	}

	public static void AddCompetitorHitZeroScore(FlatBufferBuilder builder, Offset<IBubbleIndex> competitorHitZeroScoreOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, competitorHitZeroScoreOffset.Value, 0);
	}

	public static Offset<IDartCompetitorBubbles> EndIDartCompetitorBubbles(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartCompetitorBubbles>(builder.EndTable());
	}

	public IDartCompetitorBubblesT UnPack()
	{
		IDartCompetitorBubblesT dartCompetitorBubblesT = new IDartCompetitorBubblesT();
		UnPackTo(dartCompetitorBubblesT);
		return dartCompetitorBubblesT;
	}

	public void UnPackTo(IDartCompetitorBubblesT _o)
	{
		_o.PlayerRoundScoreOver150 = (PlayerRoundScoreOver150.HasValue ? PlayerRoundScoreOver150.Value.UnPack() : null);
		_o.CompetitorRoundScoreOver150 = (CompetitorRoundScoreOver150.HasValue ? CompetitorRoundScoreOver150.Value.UnPack() : null);
		_o.CompetitorRoundScore100To149 = (CompetitorRoundScore100To149.HasValue ? CompetitorRoundScore100To149.Value.UnPack() : null);
		_o.CompetitorHitZeroScore = (CompetitorHitZeroScore.HasValue ? CompetitorHitZeroScore.Value.UnPack() : null);
	}

	public static Offset<IDartCompetitorBubbles> Pack(FlatBufferBuilder builder, IDartCompetitorBubblesT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBubbleIndex> playerRoundScoreOver150Offset = ((_o.PlayerRoundScoreOver150 == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.PlayerRoundScoreOver150));
		Offset<IBubbleIndex> competitorRoundScoreOver150Offset = ((_o.CompetitorRoundScoreOver150 == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.CompetitorRoundScoreOver150));
		Offset<IBubbleIndex> competitorRoundScore100To149Offset = ((_o.CompetitorRoundScore100To149 == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.CompetitorRoundScore100To149));
		Offset<IBubbleIndex> competitorHitZeroScoreOffset = ((_o.CompetitorHitZeroScore == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.CompetitorHitZeroScore));
		return CreateIDartCompetitorBubbles(builder, playerRoundScoreOver150Offset, competitorRoundScoreOver150Offset, competitorRoundScore100To149Offset, competitorHitZeroScoreOffset);
	}
}
