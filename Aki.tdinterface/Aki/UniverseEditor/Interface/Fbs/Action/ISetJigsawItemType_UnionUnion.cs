using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetJigsawItemType_UnionUnion
{
	public ISetJigsawItemType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetJigsawItemType_UnionUnion()
	{
		Type = ISetJigsawItemType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetJigsawItemTypeT AsISetJigsawItemType()
	{
		return As<ISetJigsawItemTypeT>();
	}

	public static ISetJigsawItemType_UnionUnion FromISetJigsawItemType(ISetJigsawItemTypeT _isetjigsawitemtype)
	{
		return new ISetJigsawItemType_UnionUnion
		{
			Type = ISetJigsawItemType_Union.ISetJigsawItemType,
			Value = _isetjigsawitemtype
		};
	}

	public IMoveJigsawItemT AsIMoveJigsawItem()
	{
		return As<IMoveJigsawItemT>();
	}

	public static ISetJigsawItemType_UnionUnion FromIMoveJigsawItem(IMoveJigsawItemT _imovejigsawitem)
	{
		return new ISetJigsawItemType_UnionUnion
		{
			Type = ISetJigsawItemType_Union.IMoveJigsawItem,
			Value = _imovejigsawitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetJigsawItemType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetJigsawItemType_Union.ISetJigsawItemType => ISetJigsawItemType.Pack(builder, _o.AsISetJigsawItemType()).Value, 
			ISetJigsawItemType_Union.IMoveJigsawItem => IMoveJigsawItem.Pack(builder, _o.AsIMoveJigsawItem()).Value, 
			_ => 0, 
		};
	}
}
