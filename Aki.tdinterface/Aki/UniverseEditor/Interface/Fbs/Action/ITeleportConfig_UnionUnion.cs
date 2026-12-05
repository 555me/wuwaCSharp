using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportConfig_UnionUnion
{
	public ITeleportConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleportConfig_UnionUnion()
	{
		Type = ITeleportConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleportConfigT AsITeleportConfig()
	{
		return As<ITeleportConfigT>();
	}

	public static ITeleportConfig_UnionUnion FromITeleportConfig(ITeleportConfigT _iteleportconfig)
	{
		return new ITeleportConfig_UnionUnion
		{
			Type = ITeleportConfig_Union.ITeleportConfig,
			Value = _iteleportconfig
		};
	}

	public IFixedPosT AsIFixedPos()
	{
		return As<IFixedPosT>();
	}

	public static ITeleportConfig_UnionUnion FromIFixedPos(IFixedPosT _ifixedpos)
	{
		return new ITeleportConfig_UnionUnion
		{
			Type = ITeleportConfig_Union.IFixedPos,
			Value = _ifixedpos
		};
	}

	public INearestEntityT AsINearestEntity()
	{
		return As<INearestEntityT>();
	}

	public static ITeleportConfig_UnionUnion FromINearestEntity(INearestEntityT _inearestentity)
	{
		return new ITeleportConfig_UnionUnion
		{
			Type = ITeleportConfig_Union.INearestEntity,
			Value = _inearestentity
		};
	}

	public IGravityFlipFixedPosT AsIGravityFlipFixedPos()
	{
		return As<IGravityFlipFixedPosT>();
	}

	public static ITeleportConfig_UnionUnion FromIGravityFlipFixedPos(IGravityFlipFixedPosT _igravityflipfixedpos)
	{
		return new ITeleportConfig_UnionUnion
		{
			Type = ITeleportConfig_Union.IGravityFlipFixedPos,
			Value = _igravityflipfixedpos
		};
	}

	public ISafePosT AsISafePos()
	{
		return As<ISafePosT>();
	}

	public static ITeleportConfig_UnionUnion FromISafePos(ISafePosT _isafepos)
	{
		return new ITeleportConfig_UnionUnion
		{
			Type = ITeleportConfig_Union.ISafePos,
			Value = _isafepos
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleportConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleportConfig_Union.ITeleportConfig => ITeleportConfig.Pack(builder, _o.AsITeleportConfig()).Value, 
			ITeleportConfig_Union.IFixedPos => IFixedPos.Pack(builder, _o.AsIFixedPos()).Value, 
			ITeleportConfig_Union.INearestEntity => INearestEntity.Pack(builder, _o.AsINearestEntity()).Value, 
			ITeleportConfig_Union.IGravityFlipFixedPos => IGravityFlipFixedPos.Pack(builder, _o.AsIGravityFlipFixedPos()).Value, 
			ITeleportConfig_Union.ISafePos => ISafePos.Pack(builder, _o.AsISafePos()).Value, 
			_ => 0, 
		};
	}
}
