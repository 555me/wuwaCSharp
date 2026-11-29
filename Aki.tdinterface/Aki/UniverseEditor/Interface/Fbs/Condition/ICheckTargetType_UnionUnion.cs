using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTargetType_UnionUnion
{
	public ICheckTargetType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckTargetType_UnionUnion()
	{
		Type = ICheckTargetType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckTargetTypeT AsICheckTargetType()
	{
		return As<ICheckTargetTypeT>();
	}

	public static ICheckTargetType_UnionUnion FromICheckTargetType(ICheckTargetTypeT _ichecktargettype)
	{
		return new ICheckTargetType_UnionUnion
		{
			Type = ICheckTargetType_Union.ICheckTargetType,
			Value = _ichecktargettype
		};
	}

	public IAllPlayerTypeT AsIAllPlayerType()
	{
		return As<IAllPlayerTypeT>();
	}

	public static ICheckTargetType_UnionUnion FromIAllPlayerType(IAllPlayerTypeT _iallplayertype)
	{
		return new ICheckTargetType_UnionUnion
		{
			Type = ICheckTargetType_Union.IAllPlayerType,
			Value = _iallplayertype
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckTargetType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckTargetType_Union.ICheckTargetType => ICheckTargetType.Pack(builder, _o.AsICheckTargetType()).Value, 
			ICheckTargetType_Union.IAllPlayerType => IAllPlayerType.Pack(builder, _o.AsIAllPlayerType()).Value, 
			_ => 0, 
		};
	}
}
