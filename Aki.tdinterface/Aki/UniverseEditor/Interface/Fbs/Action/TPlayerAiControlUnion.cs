using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPlayerAiControlUnion
{
	public TPlayerAiControl Type { get; set; }

	public object Value { get; set; }

	public TPlayerAiControlUnion()
	{
		Type = TPlayerAiControl.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisablePlayerAiControlT AsIDisablePlayerAiControl()
	{
		return As<IDisablePlayerAiControlT>();
	}

	public static TPlayerAiControlUnion FromIDisablePlayerAiControl(IDisablePlayerAiControlT _idisableplayeraicontrol)
	{
		return new TPlayerAiControlUnion
		{
			Type = TPlayerAiControl.IDisablePlayerAiControl,
			Value = _idisableplayeraicontrol
		};
	}

	public IEnablePlayerAiControlT AsIEnablePlayerAiControl()
	{
		return As<IEnablePlayerAiControlT>();
	}

	public static TPlayerAiControlUnion FromIEnablePlayerAiControl(IEnablePlayerAiControlT _ienableplayeraicontrol)
	{
		return new TPlayerAiControlUnion
		{
			Type = TPlayerAiControl.IEnablePlayerAiControl,
			Value = _ienableplayeraicontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPlayerAiControlUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPlayerAiControl.IDisablePlayerAiControl => IDisablePlayerAiControl.Pack(builder, _o.AsIDisablePlayerAiControl()).Value, 
			TPlayerAiControl.IEnablePlayerAiControl => IEnablePlayerAiControl.Pack(builder, _o.AsIEnablePlayerAiControl()).Value, 
			_ => 0, 
		};
	}
}
