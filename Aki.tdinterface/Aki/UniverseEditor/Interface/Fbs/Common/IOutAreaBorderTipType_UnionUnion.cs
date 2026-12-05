using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderTipType_UnionUnion
{
	public IOutAreaBorderTipType_Union Type { get; set; }

	public object Value { get; set; }

	public IOutAreaBorderTipType_UnionUnion()
	{
		Type = IOutAreaBorderTipType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOutAreaBorderTipTypeT AsIOutAreaBorderTipType()
	{
		return As<IOutAreaBorderTipTypeT>();
	}

	public static IOutAreaBorderTipType_UnionUnion FromIOutAreaBorderTipType(IOutAreaBorderTipTypeT _ioutareabordertiptype)
	{
		return new IOutAreaBorderTipType_UnionUnion
		{
			Type = IOutAreaBorderTipType_Union.IOutAreaBorderTipType,
			Value = _ioutareabordertiptype
		};
	}

	public IOutAreaBorderDownTimeTextTipT AsIOutAreaBorderDownTimeTextTip()
	{
		return As<IOutAreaBorderDownTimeTextTipT>();
	}

	public static IOutAreaBorderTipType_UnionUnion FromIOutAreaBorderDownTimeTextTip(IOutAreaBorderDownTimeTextTipT _ioutareaborderdowntimetexttip)
	{
		return new IOutAreaBorderTipType_UnionUnion
		{
			Type = IOutAreaBorderTipType_Union.IOutAreaBorderDownTimeTextTip,
			Value = _ioutareaborderdowntimetexttip
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOutAreaBorderTipType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOutAreaBorderTipType_Union.IOutAreaBorderTipType => IOutAreaBorderTipType.Pack(builder, _o.AsIOutAreaBorderTipType()).Value, 
			IOutAreaBorderTipType_Union.IOutAreaBorderDownTimeTextTip => IOutAreaBorderDownTimeTextTip.Pack(builder, _o.AsIOutAreaBorderDownTimeTextTip()).Value, 
			_ => 0, 
		};
	}
}
