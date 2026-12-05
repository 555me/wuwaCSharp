using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCollectionShopState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EShopType ShopType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EShopType.ChengXiaoShan;
			}
			return (EShopType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckCollectionShopState GetRootAsICheckCollectionShopState(ByteBuffer _bb)
	{
		return GetRootAsICheckCollectionShopState(_bb, default);
	}

	public static ICheckCollectionShopState GetRootAsICheckCollectionShopState(ByteBuffer _bb, ICheckCollectionShopState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCollectionShopState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckCollectionShopState> CreateICheckCollectionShopState(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, EShopType ShopType = EShopType.ChengXiaoShan)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddShopType(builder, ShopType);
		AddType(builder, Type);
		return EndICheckCollectionShopState(builder);
	}

	public static void StartICheckCollectionShopState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShopType(FlatBufferBuilder builder, EShopType shopType)
	{
		builder.AddByte(1, (byte)shopType, (byte)0);
	}

	public static Offset<ICheckCollectionShopState> EndICheckCollectionShopState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCollectionShopState>(builder.EndTable());
	}

	public ICheckCollectionShopStateT UnPack()
	{
		ICheckCollectionShopStateT checkCollectionShopStateT = new ICheckCollectionShopStateT();
		UnPackTo(checkCollectionShopStateT);
		return checkCollectionShopStateT;
	}

	public void UnPackTo(ICheckCollectionShopStateT _o)
	{
		_o.Type = Type;
		_o.ShopType = ShopType;
	}

	public static Offset<ICheckCollectionShopState> Pack(FlatBufferBuilder builder, ICheckCollectionShopStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckCollectionShopState(builder, _o.Type, _o.ShopType);
	}
}
