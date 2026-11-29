using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetAssistCharacterPos : ActionParams
{
	private ISetAssistCharacterPos Instance;

	private PosA? _PosCache;

	private bool _PosInited;

	public virtual int Id => Instance.Id;

	public virtual PosA Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			_PosCache = PosA.Create(Instance.Pos);
			return _PosCache;
		}
	}

	public static SetAssistCharacterPos Create(ISetAssistCharacterPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetAssistCharacterPos
		{
			Instance = instance.Value
		};
	}
}
