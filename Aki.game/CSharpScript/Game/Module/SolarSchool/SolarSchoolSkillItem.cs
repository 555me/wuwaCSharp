using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSkillItem : GridProxyAbstract<SolarSchoolBehaviorSkill>
{
	private class EComponents
	{
		public const int Root = 0;

		public const int PnlHead = 1;

		public const int TexHead = 2;

		public const int PnlIcon = 3;

		public const int TexIcon = 4;

		public const int TxtName = 5;

		public const int TxtDesc = 6;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolBehaviorSkill data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRole role = data.Role;
		TrySetTextureByPath(role.FrameHeadIcon, GetTexture(2));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		role = data.Role;
		instance.TrySetLocalTextNew(text, role.Name);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), GetSkillDesc(data));
	}

	private string? GetSkillDesc(SolarSchoolBehaviorSkill data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolBuff buff = data.Buff;
		if (!string.IsNullOrEmpty(buff.EffectDesc))
		{
			buff = data.Buff;
			return buff.EffectDesc;
		}
		SolarSchoolRoleFavorLevel favorLevel = data.FavorLevel;
		return favorLevel.SkillDesc;
	}
}
