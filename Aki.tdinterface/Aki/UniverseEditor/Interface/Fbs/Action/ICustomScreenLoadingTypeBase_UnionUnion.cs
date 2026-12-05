using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenLoadingTypeBase_UnionUnion
{
	public ICustomScreenLoadingTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICustomScreenLoadingTypeBase_UnionUnion()
	{
		Type = ICustomScreenLoadingTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomScreenLoadingTypeBaseT AsICustomScreenLoadingTypeBase()
	{
		return As<ICustomScreenLoadingTypeBaseT>();
	}

	public static ICustomScreenLoadingTypeBase_UnionUnion FromICustomScreenLoadingTypeBase(ICustomScreenLoadingTypeBaseT _icustomscreenloadingtypebase)
	{
		return new ICustomScreenLoadingTypeBase_UnionUnion
		{
			Type = ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingTypeBase,
			Value = _icustomscreenloadingtypebase
		};
	}

	public ICustomScreenLoadingCyberpunkT AsICustomScreenLoadingCyberpunk()
	{
		return As<ICustomScreenLoadingCyberpunkT>();
	}

	public static ICustomScreenLoadingTypeBase_UnionUnion FromICustomScreenLoadingCyberpunk(ICustomScreenLoadingCyberpunkT _icustomscreenloadingcyberpunk)
	{
		return new ICustomScreenLoadingTypeBase_UnionUnion
		{
			Type = ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingCyberpunk,
			Value = _icustomscreenloadingcyberpunk
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICustomScreenLoadingTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingTypeBase => ICustomScreenLoadingTypeBase.Pack(builder, _o.AsICustomScreenLoadingTypeBase()).Value, 
			ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingCyberpunk => ICustomScreenLoadingCyberpunk.Pack(builder, _o.AsICustomScreenLoadingCyberpunk()).Value, 
			_ => 0, 
		};
	}
}
