using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TDangoBrawlObjectUnion
{
	public TDangoBrawlObject Type { get; set; }

	public object Value { get; set; }

	public TDangoBrawlObjectUnion()
	{
		Type = TDangoBrawlObject.NONE;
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

	public static TDangoBrawlObjectUnion FromIDangoBrawlBag(IDangoBrawlBagT _idangobrawlbag)
	{
		return new TDangoBrawlObjectUnion
		{
			Type = TDangoBrawlObject.IDangoBrawlBag,
			Value = _idangobrawlbag
		};
	}

	public IDangoBrawlItemT AsIDangoBrawlItem()
	{
		return As<IDangoBrawlItemT>();
	}

	public static TDangoBrawlObjectUnion FromIDangoBrawlItem(IDangoBrawlItemT _idangobrawlitem)
	{
		return new TDangoBrawlObjectUnion
		{
			Type = TDangoBrawlObject.IDangoBrawlItem,
			Value = _idangobrawlitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDangoBrawlObjectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDangoBrawlObject.IDangoBrawlBag => IDangoBrawlBag.Pack(builder, _o.AsIDangoBrawlBag()).Value, 
			TDangoBrawlObject.IDangoBrawlItem => IDangoBrawlItem.Pack(builder, _o.AsIDangoBrawlItem()).Value, 
			_ => 0, 
		};
	}
}
