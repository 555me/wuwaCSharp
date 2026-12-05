using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConveyorBeltState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltState Instance;

	private Aki.TDConfigMgr.Component.IConveyorBeltField _FieldTypeCache;

	private bool _FieldTypeInited;

	private IFixSpeed? _MoveTypeCache;

	private bool _MoveTypeInited;

	public virtual string EntityState => Instance.EntityState;

	public virtual Aki.TDConfigMgr.Component.IConveyorBeltField FieldType
	{
		get
		{
			if (_FieldTypeInited)
			{
				return _FieldTypeCache;
			}
			_FieldTypeInited = true;
			_FieldTypeCache = ComponentReadHelper.ReadIConveyorBeltState_FieldType(Instance);
			return _FieldTypeCache;
		}
	}

	public virtual IFixSpeed MoveType
	{
		get
		{
			if (_MoveTypeInited)
			{
				return _MoveTypeCache;
			}
			_MoveTypeInited = true;
			_MoveTypeCache = IFixSpeed.Create(Instance.MoveType);
			return _MoveTypeCache;
		}
	}

	public static IConveyorBeltState Create(Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConveyorBeltState
		{
			Instance = instance.Value
		};
	}
}
