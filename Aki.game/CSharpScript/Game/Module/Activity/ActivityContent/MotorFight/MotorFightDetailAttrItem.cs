using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightDetailAttrItem : GridProxyAbstract<MotorFightDetailAttrDetailData>
{
	private class EComponent
	{
		public const int ToggleBase = 0;

		public const int SpriteBg = 1;

		public const int TextAttrName = 2;

		public const int TextValue = 3;

		public const int SpriteArrow = 4;

		public const int ItemDescPanel = 5;

		public const int TextDesc = 6;
	}

	private MotorFightAttrShow Config;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickToggle);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(5).SetUIActive(false);
	}

	public override void Refresh(MotorFightDetailAttrDetailData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Config = data.Config;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		MotorFightAttrShow config = data.Config;
		instance.SetLocalTextNew(text, config.Name);
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			config = data.Config;
			((UUIItem)sprite).SetUIActive(config.Desc.Length > 0);
		}
		config = data.Config;
		if (!StringUtils.IsEmpty(config.Desc))
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(6);
			config = data.Config;
			instance2.SetLocalTextNew(text2, config.Desc);
		}
		UUISprite sprite2 = GetSprite(1);
		bool flag = gridIndex % 2 != 0;
		Nullable val = ((UUIItem)sprite2).changeColor;
		((UUIItem)sprite2).SetChangeColor(flag, ref val);
		EMotorFightAttrShowType type = data.Type;
		AKSC_Entity val2 = null;
		val2 = ((type != EMotorFightAttrShowType.Wingman) ? KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity : (KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel).MotorcycleKscEntity);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "实体不存在", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		UKSC_SkillComp skillComp = val2.GetSkillComp();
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
		TMap<EKSC_AttrType, int> val3 = (TMap<EKSC_AttrType, int>)obj;
		if (val3 == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "实体属性不存在", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		int num = default;
		val3.TryGetValue((EKSC_AttrType)(byte)Config.AttriId, ref num);
		float value = (float)(num * Config.Ratio) * 0.0001f;
		string value2 = (Config.IsNeedPercentSign ? "%" : "");
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText($"{value}{value2}", true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	private bool CanClickToggle()
	{
		if (!StringUtils.IsEmpty(Config.Desc))
		{
			return true;
		}
		return false;
	}

	protected void OnToggleClick(EToggleState bState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)bState == 1;
		GetItem(5).SetUIActive(flag);
		string sequenceName = (flag ? "Show" : "Hide");
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
	}
}
