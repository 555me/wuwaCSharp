using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightSummaryAttrItem : GridProxyAbstract<EMotorFightAttrShowType>
{
	private class EComponent
	{
		public const int TextAttrName = 0;

		public const int TextAttack = 1;

		public const int TextAttackSpeed = 2;

		public const int TextCrit = 3;

		public const int TextCritDamage = 4;

		public const int TextAttackSpeedTitle = 5;
	}

	public const int WINGMAN_ATTACK_SPEED_ID = 1019;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(EMotorFightAttrShowType type, bool isSelected, int gridIndex)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), MotorFightDefine.motorFightAttrShowTypeToName[type]);
		AKSC_Entity val = null;
		switch (type)
		{
		case EMotorFightAttrShowType.MainGun:
			val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
			break;
		case EMotorFightAttrShowType.Wingman:
			val = (KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel).MotorcycleKscEntity;
			break;
		}
		if (val == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "实体不存在", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		UKSC_SkillComp skillComp = val.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		TMap<EKSC_AttrType, int> val2 = (TMap<EKSC_AttrType, int>)obj;
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "实体属性不存在", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		SetAttrText(val2);
		if (type == EMotorFightAttrShowType.MainGun)
		{
			int num2 = default;
			int num = ((!val2.TryGetValue((EKSC_AttrType)220, ref num2)) ? 1 : num2);
			int num3 = (val2.TryGetValue((EKSC_AttrType)221, ref num2) ? num2 : 0);
			int num4 = (int)Math.Ceiling((float)num * (1f + (float)num3 * 0.0001f));
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(num4.ToString(), true);
			}
			return;
		}
		MotorFightAttrShow value = MotorFightConfig.Instance.GetMotorFightAttrShowById(1019).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.Name);
		int num5 = default;
		val2.TryGetValue((EKSC_AttrType)(byte)value.AttriId, ref num5);
		float value2 = (float)(num5 * value.Ratio) * 0.0001f;
		string value3 = (value.IsNeedPercentSign ? "%" : "");
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText($"{value2}{value3}", true);
		}
	}

	private void SetAttrText(TMap<EKSC_AttrType, int> attrs)
	{
		int num2 = default;
		int num = ((!attrs.TryGetValue((EKSC_AttrType)7, ref num2)) ? 1 : num2);
		int num3 = (attrs.TryGetValue((EKSC_AttrType)11, ref num2) ? num2 : 0);
		int num4 = (int)Math.Ceiling((float)num * (1f + (float)num3 * 0.0001f));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(num4.ToString(), true);
		}
		int num5 = (attrs.TryGetValue((EKSC_AttrType)8, ref num2) ? num2 : 0);
		int num6 = (attrs.TryGetValue((EKSC_AttrType)14, ref num2) ? num2 : 0);
		int value = (int)Math.Ceiling((float)num5 * (1f + (float)num6 * 0.0001f) / 100f);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText($"{value}%", true);
		}
		int num7 = (attrs.TryGetValue((EKSC_AttrType)9, ref num2) ? num2 : 0);
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText($"{num7 / 100}%", true);
		}
	}
}
