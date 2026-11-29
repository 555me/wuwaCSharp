using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerAiControlBase_UnionUnion
{
	public IPlayerAiControlBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPlayerAiControlBase_UnionUnion()
	{
		Type = IPlayerAiControlBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayerAiControlBaseT AsIPlayerAiControlBase()
	{
		return As<IPlayerAiControlBaseT>();
	}

	public static IPlayerAiControlBase_UnionUnion FromIPlayerAiControlBase(IPlayerAiControlBaseT _iplayeraicontrolbase)
	{
		return new IPlayerAiControlBase_UnionUnion
		{
			Type = IPlayerAiControlBase_Union.IPlayerAiControlBase,
			Value = _iplayeraicontrolbase
		};
	}

	public IEnablePlayerAiControlT AsIEnablePlayerAiControl()
	{
		return As<IEnablePlayerAiControlT>();
	}

	public static IPlayerAiControlBase_UnionUnion FromIEnablePlayerAiControl(IEnablePlayerAiControlT _ienableplayeraicontrol)
	{
		return new IPlayerAiControlBase_UnionUnion
		{
			Type = IPlayerAiControlBase_Union.IEnablePlayerAiControl,
			Value = _ienableplayeraicontrol
		};
	}

	public IDisablePlayerAiControlT AsIDisablePlayerAiControl()
	{
		return As<IDisablePlayerAiControlT>();
	}

	public static IPlayerAiControlBase_UnionUnion FromIDisablePlayerAiControl(IDisablePlayerAiControlT _idisableplayeraicontrol)
	{
		return new IPlayerAiControlBase_UnionUnion
		{
			Type = IPlayerAiControlBase_Union.IDisablePlayerAiControl,
			Value = _idisableplayeraicontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPlayerAiControlBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPlayerAiControlBase_Union.IPlayerAiControlBase => IPlayerAiControlBase.Pack(builder, _o.AsIPlayerAiControlBase()).Value, 
			IPlayerAiControlBase_Union.IEnablePlayerAiControl => IEnablePlayerAiControl.Pack(builder, _o.AsIEnablePlayerAiControl()).Value, 
			IPlayerAiControlBase_Union.IDisablePlayerAiControl => IDisablePlayerAiControl.Pack(builder, _o.AsIDisablePlayerAiControl()).Value, 
			_ => 0, 
		};
	}
}
