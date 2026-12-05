using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQteConfig_UnionUnion
{
	public IOpenQteConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IOpenQteConfig_UnionUnion()
	{
		Type = IOpenQteConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOpenQteConfigT AsIOpenQteConfig()
	{
		return As<IOpenQteConfigT>();
	}

	public static IOpenQteConfig_UnionUnion FromIOpenQteConfig(IOpenQteConfigT _iopenqteconfig)
	{
		return new IOpenQteConfig_UnionUnion
		{
			Type = IOpenQteConfig_Union.IOpenQteConfig,
			Value = _iopenqteconfig
		};
	}

	public IOpenPanelQteQteT AsIOpenPanelQteQte()
	{
		return As<IOpenPanelQteQteT>();
	}

	public static IOpenQteConfig_UnionUnion FromIOpenPanelQteQte(IOpenPanelQteQteT _iopenpanelqteqte)
	{
		return new IOpenQteConfig_UnionUnion
		{
			Type = IOpenQteConfig_Union.IOpenPanelQteQte,
			Value = _iopenpanelqteqte
		};
	}

	public IOpenLevelQteT AsIOpenLevelQte()
	{
		return As<IOpenLevelQteT>();
	}

	public static IOpenQteConfig_UnionUnion FromIOpenLevelQte(IOpenLevelQteT _iopenlevelqte)
	{
		return new IOpenQteConfig_UnionUnion
		{
			Type = IOpenQteConfig_Union.IOpenLevelQte,
			Value = _iopenlevelqte
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOpenQteConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOpenQteConfig_Union.IOpenQteConfig => IOpenQteConfig.Pack(builder, _o.AsIOpenQteConfig()).Value, 
			IOpenQteConfig_Union.IOpenPanelQteQte => IOpenPanelQteQte.Pack(builder, _o.AsIOpenPanelQteQte()).Value, 
			IOpenQteConfig_Union.IOpenLevelQte => IOpenLevelQte.Pack(builder, _o.AsIOpenLevelQte()).Value, 
			_ => 0, 
		};
	}
}
