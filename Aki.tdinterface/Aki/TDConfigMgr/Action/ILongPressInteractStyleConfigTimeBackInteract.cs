using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractStyleConfigTimeBackInteract : ILongPressInteractStyleConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfigTimeBackInteract? FbInstance;

	protected new ILongPressInteractStyleConfigTimeBackInteract_SetValue? PocoInterface;

	public override ELongPressInteractStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELongPressInteractStyle.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? TidContent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidContent;
			}
			return PocoInterface?.TidContent;
		}
		set
		{
			GetOrCreatePoco().TidContent = value;
		}
	}

	public virtual float? StartProgress
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartProgress;
			}
			return PocoInterface?.StartProgress;
		}
		set
		{
			GetOrCreatePoco().StartProgress = value;
		}
	}

	public virtual string? EdTidContent
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidContent;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidContent = value;
		}
	}

	private ILongPressInteractStyleConfigTimeBackInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressInteractStyleConfigTimeBackInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractStyleConfigTimeBackInteract_SetValue());
	}

	public static ILongPressInteractStyleConfigTimeBackInteract Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfigTimeBackInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigTimeBackInteract
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractStyleConfigTimeBackInteract CreateFromSetValue(ILongPressInteractStyleConfigTimeBackInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigTimeBackInteract
		{
			PocoInterface = value
		};
	}

	public new ILongPressInteractStyleConfigTimeBackInteract_SetValue ToSetValue()
	{
		return new ILongPressInteractStyleConfigTimeBackInteract_SetValue
		{
			Type = Type,
			TidContent = TidContent,
			StartProgress = StartProgress,
			EdTidContent = EdTidContent
		};
	}
}
