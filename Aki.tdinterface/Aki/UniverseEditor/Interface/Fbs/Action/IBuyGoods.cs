using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBuyGoods : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemFunction Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemFunction.BuyGoods;
			}
			return (ESystemFunction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GoodsId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuyGoods GetRootAsIBuyGoods(ByteBuffer _bb)
	{
		return GetRootAsIBuyGoods(_bb, default);
	}

	public static IBuyGoods GetRootAsIBuyGoods(ByteBuffer _bb, IBuyGoods obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuyGoods __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBuyGoods> CreateIBuyGoods(FlatBufferBuilder builder, ESystemFunction Type = ESystemFunction.BuyGoods, int GoodsId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGoodsId(builder, GoodsId);
		AddType(builder, Type);
		return EndIBuyGoods(builder);
	}

	public static void StartIBuyGoods(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemFunction type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGoodsId(FlatBufferBuilder builder, int goodsId)
	{
		builder.AddInt(1, goodsId, 0);
	}

	public static Offset<IBuyGoods> EndIBuyGoods(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuyGoods>(builder.EndTable());
	}

	public IBuyGoodsT UnPack()
	{
		IBuyGoodsT buyGoodsT = new IBuyGoodsT();
		UnPackTo(buyGoodsT);
		return buyGoodsT;
	}

	public void UnPackTo(IBuyGoodsT _o)
	{
		_o.Type = Type;
		_o.GoodsId = GoodsId;
	}

	public static Offset<IBuyGoods> Pack(FlatBufferBuilder builder, IBuyGoodsT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBuyGoods(builder, _o.Type, _o.GoodsId);
	}
}
