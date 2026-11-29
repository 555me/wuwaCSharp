using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowMotionLevitate : IThrowMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowMotionLevitate Instance;

	private IRenderTrajectoryConfig? _RenderTrajectoryConfigCache;

	private bool _RenderTrajectoryConfigInited;

	public override EThrowMotion Type => (EThrowMotion)Instance.Type;

	public virtual float Velocity => Instance.Velocity;

	public virtual string? VelocityCurve => Instance.VelocityCurve;

	public virtual float MoveTime => Instance.MoveTime;

	public virtual float? RayRadius
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RayRadius;
		}
	}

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

	public static IThrowMotionLevitate Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowMotionLevitate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowMotionLevitate
		{
			Instance = instance.Value
		};
	}
}
