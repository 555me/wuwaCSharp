using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTargetBattleAttributeUnion
{
	public TTargetBattleAttribute Type { get; set; }

	public object Value { get; set; }

	public TTargetBattleAttributeUnion()
	{
		Type = TTargetBattleAttribute.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckMonsterBattleAttributeT AsICheckMonsterBattleAttribute()
	{
		return As<ICheckMonsterBattleAttributeT>();
	}

	public static TTargetBattleAttributeUnion FromICheckMonsterBattleAttribute(ICheckMonsterBattleAttributeT _icheckmonsterbattleattribute)
	{
		return new TTargetBattleAttributeUnion
		{
			Type = TTargetBattleAttribute.ICheckMonsterBattleAttribute,
			Value = _icheckmonsterbattleattribute
		};
	}

	public ICheckPlayerBattleAttributeT AsICheckPlayerBattleAttribute()
	{
		return As<ICheckPlayerBattleAttributeT>();
	}

	public static TTargetBattleAttributeUnion FromICheckPlayerBattleAttribute(ICheckPlayerBattleAttributeT _icheckplayerbattleattribute)
	{
		return new TTargetBattleAttributeUnion
		{
			Type = TTargetBattleAttribute.ICheckPlayerBattleAttribute,
			Value = _icheckplayerbattleattribute
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetBattleAttributeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetBattleAttribute.ICheckMonsterBattleAttribute => ICheckMonsterBattleAttribute.Pack(builder, _o.AsICheckMonsterBattleAttribute()).Value, 
			TTargetBattleAttribute.ICheckPlayerBattleAttribute => ICheckPlayerBattleAttribute.Pack(builder, _o.AsICheckPlayerBattleAttribute()).Value, 
			_ => 0, 
		};
	}
}
