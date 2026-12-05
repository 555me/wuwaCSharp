using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerOption_UnionUnion
{
	public ILimitPlayerOption_Union Type { get; set; }

	public object Value { get; set; }

	public ILimitPlayerOption_UnionUnion()
	{
		Type = ILimitPlayerOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILimitPlayerOptionT AsILimitPlayerOption()
	{
		return As<ILimitPlayerOptionT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerOption(ILimitPlayerOptionT _ilimitplayeroption)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerOption,
			Value = _ilimitplayeroption
		};
	}

	public ILimitPlayerMoveT AsILimitPlayerMove()
	{
		return As<ILimitPlayerMoveT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerMove(ILimitPlayerMoveT _ilimitplayermove)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerMove,
			Value = _ilimitplayermove
		};
	}

	public ILimitPlayerActionT AsILimitPlayerAction()
	{
		return As<ILimitPlayerActionT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerAction(ILimitPlayerActionT _ilimitplayeraction)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerAction,
			Value = _ilimitplayeraction
		};
	}

	public ILimitPlayerCameraT AsILimitPlayerCamera()
	{
		return As<ILimitPlayerCameraT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerCamera(ILimitPlayerCameraT _ilimitplayercamera)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerCamera,
			Value = _ilimitplayercamera
		};
	}

	public ILimitPlayerMouseT AsILimitPlayerMouse()
	{
		return As<ILimitPlayerMouseT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerMouse(ILimitPlayerMouseT _ilimitplayermouse)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerMouse,
			Value = _ilimitplayermouse
		};
	}

	public ILimitPlayerMoveNewT AsILimitPlayerMoveNew()
	{
		return As<ILimitPlayerMoveNewT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerMoveNew(ILimitPlayerMoveNewT _ilimitplayermovenew)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerMoveNew,
			Value = _ilimitplayermovenew
		};
	}

	public ILimitPlayerUIT AsILimitPlayerUI()
	{
		return As<ILimitPlayerUIT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerUI(ILimitPlayerUIT _ilimitplayerui)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerUI,
			Value = _ilimitplayerui
		};
	}

	public ILimitPlayerBlockAllT AsILimitPlayerBlockAll()
	{
		return As<ILimitPlayerBlockAllT>();
	}

	public static ILimitPlayerOption_UnionUnion FromILimitPlayerBlockAll(ILimitPlayerBlockAllT _ilimitplayerblockall)
	{
		return new ILimitPlayerOption_UnionUnion
		{
			Type = ILimitPlayerOption_Union.ILimitPlayerBlockAll,
			Value = _ilimitplayerblockall
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILimitPlayerOption_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILimitPlayerOption_Union.ILimitPlayerOption => ILimitPlayerOption.Pack(builder, _o.AsILimitPlayerOption()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerMove => ILimitPlayerMove.Pack(builder, _o.AsILimitPlayerMove()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerAction => ILimitPlayerAction.Pack(builder, _o.AsILimitPlayerAction()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerCamera => ILimitPlayerCamera.Pack(builder, _o.AsILimitPlayerCamera()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerMouse => ILimitPlayerMouse.Pack(builder, _o.AsILimitPlayerMouse()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerMoveNew => ILimitPlayerMoveNew.Pack(builder, _o.AsILimitPlayerMoveNew()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerUI => ILimitPlayerUI.Pack(builder, _o.AsILimitPlayerUI()).Value, 
			ILimitPlayerOption_Union.ILimitPlayerBlockAll => ILimitPlayerBlockAll.Pack(builder, _o.AsILimitPlayerBlockAll()).Value, 
			_ => 0, 
		};
	}
}
