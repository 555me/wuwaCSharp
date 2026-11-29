using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleSkillInputItem : GridProxyAbstract<IRoleSkillInputParam>
{
	private enum EComponent
	{
		NameText,
		BgItem
	}

	private int SkillInputId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoleSkillInputParam skillInputInfo, bool isSelected, int gridIndex)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		SkillInputId = skillInputInfo.InputId;
		Nullable skillInputConfigById = RoleSkillConfig.Instance.GetSkillInputConfigById(SkillInputId);
		if (skillInputConfigById.HasValue)
		{
			SetBgActive(skillInputInfo.InputIndex % 2 != 0);
			if (Info.Instance.IsInKeyBoard())
			{
				HandlePcInputText(skillInputConfigById.Value);
			}
			else if (Info.Instance.IsInTouch())
			{
				HandleMobileInputText(skillInputConfigById.Value);
			}
			else if (Info.Instance.IsInGamepad())
			{
				HandleGamepadInputText(skillInputConfigById.Value);
			}
		}
	}

	private void SetBgActive(bool bActive)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		if (item != null)
		{
			bool flag = !bActive;
			Nullable val = item.changeColor;
			item.SetChangeColor(flag, ref val);
		}
	}

	protected void HandlePcInputText(SkillInput skillInputConfig)
	{
		List<string> list = new List<string>();
		int inputArrayLength = skillInputConfig.InputArrayLength;
		for (int i = 0; i < inputArrayLength; i++)
		{
			string[][] pcKeyNameByAction = KeyUtil.GetPcKeyNameByAction(skillInputConfig.InputArray(i));
			if (pcKeyNameByAction == null)
			{
				continue;
			}
			string[] array = pcKeyNameByAction[0];
			string[] array2 = pcKeyNameByAction[1];
			StringBuilder stringBuilder = new StringBuilder();
			int num = array.Length;
			int num2 = array2.Length;
			int num3 = num + num2;
			for (int j = 0; j < num3; j++)
			{
				string pcKeyIconPathByCurrentPlatform = InputKeyUtils.GetPcKeyIconPathByCurrentPlatform((j < num) ? array[j] : array2[j - num]);
				if (!string.IsNullOrEmpty(pcKeyIconPathByCurrentPlatform))
				{
					stringBuilder.Append("<texture=");
					stringBuilder.Append(pcKeyIconPathByCurrentPlatform);
					stringBuilder.Append("/>");
				}
				if (j == num - 1 && num2 > 0)
				{
					stringBuilder.Append("/");
				}
				else if (j < num3 - 1)
				{
					stringBuilder.Append("+");
				}
			}
			list.Add(stringBuilder.ToString());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), skillInputConfig.Description, list.ToArray());
	}

	protected void HandleGamepadInputText(SkillInput skillInputConfig)
	{
		List<string> list = new List<string>();
		int inputArrayLength = skillInputConfig.InputArrayLength;
		for (int i = 0; i < inputArrayLength; i++)
		{
			string actionName = skillInputConfig.InputArray(i);
			InputKeyDisplayData inputKeyDisplayData = new InputKeyDisplayData();
			if (!InputSettingsManager.Instance.GetActionKeyDisplayData(inputKeyDisplayData, actionName))
			{
				continue;
			}
			string[] displayKeyNameList = inputKeyDisplayData.GetDisplayKeyNameList();
			if (displayKeyNameList == null)
			{
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = displayKeyNameList.Length;
			for (int j = 0; j < num; j++)
			{
				string keyName = displayKeyNameList[j];
				string keyIconPath = InputSettings.Instance.GetKeyIconPath(keyName);
				if (!StringUtils.IsEmpty(keyIconPath))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
					handler.AppendLiteral("<texture=");
					handler.AppendFormatted(keyIconPath);
					handler.AppendLiteral(">");
					stringBuilder2.Append(ref handler);
				}
				if (j < num - 1)
				{
					stringBuilder.Append("+");
				}
			}
			list.Add(stringBuilder.ToString());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), skillInputConfig.Description, list.ToArray());
	}

	protected void HandleMobileInputText(SkillInput skillInputConfig)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_RoleSkillIcon");
		Regex regex = new Regex("\\{[0-9]+\\}");
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(skillInputConfig.Description, (string)null);
		MatchCollection matchCollection = regex.Matches(localTextNew);
		if (matchCollection.Count == 0)
		{
			GetText(0).SetText(localTextNew, true);
			return;
		}
		List<int> skillIdList = new List<int>();
		for (int i = 0; i < matchCollection.Count; i++)
		{
			string value = matchCollection[i].Value;
			int num = int.Parse(value.Substring(1, value.Length - 2));
			list.Add($"<snidx={i}/>");
			list2.Add(resourcePath);
			skillIdList.Add(skillInputConfig.SkillArray(num));
		}
		object[] array = new object[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array[j] = list[j];
		}
		string content = StringUtils.FormatStaticBuilder(localTextNew, array);
		LguiUtil.Instance.LoadAndSetText(GetText(0), content, list2.ToArray(), (AActor[] actorList) =>
		{
			for (int k = 0; k < actorList.Length; k++)
			{
				new RoleSkillTreeSkillSpriteItem(actorList[k]).Update(skillIdList[k]);
			}
		});
	}
}
