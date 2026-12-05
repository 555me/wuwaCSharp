using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IPerformanceModeSetting_UnionUnion
{
	public IPerformanceModeSetting_Union Type { get; set; }

	public object Value { get; set; }

	public IPerformanceModeSetting_UnionUnion()
	{
		Type = IPerformanceModeSetting_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformanceModeSettingT AsIPerformanceModeSetting()
	{
		return As<IPerformanceModeSettingT>();
	}

	public static IPerformanceModeSetting_UnionUnion FromIPerformanceModeSetting(IPerformanceModeSettingT _iperformancemodesetting)
	{
		return new IPerformanceModeSetting_UnionUnion
		{
			Type = IPerformanceModeSetting_Union.IPerformanceModeSetting,
			Value = _iperformancemodesetting
		};
	}

	public IHighPerformanceModeT AsIHighPerformanceMode()
	{
		return As<IHighPerformanceModeT>();
	}

	public static IPerformanceModeSetting_UnionUnion FromIHighPerformanceMode(IHighPerformanceModeT _ihighperformancemode)
	{
		return new IPerformanceModeSetting_UnionUnion
		{
			Type = IPerformanceModeSetting_Union.IHighPerformanceMode,
			Value = _ihighperformancemode
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPerformanceModeSetting_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPerformanceModeSetting_Union.IPerformanceModeSetting => IPerformanceModeSetting.Pack(builder, _o.AsIPerformanceModeSetting()).Value, 
			IPerformanceModeSetting_Union.IHighPerformanceMode => IHighPerformanceMode.Pack(builder, _o.AsIHighPerformanceMode()).Value, 
			_ => 0, 
		};
	}
}
