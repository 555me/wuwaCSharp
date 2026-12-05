using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryEquipItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public int Count
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckHonamiStoryEquipItem GetRootAsICheckHonamiStoryEquipItem(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryEquipItem(_bb, default);
	}

	public static ICheckHonamiStoryEquipItem GetRootAsICheckHonamiStoryEquipItem(ByteBuffer _bb, ICheckHonamiStoryEquipItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryEquipItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryEquipItem> CreateICheckHonamiStoryEquipItem(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ItemId = 0, int Count = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCount(builder, Count);
		AddItemId(builder, ItemId);
		AddType(builder, Type);
		return EndICheckHonamiStoryEquipItem(builder);
	}

	public static void StartICheckHonamiStoryEquipItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(2, count, 0);
	}

	public static Offset<ICheckHonamiStoryEquipItem> EndICheckHonamiStoryEquipItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryEquipItem>(builder.EndTable());
	}

	public ICheckHonamiStoryEquipItemT UnPack()
	{
		ICheckHonamiStoryEquipItemT checkHonamiStoryEquipItemT = new ICheckHonamiStoryEquipItemT();
		UnPackTo(checkHonamiStoryEquipItemT);
		return checkHonamiStoryEquipItemT;
	}

	public void UnPackTo(ICheckHonamiStoryEquipItemT _o)
	{
		_o.Type = Type;
		_o.ItemId = ItemId;
		_o.Count = Count;
	}

	public static Offset<ICheckHonamiStoryEquipItem> Pack(FlatBufferBuilder builder, ICheckHonamiStoryEquipItemT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryEquipItem(builder, _o.Type, _o.ItemId, _o.Count);
	}
}
