using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckPlayerInputBase_UnionUnion
{
	public ICheckPlayerInputBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckPlayerInputBase_UnionUnion()
	{
		Type = ICheckPlayerInputBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckPlayerInputBaseT AsICheckPlayerInputBase()
	{
		return As<ICheckPlayerInputBaseT>();
	}

	public static ICheckPlayerInputBase_UnionUnion FromICheckPlayerInputBase(ICheckPlayerInputBaseT _icheckplayerinputbase)
	{
		return new ICheckPlayerInputBase_UnionUnion
		{
			Type = ICheckPlayerInputBase_Union.ICheckPlayerInputBase,
			Value = _icheckplayerinputbase
		};
	}

	public ICheckPlayerPressButtonT AsICheckPlayerPressButton()
	{
		return As<ICheckPlayerPressButtonT>();
	}

	public static ICheckPlayerInputBase_UnionUnion FromICheckPlayerPressButton(ICheckPlayerPressButtonT _icheckplayerpressbutton)
	{
		return new ICheckPlayerInputBase_UnionUnion
		{
			Type = ICheckPlayerInputBase_Union.ICheckPlayerPressButton,
			Value = _icheckplayerpressbutton
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckPlayerInputBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckPlayerInputBase_Union.ICheckPlayerInputBase => ICheckPlayerInputBase.Pack(builder, _o.AsICheckPlayerInputBase()).Value, 
			ICheckPlayerInputBase_Union.ICheckPlayerPressButton => ICheckPlayerPressButton.Pack(builder, _o.AsICheckPlayerPressButton()).Value, 
			_ => 0, 
		};
	}
}
