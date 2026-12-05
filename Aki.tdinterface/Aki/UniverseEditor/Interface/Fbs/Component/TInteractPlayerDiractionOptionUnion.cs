using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInteractPlayerDiractionOptionUnion
{
	public TInteractPlayerDiractionOption Type { get; set; }

	public object Value { get; set; }

	public TInteractPlayerDiractionOptionUnion()
	{
		Type = TInteractPlayerDiractionOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractPlayerDiractionToLeisureT AsIInteractPlayerDiractionToLeisure()
	{
		return As<IInteractPlayerDiractionToLeisureT>();
	}

	public static TInteractPlayerDiractionOptionUnion FromIInteractPlayerDiractionToLeisure(IInteractPlayerDiractionToLeisureT _iinteractplayerdiractiontoleisure)
	{
		return new TInteractPlayerDiractionOptionUnion
		{
			Type = TInteractPlayerDiractionOption.IInteractPlayerDiractionToLeisure,
			Value = _iinteractplayerdiractiontoleisure
		};
	}

	public IInteractPlayerDiractionToNpcT AsIInteractPlayerDiractionToNpc()
	{
		return As<IInteractPlayerDiractionToNpcT>();
	}

	public static TInteractPlayerDiractionOptionUnion FromIInteractPlayerDiractionToNpc(IInteractPlayerDiractionToNpcT _iinteractplayerdiractiontonpc)
	{
		return new TInteractPlayerDiractionOptionUnion
		{
			Type = TInteractPlayerDiractionOption.IInteractPlayerDiractionToNpc,
			Value = _iinteractplayerdiractiontonpc
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractPlayerDiractionOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractPlayerDiractionOption.IInteractPlayerDiractionToLeisure => IInteractPlayerDiractionToLeisure.Pack(builder, _o.AsIInteractPlayerDiractionToLeisure()).Value, 
			TInteractPlayerDiractionOption.IInteractPlayerDiractionToNpc => IInteractPlayerDiractionToNpc.Pack(builder, _o.AsIInteractPlayerDiractionToNpc()).Value, 
			_ => 0, 
		};
	}
}
