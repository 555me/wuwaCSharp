using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TetrisThrowBlock : ActionParams
{
	private ITetrisThrowBlock Instance;

	public virtual string ShapeName => Instance.ShapeName;

	public virtual int PosIndex => Instance.PosIndex;

	public virtual int HeightIndex => Instance.HeightIndex;

	public virtual ETetrisRotation Rotation => (ETetrisRotation)Instance.Rotation;

	public virtual bool? IsDelayFall
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsDelayFall;
		}
	}

	public virtual int? FallSpeed
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FallSpeed;
		}
	}

	public virtual int? FallAcceleration
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FallAcceleration;
		}
	}

	public static TetrisThrowBlock Create(ITetrisThrowBlock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TetrisThrowBlock
		{
			Instance = instance.Value
		};
	}
}
