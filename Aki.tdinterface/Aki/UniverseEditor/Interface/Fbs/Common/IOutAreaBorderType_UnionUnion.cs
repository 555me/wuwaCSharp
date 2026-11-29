using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderType_UnionUnion
{
	public IOutAreaBorderType_Union Type { get; set; }

	public object Value { get; set; }

	public IOutAreaBorderType_UnionUnion()
	{
		Type = IOutAreaBorderType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOutAreaBorderTypeT AsIOutAreaBorderType()
	{
		return As<IOutAreaBorderTypeT>();
	}

	public static IOutAreaBorderType_UnionUnion FromIOutAreaBorderType(IOutAreaBorderTypeT _ioutareabordertype)
	{
		return new IOutAreaBorderType_UnionUnion
		{
			Type = IOutAreaBorderType_Union.IOutAreaBorderType,
			Value = _ioutareabordertype
		};
	}

	public IOutAreaBorderTimerConfigT AsIOutAreaBorderTimerConfig()
	{
		return As<IOutAreaBorderTimerConfigT>();
	}

	public static IOutAreaBorderType_UnionUnion FromIOutAreaBorderTimerConfig(IOutAreaBorderTimerConfigT _ioutareabordertimerconfig)
	{
		return new IOutAreaBorderType_UnionUnion
		{
			Type = IOutAreaBorderType_Union.IOutAreaBorderTimerConfig,
			Value = _ioutareabordertimerconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOutAreaBorderType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOutAreaBorderType_Union.IOutAreaBorderType => IOutAreaBorderType.Pack(builder, _o.AsIOutAreaBorderType()).Value, 
			IOutAreaBorderType_Union.IOutAreaBorderTimerConfig => IOutAreaBorderTimerConfig.Pack(builder, _o.AsIOutAreaBorderTimerConfig()).Value, 
			_ => 0, 
		};
	}
}
