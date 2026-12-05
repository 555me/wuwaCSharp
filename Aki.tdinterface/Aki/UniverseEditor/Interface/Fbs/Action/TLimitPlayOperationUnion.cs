using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLimitPlayOperationUnion
{
	public TLimitPlayOperation Type { get; set; }

	public object Value { get; set; }

	public TLimitPlayOperationUnion()
	{
		Type = TLimitPlayOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILimitPlayerActionT AsILimitPlayerAction()
	{
		return As<ILimitPlayerActionT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerAction(ILimitPlayerActionT _ilimitplayeraction)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerAction,
			Value = _ilimitplayeraction
		};
	}

	public ILimitPlayerBlockAllT AsILimitPlayerBlockAll()
	{
		return As<ILimitPlayerBlockAllT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerBlockAll(ILimitPlayerBlockAllT _ilimitplayerblockall)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerBlockAll,
			Value = _ilimitplayerblockall
		};
	}

	public ILimitPlayerCameraT AsILimitPlayerCamera()
	{
		return As<ILimitPlayerCameraT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerCamera(ILimitPlayerCameraT _ilimitplayercamera)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerCamera,
			Value = _ilimitplayercamera
		};
	}

	public ILimitPlayerMouseT AsILimitPlayerMouse()
	{
		return As<ILimitPlayerMouseT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerMouse(ILimitPlayerMouseT _ilimitplayermouse)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerMouse,
			Value = _ilimitplayermouse
		};
	}

	public ILimitPlayerMoveT AsILimitPlayerMove()
	{
		return As<ILimitPlayerMoveT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerMove(ILimitPlayerMoveT _ilimitplayermove)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerMove,
			Value = _ilimitplayermove
		};
	}

	public ILimitPlayerMoveNewT AsILimitPlayerMoveNew()
	{
		return As<ILimitPlayerMoveNewT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerMoveNew(ILimitPlayerMoveNewT _ilimitplayermovenew)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerMoveNew,
			Value = _ilimitplayermovenew
		};
	}

	public ILimitPlayerUIT AsILimitPlayerUI()
	{
		return As<ILimitPlayerUIT>();
	}

	public static TLimitPlayOperationUnion FromILimitPlayerUI(ILimitPlayerUIT _ilimitplayerui)
	{
		return new TLimitPlayOperationUnion
		{
			Type = TLimitPlayOperation.ILimitPlayerUI,
			Value = _ilimitplayerui
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLimitPlayOperationUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLimitPlayOperation.ILimitPlayerAction => ILimitPlayerAction.Pack(builder, _o.AsILimitPlayerAction()).Value, 
			TLimitPlayOperation.ILimitPlayerBlockAll => ILimitPlayerBlockAll.Pack(builder, _o.AsILimitPlayerBlockAll()).Value, 
			TLimitPlayOperation.ILimitPlayerCamera => ILimitPlayerCamera.Pack(builder, _o.AsILimitPlayerCamera()).Value, 
			TLimitPlayOperation.ILimitPlayerMouse => ILimitPlayerMouse.Pack(builder, _o.AsILimitPlayerMouse()).Value, 
			TLimitPlayOperation.ILimitPlayerMove => ILimitPlayerMove.Pack(builder, _o.AsILimitPlayerMove()).Value, 
			TLimitPlayOperation.ILimitPlayerMoveNew => ILimitPlayerMoveNew.Pack(builder, _o.AsILimitPlayerMoveNew()).Value, 
			TLimitPlayOperation.ILimitPlayerUI => ILimitPlayerUI.Pack(builder, _o.AsILimitPlayerUI()).Value, 
			_ => 0, 
		};
	}
}
