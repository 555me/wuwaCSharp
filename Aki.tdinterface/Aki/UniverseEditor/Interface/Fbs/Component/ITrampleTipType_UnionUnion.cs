using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrampleTipType_UnionUnion
{
	public ITrampleTipType_Union Type { get; set; }

	public object Value { get; set; }

	public ITrampleTipType_UnionUnion()
	{
		Type = ITrampleTipType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrampleTipTypeT AsITrampleTipType()
	{
		return As<ITrampleTipTypeT>();
	}

	public static ITrampleTipType_UnionUnion FromITrampleTipType(ITrampleTipTypeT _itrampletiptype)
	{
		return new ITrampleTipType_UnionUnion
		{
			Type = ITrampleTipType_Union.ITrampleTipType,
			Value = _itrampletiptype
		};
	}

	public ICountDownTextTipT AsICountDownTextTip()
	{
		return As<ICountDownTextTipT>();
	}

	public static ITrampleTipType_UnionUnion FromICountDownTextTip(ICountDownTextTipT _icountdowntexttip)
	{
		return new ITrampleTipType_UnionUnion
		{
			Type = ITrampleTipType_Union.ICountDownTextTip,
			Value = _icountdowntexttip
		};
	}

	public IMechaTrackCountDownTipT AsIMechaTrackCountDownTip()
	{
		return As<IMechaTrackCountDownTipT>();
	}

	public static ITrampleTipType_UnionUnion FromIMechaTrackCountDownTip(IMechaTrackCountDownTipT _imechatrackcountdowntip)
	{
		return new ITrampleTipType_UnionUnion
		{
			Type = ITrampleTipType_Union.IMechaTrackCountDownTip,
			Value = _imechatrackcountdowntip
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrampleTipType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrampleTipType_Union.ITrampleTipType => ITrampleTipType.Pack(builder, _o.AsITrampleTipType()).Value, 
			ITrampleTipType_Union.ICountDownTextTip => ICountDownTextTip.Pack(builder, _o.AsICountDownTextTip()).Value, 
			ITrampleTipType_Union.IMechaTrackCountDownTip => IMechaTrackCountDownTip.Pack(builder, _o.AsIMechaTrackCountDownTip()).Value, 
			_ => 0, 
		};
	}
}
