using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDartGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDartGameplay Instance;

	private Aki.TDConfigMgr.Action.IDartInteractTypeBase _InteractTypeCache;

	private bool _InteractTypeInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int MachineEntityId => Instance.MachineEntityId;

	public virtual Aki.TDConfigMgr.Action.IDartInteractTypeBase InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ActionReadHelper.ReadIDartGameplay_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public static IDartGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IDartGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDartGameplay
		{
			Instance = instance.Value
		};
	}
}
