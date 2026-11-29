using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Module.SceneGuide;

public class SceneGuideKeyIconResolver
{
	private readonly InputKeyDisplayData DisplayData = new InputKeyDisplayData();

	public void Resolve(SceneGuideOpenParam param, List<SceneGuideIconData> outList)
	{
		outList.Clear();
		if (Info.Instance.IsInTouch())
		{
			ResolveMobile(param, outList);
			return;
		}
		foreach (SceneGuideActionIconConfig iconConfig in param.IconConfigList)
		{
			ResolveByInputMapping(iconConfig, outList);
		}
	}

	private void ResolveMobile(SceneGuideOpenParam param, List<SceneGuideIconData> outList)
	{
		if (param.MobileIconPathList.Count == 0)
		{
			if (param.IconConfigList.Count > 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("TidText", param.TidText);
				buffer[1] = ("ActionIconCount", param.IconConfigList.Count);
				instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneGuideKeyIconResolver]移动端图标未配置", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		foreach (string mobileIconPath in param.MobileIconPathList)
		{
			outList.Add(new SceneGuideIconData
			{
				IconPath = mobileIconPath
			});
		}
	}

	private void ResolveByInputMapping(SceneGuideActionIconConfig iconConfig, List<SceneGuideIconData> outList)
	{
		string[] keyNameListByActionName = GetKeyNameListByActionName(iconConfig.ActionName);
		if (keyNameListByActionName == null && iconConfig.Id > 0)
		{
			keyNameListByActionName = GetKeyNameListByActionName(InputSettingsManager.Instance.GetActionBindingByConfigId(iconConfig.Id)?.GetActionName() ?? string.Empty);
		}
		if (keyNameListByActionName == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", iconConfig.Id);
			buffer[1] = ("ActionName", iconConfig.ActionName);
			instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneGuideKeyIconResolver]按键解析失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		int num = 0;
		string[] array = keyNameListByActionName;
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				outList.Add(new SceneGuideIconData
				{
					KeyName = text,
					IsCombinationContinuation = (num > 0)
				});
				num++;
			}
		}
	}

	private string[]? GetKeyNameListByActionName(string actionName)
	{
		if (string.IsNullOrEmpty(actionName))
		{
			return null;
		}
		DisplayData.Reset();
		bool flag = InputSettingsManager.Instance.GetActionKeyDisplayData(DisplayData, actionName);
		if (!flag)
		{
			flag = InputSettingsManager.Instance.GetAxisKeyDisplayData(DisplayData, actionName);
		}
		if (!flag)
		{
			return null;
		}
		return DisplayData.GetDisplayKeyNameList();
	}
}
