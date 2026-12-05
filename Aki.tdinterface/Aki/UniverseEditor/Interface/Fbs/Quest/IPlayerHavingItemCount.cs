using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPlayerHavingItemCount : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBindingProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBindingProgressType.PlayerHavingItemCount;
			}
			return (EBindingProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemId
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

	public static IPlayerHavingItemCount GetRootAsIPlayerHavingItemCount(ByteBuffer _bb)
	{
		return GetRootAsIPlayerHavingItemCount(_bb, default);
	}

	public static IPlayerHavingItemCount GetRootAsIPlayerHavingItemCount(ByteBuffer _bb, IPlayerHavingItemCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerHavingItemCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerHavingItemCount> CreateIPlayerHavingItemCount(FlatBufferBuilder builder, EBindingProgressType Type = EBindingProgressType.PlayerHavingItemCount, int ItemId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItemId(builder, ItemId);
		AddType(builder, Type);
		return EndIPlayerHavingItemCount(builder);
	}

	public static void StartIPlayerHavingItemCount(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBindingProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static Offset<IPlayerHavingItemCount> EndIPlayerHavingItemCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerHavingItemCount>(builder.EndTable());
	}

	public IPlayerHavingItemCountT UnPack()
	{
		IPlayerHavingItemCountT playerHavingItemCountT = new IPlayerHavingItemCountT();
		UnPackTo(playerHavingItemCountT);
		return playerHavingItemCountT;
	}

	public void UnPackTo(IPlayerHavingItemCountT _o)
	{
		_o.Type = Type;
		_o.ItemId = ItemId;
	}

	public static Offset<IPlayerHavingItemCount> Pack(FlatBufferBuilder builder, IPlayerHavingItemCountT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerHavingItemCount(builder, _o.Type, _o.ItemId);
	}
}
