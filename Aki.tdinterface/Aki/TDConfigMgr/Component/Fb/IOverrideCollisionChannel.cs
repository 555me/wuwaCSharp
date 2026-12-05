using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOverrideCollisionChannel
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOverrideCollisionChannel Instance;

	public virtual ECollisionChannelPreset? CollisionChannelPreset
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ECollisionChannelPreset)Instance.CollisionChannelPreset;
		}
	}

	public virtual float? BlurResponseRadius
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BlurResponseRadius;
		}
	}

	public static IOverrideCollisionChannel Create(Aki.UniverseEditor.Interface.Fbs.Component.IOverrideCollisionChannel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOverrideCollisionChannel
		{
			Instance = instance.Value
		};
	}
}
