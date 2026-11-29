using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTeleportConfigUnion
{
	public TTeleportConfig Type { get; set; }

	public object Value { get; set; }

	public TTeleportConfigUnion()
	{
		Type = TTeleportConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFixedPosT AsIFixedPos()
	{
		return As<IFixedPosT>();
	}

	public static TTeleportConfigUnion FromIFixedPos(IFixedPosT _ifixedpos)
	{
		return new TTeleportConfigUnion
		{
			Type = TTeleportConfig.IFixedPos,
			Value = _ifixedpos
		};
	}

	public IGravityFlipFixedPosT AsIGravityFlipFixedPos()
	{
		return As<IGravityFlipFixedPosT>();
	}

	public static TTeleportConfigUnion FromIGravityFlipFixedPos(IGravityFlipFixedPosT _igravityflipfixedpos)
	{
		return new TTeleportConfigUnion
		{
			Type = TTeleportConfig.IGravityFlipFixedPos,
			Value = _igravityflipfixedpos
		};
	}

	public INearestEntityT AsINearestEntity()
	{
		return As<INearestEntityT>();
	}

	public static TTeleportConfigUnion FromINearestEntity(INearestEntityT _inearestentity)
	{
		return new TTeleportConfigUnion
		{
			Type = TTeleportConfig.INearestEntity,
			Value = _inearestentity
		};
	}

	public ISafePosT AsISafePos()
	{
		return As<ISafePosT>();
	}

	public static TTeleportConfigUnion FromISafePos(ISafePosT _isafepos)
	{
		return new TTeleportConfigUnion
		{
			Type = TTeleportConfig.ISafePos,
			Value = _isafepos
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTeleportConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTeleportConfig.IFixedPos => IFixedPos.Pack(builder, _o.AsIFixedPos()).Value, 
			TTeleportConfig.IGravityFlipFixedPos => IGravityFlipFixedPos.Pack(builder, _o.AsIGravityFlipFixedPos()).Value, 
			TTeleportConfig.INearestEntity => INearestEntity.Pack(builder, _o.AsINearestEntity()).Value, 
			TTeleportConfig.ISafePos => ISafePos.Pack(builder, _o.AsISafePos()).Value, 
			_ => 0, 
		};
	}
}
