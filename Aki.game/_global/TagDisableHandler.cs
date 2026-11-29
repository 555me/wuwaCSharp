using System;
using System.Collections.Generic;

public class TagDisableHandler : DisableHandler<InputFunctionContext>
{
	[StaticVariableRuleIgnore]
	private static readonly int[] MotorcycleConstraintTags = new int[2]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"],
		GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.下车"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] MotorcycleParkConstraintTags;

	protected override bool ShouldStop(InputFunctionContext context)
	{
		BaseTagComponent component = context.Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		return context.SkillId switch
		{
			800001 => component.HasAnyTag((IEnumerable<int>)MotorcycleConstraintTags), 
			800003 => component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]), 
			800002 => component.HasAnyTag((IEnumerable<int>)MotorcycleParkConstraintTags), 
			_ => false, 
		};
	}

	static TagDisableHandler()
	{
		int[] motorcycleConstraintTags = MotorcycleConstraintTags;
		int num = 0;
		int[] array = new int[5 + motorcycleConstraintTags.Length];
		ReadOnlySpan<int> readOnlySpan = new ReadOnlySpan<int>(motorcycleConstraintTags);
		readOnlySpan.CopyTo(new Span<int>(array).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		array[num] = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.空中控物通用"];
		num++;
		array[num] = GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止探索幻象技能"];
		num++;
		array[num] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏探索幻象按键"];
		num++;
		array[num] = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.水面"];
		num++;
		array[num] = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.空中行走"];
		MotorcycleParkConstraintTags = array;
	}
}
