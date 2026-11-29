using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyQuestItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemId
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

	public int Count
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

	public bool IsAll
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroyQuestItem GetRootAsIDestroyQuestItem(ByteBuffer _bb)
	{
		return GetRootAsIDestroyQuestItem(_bb, default);
	}

	public static IDestroyQuestItem GetRootAsIDestroyQuestItem(ByteBuffer _bb, IDestroyQuestItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyQuestItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroyQuestItem> CreateIDestroyQuestItem(FlatBufferBuilder builder, int ItemId = 0, int Count = 0, bool IsAll = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCount(builder, Count);
		AddItemId(builder, ItemId);
		AddIsAll(builder, IsAll);
		return EndIDestroyQuestItem(builder);
	}

	public static void StartIDestroyQuestItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(0, itemId, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static void AddIsAll(FlatBufferBuilder builder, bool isAll)
	{
		builder.AddBool(2, isAll, false);
	}

	public static Offset<IDestroyQuestItem> EndIDestroyQuestItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyQuestItem>(builder.EndTable());
	}

	public IDestroyQuestItemT UnPack()
	{
		IDestroyQuestItemT destroyQuestItemT = new IDestroyQuestItemT();
		UnPackTo(destroyQuestItemT);
		return destroyQuestItemT;
	}

	public void UnPackTo(IDestroyQuestItemT _o)
	{
		_o.ItemId = ItemId;
		_o.Count = Count;
		_o.IsAll = IsAll;
	}

	public static Offset<IDestroyQuestItem> Pack(FlatBufferBuilder builder, IDestroyQuestItemT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDestroyQuestItem(builder, _o.ItemId, _o.Count, _o.IsAll);
	}
}
