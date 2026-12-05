using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TElementalBoxTargetPosTypeUnion
{
	public TElementalBoxTargetPosType Type { get; set; }

	public object Value { get; set; }

	public TElementalBoxTargetPosTypeUnion()
	{
		Type = TElementalBoxTargetPosType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalBoxTargetPrefabPosT AsIElementalBoxTargetPrefabPos()
	{
		return As<IElementalBoxTargetPrefabPosT>();
	}

	public static TElementalBoxTargetPosTypeUnion FromIElementalBoxTargetPrefabPos(IElementalBoxTargetPrefabPosT _ielementalboxtargetprefabpos)
	{
		return new TElementalBoxTargetPosTypeUnion
		{
			Type = TElementalBoxTargetPosType.IElementalBoxTargetPrefabPos,
			Value = _ielementalboxtargetprefabpos
		};
	}

	public IElementalBoxTargetRelativePosT AsIElementalBoxTargetRelativePos()
	{
		return As<IElementalBoxTargetRelativePosT>();
	}

	public static TElementalBoxTargetPosTypeUnion FromIElementalBoxTargetRelativePos(IElementalBoxTargetRelativePosT _ielementalboxtargetrelativepos)
	{
		return new TElementalBoxTargetPosTypeUnion
		{
			Type = TElementalBoxTargetPosType.IElementalBoxTargetRelativePos,
			Value = _ielementalboxtargetrelativepos
		};
	}

	public static int Pack(FlatBufferBuilder builder, TElementalBoxTargetPosTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TElementalBoxTargetPosType.IElementalBoxTargetPrefabPos => IElementalBoxTargetPrefabPos.Pack(builder, _o.AsIElementalBoxTargetPrefabPos()).Value, 
			TElementalBoxTargetPosType.IElementalBoxTargetRelativePos => IElementalBoxTargetRelativePos.Pack(builder, _o.AsIElementalBoxTargetRelativePos()).Value, 
			_ => 0, 
		};
	}
}
