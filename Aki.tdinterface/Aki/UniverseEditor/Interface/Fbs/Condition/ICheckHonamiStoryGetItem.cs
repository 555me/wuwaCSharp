using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryGetItem : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckHonamiStoryGetItem GetRootAsICheckHonamiStoryGetItem(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryGetItem(_bb, default);
	}

	public static ICheckHonamiStoryGetItem GetRootAsICheckHonamiStoryGetItem(ByteBuffer _bb, ICheckHonamiStoryGetItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryGetItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryGetItem> CreateICheckHonamiStoryGetItem(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ItemId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItemId(builder, ItemId);
		AddType(builder, Type);
		return EndICheckHonamiStoryGetItem(builder);
	}

	public static void StartICheckHonamiStoryGetItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static Offset<ICheckHonamiStoryGetItem> EndICheckHonamiStoryGetItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryGetItem>(builder.EndTable());
	}

	public ICheckHonamiStoryGetItemT UnPack()
	{
		ICheckHonamiStoryGetItemT checkHonamiStoryGetItemT = new ICheckHonamiStoryGetItemT();
		UnPackTo(checkHonamiStoryGetItemT);
		return checkHonamiStoryGetItemT;
	}

	public void UnPackTo(ICheckHonamiStoryGetItemT _o)
	{
		_o.Type = Type;
		_o.ItemId = ItemId;
	}

	public static Offset<ICheckHonamiStoryGetItem> Pack(FlatBufferBuilder builder, ICheckHonamiStoryGetItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryGetItem(builder, _o.Type, _o.ItemId);
	}
}
