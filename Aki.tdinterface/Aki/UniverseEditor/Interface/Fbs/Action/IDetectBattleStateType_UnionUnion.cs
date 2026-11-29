using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleStateType_UnionUnion
{
	public IDetectBattleStateType_Union Type { get; set; }

	public object Value { get; set; }

	public IDetectBattleStateType_UnionUnion()
	{
		Type = IDetectBattleStateType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDetectBattleStateTypeT AsIDetectBattleStateType()
	{
		return As<IDetectBattleStateTypeT>();
	}

	public static IDetectBattleStateType_UnionUnion FromIDetectBattleStateType(IDetectBattleStateTypeT _idetectbattlestatetype)
	{
		return new IDetectBattleStateType_UnionUnion
		{
			Type = IDetectBattleStateType_Union.IDetectBattleStateType,
			Value = _idetectbattlestatetype
		};
	}

	public IDetectBattleTagT AsIDetectBattleTag()
	{
		return As<IDetectBattleTagT>();
	}

	public static IDetectBattleStateType_UnionUnion FromIDetectBattleTag(IDetectBattleTagT _idetectbattletag)
	{
		return new IDetectBattleStateType_UnionUnion
		{
			Type = IDetectBattleStateType_Union.IDetectBattleTag,
			Value = _idetectbattletag
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDetectBattleStateType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDetectBattleStateType_Union.IDetectBattleStateType => IDetectBattleStateType.Pack(builder, _o.AsIDetectBattleStateType()).Value, 
			IDetectBattleStateType_Union.IDetectBattleTag => IDetectBattleTag.Pack(builder, _o.AsIDetectBattleTag()).Value, 
			_ => 0, 
		};
	}
}
