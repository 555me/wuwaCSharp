using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITargetBattleAttribute_UnionUnion
{
	public ITargetBattleAttribute_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetBattleAttribute_UnionUnion()
	{
		Type = ITargetBattleAttribute_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetBattleAttributeT AsITargetBattleAttribute()
	{
		return As<ITargetBattleAttributeT>();
	}

	public static ITargetBattleAttribute_UnionUnion FromITargetBattleAttribute(ITargetBattleAttributeT _itargetbattleattribute)
	{
		return new ITargetBattleAttribute_UnionUnion
		{
			Type = ITargetBattleAttribute_Union.ITargetBattleAttribute,
			Value = _itargetbattleattribute
		};
	}

	public ICheckPlayerBattleAttributeT AsICheckPlayerBattleAttribute()
	{
		return As<ICheckPlayerBattleAttributeT>();
	}

	public static ITargetBattleAttribute_UnionUnion FromICheckPlayerBattleAttribute(ICheckPlayerBattleAttributeT _icheckplayerbattleattribute)
	{
		return new ITargetBattleAttribute_UnionUnion
		{
			Type = ITargetBattleAttribute_Union.ICheckPlayerBattleAttribute,
			Value = _icheckplayerbattleattribute
		};
	}

	public ICheckMonsterBattleAttributeT AsICheckMonsterBattleAttribute()
	{
		return As<ICheckMonsterBattleAttributeT>();
	}

	public static ITargetBattleAttribute_UnionUnion FromICheckMonsterBattleAttribute(ICheckMonsterBattleAttributeT _icheckmonsterbattleattribute)
	{
		return new ITargetBattleAttribute_UnionUnion
		{
			Type = ITargetBattleAttribute_Union.ICheckMonsterBattleAttribute,
			Value = _icheckmonsterbattleattribute
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetBattleAttribute_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetBattleAttribute_Union.ITargetBattleAttribute => ITargetBattleAttribute.Pack(builder, _o.AsITargetBattleAttribute()).Value, 
			ITargetBattleAttribute_Union.ICheckPlayerBattleAttribute => ICheckPlayerBattleAttribute.Pack(builder, _o.AsICheckPlayerBattleAttribute()).Value, 
			ITargetBattleAttribute_Union.ICheckMonsterBattleAttribute => ICheckMonsterBattleAttribute.Pack(builder, _o.AsICheckMonsterBattleAttribute()).Value, 
			_ => 0, 
		};
	}
}
