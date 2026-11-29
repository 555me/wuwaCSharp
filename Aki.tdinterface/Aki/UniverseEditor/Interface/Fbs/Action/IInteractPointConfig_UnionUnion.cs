using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractPointConfig_UnionUnion
{
	public IInteractPointConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractPointConfig_UnionUnion()
	{
		Type = IInteractPointConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractPointConfigT AsIInteractPointConfig()
	{
		return As<IInteractPointConfigT>();
	}

	public static IInteractPointConfig_UnionUnion FromIInteractPointConfig(IInteractPointConfigT _iinteractpointconfig)
	{
		return new IInteractPointConfig_UnionUnion
		{
			Type = IInteractPointConfig_Union.IInteractPointConfig,
			Value = _iinteractpointconfig
		};
	}

	public ISequenceUnlockPointsT AsISequenceUnlockPoints()
	{
		return As<ISequenceUnlockPointsT>();
	}

	public static IInteractPointConfig_UnionUnion FromISequenceUnlockPoints(ISequenceUnlockPointsT _isequenceunlockpoints)
	{
		return new IInteractPointConfig_UnionUnion
		{
			Type = IInteractPointConfig_Union.ISequenceUnlockPoints,
			Value = _isequenceunlockpoints
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractPointConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractPointConfig_Union.IInteractPointConfig => IInteractPointConfig.Pack(builder, _o.AsIInteractPointConfig()).Value, 
			IInteractPointConfig_Union.ISequenceUnlockPoints => ISequenceUnlockPoints.Pack(builder, _o.AsISequenceUnlockPoints()).Value, 
			_ => 0, 
		};
	}
}
