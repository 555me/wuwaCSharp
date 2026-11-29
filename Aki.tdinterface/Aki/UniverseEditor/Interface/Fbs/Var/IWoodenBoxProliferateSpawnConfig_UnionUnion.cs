using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IWoodenBoxProliferateSpawnConfig_UnionUnion
{
	public IWoodenBoxProliferateSpawnConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IWoodenBoxProliferateSpawnConfig_UnionUnion()
	{
		Type = IWoodenBoxProliferateSpawnConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWoodenBoxProliferateSpawnConfigT AsIWoodenBoxProliferateSpawnConfig()
	{
		return As<IWoodenBoxProliferateSpawnConfigT>();
	}

	public static IWoodenBoxProliferateSpawnConfig_UnionUnion FromIWoodenBoxProliferateSpawnConfig(IWoodenBoxProliferateSpawnConfigT _iwoodenboxproliferatespawnconfig)
	{
		return new IWoodenBoxProliferateSpawnConfig_UnionUnion
		{
			Type = IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateSpawnConfig,
			Value = _iwoodenboxproliferatespawnconfig
		};
	}

	public IWoodenBoxProliferateRandomInRangeT AsIWoodenBoxProliferateRandomInRange()
	{
		return As<IWoodenBoxProliferateRandomInRangeT>();
	}

	public static IWoodenBoxProliferateSpawnConfig_UnionUnion FromIWoodenBoxProliferateRandomInRange(IWoodenBoxProliferateRandomInRangeT _iwoodenboxproliferaterandominrange)
	{
		return new IWoodenBoxProliferateSpawnConfig_UnionUnion
		{
			Type = IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateRandomInRange,
			Value = _iwoodenboxproliferaterandominrange
		};
	}

	public IWoodenBoxProliferatePositionListT AsIWoodenBoxProliferatePositionList()
	{
		return As<IWoodenBoxProliferatePositionListT>();
	}

	public static IWoodenBoxProliferateSpawnConfig_UnionUnion FromIWoodenBoxProliferatePositionList(IWoodenBoxProliferatePositionListT _iwoodenboxproliferatepositionlist)
	{
		return new IWoodenBoxProliferateSpawnConfig_UnionUnion
		{
			Type = IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferatePositionList,
			Value = _iwoodenboxproliferatepositionlist
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWoodenBoxProliferateSpawnConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateSpawnConfig => IWoodenBoxProliferateSpawnConfig.Pack(builder, _o.AsIWoodenBoxProliferateSpawnConfig()).Value, 
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateRandomInRange => IWoodenBoxProliferateRandomInRange.Pack(builder, _o.AsIWoodenBoxProliferateRandomInRange()).Value, 
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferatePositionList => IWoodenBoxProliferatePositionList.Pack(builder, _o.AsIWoodenBoxProliferatePositionList()).Value, 
			_ => 0, 
		};
	}
}
