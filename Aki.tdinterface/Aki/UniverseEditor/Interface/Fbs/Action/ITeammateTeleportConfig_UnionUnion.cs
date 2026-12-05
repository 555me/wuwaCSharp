using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeammateTeleportConfig_UnionUnion
{
	public ITeammateTeleportConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ITeammateTeleportConfig_UnionUnion()
	{
		Type = ITeammateTeleportConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeammateTeleportConfigT AsITeammateTeleportConfig()
	{
		return As<ITeammateTeleportConfigT>();
	}

	public static ITeammateTeleportConfig_UnionUnion FromITeammateTeleportConfig(ITeammateTeleportConfigT _iteammateteleportconfig)
	{
		return new ITeammateTeleportConfig_UnionUnion
		{
			Type = ITeammateTeleportConfig_Union.ITeammateTeleportConfig,
			Value = _iteammateteleportconfig
		};
	}

	public ITelePortAfterTimeOutT AsITelePortAfterTimeOut()
	{
		return As<ITelePortAfterTimeOutT>();
	}

	public static ITeammateTeleportConfig_UnionUnion FromITelePortAfterTimeOut(ITelePortAfterTimeOutT _iteleportaftertimeout)
	{
		return new ITeammateTeleportConfig_UnionUnion
		{
			Type = ITeammateTeleportConfig_Union.ITelePortAfterTimeOut,
			Value = _iteleportaftertimeout
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeammateTeleportConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeammateTeleportConfig_Union.ITeammateTeleportConfig => ITeammateTeleportConfig.Pack(builder, _o.AsITeammateTeleportConfig()).Value, 
			ITeammateTeleportConfig_Union.ITelePortAfterTimeOut => ITelePortAfterTimeOut.Pack(builder, _o.AsITelePortAfterTimeOut()).Value, 
			_ => 0, 
		};
	}
}
