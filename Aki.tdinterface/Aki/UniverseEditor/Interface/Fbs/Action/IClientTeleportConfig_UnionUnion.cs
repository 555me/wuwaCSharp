using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientTeleportConfig_UnionUnion
{
	public IClientTeleportConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IClientTeleportConfig_UnionUnion()
	{
		Type = IClientTeleportConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientTeleportConfigT AsIClientTeleportConfig()
	{
		return As<IClientTeleportConfigT>();
	}

	public static IClientTeleportConfig_UnionUnion FromIClientTeleportConfig(IClientTeleportConfigT _iclientteleportconfig)
	{
		return new IClientTeleportConfig_UnionUnion
		{
			Type = IClientTeleportConfig_Union.IClientTeleportConfig,
			Value = _iclientteleportconfig
		};
	}

	public IClientTpRelativeEntityPosT AsIClientTpRelativeEntityPos()
	{
		return As<IClientTpRelativeEntityPosT>();
	}

	public static IClientTeleportConfig_UnionUnion FromIClientTpRelativeEntityPos(IClientTpRelativeEntityPosT _iclienttprelativeentitypos)
	{
		return new IClientTeleportConfig_UnionUnion
		{
			Type = IClientTeleportConfig_Union.IClientTpRelativeEntityPos,
			Value = _iclienttprelativeentitypos
		};
	}

	public IClientTpToStreamingTargetPointT AsIClientTpToStreamingTargetPoint()
	{
		return As<IClientTpToStreamingTargetPointT>();
	}

	public static IClientTeleportConfig_UnionUnion FromIClientTpToStreamingTargetPoint(IClientTpToStreamingTargetPointT _iclienttptostreamingtargetpoint)
	{
		return new IClientTeleportConfig_UnionUnion
		{
			Type = IClientTeleportConfig_Union.IClientTpToStreamingTargetPoint,
			Value = _iclienttptostreamingtargetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientTeleportConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientTeleportConfig_Union.IClientTeleportConfig => IClientTeleportConfig.Pack(builder, _o.AsIClientTeleportConfig()).Value, 
			IClientTeleportConfig_Union.IClientTpRelativeEntityPos => IClientTpRelativeEntityPos.Pack(builder, _o.AsIClientTpRelativeEntityPos()).Value, 
			IClientTeleportConfig_Union.IClientTpToStreamingTargetPoint => IClientTpToStreamingTargetPoint.Pack(builder, _o.AsIClientTpToStreamingTargetPoint()).Value, 
			_ => 0, 
		};
	}
}
