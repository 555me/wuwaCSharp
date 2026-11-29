using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SpawnChild : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SpawnChild? FbInstance;

	protected SpawnChild_SetValue? PocoInterface;

	private ITransform _TransformCache;

	private bool _TransformInited;

	public virtual string TemplateGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateGuid;
			}
			if (PocoInterface == null)
			{
				return null;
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

	private SpawnChild_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SpawnChild 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SpawnChild_SetValue());
	}

	public static SpawnChild Create(Aki.TDConfigMgr.Action.Fb.SpawnChild? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SpawnChild
		{
			FbInstance = instance
		};
	}

	public static SpawnChild CreateFromSetValue(SpawnChild_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SpawnChild
		{
			PocoInterface = value
		};
	}

	public SpawnChild_SetValue ToSetValue()
	{
		return new SpawnChild_SetValue
		{
			TemplateGuid = TemplateGuid,
			Transform = Transform
		};
	}
}
