using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCameraMode : LevelConditionBase
{
	private readonly Dictionary<int, List<int>> ModeCache = new Dictionary<int, List<int>>();

	private List<int> ParseModes(string? raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return new List<int>();
		}
		string text = raw.TrimStart('[').TrimEnd(']');
		List<int> list = new List<int>();
		string[] array = text.Split(',');
		foreach (string s in array)
		{
			list.Add(int.Parse(s));
		}
		return list;
	}

	private List<int> GetModes(Condition inConditionInfo)
	{
		if (!ModeCache.TryGetValue(inConditionInfo.Id, out List<int> value))
		{
			value = ParseModes(inConditionInfo.GetLimitParams("Mode"));
			ModeCache[inConditionInfo.Id] = value;
		}
		return value;
	}

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		List<int> modes = GetModes(inConditionInfo);
		if (modes.Count == 0)
		{
			return false;
		}
		ECustomCameraMode value = CameraModel.Instance.MainModel.CameraMode.Value;
		bool flag = modes.Contains((int)value);
		string text = inConditionInfo.GetLimitParamsOpe("Mode") ?? "";
		bool result = false;
		switch (text)
		{
		default:
			if (text.Length != 0)
			{
				break;
			}
			goto case "=";
		case "!=":
			result = !flag;
			break;
		case "=":
			result = flag;
			break;
		case null:
			break;
		}
		return result;
	}
}
