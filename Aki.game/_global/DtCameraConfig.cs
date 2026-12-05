using System;
using System.Collections.Generic;
using System.Diagnostics;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using UnrealEngine;
using UnrealEngine.Extension;

internal class DtCameraConfig(UDataTable dataTable)
{
	public int ReferenceCount;

	public HashSet<int> SubValidKeys = new HashSet<int>();

	public HashSet<int> FocusValidKeys = new HashSet<int>();

	public HashSet<int> AccompanyValidKeys = new HashSet<int>();

	private readonly bool EnablePrintLogToScreen = true;

	public UDataTable DataTable { get; } = dataTable;

	public void SetToConfigs(Dictionary<int, CameraConfig> subConfigs, Dictionary<int, CameraConfig> focusConfigs, Dictionary<int, CameraConfig> accompanyConfigs)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		TArray<SCameraConfig> cameraConfigList = CameraController.Instance.GetCameraConfigList(DataTable);
		int num = cameraConfigList.Num();
		for (int i = 0; i < num; i++)
		{
			CameraConfig cameraConfig = new CameraConfig(cameraConfigList.Get(i));
			if (!(Info.Instance.IsMobilePlatform() ? cameraConfig.MobileValid : cameraConfig.PcValid))
			{
				continue;
			}
			if (!cameraConfig.Tag.HasValue || cameraConfig.Tag.Value.TagName == FName.NAME_None)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "独有镜头配置不允许Tag为None", new ReadOnlySpan<(string, object)>(("DT", (object)UObjectExtensions.GetOuter((UObject)(object)DataTable))));
				continue;
			}
			int num2 = GameplayTagExtensions.TagId(cameraConfig.Tag.Value);
			if (cameraConfig.Type == EFightCameraType.子镜头)
			{
				if (!subConfigs.TryAdd(num2, cameraConfig))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("DT", UObjectExtensions.GetOuter((UObject)(object)DataTable));
					buffer[1] = ("Tag", cameraConfig.Tag.Value.TagName);
					buffer[2] = ("Type", cameraConfig.Type);
					instance.Error((ELogModule)28, (ELogAuthor)58, "[子镜头]独有镜头配置不允许重复的Tag", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					SubValidKeys.Add(num2);
				}
			}
			else if (cameraConfig.Type == EFightCameraType.锁定目标镜头)
			{
				if (!focusConfigs.TryAdd(num2, cameraConfig))
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("DT", UObjectExtensions.GetOuter((UObject)(object)DataTable));
					buffer2[1] = ("Tag", cameraConfig.Tag.Value.TagName);
					buffer2[2] = ("Type", cameraConfig.Type);
					instance2.Error((ELogModule)28, (ELogAuthor)58, "[锁定目标镜头]独有镜头配置不允许重复的Tag", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else
				{
					FocusValidKeys.Add(num2);
				}
			}
			else if (cameraConfig.Type == EFightCameraType.伴随目标镜头)
			{
				if (!accompanyConfigs.TryAdd(num2, cameraConfig))
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
					buffer3[0] = ("DT", UObjectExtensions.GetOuter((UObject)(object)DataTable));
					buffer3[1] = ("Tag", cameraConfig.Tag.Value.TagName);
					buffer3[2] = ("Type", cameraConfig.Type);
					instance3.Error((ELogModule)28, (ELogAuthor)58, "[伴随目标镜头]独有镜头配置不允许重复的Tag", (ReadOnlySpan<(string, object)>)buffer3);
				}
				else
				{
					AccompanyValidKeys.Add(num2);
				}
			}
		}
	}

	[Conditional("DEBUG")]
	private void PrintToScreen(string content)
	{
	}

	public void RemoveFromConfigs(Dictionary<int, CameraConfig> subConfigs, Dictionary<int, CameraConfig> focusConfigs, Dictionary<int, CameraConfig> accompanyConfigs)
	{
		foreach (int subValidKey in SubValidKeys)
		{
			subConfigs.Remove(subValidKey);
		}
		foreach (int focusValidKey in FocusValidKeys)
		{
			focusConfigs.Remove(focusValidKey);
		}
		foreach (int accompanyValidKey in AccompanyValidKeys)
		{
			accompanyConfigs.Remove(accompanyValidKey);
		}
		SubValidKeys.Clear();
		FocusValidKeys.Clear();
		AccompanyValidKeys.Clear();
	}
}
