using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMontageConfigUnion
{
	public TMontageConfig Type { get; set; }

	public object Value { get; set; }

	public TMontageConfigUnion()
	{
		Type = TMontageConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMontageAssetT AsIMontageAsset()
	{
		return As<IMontageAssetT>();
	}

	public static TMontageConfigUnion FromIMontageAsset(IMontageAssetT _imontageasset)
	{
		return new TMontageConfigUnion
		{
			Type = TMontageConfig.IMontageAsset,
			Value = _imontageasset
		};
	}

	public IMontageRegisteredT AsIMontageRegistered()
	{
		return As<IMontageRegisteredT>();
	}

	public static TMontageConfigUnion FromIMontageRegistered(IMontageRegisteredT _imontageregistered)
	{
		return new TMontageConfigUnion
		{
			Type = TMontageConfig.IMontageRegistered,
			Value = _imontageregistered
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMontageConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMontageConfig.IMontageAsset => IMontageAsset.Pack(builder, _o.AsIMontageAsset()).Value, 
			TMontageConfig.IMontageRegistered => IMontageRegistered.Pack(builder, _o.AsIMontageRegistered()).Value, 
			_ => 0, 
		};
	}
}
