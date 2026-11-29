using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TAssistCharacterMoveToPointOptionUnion
{
	public TAssistCharacterMoveToPointOption Type { get; set; }

	public object Value { get; set; }

	public TAssistCharacterMoveToPointOptionUnion()
	{
		Type = TAssistCharacterMoveToPointOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterEnterMoveToPointT AsIAssistCharacterEnterMoveToPoint()
	{
		return As<IAssistCharacterEnterMoveToPointT>();
	}

	public static TAssistCharacterMoveToPointOptionUnion FromIAssistCharacterEnterMoveToPoint(IAssistCharacterEnterMoveToPointT _iassistcharacterentermovetopoint)
	{
		return new TAssistCharacterMoveToPointOptionUnion
		{
			Type = TAssistCharacterMoveToPointOption.IAssistCharacterEnterMoveToPoint,
			Value = _iassistcharacterentermovetopoint
		};
	}

	public IAssistCharacterExitMoveToPointT AsIAssistCharacterExitMoveToPoint()
	{
		return As<IAssistCharacterExitMoveToPointT>();
	}

	public static TAssistCharacterMoveToPointOptionUnion FromIAssistCharacterExitMoveToPoint(IAssistCharacterExitMoveToPointT _iassistcharacterexitmovetopoint)
	{
		return new TAssistCharacterMoveToPointOptionUnion
		{
			Type = TAssistCharacterMoveToPointOption.IAssistCharacterExitMoveToPoint,
			Value = _iassistcharacterexitmovetopoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAssistCharacterMoveToPointOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAssistCharacterMoveToPointOption.IAssistCharacterEnterMoveToPoint => IAssistCharacterEnterMoveToPoint.Pack(builder, _o.AsIAssistCharacterEnterMoveToPoint()).Value, 
			TAssistCharacterMoveToPointOption.IAssistCharacterExitMoveToPoint => IAssistCharacterExitMoveToPoint.Pack(builder, _o.AsIAssistCharacterExitMoveToPoint()).Value, 
			_ => 0, 
		};
	}
}
