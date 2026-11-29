using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayCommandMgr(IGameplayLogicContext context) : DropCatchGameplayBaseMgr(context), ICommandContext
{
	private readonly Dictionary<float, List<CommandData>> GameplayTimeCommands = new Dictionary<float, List<CommandData>>();

	private readonly Dictionary<float, List<CommandData>> RemainingTimeCommands = new Dictionary<float, List<CommandData>>();

	private readonly List<CommandData> SkillCommands = new List<CommandData>();

	private readonly Dictionary<int, List<CommandData>> DropItemEffectCommands = new Dictionary<int, List<CommandData>>();

	private readonly List<float> TmpArray = new List<float>();

	public IGameplayLogicContext GetLogicContext()
	{
		return Context;
	}

	public override void Init()
	{
		GameplayTimeCommands.Clear();
		RemainingTimeCommands.Clear();
		SkillCommands.Clear();
		DropItemEffectCommands.Clear();
		TmpArray.Clear();
		InitCommands();
	}

	private void InitCommands()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Context.GetProxy().GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			return;
		}
		DropCatchGameplay value = gameplayConfig.Value;
		LoadTimeCommands(value.GameplayTimeCommands, (TimeCommands timeCommands) =>
		{
			float key = timeCommands.Time * (float)TimeUtil.Instance.InverseMillisecond;
			if (!GameplayTimeCommands.TryGetValue(key, out List<CommandData> value2))
			{
				value2 = new List<CommandData>();
				GameplayTimeCommands.Add(key, value2);
			}
			value2.AddRange(timeCommands.Commands);
		});
		value = gameplayConfig.Value;
		LoadTimeCommands(value.RemainingTimeCommands, (TimeCommands timeCommands) =>
		{
			float key = timeCommands.Time * (float)TimeUtil.Instance.InverseMillisecond;
			if (!RemainingTimeCommands.TryGetValue(key, out List<CommandData> value2))
			{
				value2 = new List<CommandData>();
				RemainingTimeCommands.Add(key, value2);
			}
			value2.AddRange(timeCommands.Commands);
		});
		value = gameplayConfig.Value;
		LoadCommands(value.SkillCommands, (CommandData cmd) =>
		{
			SkillCommands.Add(cmd);
		});
		IReadOnlyList<DropCatchDropItem> allDropItemConfig = DropCatchConfig.Instance.GetAllDropItemConfig();
		if (allDropItemConfig == null)
		{
			return;
		}
		foreach (DropCatchDropItem item in allDropItemConfig)
		{
			DropCatchDropItem dropItemConfig = item;
			LoadCommands(dropItemConfig.EffectCommands, (CommandData cmd) =>
			{
				if (!DropItemEffectCommands.TryGetValue(dropItemConfig.Id, out List<CommandData> value2))
				{
					value2 = new List<CommandData>();
					DropItemEffectCommands.Add(dropItemConfig.Id, value2);
				}
				value2.Add(cmd);
			});
		}
	}

	public override void OnTick(float deltaTime)
	{
		ProcessTimedCommands();
	}

	private void LoadCommands(string serializedValue, Action<CommandData> addFn)
	{
		if (StringUtils.IsEmpty(serializedValue))
		{
			return;
		}
		List<CommandData> list = Json.Parse<List<CommandData>>(serializedValue, (JsonSerializerOptions)null);
		if (list == null)
		{
			return;
		}
		foreach (CommandData item in list)
		{
			addFn(item);
		}
	}

	private void LoadTimeCommands(string serializedValue, Action<TimeCommands> addFn)
	{
		if (StringUtils.IsEmpty(serializedValue))
		{
			return;
		}
		List<TimeCommands> list = Json.Parse<List<TimeCommands>>(serializedValue, (JsonSerializerOptions)null);
		if (list == null)
		{
			return;
		}
		foreach (TimeCommands item in list)
		{
			addFn(item);
		}
	}

	public void ExecuteCommand(EDropCatchCommandName commandName, object? @params)
	{
		if (!DropCatchDefine.Instance.CommandClass.TryGetValue(commandName.ToEnumString(), out IDropCatchCommand value))
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "ExecuteCommand failed", new ReadOnlySpan<(string, object)>(("CommandName", (object)commandName)));
			return;
		}
		@params = DeserializeParams(commandName, @params);
		value.Execute(this, @params);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CommandName", commandName);
		buffer[1] = ("Params", @params);
		instance.Info((ELogModule)327, (ELogAuthor)88, "ExecuteCommand success", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void ExecuteDropItemEffectCommand(int itemId)
	{
		if (!DropItemEffectCommands.TryGetValue(itemId, out List<CommandData> value))
		{
			return;
		}
		foreach (CommandData item in value)
		{
			ExecuteCommand(item.CommandName, item.Params);
		}
	}

	public void ExecuteSkillCommand()
	{
		foreach (CommandData skillCommand in SkillCommands)
		{
			ExecuteCommand(skillCommand.CommandName, skillCommand.Params);
		}
	}

	private void ProcessTimedCommands()
	{
		float time = Context.GetGameplayTimeMgr().GetTime();
		TmpArray.Clear();
		foreach (KeyValuePair<float, List<CommandData>> gameplayTimeCommand in GameplayTimeCommands)
		{
			float key = gameplayTimeCommand.Key;
			List<CommandData> value = gameplayTimeCommand.Value;
			if (!(time >= key))
			{
				continue;
			}
			foreach (CommandData item in value)
			{
				ExecuteCommand(item.CommandName, item.Params);
			}
			TmpArray.Add(key);
		}
		foreach (float item2 in TmpArray)
		{
			GameplayTimeCommands.Remove(item2);
		}
		float remainingTime = Context.GetGameplayTimeMgr().GetRemainingTime();
		TmpArray.Clear();
		foreach (KeyValuePair<float, List<CommandData>> remainingTimeCommand in RemainingTimeCommands)
		{
			float key2 = remainingTimeCommand.Key;
			List<CommandData> value2 = remainingTimeCommand.Value;
			if (!(remainingTime <= key2))
			{
				continue;
			}
			foreach (CommandData item3 in value2)
			{
				ExecuteCommand(item3.CommandName, item3.Params);
			}
			TmpArray.Add(key2);
		}
		foreach (float item4 in TmpArray)
		{
			RemainingTimeCommands.Remove(item4);
		}
	}

	private static object? DeserializeParams(EDropCatchCommandName commandName, object? @params)
	{
		if (!(@params is JsonElement element))
		{
			return @params;
		}
		if (!DropCatchDefine.Instance.CommandParamsTypeMap.TryGetValue(commandName, out Type value))
		{
			return @params;
		}
		return element.Deserialize(value, JsonSettings.DecodeOptions);
	}
}
