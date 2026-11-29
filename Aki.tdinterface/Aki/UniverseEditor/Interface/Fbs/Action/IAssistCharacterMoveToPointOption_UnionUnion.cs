using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterMoveToPointOption_UnionUnion
{
	public IAssistCharacterMoveToPointOption_Union Type { get; set; }

	public object Value { get; set; }

	public IAssistCharacterMoveToPointOption_UnionUnion()
	{
		Type = IAssistCharacterMoveToPointOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterMoveToPointOptionT AsIAssistCharacterMoveToPointOption()
	{
		return As<IAssistCharacterMoveToPointOptionT>();
	}

	public static IAssistCharacterMoveToPointOption_UnionUnion FromIAssistCharacterMoveToPointOption(IAssistCharacterMoveToPointOptionT _iassistcharactermovetopointoption)
	{
		return new IAssistCharacterMoveToPointOption_UnionUnion
		{
			Type = IAssistCharacterMoveToPointOption_Union.IAssistCharacterMoveToPointOption,
			Value = _iassistcharactermovetopointoption
		};
	}

	public IAssistCharacterEnterMoveToPointT AsIAssistCharacterEnterMoveToPoint()
	{
		return As<IAssistCharacterEnterMoveToPointT>();
	}

	public static IAssistCharacterMoveToPointOption_UnionUnion FromIAssistCharacterEnterMoveToPoint(IAssistCharacterEnterMoveToPointT _iassistcharacterentermovetopoint)
	{
		return new IAssistCharacterMoveToPointOption_UnionUnion
		{
			Type = IAssistCharacterMoveToPointOption_Union.IAssistCharacterEnterMoveToPoint,
			Value = _iassistcharacterentermovetopoint
		};
	}

	public IAssistCharacterExitMoveToPointT AsIAssistCharacterExitMoveToPoint()
	{
		return As<IAssistCharacterExitMoveToPointT>();
	}

	public static IAssistCharacterMoveToPointOption_UnionUnion FromIAssistCharacterExitMoveToPoint(IAssistCharacterExitMoveToPointT _iassistcharacterexitmovetopoint)
	{
		return new IAssistCharacterMoveToPointOption_UnionUnion
		{
			Type = IAssistCharacterMoveToPointOption_Union.IAssistCharacterExitMoveToPoint,
			Value = _iassistcharacterexitmovetopoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAssistCharacterMoveToPointOption_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterMoveToPointOption => IAssistCharacterMoveToPointOption.Pack(builder, _o.AsIAssistCharacterMoveToPointOption()).Value, 
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterEnterMoveToPoint => IAssistCharacterEnterMoveToPoint.Pack(builder, _o.AsIAssistCharacterEnterMoveToPoint()).Value, 
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterExitMoveToPoint => IAssistCharacterExitMoveToPoint.Pack(builder, _o.AsIAssistCharacterExitMoveToPoint()).Value, 
			_ => 0, 
		};
	}
}
