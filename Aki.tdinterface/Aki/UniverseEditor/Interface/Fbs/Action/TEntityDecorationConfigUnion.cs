using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TEntityDecorationConfigUnion
{
	public TEntityDecorationConfig Type { get; set; }

	public object Value { get; set; }

	public TEntityDecorationConfigUnion()
	{
		Type = TEntityDecorationConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAddEntityDecorationT AsIAddEntityDecoration()
	{
		return As<IAddEntityDecorationT>();
	}

	public static TEntityDecorationConfigUnion FromIAddEntityDecoration(IAddEntityDecorationT _iaddentitydecoration)
	{
		return new TEntityDecorationConfigUnion
		{
			Type = TEntityDecorationConfig.IAddEntityDecoration,
			Value = _iaddentitydecoration
		};
	}

	public IRemoveEntityDecorationT AsIRemoveEntityDecoration()
	{
		return As<IRemoveEntityDecorationT>();
	}

	public static TEntityDecorationConfigUnion FromIRemoveEntityDecoration(IRemoveEntityDecorationT _iremoveentitydecoration)
	{
		return new TEntityDecorationConfigUnion
		{
			Type = TEntityDecorationConfig.IRemoveEntityDecoration,
			Value = _iremoveentitydecoration
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEntityDecorationConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEntityDecorationConfig.IAddEntityDecoration => IAddEntityDecoration.Pack(builder, _o.AsIAddEntityDecoration()).Value, 
			TEntityDecorationConfig.IRemoveEntityDecoration => IRemoveEntityDecoration.Pack(builder, _o.AsIRemoveEntityDecoration()).Value, 
			_ => 0, 
		};
	}
}
