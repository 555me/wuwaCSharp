using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILevelSequenceTransitionType_UnionUnion
{
	public ILevelSequenceTransitionType_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelSequenceTransitionType_UnionUnion()
	{
		Type = ILevelSequenceTransitionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelSequenceTransitionTypeT AsILevelSequenceTransitionType()
	{
		return As<ILevelSequenceTransitionTypeT>();
	}

	public static ILevelSequenceTransitionType_UnionUnion FromILevelSequenceTransitionType(ILevelSequenceTransitionTypeT _ilevelsequencetransitiontype)
	{
		return new ILevelSequenceTransitionType_UnionUnion
		{
			Type = ILevelSequenceTransitionType_Union.ILevelSequenceTransitionType,
			Value = _ilevelsequencetransitiontype
		};
	}

	public ICameraTransitionT AsICameraTransition()
	{
		return As<ICameraTransitionT>();
	}

	public static ILevelSequenceTransitionType_UnionUnion FromICameraTransition(ICameraTransitionT _icameratransition)
	{
		return new ILevelSequenceTransitionType_UnionUnion
		{
			Type = ILevelSequenceTransitionType_Union.ICameraTransition,
			Value = _icameratransition
		};
	}

	public IMaskTransitionT AsIMaskTransition()
	{
		return As<IMaskTransitionT>();
	}

	public static ILevelSequenceTransitionType_UnionUnion FromIMaskTransition(IMaskTransitionT _imasktransition)
	{
		return new ILevelSequenceTransitionType_UnionUnion
		{
			Type = ILevelSequenceTransitionType_Union.IMaskTransition,
			Value = _imasktransition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelSequenceTransitionType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelSequenceTransitionType_Union.ILevelSequenceTransitionType => ILevelSequenceTransitionType.Pack(builder, _o.AsILevelSequenceTransitionType()).Value, 
			ILevelSequenceTransitionType_Union.ICameraTransition => ICameraTransition.Pack(builder, _o.AsICameraTransition()).Value, 
			ILevelSequenceTransitionType_Union.IMaskTransition => IMaskTransition.Pack(builder, _o.AsIMaskTransition()).Value, 
			_ => 0, 
		};
	}
}
