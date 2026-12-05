using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TExhibitConfigUnion
{
	public TExhibitConfig Type { get; set; }

	public object Value { get; set; }

	public TExhibitConfigUnion()
	{
		Type = TExhibitConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhantomExhibitConfigT AsIPhantomExhibitConfig()
	{
		return As<IPhantomExhibitConfigT>();
	}

	public static TExhibitConfigUnion FromIPhantomExhibitConfig(IPhantomExhibitConfigT _iphantomexhibitconfig)
	{
		return new TExhibitConfigUnion
		{
			Type = TExhibitConfig.IPhantomExhibitConfig,
			Value = _iphantomexhibitconfig
		};
	}

	public IWeaponExhibitConfigT AsIWeaponExhibitConfig()
	{
		return As<IWeaponExhibitConfigT>();
	}

	public static TExhibitConfigUnion FromIWeaponExhibitConfig(IWeaponExhibitConfigT _iweaponexhibitconfig)
	{
		return new TExhibitConfigUnion
		{
			Type = TExhibitConfig.IWeaponExhibitConfig,
			Value = _iweaponexhibitconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TExhibitConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TExhibitConfig.IPhantomExhibitConfig => IPhantomExhibitConfig.Pack(builder, _o.AsIPhantomExhibitConfig()).Value, 
			TExhibitConfig.IWeaponExhibitConfig => IWeaponExhibitConfig.Pack(builder, _o.AsIWeaponExhibitConfig()).Value, 
			_ => 0, 
		};
	}
}
