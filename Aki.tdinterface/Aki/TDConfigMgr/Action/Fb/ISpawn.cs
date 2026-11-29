using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpawn
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpawn Instance;

	private ITransform? _TransformCache;

	private bool _TransformInited;

	public virtual int TemplateGuid => Instance.TemplateGuid;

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

	public static ISpawn Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpawn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawn
		{
			Instance = instance.Value
		};
	}
}
