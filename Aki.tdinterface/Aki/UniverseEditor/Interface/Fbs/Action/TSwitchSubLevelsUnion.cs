using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSwitchSubLevelsUnion
{
	public TSwitchSubLevels Type { get; set; }

	public object Value { get; set; }

	public TSwitchSubLevelsUnion()
	{
		Type = TSwitchSubLevels.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPreloadSubLevelsT AsIPreloadSubLevels()
	{
		return As<IPreloadSubLevelsT>();
	}

	public static TSwitchSubLevelsUnion FromIPreloadSubLevels(IPreloadSubLevelsT _ipreloadsublevels)
	{
		return new TSwitchSubLevelsUnion
		{
			Type = TSwitchSubLevels.IPreloadSubLevels,
			Value = _ipreloadsublevels
		};
	}

	public ISwitchPermissionT AsISwitchPermission()
	{
		return As<ISwitchPermissionT>();
	}

	public static TSwitchSubLevelsUnion FromISwitchPermission(ISwitchPermissionT _iswitchpermission)
	{
		return new TSwitchSubLevelsUnion
		{
			Type = TSwitchSubLevels.ISwitchPermission,
			Value = _iswitchpermission
		};
	}

	public ISwitchSubLevelsDirectlyT AsISwitchSubLevelsDirectly()
	{
		return As<ISwitchSubLevelsDirectlyT>();
	}

	public static TSwitchSubLevelsUnion FromISwitchSubLevelsDirectly(ISwitchSubLevelsDirectlyT _iswitchsublevelsdirectly)
	{
		return new TSwitchSubLevelsUnion
		{
			Type = TSwitchSubLevels.ISwitchSubLevelsDirectly,
			Value = _iswitchsublevelsdirectly
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSwitchSubLevelsUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSwitchSubLevels.IPreloadSubLevels => IPreloadSubLevels.Pack(builder, _o.AsIPreloadSubLevels()).Value, 
			TSwitchSubLevels.ISwitchPermission => ISwitchPermission.Pack(builder, _o.AsISwitchPermission()).Value, 
			TSwitchSubLevels.ISwitchSubLevelsDirectly => ISwitchSubLevelsDirectly.Pack(builder, _o.AsISwitchSubLevelsDirectly()).Value, 
			_ => 0, 
		};
	}
}
