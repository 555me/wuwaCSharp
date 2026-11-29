using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPrefabCompTransform
{
	protected Aki.TDConfigMgr.Component.Fb.IPrefabCompTransform? FbInstance;

	protected IPrefabCompTransform_SetValue? PocoInterface;

	private IPrefabCompTransformItem _LocationCache;

	private bool _LocationInited;

	private IPrefabCompTransformItem _RotationCache;

	private bool _RotationInited;

	private IPrefabCompTransformItem _ScaleCache;

	private bool _ScaleInited;

	public virtual string ReferenceActorKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReferenceActorKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ReferenceActorKey;
		}
		set
		{
			GetOrCreatePoco().ReferenceActorKey = value;
		}
	}

	public virtual IPrefabCompTransformItem? Location
	{
		get
		{
			if (_LocationInited)
			{
				return _LocationCache;
			}
			_LocationInited = true;
			if (FbInstance != null)
			{
				_LocationCache = IPrefabCompTransformItem.Create(FbInstance.Location);
			}
			else
			{
				_LocationCache = PocoInterface?.Location;
			}
			return _LocationCache;
		}
		set
		{
			GetOrCreatePoco().Location = value;
			_LocationInited = false;
		}
	}

	public virtual IPrefabCompTransformItem? Rotation
	{
		get
		{
			if (_RotationInited)
			{
				return _RotationCache;
			}
			_RotationInited = true;
			if (FbInstance != null)
			{
				_RotationCache = IPrefabCompTransformItem.Create(FbInstance.Rotation);
			}
			else
			{
				_RotationCache = PocoInterface?.Rotation;
			}
			return _RotationCache;
		}
		set
		{
			GetOrCreatePoco().Rotation = value;
			_RotationInited = false;
		}
	}

	public virtual IPrefabCompTransformItem? Scale
	{
		get
		{
			if (_ScaleInited)
			{
				return _ScaleCache;
			}
			_ScaleInited = true;
			if (FbInstance != null)
			{
				_ScaleCache = IPrefabCompTransformItem.Create(FbInstance.Scale);
			}
			else
			{
				_ScaleCache = PocoInterface?.Scale;
			}
			return _ScaleCache;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
			_ScaleInited = false;
		}
	}

	private IPrefabCompTransform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPrefabCompTransform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPrefabCompTransform_SetValue());
	}

	public static IPrefabCompTransform Create(Aki.TDConfigMgr.Component.Fb.IPrefabCompTransform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPrefabCompTransform
		{
			FbInstance = instance
		};
	}

	public static IPrefabCompTransform CreateFromSetValue(IPrefabCompTransform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPrefabCompTransform
		{
			PocoInterface = value
		};
	}

	public IPrefabCompTransform_SetValue ToSetValue()
	{
		return new IPrefabCompTransform_SetValue
		{
			ReferenceActorKey = ReferenceActorKey,
			Location = Location,
			Rotation = Rotation,
			Scale = Scale
		};
	}
}
