using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TTwoDimensionItemUnion
{
	public TTwoDimensionItem Type { get; set; }

	public object Value { get; set; }

	public TTwoDimensionItemUnion()
	{
		Type = TTwoDimensionItem.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDangoBrawlBagT AsIDangoBrawlBag()
	{
		return As<IDangoBrawlBagT>();
	}

	public static TTwoDimensionItemUnion FromIDangoBrawlBag(IDangoBrawlBagT _idangobrawlbag)
	{
		return new TTwoDimensionItemUnion
		{
			Type = TTwoDimensionItem.IDangoBrawlBag,
			Value = _idangobrawlbag
		};
	}

	public IDangoBrawlItemT AsIDangoBrawlItem()
	{
		return As<IDangoBrawlItemT>();
	}

	public static TTwoDimensionItemUnion FromIDangoBrawlItem(IDangoBrawlItemT _idangobrawlitem)
	{
		return new TTwoDimensionItemUnion
		{
			Type = TTwoDimensionItem.IDangoBrawlItem,
			Value = _idangobrawlitem
		};
	}

	public IMarbleCommonItemT AsIMarbleCommonItem()
	{
		return As<IMarbleCommonItemT>();
	}

	public static TTwoDimensionItemUnion FromIMarbleCommonItem(IMarbleCommonItemT _imarblecommonitem)
	{
		return new TTwoDimensionItemUnion
		{
			Type = TTwoDimensionItem.IMarbleCommonItem,
			Value = _imarblecommonitem
		};
	}

	public IMarbleSpawnPointT AsIMarbleSpawnPoint()
	{
		return As<IMarbleSpawnPointT>();
	}

	public static TTwoDimensionItemUnion FromIMarbleSpawnPoint(IMarbleSpawnPointT _imarblespawnpoint)
	{
		return new TTwoDimensionItemUnion
		{
			Type = TTwoDimensionItem.IMarbleSpawnPoint,
			Value = _imarblespawnpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTwoDimensionItemUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTwoDimensionItem.IDangoBrawlBag => IDangoBrawlBag.Pack(builder, _o.AsIDangoBrawlBag()).Value, 
			TTwoDimensionItem.IDangoBrawlItem => IDangoBrawlItem.Pack(builder, _o.AsIDangoBrawlItem()).Value, 
			TTwoDimensionItem.IMarbleCommonItem => IMarbleCommonItem.Pack(builder, _o.AsIMarbleCommonItem()).Value, 
			TTwoDimensionItem.IMarbleSpawnPoint => IMarbleSpawnPoint.Pack(builder, _o.AsIMarbleSpawnPoint()).Value, 
			_ => 0, 
		};
	}
}
