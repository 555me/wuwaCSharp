using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientTeleportConfigUnion
{
	public TClientTeleportConfig Type { get; set; }

	public object Value { get; set; }

	public TClientTeleportConfigUnion()
	{
		Type = TClientTeleportConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientTpRelativeEntityPosT AsIClientTpRelativeEntityPos()
	{
		return As<IClientTpRelativeEntityPosT>();
	}

	public static TClientTeleportConfigUnion FromIClientTpRelativeEntityPos(IClientTpRelativeEntityPosT _iclienttprelativeentitypos)
	{
		return new TClientTeleportConfigUnion
		{
			Type = TClientTeleportConfig.IClientTpRelativeEntityPos,
			Value = _iclienttprelativeentitypos
		};
	}

	public IClientTpToStreamingTargetPointT AsIClientTpToStreamingTargetPoint()
	{
		return As<IClientTpToStreamingTargetPointT>();
	}

	public static TClientTeleportConfigUnion FromIClientTpToStreamingTargetPoint(IClientTpToStreamingTargetPointT _iclienttptostreamingtargetpoint)
	{
		return new TClientTeleportConfigUnion
		{
			Type = TClientTeleportConfig.IClientTpToStreamingTargetPoint,
			Value = _iclienttptostreamingtargetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientTeleportConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientTeleportConfig.IClientTpRelativeEntityPos => IClientTpRelativeEntityPos.Pack(builder, _o.AsIClientTpRelativeEntityPos()).Value, 
			TClientTeleportConfig.IClientTpToStreamingTargetPoint => IClientTpToStreamingTargetPoint.Pack(builder, _o.AsIClientTpToStreamingTargetPoint()).Value, 
			_ => 0, 
		};
	}
}
