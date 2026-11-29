using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IJigsawCompletedConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IJigsawCompletedConfig Instance;

	public virtual bool? IsSilentPiece
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsSilentPiece;
		}
	}

	public virtual bool? IsSilentFoundation
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsSilentFoundation;
		}
	}

	public static IJigsawCompletedConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IJigsawCompletedConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawCompletedConfig
		{
			Instance = instance.Value
		};
	}
}
