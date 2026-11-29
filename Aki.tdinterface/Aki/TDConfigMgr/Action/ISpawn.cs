using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpawn
{
	protected Aki.TDConfigMgr.Action.Fb.ISpawn? FbInstance;

	protected ISpawn_SetValue? PocoInterface;

	private ITransform _TransformCache;

	private bool _TransformInited;

	public virtual int TemplateGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateGuid;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TemplateGuid;
		}
		set
		{
			GetOrCreatePoco().TemplateGuid = value;
		}
	}

	public virtual ITransform Transform
	{
		get
		{
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			if (FbInstance != null)
			{
				_TransformCache = ITransform.Create(FbInstance.Transform);
			}
			else
			{
				_TransformCache = PocoInterface?.Transform;
			}
			return _TransformCache;
		}
		set
		{
			GetOrCreatePoco().Transform = value;
			_TransformInited = false;
		}
	}

	private ISpawn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawn_SetValue());
	}

	public static ISpawn Create(Aki.TDConfigMgr.Action.Fb.ISpawn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawn
		{
			FbInstance = instance
		};
	}

	public static ISpawn CreateFromSetValue(ISpawn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawn
		{
			PocoInterface = value
		};
	}

	public ISpawn_SetValue ToSetValue()
	{
		return new ISpawn_SetValue
		{
			TemplateGuid = TemplateGuid,
			Transform = Transform
		};
	}
}
