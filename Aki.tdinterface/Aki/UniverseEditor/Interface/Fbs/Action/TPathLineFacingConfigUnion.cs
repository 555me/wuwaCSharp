using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPathLineFacingConfigUnion
{
	public TPathLineFacingConfig Type { get; set; }

	public object Value { get; set; }

	public TPathLineFacingConfigUnion()
	{
		Type = TPathLineFacingConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPathLineFacingCurrentDirectionT AsIPathLineFacingCurrentDirection()
	{
		return As<IPathLineFacingCurrentDirectionT>();
	}

	public static TPathLineFacingConfigUnion FromIPathLineFacingCurrentDirection(IPathLineFacingCurrentDirectionT _ipathlinefacingcurrentdirection)
	{
		return new TPathLineFacingConfigUnion
		{
			Type = TPathLineFacingConfig.IPathLineFacingCurrentDirection,
			Value = _ipathlinefacingcurrentdirection
		};
	}

	public IPathLineFacingCustomDirectionT AsIPathLineFacingCustomDirection()
	{
		return As<IPathLineFacingCustomDirectionT>();
	}

	public static TPathLineFacingConfigUnion FromIPathLineFacingCustomDirection(IPathLineFacingCustomDirectionT _ipathlinefacingcustomdirection)
	{
		return new TPathLineFacingConfigUnion
		{
			Type = TPathLineFacingConfig.IPathLineFacingCustomDirection,
			Value = _ipathlinefacingcustomdirection
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPathLineFacingConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPathLineFacingConfig.IPathLineFacingCurrentDirection => IPathLineFacingCurrentDirection.Pack(builder, _o.AsIPathLineFacingCurrentDirection()).Value, 
			TPathLineFacingConfig.IPathLineFacingCustomDirection => IPathLineFacingCustomDirection.Pack(builder, _o.AsIPathLineFacingCustomDirection()).Value, 
			_ => 0, 
		};
	}
}
