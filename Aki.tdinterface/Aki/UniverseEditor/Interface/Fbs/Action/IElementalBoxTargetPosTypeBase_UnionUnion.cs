using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IElementalBoxTargetPosTypeBase_UnionUnion
{
	public IElementalBoxTargetPosTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IElementalBoxTargetPosTypeBase_UnionUnion()
	{
		Type = IElementalBoxTargetPosTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalBoxTargetPosTypeBaseT AsIElementalBoxTargetPosTypeBase()
	{
		return As<IElementalBoxTargetPosTypeBaseT>();
	}

	public static IElementalBoxTargetPosTypeBase_UnionUnion FromIElementalBoxTargetPosTypeBase(IElementalBoxTargetPosTypeBaseT _ielementalboxtargetpostypebase)
	{
		return new IElementalBoxTargetPosTypeBase_UnionUnion
		{
			Type = IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPosTypeBase,
			Value = _ielementalboxtargetpostypebase
		};
	}

	public IElementalBoxTargetPrefabPosT AsIElementalBoxTargetPrefabPos()
	{
		return As<IElementalBoxTargetPrefabPosT>();
	}

	public static IElementalBoxTargetPosTypeBase_UnionUnion FromIElementalBoxTargetPrefabPos(IElementalBoxTargetPrefabPosT _ielementalboxtargetprefabpos)
	{
		return new IElementalBoxTargetPosTypeBase_UnionUnion
		{
			Type = IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPrefabPos,
			Value = _ielementalboxtargetprefabpos
		};
	}

	public IElementalBoxTargetRelativePosT AsIElementalBoxTargetRelativePos()
	{
		return As<IElementalBoxTargetRelativePosT>();
	}

	public static IElementalBoxTargetPosTypeBase_UnionUnion FromIElementalBoxTargetRelativePos(IElementalBoxTargetRelativePosT _ielementalboxtargetrelativepos)
	{
		return new IElementalBoxTargetPosTypeBase_UnionUnion
		{
			Type = IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetRelativePos,
			Value = _ielementalboxtargetrelativepos
		};
	}

	public static int Pack(FlatBufferBuilder builder, IElementalBoxTargetPosTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPosTypeBase => IElementalBoxTargetPosTypeBase.Pack(builder, _o.AsIElementalBoxTargetPosTypeBase()).Value, 
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPrefabPos => IElementalBoxTargetPrefabPos.Pack(builder, _o.AsIElementalBoxTargetPrefabPos()).Value, 
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetRelativePos => IElementalBoxTargetRelativePos.Pack(builder, _o.AsIElementalBoxTargetRelativePos()).Value, 
			_ => 0, 
		};
	}
}
