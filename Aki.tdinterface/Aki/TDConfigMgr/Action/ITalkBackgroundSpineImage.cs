using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackgroundSpineImage : ITalkBackground
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkBackgroundSpineImage? FbInstance;

	protected new ITalkBackgroundSpineImage_SetValue? PocoInterface;

	public override ETalkBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkBackgroundType.Clean;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			return PocoInterface?.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	private ITalkBackgroundSpineImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackgroundSpineImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackgroundSpineImage_SetValue());
	}

	public static ITalkBackgroundSpineImage Create(Aki.TDConfigMgr.Action.Fb.ITalkBackgroundSpineImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackgroundSpineImage
		{
			FbInstance = instance
		};
	}

	public static ITalkBackgroundSpineImage CreateFromSetValue(ITalkBackgroundSpineImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackgroundSpineImage
		{
			PocoInterface = value
		};
	}

	public new ITalkBackgroundSpineImage_SetValue ToSetValue()
	{
		return new ITalkBackgroundSpineImage_SetValue
		{
			Type = Type,
			Id = Id,
			IsLoop = IsLoop
		};
	}
}
