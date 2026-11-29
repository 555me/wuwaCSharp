using System.Collections.Generic;

public class LogCaptureController
{
	private int Uid;

	public List<bool> RegisterCapture = new List<bool>();

	private readonly Dictionary<int, ILogCaptureParam> CaptureParamMap = new Dictionary<int, ILogCaptureParam>();

	private readonly Dictionary<ELogLevel, HashSet<int>> LogLevelMap = new Dictionary<ELogLevel, HashSet<int>>();

	public int AddCaptureCallback(ILogCaptureParam param)
	{
		if (param.Callback == null)
		{
			return 0;
		}
		Uid++;
		int logLevel = (int)param.LogLevel;
		while (RegisterCapture.Count <= logLevel)
		{
			RegisterCapture.Add(item: false);
		}
		RegisterCapture[logLevel] = true;
		CaptureParamMap[Uid] = param;
		if (!LogLevelMap.ContainsKey(param.LogLevel))
		{
			LogLevelMap[param.LogLevel] = new HashSet<int>();
		}
		LogLevelMap[param.LogLevel].Add(Uid);
		return Uid;
	}

	public void RemoveCaptureCallback(int handle)
	{
		if (CaptureParamMap.ContainsKey(handle))
		{
			ELogLevel logLevel = CaptureParamMap[handle].LogLevel;
			LogLevelMap[logLevel].Remove(handle);
			CaptureParamMap.Remove(handle);
			int num = (int)logLevel;
			while (RegisterCapture.Count <= num)
			{
				RegisterCapture.Add(item: false);
			}
			RegisterCapture[num] = CaptureParamMap.Count != 0;
		}
	}

	public void LogCapture(ELogLevel level, ELogModule module, ELogAuthor author, string message, string stack)
	{
		if ((int)level < RegisterCapture.Count)
		{
			_ = RegisterCapture[(int)level];
		}
	}
}
