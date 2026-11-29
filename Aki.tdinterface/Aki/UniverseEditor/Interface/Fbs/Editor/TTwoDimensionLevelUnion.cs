using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TTwoDimensionLevelUnion
{
	public TTwoDimensionLevel Type { get; set; }

	public object Value { get; set; }

	public TTwoDimensionLevelUnion()
	{
		Type = TTwoDimensionLevel.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDangoBrawlLevelT AsIDangoBrawlLevel()
	{
		return As<IDangoBrawlLevelT>();
	}

	public static TTwoDimensionLevelUnion FromIDangoBrawlLevel(IDangoBrawlLevelT _idangobrawllevel)
	{
		return new TTwoDimensionLevelUnion
		{
			Type = TTwoDimensionLevel.IDangoBrawlLevel,
			Value = _idangobrawllevel
		};
	}

	public IMarbleLevelT AsIMarbleLevel()
	{
		return As<IMarbleLevelT>();
	}

	public static TTwoDimensionLevelUnion FromIMarbleLevel(IMarbleLevelT _imarblelevel)
	{
		return new TTwoDimensionLevelUnion
		{
			Type = TTwoDimensionLevel.IMarbleLevel,
			Value = _imarblelevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTwoDimensionLevelUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTwoDimensionLevel.IDangoBrawlLevel => IDangoBrawlLevel.Pack(builder, _o.AsIDangoBrawlLevel()).Value, 
			TTwoDimensionLevel.IMarbleLevel => IMarbleLevel.Pack(builder, _o.AsIMarbleLevel()).Value, 
			_ => 0, 
		};
	}
}
