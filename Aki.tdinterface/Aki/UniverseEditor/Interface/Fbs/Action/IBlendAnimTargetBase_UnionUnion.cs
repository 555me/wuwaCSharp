using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlendAnimTargetBase_UnionUnion
{
	public IBlendAnimTargetBase_Union Type { get; set; }

	public object Value { get; set; }

	public IBlendAnimTargetBase_UnionUnion()
	{
		Type = IBlendAnimTargetBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBlendAnimTargetBaseT AsIBlendAnimTargetBase()
	{
		return As<IBlendAnimTargetBaseT>();
	}

	public static IBlendAnimTargetBase_UnionUnion FromIBlendAnimTargetBase(IBlendAnimTargetBaseT _iblendanimtargetbase)
	{
		return new IBlendAnimTargetBase_UnionUnion
		{
			Type = IBlendAnimTargetBase_Union.IBlendAnimTargetBase,
			Value = _iblendanimtargetbase
		};
	}

	public IPlayerBlendAnimTargetT AsIPlayerBlendAnimTarget()
	{
		return As<IPlayerBlendAnimTargetT>();
	}

	public static IBlendAnimTargetBase_UnionUnion FromIPlayerBlendAnimTarget(IPlayerBlendAnimTargetT _iplayerblendanimtarget)
	{
		return new IBlendAnimTargetBase_UnionUnion
		{
			Type = IBlendAnimTargetBase_Union.IPlayerBlendAnimTarget,
			Value = _iplayerblendanimtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBlendAnimTargetBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBlendAnimTargetBase_Union.IBlendAnimTargetBase => IBlendAnimTargetBase.Pack(builder, _o.AsIBlendAnimTargetBase()).Value, 
			IBlendAnimTargetBase_Union.IPlayerBlendAnimTarget => IPlayerBlendAnimTarget.Pack(builder, _o.AsIPlayerBlendAnimTarget()).Value, 
			_ => 0, 
		};
	}
}
