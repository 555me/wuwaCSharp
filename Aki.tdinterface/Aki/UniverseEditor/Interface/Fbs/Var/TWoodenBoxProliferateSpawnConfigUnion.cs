using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TWoodenBoxProliferateSpawnConfigUnion
{
	public TWoodenBoxProliferateSpawnConfig Type { get; set; }

	public object Value { get; set; }

	public TWoodenBoxProliferateSpawnConfigUnion()
	{
		Type = TWoodenBoxProliferateSpawnConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWoodenBoxProliferatePositionListT AsIWoodenBoxProliferatePositionList()
	{
		return As<IWoodenBoxProliferatePositionListT>();
	}

	public static TWoodenBoxProliferateSpawnConfigUnion FromIWoodenBoxProliferatePositionList(IWoodenBoxProliferatePositionListT _iwoodenboxproliferatepositionlist)
	{
		return new TWoodenBoxProliferateSpawnConfigUnion
		{
			Type = TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferatePositionList,
			Value = _iwoodenboxproliferatepositionlist
		};
	}

	public IWoodenBoxProliferateRandomInRangeT AsIWoodenBoxProliferateRandomInRange()
	{
		return As<IWoodenBoxProliferateRandomInRangeT>();
	}

	public static TWoodenBoxProliferateSpawnConfigUnion FromIWoodenBoxProliferateRandomInRange(IWoodenBoxProliferateRandomInRangeT _iwoodenboxproliferaterandominrange)
	{
		return new TWoodenBoxProliferateSpawnConfigUnion
		{
			Type = TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferateRandomInRange,
			Value = _iwoodenboxproliferaterandominrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWoodenBoxProliferateSpawnConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferatePositionList => IWoodenBoxProliferatePositionList.Pack(builder, _o.AsIWoodenBoxProliferatePositionList()).Value, 
			TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferateRandomInRange => IWoodenBoxProliferateRandomInRange.Pack(builder, _o.AsIWoodenBoxProliferateRandomInRange()).Value, 
			_ => 0, 
		};
	}
}
