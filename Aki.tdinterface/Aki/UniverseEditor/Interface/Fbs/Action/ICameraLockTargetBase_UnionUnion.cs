using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLockTargetBase_UnionUnion
{
	public ICameraLockTargetBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICameraLockTargetBase_UnionUnion()
	{
		Type = ICameraLockTargetBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICameraLockTargetBaseT AsICameraLockTargetBase()
	{
		return As<ICameraLockTargetBaseT>();
	}

	public static ICameraLockTargetBase_UnionUnion FromICameraLockTargetBase(ICameraLockTargetBaseT _icameralocktargetbase)
	{
		return new ICameraLockTargetBase_UnionUnion
		{
			Type = ICameraLockTargetBase_Union.ICameraLockTargetBase,
			Value = _icameralocktargetbase
		};
	}

	public ICameraLockTargetPositionT AsICameraLockTargetPosition()
	{
		return As<ICameraLockTargetPositionT>();
	}

	public static ICameraLockTargetBase_UnionUnion FromICameraLockTargetPosition(ICameraLockTargetPositionT _icameralocktargetposition)
	{
		return new ICameraLockTargetBase_UnionUnion
		{
			Type = ICameraLockTargetBase_Union.ICameraLockTargetPosition,
			Value = _icameralocktargetposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICameraLockTargetBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICameraLockTargetBase_Union.ICameraLockTargetBase => ICameraLockTargetBase.Pack(builder, _o.AsICameraLockTargetBase()).Value, 
			ICameraLockTargetBase_Union.ICameraLockTargetPosition => ICameraLockTargetPosition.Pack(builder, _o.AsICameraLockTargetPosition()).Value, 
			_ => 0, 
		};
	}
}
