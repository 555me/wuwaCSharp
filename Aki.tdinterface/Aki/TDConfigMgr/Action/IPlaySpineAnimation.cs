using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlaySpineAnimation : ISetSpineAnimationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlaySpineAnimation? FbInstance;

	protected new IPlaySpineAnimation_SetValue? PocoInterface;

	public override ESetSpineAnimation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetSpineAnimation.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual bool IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	private IPlaySpineAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlaySpineAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlaySpineAnimation_SetValue());
	}

	public static IPlaySpineAnimation Create(Aki.TDConfigMgr.Action.Fb.IPlaySpineAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlaySpineAnimation
		{
			FbInstance = instance
		};
	}

	public static IPlaySpineAnimation CreateFromSetValue(IPlaySpineAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlaySpineAnimation
		{
			PocoInterface = value
		};
	}

	public new IPlaySpineAnimation_SetValue ToSetValue()
	{
		return new IPlaySpineAnimation_SetValue
		{
			Type = Type,
			Name = Name,
			IsLoop = IsLoop
		};
	}
}
