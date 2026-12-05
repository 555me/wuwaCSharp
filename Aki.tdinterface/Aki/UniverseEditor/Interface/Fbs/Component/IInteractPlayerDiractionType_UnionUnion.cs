using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractPlayerDiractionType_UnionUnion
{
	public IInteractPlayerDiractionType_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractPlayerDiractionType_UnionUnion()
	{
		Type = IInteractPlayerDiractionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractPlayerDiractionTypeT AsIInteractPlayerDiractionType()
	{
		return As<IInteractPlayerDiractionTypeT>();
	}

	public static IInteractPlayerDiractionType_UnionUnion FromIInteractPlayerDiractionType(IInteractPlayerDiractionTypeT _iinteractplayerdiractiontype)
	{
		return new IInteractPlayerDiractionType_UnionUnion
		{
			Type = IInteractPlayerDiractionType_Union.IInteractPlayerDiractionType,
			Value = _iinteractplayerdiractiontype
		};
	}

	public IInteractPlayerDiractionToNpcT AsIInteractPlayerDiractionToNpc()
	{
		return As<IInteractPlayerDiractionToNpcT>();
	}

	public static IInteractPlayerDiractionType_UnionUnion FromIInteractPlayerDiractionToNpc(IInteractPlayerDiractionToNpcT _iinteractplayerdiractiontonpc)
	{
		return new IInteractPlayerDiractionType_UnionUnion
		{
			Type = IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToNpc,
			Value = _iinteractplayerdiractiontonpc
		};
	}

	public IInteractPlayerDiractionToLeisureT AsIInteractPlayerDiractionToLeisure()
	{
		return As<IInteractPlayerDiractionToLeisureT>();
	}

	public static IInteractPlayerDiractionType_UnionUnion FromIInteractPlayerDiractionToLeisure(IInteractPlayerDiractionToLeisureT _iinteractplayerdiractiontoleisure)
	{
		return new IInteractPlayerDiractionType_UnionUnion
		{
			Type = IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToLeisure,
			Value = _iinteractplayerdiractiontoleisure
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractPlayerDiractionType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionType => IInteractPlayerDiractionType.Pack(builder, _o.AsIInteractPlayerDiractionType()).Value, 
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToNpc => IInteractPlayerDiractionToNpc.Pack(builder, _o.AsIInteractPlayerDiractionToNpc()).Value, 
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToLeisure => IInteractPlayerDiractionToLeisure.Pack(builder, _o.AsIInteractPlayerDiractionToLeisure()).Value, 
			_ => 0, 
		};
	}
}
