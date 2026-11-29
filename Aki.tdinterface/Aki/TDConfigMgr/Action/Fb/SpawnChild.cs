using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SpawnChild : ActionParams
{
	private ISpawnChild Instance;

	private ITransform? _TransformCache;

	private bool _TransformInited;

	public virtual string TemplateGuid => Instance.TemplateGuid;

	public virtual ITransform Transform
	{
		get
		{
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			_TransformCache = ITransform.Create(Instance.Transform);
			return _TransformCache;
		}
	}

	public static SpawnChild Create(ISpawnChild? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SpawnChild
		{
			Instance = instance.Value
		};
	}
}
