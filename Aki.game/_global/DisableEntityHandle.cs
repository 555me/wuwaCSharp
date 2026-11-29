using System;
using System.Collections.Generic;

public class DisableEntityHandle
{
	private int DisableCount;

	private readonly Dictionary<int, string> DisableMap = new Dictionary<int, string>();

	private readonly string Type;

	public bool Empty => DisableMap.Count == 0;

	public DisableEntityHandle(string type)
	{
		Type = type;
	}

	public int Disable(string reason, string constructorName)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason不能使用undefined", new ReadOnlySpan<(string, object)>(("ConstructorName", (object)constructorName)));
		}
		else if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ConstructorName", constructorName);
			buffer[1] = ("Reason", reason);
			buffer[2] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
		}
		int num = ++DisableCount;
		DisableMap[num] = reason;
		return num;
	}

	public bool Enable(int handle, string constructorName)
	{
		if (!DisableMap.TryGetValue(handle, out string _))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Type", Type);
			buffer[1] = ("ConstructorName", constructorName);
			buffer[2] = ("handle", handle);
			instance.Error((ELogModule)9, (ELogAuthor)1, "激活句柄不存在", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return DisableMap.Remove(handle);
	}

	public void Clear()
	{
		DisableMap.Clear();
	}

	public string DumpDisableInfo()
	{
		List<string> list = new List<string>();
		string value = "";
		foreach (KeyValuePair<int, string> item in DisableMap)
		{
			list.Add($"{value}{{Type:{Type},Handle:{item.Key},Reason:{item.Value}}}");
			value = " ";
		}
		return string.Join("", list);
	}
}
