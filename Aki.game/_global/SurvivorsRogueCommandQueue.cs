using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueCommandQueue
{
	private readonly List<SurvivorsRogueCommandBase> Commands = new List<SurvivorsRogueCommandBase>();

	private readonly Dictionary<int, SurvivorsRogueCommandBase> CommandsMap = new Dictionary<int, SurvivorsRogueCommandBase>();

	public int ForegroundCommandIncId = -1;

	public SurvivorsRogueCommandBase? ForegroundCommand
	{
		get
		{
			if (!CommandsMap.TryGetValue(ForegroundCommandIncId, out SurvivorsRogueCommandBase value))
			{
				return null;
			}
			return value;
		}
	}

	public void InitCommands(IList<SurvivorsOpData> dataList)
	{
		Commands.Clear();
		CommandsMap.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			AddCommand(dataList[i]);
		}
		PrintCommands();
	}

	public void Clear()
	{
		Commands.Clear();
		CommandsMap.Clear();
	}

	public void PrintCommands()
	{
		Log.Instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 指令队列打印开始", default(ReadOnlySpan<(string, object)>));
		for (int i = 0; i < Commands.Count; i++)
		{
			SurvivorsRogueCommandBase survivorsRogueCommandBase = Commands[i];
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Index", i);
			buffer[1] = ("IncId", survivorsRogueCommandBase.IncId);
			buffer[2] = ("Data", survivorsRogueCommandBase.ToString());
			instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 指令", (ReadOnlySpan<(string, object)>)buffer);
		}
		Log.Instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 指令队列打印结束", default(ReadOnlySpan<(string, object)>));
	}

	public void AddCommand(SurvivorsOpData data)
	{
		SurvivorsRogueCommandBase survivorsRogueCommandBase = SurvivorsRogueCommandFactory.Create(data);
		if (survivorsRogueCommandBase != null)
		{
			survivorsRogueCommandBase.Update(data);
			bool foregroundStatus = survivorsRogueCommandBase.IncId == ForegroundCommandIncId;
			survivorsRogueCommandBase.SetForegroundStatus(foregroundStatus);
			Commands.Add(survivorsRogueCommandBase);
			CommandsMap[data.IncId] = survivorsRogueCommandBase;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Index", Commands.Count - 1);
			buffer[1] = ("IncId", survivorsRogueCommandBase.IncId);
			buffer[2] = ("Data", survivorsRogueCommandBase.ToString());
			instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 新增指令", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UpdateCommand(SurvivorsOpData data)
	{
		if (CommandsMap.TryGetValue(data.IncId, out SurvivorsRogueCommandBase value))
		{
			value.Update(data);
		}
	}

	public void RemoveCommand(int incId)
	{
		if (!CommandsMap.TryGetValue(incId, out SurvivorsRogueCommandBase value))
		{
			return;
		}
		value.Delete();
		int num = -1;
		for (int i = 0; i < Commands.Count; i++)
		{
			if (Commands[i].IncId == incId)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			Commands.RemoveAt(num);
		}
		CommandsMap.Remove(incId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Index", num);
		buffer[1] = ("IncId", incId);
		instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 删除指令", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void SetForegroundIncId(int incId)
	{
		ForegroundCommandIncId = incId;
		for (int i = 0; i < Commands.Count; i++)
		{
			SurvivorsRogueCommandBase survivorsRogueCommandBase = Commands[i];
			bool foregroundStatus = survivorsRogueCommandBase.IncId == ForegroundCommandIncId;
			survivorsRogueCommandBase.SetForegroundStatus(foregroundStatus);
		}
		Log.Instance.Info((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 前台指令变更", new ReadOnlySpan<(string, object)>(("ForegroundIncId", (object)incId)));
	}

	public void StartForegroundCommand()
	{
		if (ForegroundCommand != null)
		{
			ForegroundCommand.TryStartExecute();
		}
	}

	public SurvivorsRogueCommandBase? GetCommandByIncId(int incId)
	{
		if (!CommandsMap.TryGetValue(incId, out SurvivorsRogueCommandBase value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyList<SurvivorsRogueCommandBase> GetCommands()
	{
		return Commands;
	}
}
