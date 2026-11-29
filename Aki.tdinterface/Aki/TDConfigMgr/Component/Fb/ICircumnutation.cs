using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircumnutation : IThrowMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircumnutation Instance;

	private IRenderTrajectoryConfig? _RenderTrajectoryConfigCache;

	private bool _RenderTrajectoryConfigInited;

	public override EThrowMotion Type => (EThrowMotion)Instance.Type;

	public virtual float Velocity => Instance.Velocity;

	public virtual string? VelocityCurve => Instance.VelocityCurve;

	public virtual EDirection Direction => (EDirection)Instance.Direction;

	public virtual float AngularVelocity => Instance.AngularVelocity;

	public virtual float RotationSpeed => Instance.RotationSpeed;

	public virtual string? AngularVelocityCurve => Instance.AngularVelocityCurve;

	public virtual IRenderTrajectoryConfig? RenderTrajectoryConfig
	{
		get
		{
			if (_RenderTrajectoryConfigInited)
			{
				return _RenderTrajectoryConfigCache;
			}
			_RenderTrajectoryConfigInited = true;
			_RenderTrajectoryConfigCache = IRenderTrajectoryConfig.Create(Instance.RenderTrajectoryConfig);
			return _RenderTrajectoryConfigCache;
		}
	}

	public static ICircumnutation Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircumnutation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircumnutation
		{
			Instance = instance.Value
		};
	}
}
