using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPrefabCompTransform
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPrefabCompTransform Instance;

	private IPrefabCompTransformItem? _LocationCache;

	private bool _LocationInited;

	private IPrefabCompTransformItem? _RotationCache;

	private bool _RotationInited;

	private IPrefabCompTransformItem? _ScaleCache;

	private bool _ScaleInited;

	public virtual string ReferenceActorKey => Instance.ReferenceActorKey;

	public virtual IPrefabCompTransformItem? Location
	{
		get
		{
			if (_LocationInited)
			{
				return _LocationCache;
			}
			_LocationInited = true;
			_LocationCache = IPrefabCompTransformItem.Create(Instance.Location);
			return _LocationCache;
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
			_RotationCache = IPrefabCompTransformItem.Create(Instance.Rotation);
			return _RotationCache;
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
			_ScaleCache = IPrefabCompTransformItem.Create(Instance.Scale);
			return _ScaleCache;
		}
	}

	public static IPrefabCompTransform Create(Aki.UniverseEditor.Interface.Fbs.Component.IPrefabCompTransform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPrefabCompTransform
		{
			Instance = instance.Value
		};
	}
}
