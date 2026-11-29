using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmote : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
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

	public TActorFxEmote FxEmoteType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorFxEmote.NONE;
			}
			return (TActorFxEmote)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorFxEmote GetRootAsIActorFxEmote(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmote(_bb, default);
	}

	public static IActorFxEmote GetRootAsIActorFxEmote(ByteBuffer _bb, IActorFxEmote obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmote __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FxEmote<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorFxEmotePlay FxEmoteAsIActorFxEmotePlay()
	{
		return this.FxEmote<IActorFxEmotePlay>().Value;
	}

	public IActorFxEmoteStop FxEmoteAsIActorFxEmoteStop()
	{
		return this.FxEmote<IActorFxEmoteStop>().Value;
	}

	public static Offset<IActorFxEmote> CreateIActorFxEmote(FlatBufferBuilder builder, int ActorIndex = 0, TActorFxEmote FxEmote_type = TActorFxEmote.NONE, int FxEmoteOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFxEmote(builder, FxEmoteOffset);
		AddActorIndex(builder, ActorIndex);
		AddFxEmoteType(builder, FxEmote_type);
		return EndIActorFxEmote(builder);
	}

	public static void StartIActorFxEmote(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddFxEmoteType(FlatBufferBuilder builder, TActorFxEmote fxEmoteType)
	{
		builder.AddByte(1, (byte)fxEmoteType, (byte)0);
	}

	public static void AddFxEmote(FlatBufferBuilder builder, int fxEmoteOffset)
	{
		builder.AddOffset(2, fxEmoteOffset, 0);
	}

	public static Offset<IActorFxEmote> EndIActorFxEmote(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmote>(builder.EndTable());
	}

	public IActorFxEmoteT UnPack()
	{
		IActorFxEmoteT actorFxEmoteT = new IActorFxEmoteT();
		UnPackTo(actorFxEmoteT);
		return actorFxEmoteT;
	}

	public void UnPackTo(IActorFxEmoteT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.FxEmote = new TActorFxEmoteUnion();
		_o.FxEmote.Type = FxEmoteType;
		switch (FxEmoteType)
		{
		case TActorFxEmote.IActorFxEmotePlay:
			_o.FxEmote.Value = (this.FxEmote<IActorFxEmotePlay>().HasValue ? this.FxEmote<IActorFxEmotePlay>().Value.UnPack() : null);
			break;
		case TActorFxEmote.IActorFxEmoteStop:
			_o.FxEmote.Value = (this.FxEmote<IActorFxEmoteStop>().HasValue ? this.FxEmote<IActorFxEmoteStop>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IActorFxEmote> Pack(FlatBufferBuilder builder, IActorFxEmoteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorFxEmote fxEmote_type = ((_o.FxEmote != null) ? _o.FxEmote.Type : TActorFxEmote.NONE);
		int fxEmoteOffset = ((_o.FxEmote != null) ? TActorFxEmoteUnion.Pack(builder, _o.FxEmote) : 0);
		return CreateIActorFxEmote(builder, _o.ActorIndex, fxEmote_type, fxEmoteOffset);
	}
}
