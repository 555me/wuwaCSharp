using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillMechaRailParkour : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillMechaRailParkour Instance;

	private Aki.TDConfigMgr.Component.IMechaRailParkourInteractType _InteractTypeCache;

	private bool _InteractTypeInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.IMechaRailParkourInteractType InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ComponentReadHelper.ReadIExploreSkillMechaRailParkour_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public static IExploreSkillMechaRailParkour Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillMechaRailParkour? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillMechaRailParkour
		{
			Instance = instance.Value
		};
	}
}
