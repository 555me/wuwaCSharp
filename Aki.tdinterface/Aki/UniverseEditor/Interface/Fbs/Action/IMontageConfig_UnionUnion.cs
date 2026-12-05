using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageConfig_UnionUnion
{
	public IMontageConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IMontageConfig_UnionUnion()
	{
		Type = IMontageConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMontageConfigT AsIMontageConfig()
	{
		return As<IMontageConfigT>();
	}

	public static IMontageConfig_UnionUnion FromIMontageConfig(IMontageConfigT _imontageconfig)
	{
		return new IMontageConfig_UnionUnion
		{
			Type = IMontageConfig_Union.IMontageConfig,
			Value = _imontageconfig
		};
	}

	public IMontageAssetT AsIMontageAsset()
	{
		return As<IMontageAssetT>();
	}

	public static IMontageConfig_UnionUnion FromIMontageAsset(IMontageAssetT _imontageasset)
	{
		return new IMontageConfig_UnionUnion
		{
			Type = IMontageConfig_Union.IMontageAsset,
			Value = _imontageasset
		};
	}

	public IMontageRegisteredT AsIMontageRegistered()
	{
		return As<IMontageRegisteredT>();
	}

	public static IMontageConfig_UnionUnion FromIMontageRegistered(IMontageRegisteredT _imontageregistered)
	{
		return new IMontageConfig_UnionUnion
		{
			Type = IMontageConfig_Union.IMontageRegistered,
			Value = _imontageregistered
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMontageConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMontageConfig_Union.IMontageConfig => IMontageConfig.Pack(builder, _o.AsIMontageConfig()).Value, 
			IMontageConfig_Union.IMontageAsset => IMontageAsset.Pack(builder, _o.AsIMontageAsset()).Value, 
			IMontageConfig_Union.IMontageRegistered => IMontageRegistered.Pack(builder, _o.AsIMontageRegistered()).Value, 
			_ => 0, 
		};
	}
}
