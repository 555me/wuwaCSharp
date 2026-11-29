using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IRefSource_UnionUnion
{
	public IRefSource_Union Type { get; set; }

	public object Value { get; set; }

	public IRefSource_UnionUnion()
	{
		Type = IRefSource_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRefSourceT AsIRefSource()
	{
		return As<IRefSourceT>();
	}

	public static IRefSource_UnionUnion FromIRefSource(IRefSourceT _irefsource)
	{
		return new IRefSource_UnionUnion
		{
			Type = IRefSource_Union.IRefSource,
			Value = _irefsource
		};
	}

	public IAwakeEntityRefSourceT AsIAwakeEntityRefSource()
	{
		return As<IAwakeEntityRefSourceT>();
	}

	public static IRefSource_UnionUnion FromIAwakeEntityRefSource(IAwakeEntityRefSourceT _iawakeentityrefsource)
	{
		return new IRefSource_UnionUnion
		{
			Type = IRefSource_Union.IAwakeEntityRefSource,
			Value = _iawakeentityrefsource
		};
	}

	public IDestroyEntityRefSourceT AsIDestroyEntityRefSource()
	{
		return As<IDestroyEntityRefSourceT>();
	}

	public static IRefSource_UnionUnion FromIDestroyEntityRefSource(IDestroyEntityRefSourceT _idestroyentityrefsource)
	{
		return new IRefSource_UnionUnion
		{
			Type = IRefSource_Union.IDestroyEntityRefSource,
			Value = _idestroyentityrefsource
		};
	}

	public IManualOccupationRefSourceT AsIManualOccupationRefSource()
	{
		return As<IManualOccupationRefSourceT>();
	}

	public static IRefSource_UnionUnion FromIManualOccupationRefSource(IManualOccupationRefSourceT _imanualoccupationrefsource)
	{
		return new IRefSource_UnionUnion
		{
			Type = IRefSource_Union.IManualOccupationRefSource,
			Value = _imanualoccupationrefsource
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRefSource_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRefSource_Union.IRefSource => IRefSource.Pack(builder, _o.AsIRefSource()).Value, 
			IRefSource_Union.IAwakeEntityRefSource => IAwakeEntityRefSource.Pack(builder, _o.AsIAwakeEntityRefSource()).Value, 
			IRefSource_Union.IDestroyEntityRefSource => IDestroyEntityRefSource.Pack(builder, _o.AsIDestroyEntityRefSource()).Value, 
			IRefSource_Union.IManualOccupationRefSource => IManualOccupationRefSource.Pack(builder, _o.AsIManualOccupationRefSource()).Value, 
			_ => 0, 
		};
	}
}
