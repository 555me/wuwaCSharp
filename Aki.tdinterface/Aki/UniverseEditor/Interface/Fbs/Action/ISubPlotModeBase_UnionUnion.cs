using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubPlotModeBase_UnionUnion
{
	public ISubPlotModeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISubPlotModeBase_UnionUnion()
	{
		Type = ISubPlotModeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubPlotModeBaseT AsISubPlotModeBase()
	{
		return As<ISubPlotModeBaseT>();
	}

	public static ISubPlotModeBase_UnionUnion FromISubPlotModeBase(ISubPlotModeBaseT _isubplotmodebase)
	{
		return new ISubPlotModeBase_UnionUnion
		{
			Type = ISubPlotModeBase_Union.ISubPlotModeBase,
			Value = _isubplotmodebase
		};
	}

	public ISubPlotModePromptWithProfilePicT AsISubPlotModePromptWithProfilePic()
	{
		return As<ISubPlotModePromptWithProfilePicT>();
	}

	public static ISubPlotModeBase_UnionUnion FromISubPlotModePromptWithProfilePic(ISubPlotModePromptWithProfilePicT _isubplotmodepromptwithprofilepic)
	{
		return new ISubPlotModeBase_UnionUnion
		{
			Type = ISubPlotModeBase_Union.ISubPlotModePromptWithProfilePic,
			Value = _isubplotmodepromptwithprofilepic
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISubPlotModeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISubPlotModeBase_Union.ISubPlotModeBase => ISubPlotModeBase.Pack(builder, _o.AsISubPlotModeBase()).Value, 
			ISubPlotModeBase_Union.ISubPlotModePromptWithProfilePic => ISubPlotModePromptWithProfilePic.Pack(builder, _o.AsISubPlotModePromptWithProfilePic()).Value, 
			_ => 0, 
		};
	}
}
