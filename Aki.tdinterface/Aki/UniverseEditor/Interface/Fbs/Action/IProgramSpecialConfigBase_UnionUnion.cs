using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IProgramSpecialConfigBase_UnionUnion
{
	public IProgramSpecialConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IProgramSpecialConfigBase_UnionUnion()
	{
		Type = IProgramSpecialConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProgramSpecialConfigBaseT AsIProgramSpecialConfigBase()
	{
		return As<IProgramSpecialConfigBaseT>();
	}

	public static IProgramSpecialConfigBase_UnionUnion FromIProgramSpecialConfigBase(IProgramSpecialConfigBaseT _iprogramspecialconfigbase)
	{
		return new IProgramSpecialConfigBase_UnionUnion
		{
			Type = IProgramSpecialConfigBase_Union.IProgramSpecialConfigBase,
			Value = _iprogramspecialconfigbase
		};
	}

	public IMp4UiReplaceMaterialT AsIMp4UiReplaceMaterial()
	{
		return As<IMp4UiReplaceMaterialT>();
	}

	public static IProgramSpecialConfigBase_UnionUnion FromIMp4UiReplaceMaterial(IMp4UiReplaceMaterialT _imp4uireplacematerial)
	{
		return new IProgramSpecialConfigBase_UnionUnion
		{
			Type = IProgramSpecialConfigBase_Union.IMp4UiReplaceMaterial,
			Value = _imp4uireplacematerial
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProgramSpecialConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProgramSpecialConfigBase_Union.IProgramSpecialConfigBase => IProgramSpecialConfigBase.Pack(builder, _o.AsIProgramSpecialConfigBase()).Value, 
			IProgramSpecialConfigBase_Union.IMp4UiReplaceMaterial => IMp4UiReplaceMaterial.Pack(builder, _o.AsIMp4UiReplaceMaterial()).Value, 
			_ => 0, 
		};
	}
}
