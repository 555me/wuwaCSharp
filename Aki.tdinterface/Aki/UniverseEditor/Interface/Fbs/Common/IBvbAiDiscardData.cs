using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiDiscardData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ReserveHandCardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDiscardStrategy Strategy
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDiscardStrategy.LowestScore;
			}
			return (EDiscardStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbAiDiscardData GetRootAsIBvbAiDiscardData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiDiscardData(_bb, default);
	}

	public static IBvbAiDiscardData GetRootAsIBvbAiDiscardData(ByteBuffer _bb, IBvbAiDiscardData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiDiscardData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReserveHandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReserveHandCardAsIConstVarRef()
	{
		return this.ReserveHandCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReserveHandCardAsIGlobalVarRef()
	{
		return this.ReserveHandCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReserveHandCardAsIOtherVarRef()
	{
		return this.ReserveHandCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReserveHandCardAsISelfVarRef()
	{
		return this.ReserveHandCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReserveHandCardAsISystemVarRef()
	{
		return this.ReserveHandCard<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiDiscardData> CreateIBvbAiDiscardData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef ReserveHandCard_type = TVarRef.NONE, int ReserveHandCardOffset = 0, EDiscardStrategy Strategy = EDiscardStrategy.LowestScore)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddReserveHandCard(builder, ReserveHandCardOffset);
		AddStrategy(builder, Strategy);
		AddReserveHandCardType(builder, ReserveHandCard_type);
		AddType(builder, Type);
		return EndIBvbAiDiscardData(builder);
	}

	public static void StartIBvbAiDiscardData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddReserveHandCardType(FlatBufferBuilder builder, TVarRef reserveHandCardType)
	{
		builder.AddByte(1, (byte)reserveHandCardType, (byte)0);
	}

	public static void AddReserveHandCard(FlatBufferBuilder builder, int reserveHandCardOffset)
	{
		builder.AddOffset(2, reserveHandCardOffset, 0);
	}

	public static void AddStrategy(FlatBufferBuilder builder, EDiscardStrategy strategy)
	{
		builder.AddByte(3, (byte)strategy, (byte)0);
	}

	public static Offset<IBvbAiDiscardData> EndIBvbAiDiscardData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiDiscardData>(builder.EndTable());
	}

	public IBvbAiDiscardDataT UnPack()
	{
		IBvbAiDiscardDataT bvbAiDiscardDataT = new IBvbAiDiscardDataT();
		UnPackTo(bvbAiDiscardDataT);
		return bvbAiDiscardDataT;
	}

	public void UnPackTo(IBvbAiDiscardDataT _o)
	{
		_o.Type = Type;
		_o.ReserveHandCard = new TVarRefUnion();
		_o.ReserveHandCard.Type = ReserveHandCardType;
		switch (ReserveHandCardType)
		{
		case TVarRef.IConstVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IConstVarRef>().HasValue ? this.ReserveHandCard<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IGlobalVarRef>().HasValue ? this.ReserveHandCard<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IOtherVarRef>().HasValue ? this.ReserveHandCard<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<ISelfVarRef>().HasValue ? this.ReserveHandCard<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<ISystemVarRef>().HasValue ? this.ReserveHandCard<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.Strategy = Strategy;
	}

	public static Offset<IBvbAiDiscardData> Pack(FlatBufferBuilder builder, IBvbAiDiscardDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef reserveHandCard_type = ((_o.ReserveHandCard != null) ? _o.ReserveHandCard.Type : TVarRef.NONE);
		int reserveHandCardOffset = ((_o.ReserveHandCard != null) ? TVarRefUnion.Pack(builder, _o.ReserveHandCard) : 0);
		return CreateIBvbAiDiscardData(builder, _o.Type, reserveHandCard_type, reserveHandCardOffset, _o.Strategy);
	}
}
