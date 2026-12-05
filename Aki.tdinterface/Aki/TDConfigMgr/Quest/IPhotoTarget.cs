using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhotoTarget
{
	protected Aki.TDConfigMgr.Quest.Fb.IPhotoTarget? FbInstance;

	protected IPhotoTarget_SetValue? PocoInterface;

	private SetVar _SetVarCache;

	private bool _SetVarInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string TidDescription
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDescription;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDescription;
		}
		set
		{
			GetOrCreatePoco().TidDescription = value;
		}
	}

	public virtual bool? IsOptionalTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOptionalTarget;
			}
			return PocoInterface?.IsOptionalTarget;
		}
		set
		{
			GetOrCreatePoco().IsOptionalTarget = value;
		}
	}

	public virtual SetVar? SetVar
	{
		get
		{
			if (_SetVarInited)
			{
				return _SetVarCache;
			}
			_SetVarInited = true;
			if (FbInstance != null)
			{
				_SetVarCache = Aki.TDConfigMgr.Action.SetVar.Create(FbInstance.SetVar);
			}
			else
			{
				_SetVarCache = PocoInterface?.SetVar;
			}
			return _SetVarCache;
		}
		set
		{
			GetOrCreatePoco().SetVar = value;
			_SetVarInited = false;
		}
	}

	public virtual string? EdTidDescription
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDescription;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDescription = value;
		}
	}

	private IPhotoTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotoTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotoTarget_SetValue());
	}

	public static IPhotoTarget Create(Aki.TDConfigMgr.Quest.Fb.IPhotoTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotoTarget
		{
			FbInstance = instance
		};
	}

	public static IPhotoTarget CreateFromSetValue(IPhotoTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotoTarget
		{
			PocoInterface = value
		};
	}

	public IPhotoTarget_SetValue ToSetValue()
	{
		return new IPhotoTarget_SetValue
		{
			EntityId = EntityId,
			TidDescription = TidDescription,
			IsOptionalTarget = IsOptionalTarget,
			SetVar = SetVar,
			EdTidDescription = EdTidDescription
		};
	}
}
