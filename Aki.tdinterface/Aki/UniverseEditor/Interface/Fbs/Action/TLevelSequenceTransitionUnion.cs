using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLevelSequenceTransitionUnion
{
	public TLevelSequenceTransition Type { get; set; }

	public object Value { get; set; }

	public TLevelSequenceTransitionUnion()
	{
		Type = TLevelSequenceTransition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICameraTransitionT AsICameraTransition()
	{
		return As<ICameraTransitionT>();
	}

	public static TLevelSequenceTransitionUnion FromICameraTransition(ICameraTransitionT _icameratransition)
	{
		return new TLevelSequenceTransitionUnion
		{
			Type = TLevelSequenceTransition.ICameraTransition,
			Value = _icameratransition
		};
	}

	public IMaskTransitionT AsIMaskTransition()
	{
		return As<IMaskTransitionT>();
	}

	public static TLevelSequenceTransitionUnion FromIMaskTransition(IMaskTransitionT _imasktransition)
	{
		return new TLevelSequenceTransitionUnion
		{
			Type = TLevelSequenceTransition.IMaskTransition,
			Value = _imasktransition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLevelSequenceTransitionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLevelSequenceTransition.ICameraTransition => ICameraTransition.Pack(builder, _o.AsICameraTransition()).Value, 
			TLevelSequenceTransition.IMaskTransition => IMaskTransition.Pack(builder, _o.AsIMaskTransition()).Value, 
			_ => 0, 
		};
	}
}
