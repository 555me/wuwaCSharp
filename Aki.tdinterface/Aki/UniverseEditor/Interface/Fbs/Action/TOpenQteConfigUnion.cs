using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TOpenQteConfigUnion
{
	public TOpenQteConfig Type { get; set; }

	public object Value { get; set; }

	public TOpenQteConfigUnion()
	{
		Type = TOpenQteConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOpenLevelQteT AsIOpenLevelQte()
	{
		return As<IOpenLevelQteT>();
	}

	public static TOpenQteConfigUnion FromIOpenLevelQte(IOpenLevelQteT _iopenlevelqte)
	{
		return new TOpenQteConfigUnion
		{
			Type = TOpenQteConfig.IOpenLevelQte,
			Value = _iopenlevelqte
		};
	}

	public IOpenPanelQteQteT AsIOpenPanelQteQte()
	{
		return As<IOpenPanelQteQteT>();
	}

	public static TOpenQteConfigUnion FromIOpenPanelQteQte(IOpenPanelQteQteT _iopenpanelqteqte)
	{
		return new TOpenQteConfigUnion
		{
			Type = TOpenQteConfig.IOpenPanelQteQte,
			Value = _iopenpanelqteqte
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOpenQteConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TOpenQteConfig.IOpenLevelQte => IOpenLevelQte.Pack(builder, _o.AsIOpenLevelQte()).Value, 
			TOpenQteConfig.IOpenPanelQteQte => IOpenPanelQteQte.Pack(builder, _o.AsIOpenPanelQteQte()).Value, 
			_ => 0, 
		};
	}
}
