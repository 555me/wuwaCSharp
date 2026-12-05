using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleTagType_UnionUnion
{
	public IDetectBattleTagType_Union Type { get; set; }

	public object Value { get; set; }

	public IDetectBattleTagType_UnionUnion()
	{
		Type = IDetectBattleTagType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDetectBattleTagTypeT AsIDetectBattleTagType()
	{
		return As<IDetectBattleTagTypeT>();
	}

	public static IDetectBattleTagType_UnionUnion FromIDetectBattleTagType(IDetectBattleTagTypeT _idetectbattletagtype)
	{
		return new IDetectBattleTagType_UnionUnion
		{
			Type = IDetectBattleTagType_Union.IDetectBattleTagType,
			Value = _idetectbattletagtype
		};
	}

	public IDetectBattleMonsterOnGroundT AsIDetectBattleMonsterOnGround()
	{
		return As<IDetectBattleMonsterOnGroundT>();
	}

	public static IDetectBattleTagType_UnionUnion FromIDetectBattleMonsterOnGround(IDetectBattleMonsterOnGroundT _idetectbattlemonsteronground)
	{
		return new IDetectBattleTagType_UnionUnion
		{
			Type = IDetectBattleTagType_Union.IDetectBattleMonsterOnGround,
			Value = _idetectbattlemonsteronground
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDetectBattleTagType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDetectBattleTagType_Union.IDetectBattleTagType => IDetectBattleTagType.Pack(builder, _o.AsIDetectBattleTagType()).Value, 
			IDetectBattleTagType_Union.IDetectBattleMonsterOnGround => IDetectBattleMonsterOnGround.Pack(builder, _o.AsIDetectBattleMonsterOnGround()).Value, 
			_ => 0, 
		};
	}
}
