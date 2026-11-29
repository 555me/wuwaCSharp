using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsCallCard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CardId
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

	public static IReignsCallCard GetRootAsIReignsCallCard(ByteBuffer _bb)
	{
		return GetRootAsIReignsCallCard(_bb, default);
	}

	public static IReignsCallCard GetRootAsIReignsCallCard(ByteBuffer _bb, IReignsCallCard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsCallCard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReignsCallCard> CreateIReignsCallCard(FlatBufferBuilder builder, int CardId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddCardId(builder, CardId);
		return EndIReignsCallCard(builder);
	}

	public static void StartIReignsCallCard(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddCardId(FlatBufferBuilder builder, int cardId)
	{
		builder.AddInt(0, cardId, 0);
	}

	public static Offset<IReignsCallCard> EndIReignsCallCard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsCallCard>(builder.EndTable());
	}

	public IReignsCallCardT UnPack()
	{
		IReignsCallCardT reignsCallCardT = new IReignsCallCardT();
		UnPackTo(reignsCallCardT);
		return reignsCallCardT;
	}

	public void UnPackTo(IReignsCallCardT _o)
	{
		_o.CardId = CardId;
	}

	public static Offset<IReignsCallCard> Pack(FlatBufferBuilder builder, IReignsCallCardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReignsCallCard(builder, _o.CardId);
	}
}
