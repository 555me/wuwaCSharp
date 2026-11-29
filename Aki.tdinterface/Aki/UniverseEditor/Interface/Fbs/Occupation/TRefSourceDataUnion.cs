using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class TRefSourceDataUnion
{
	public TRefSourceData Type { get; set; }

	public object Value { get; set; }

	public TRefSourceDataUnion()
	{
		Type = TRefSourceData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAwakeEntityRefSourceT AsIAwakeEntityRefSource()
	{
		return As<IAwakeEntityRefSourceT>();
	}

	public static TRefSourceDataUnion FromIAwakeEntityRefSource(IAwakeEntityRefSourceT _iawakeentityrefsource)
	{
		return new TRefSourceDataUnion
		{
			Type = TRefSourceData.IAwakeEntityRefSource,
			Value = _iawakeentityrefsource
		};
	}

	public IDestroyEntityRefSourceT AsIDestroyEntityRefSource()
	{
		return As<IDestroyEntityRefSourceT>();
	}

	public static TRefSourceDataUnion FromIDestroyEntityRefSource(IDestroyEntityRefSourceT _idestroyentityrefsource)
	{
		return new TRefSourceDataUnion
		{
			Type = TRefSourceData.IDestroyEntityRefSource,
			Value = _idestroyentityrefsource
		};
	}

	public IManualOccupationRefSourceT AsIManualOccupationRefSource()
	{
		return As<IManualOccupationRefSourceT>();
	}

	public static TRefSourceDataUnion FromIManualOccupationRefSource(IManualOccupationRefSourceT _imanualoccupationrefsource)
	{
		return new TRefSourceDataUnion
		{
			Type = TRefSourceData.IManualOccupationRefSource,
			Value = _imanualoccupationrefsource
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRefSourceDataUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRefSourceData.IAwakeEntityRefSource => IAwakeEntityRefSource.Pack(builder, _o.AsIAwakeEntityRefSource()).Value, 
			TRefSourceData.IDestroyEntityRefSource => IDestroyEntityRefSource.Pack(builder, _o.AsIDestroyEntityRefSource()).Value, 
			TRefSourceData.IManualOccupationRefSource => IManualOccupationRefSource.Pack(builder, _o.AsIManualOccupationRefSource()).Value, 
			_ => 0, 
		};
	}
}
