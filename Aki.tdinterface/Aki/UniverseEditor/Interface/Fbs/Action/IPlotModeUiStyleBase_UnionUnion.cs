using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlotModeUiStyleBase_UnionUnion
{
	public IPlotModeUiStyleBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPlotModeUiStyleBase_UnionUnion()
	{
		Type = IPlotModeUiStyleBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlotModeUiStyleBaseT AsIPlotModeUiStyleBase()
	{
		return As<IPlotModeUiStyleBaseT>();
	}

	public static IPlotModeUiStyleBase_UnionUnion FromIPlotModeUiStyleBase(IPlotModeUiStyleBaseT _iplotmodeuistylebase)
	{
		return new IPlotModeUiStyleBase_UnionUnion
		{
			Type = IPlotModeUiStyleBase_Union.IPlotModeUiStyleBase,
			Value = _iplotmodeuistylebase
		};
	}

	public IPlotModeUiStyleLevelDT AsIPlotModeUiStyleLevelD()
	{
		return As<IPlotModeUiStyleLevelDT>();
	}

	public static IPlotModeUiStyleBase_UnionUnion FromIPlotModeUiStyleLevelD(IPlotModeUiStyleLevelDT _iplotmodeuistyleleveld)
	{
		return new IPlotModeUiStyleBase_UnionUnion
		{
			Type = IPlotModeUiStyleBase_Union.IPlotModeUiStyleLevelD,
			Value = _iplotmodeuistyleleveld
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPlotModeUiStyleBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPlotModeUiStyleBase_Union.IPlotModeUiStyleBase => IPlotModeUiStyleBase.Pack(builder, _o.AsIPlotModeUiStyleBase()).Value, 
			IPlotModeUiStyleBase_Union.IPlotModeUiStyleLevelD => IPlotModeUiStyleLevelD.Pack(builder, _o.AsIPlotModeUiStyleLevelD()).Value, 
			_ => 0, 
		};
	}
}
