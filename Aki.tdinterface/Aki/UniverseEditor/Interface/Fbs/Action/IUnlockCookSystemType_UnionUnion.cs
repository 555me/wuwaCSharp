using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockCookSystemType_UnionUnion
{
	public IUnlockCookSystemType_Union Type { get; set; }

	public object Value { get; set; }

	public IUnlockCookSystemType_UnionUnion()
	{
		Type = IUnlockCookSystemType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUnlockCookSystemTypeT AsIUnlockCookSystemType()
	{
		return As<IUnlockCookSystemTypeT>();
	}

	public static IUnlockCookSystemType_UnionUnion FromIUnlockCookSystemType(IUnlockCookSystemTypeT _iunlockcooksystemtype)
	{
		return new IUnlockCookSystemType_UnionUnion
		{
			Type = IUnlockCookSystemType_Union.IUnlockCookSystemType,
			Value = _iunlockcooksystemtype
		};
	}

	public IUnlockCookSystemCookBookT AsIUnlockCookSystemCookBook()
	{
		return As<IUnlockCookSystemCookBookT>();
	}

	public static IUnlockCookSystemType_UnionUnion FromIUnlockCookSystemCookBook(IUnlockCookSystemCookBookT _iunlockcooksystemcookbook)
	{
		return new IUnlockCookSystemType_UnionUnion
		{
			Type = IUnlockCookSystemType_Union.IUnlockCookSystemCookBook,
			Value = _iunlockcooksystemcookbook
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUnlockCookSystemType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUnlockCookSystemType_Union.IUnlockCookSystemType => IUnlockCookSystemType.Pack(builder, _o.AsIUnlockCookSystemType()).Value, 
			IUnlockCookSystemType_Union.IUnlockCookSystemCookBook => IUnlockCookSystemCookBook.Pack(builder, _o.AsIUnlockCookSystemCookBook()).Value, 
			_ => 0, 
		};
	}
}
