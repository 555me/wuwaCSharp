using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchSubLevels_UnionUnion
{
	public ISwitchSubLevels_Union Type { get; set; }

	public object Value { get; set; }

	public ISwitchSubLevels_UnionUnion()
	{
		Type = ISwitchSubLevels_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISwitchSubLevelsT AsISwitchSubLevels()
	{
		return As<ISwitchSubLevelsT>();
	}

	public static ISwitchSubLevels_UnionUnion FromISwitchSubLevels(ISwitchSubLevelsT _iswitchsublevels)
	{
		return new ISwitchSubLevels_UnionUnion
		{
			Type = ISwitchSubLevels_Union.ISwitchSubLevels,
			Value = _iswitchsublevels
		};
	}

	public ISwitchSubLevelsDirectlyT AsISwitchSubLevelsDirectly()
	{
		return As<ISwitchSubLevelsDirectlyT>();
	}

	public static ISwitchSubLevels_UnionUnion FromISwitchSubLevelsDirectly(ISwitchSubLevelsDirectlyT _iswitchsublevelsdirectly)
	{
		return new ISwitchSubLevels_UnionUnion
		{
			Type = ISwitchSubLevels_Union.ISwitchSubLevelsDirectly,
			Value = _iswitchsublevelsdirectly
		};
	}

	public IPreloadSubLevelsT AsIPreloadSubLevels()
	{
		return As<IPreloadSubLevelsT>();
	}

	public static ISwitchSubLevels_UnionUnion FromIPreloadSubLevels(IPreloadSubLevelsT _ipreloadsublevels)
	{
		return new ISwitchSubLevels_UnionUnion
		{
			Type = ISwitchSubLevels_Union.IPreloadSubLevels,
			Value = _ipreloadsublevels
		};
	}

	public ISwitchPermissionT AsISwitchPermission()
	{
		return As<ISwitchPermissionT>();
	}

	public static ISwitchSubLevels_UnionUnion FromISwitchPermission(ISwitchPermissionT _iswitchpermission)
	{
		return new ISwitchSubLevels_UnionUnion
		{
			Type = ISwitchSubLevels_Union.ISwitchPermission,
			Value = _iswitchpermission
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISwitchSubLevels_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISwitchSubLevels_Union.ISwitchSubLevels => ISwitchSubLevels.Pack(builder, _o.AsISwitchSubLevels()).Value, 
			ISwitchSubLevels_Union.ISwitchSubLevelsDirectly => ISwitchSubLevelsDirectly.Pack(builder, _o.AsISwitchSubLevelsDirectly()).Value, 
			ISwitchSubLevels_Union.IPreloadSubLevels => IPreloadSubLevels.Pack(builder, _o.AsIPreloadSubLevels()).Value, 
			ISwitchSubLevels_Union.ISwitchPermission => ISwitchPermission.Pack(builder, _o.AsISwitchPermission()).Value, 
			_ => 0, 
		};
	}
}
