using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITwoDimensionItemBase_UnionUnion
{
	public ITwoDimensionItemBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITwoDimensionItemBase_UnionUnion()
	{
		Type = ITwoDimensionItemBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITwoDimensionItemBaseT AsITwoDimensionItemBase()
	{
		return As<ITwoDimensionItemBaseT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromITwoDimensionItemBase(ITwoDimensionItemBaseT _itwodimensionitembase)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.ITwoDimensionItemBase,
			Value = _itwodimensionitembase
		};
	}

	public IMarbleItemLevelBaseT AsIMarbleItemLevelBase()
	{
		return As<IMarbleItemLevelBaseT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIMarbleItemLevelBase(IMarbleItemLevelBaseT _imarbleitemlevelbase)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IMarbleItemLevelBase,
			Value = _imarbleitemlevelbase
		};
	}

	public IMarbleCommonItemT AsIMarbleCommonItem()
	{
		return As<IMarbleCommonItemT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIMarbleCommonItem(IMarbleCommonItemT _imarblecommonitem)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IMarbleCommonItem,
			Value = _imarblecommonitem
		};
	}

	public IMarbleSpawnPointT AsIMarbleSpawnPoint()
	{
		return As<IMarbleSpawnPointT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIMarbleSpawnPoint(IMarbleSpawnPointT _imarblespawnpoint)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IMarbleSpawnPoint,
			Value = _imarblespawnpoint
		};
	}

	public IDangoBrawlObjectBaseT AsIDangoBrawlObjectBase()
	{
		return As<IDangoBrawlObjectBaseT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIDangoBrawlObjectBase(IDangoBrawlObjectBaseT _idangobrawlobjectbase)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IDangoBrawlObjectBase,
			Value = _idangobrawlobjectbase
		};
	}

	public IDangoBrawlBagT AsIDangoBrawlBag()
	{
		return As<IDangoBrawlBagT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIDangoBrawlBag(IDangoBrawlBagT _idangobrawlbag)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IDangoBrawlBag,
			Value = _idangobrawlbag
		};
	}

	public IDangoBrawlItemT AsIDangoBrawlItem()
	{
		return As<IDangoBrawlItemT>();
	}

	public static ITwoDimensionItemBase_UnionUnion FromIDangoBrawlItem(IDangoBrawlItemT _idangobrawlitem)
	{
		return new ITwoDimensionItemBase_UnionUnion
		{
			Type = ITwoDimensionItemBase_Union.IDangoBrawlItem,
			Value = _idangobrawlitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITwoDimensionItemBase_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITwoDimensionItemBase_Union.ITwoDimensionItemBase => ITwoDimensionItemBase.Pack(builder, _o.AsITwoDimensionItemBase()).Value, 
			ITwoDimensionItemBase_Union.IMarbleItemLevelBase => IMarbleItemLevelBase.Pack(builder, _o.AsIMarbleItemLevelBase()).Value, 
			ITwoDimensionItemBase_Union.IMarbleCommonItem => IMarbleCommonItem.Pack(builder, _o.AsIMarbleCommonItem()).Value, 
			ITwoDimensionItemBase_Union.IMarbleSpawnPoint => IMarbleSpawnPoint.Pack(builder, _o.AsIMarbleSpawnPoint()).Value, 
			ITwoDimensionItemBase_Union.IDangoBrawlObjectBase => IDangoBrawlObjectBase.Pack(builder, _o.AsIDangoBrawlObjectBase()).Value, 
			ITwoDimensionItemBase_Union.IDangoBrawlBag => IDangoBrawlBag.Pack(builder, _o.AsIDangoBrawlBag()).Value, 
			ITwoDimensionItemBase_Union.IDangoBrawlItem => IDangoBrawlItem.Pack(builder, _o.AsIDangoBrawlItem()).Value, 
			_ => 0, 
		};
	}
}
