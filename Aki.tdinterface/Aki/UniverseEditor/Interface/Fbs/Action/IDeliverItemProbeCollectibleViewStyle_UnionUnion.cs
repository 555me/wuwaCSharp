using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeliverItemProbeCollectibleViewStyle_UnionUnion
{
	public IDeliverItemProbeCollectibleViewStyle_Union Type { get; set; }

	public object Value { get; set; }

	public IDeliverItemProbeCollectibleViewStyle_UnionUnion()
	{
		Type = IDeliverItemProbeCollectibleViewStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDeliverItemProbeCollectibleViewStyleT AsIDeliverItemProbeCollectibleViewStyle()
	{
		return As<IDeliverItemProbeCollectibleViewStyleT>();
	}

	public static IDeliverItemProbeCollectibleViewStyle_UnionUnion FromIDeliverItemProbeCollectibleViewStyle(IDeliverItemProbeCollectibleViewStyleT _ideliveritemprobecollectibleviewstyle)
	{
		return new IDeliverItemProbeCollectibleViewStyle_UnionUnion
		{
			Type = IDeliverItemProbeCollectibleViewStyle_Union.IDeliverItemProbeCollectibleViewStyle,
			Value = _ideliveritemprobecollectibleviewstyle
		};
	}

	public IHandInItemViewStyleT AsIHandInItemViewStyle()
	{
		return As<IHandInItemViewStyleT>();
	}

	public static IDeliverItemProbeCollectibleViewStyle_UnionUnion FromIHandInItemViewStyle(IHandInItemViewStyleT _ihandinitemviewstyle)
	{
		return new IDeliverItemProbeCollectibleViewStyle_UnionUnion
		{
			Type = IDeliverItemProbeCollectibleViewStyle_Union.IHandInItemViewStyle,
			Value = _ihandinitemviewstyle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDeliverItemProbeCollectibleViewStyle_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDeliverItemProbeCollectibleViewStyle_Union.IDeliverItemProbeCollectibleViewStyle => IDeliverItemProbeCollectibleViewStyle.Pack(builder, _o.AsIDeliverItemProbeCollectibleViewStyle()).Value, 
			IDeliverItemProbeCollectibleViewStyle_Union.IHandInItemViewStyle => IHandInItemViewStyle.Pack(builder, _o.AsIHandInItemViewStyle()).Value, 
			_ => 0, 
		};
	}
}
