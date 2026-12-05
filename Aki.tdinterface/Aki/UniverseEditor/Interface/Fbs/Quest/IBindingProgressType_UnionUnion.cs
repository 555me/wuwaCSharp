using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBindingProgressType_UnionUnion
{
	public IBindingProgressType_Union Type { get; set; }

	public object Value { get; set; }

	public IBindingProgressType_UnionUnion()
	{
		Type = IBindingProgressType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBindingProgressTypeT AsIBindingProgressType()
	{
		return As<IBindingProgressTypeT>();
	}

	public static IBindingProgressType_UnionUnion FromIBindingProgressType(IBindingProgressTypeT _ibindingprogresstype)
	{
		return new IBindingProgressType_UnionUnion
		{
			Type = IBindingProgressType_Union.IBindingProgressType,
			Value = _ibindingprogresstype
		};
	}

	public IPlayerHavingItemCountT AsIPlayerHavingItemCount()
	{
		return As<IPlayerHavingItemCountT>();
	}

	public static IBindingProgressType_UnionUnion FromIPlayerHavingItemCount(IPlayerHavingItemCountT _iplayerhavingitemcount)
	{
		return new IBindingProgressType_UnionUnion
		{
			Type = IBindingProgressType_Union.IPlayerHavingItemCount,
			Value = _iplayerhavingitemcount
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBindingProgressType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBindingProgressType_Union.IBindingProgressType => IBindingProgressType.Pack(builder, _o.AsIBindingProgressType()).Value, 
			IBindingProgressType_Union.IPlayerHavingItemCount => IPlayerHavingItemCount.Pack(builder, _o.AsIPlayerHavingItemCount()).Value, 
			_ => 0, 
		};
	}
}
