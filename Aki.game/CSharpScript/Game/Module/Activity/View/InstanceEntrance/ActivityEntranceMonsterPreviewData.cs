using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceMonsterPreviewData
{
	private Func<int, string>? GetMonsterTipsFunc;

	private Func<int, bool>? GetMonsterPreviewStateFunc;

	private Func<int, int>? GetInstanceDungeonIdFunc;

	private Action<int>? GetClickPreviewCallBack;

	public string GetMonsterTips(int dataIndex)
	{
		if (GetMonsterTipsFunc == null)
		{
			return string.Empty;
		}
		return GetMonsterTipsFunc(dataIndex);
	}

	public bool GetMonsterPreviewState(int dataIndex)
	{
		if (GetMonsterPreviewStateFunc == null)
		{
			return false;
		}
		return GetMonsterPreviewStateFunc(dataIndex);
	}

	public int GetInstanceDungeonId(int dataIndex)
	{
		if (GetInstanceDungeonIdFunc == null)
		{
			return 0;
		}
		return GetInstanceDungeonIdFunc(dataIndex);
	}

	public Action<int> GetPreviewCallBack()
	{
		return GetClickPreviewCallBack;
	}

	public static ActivityEntranceMonsterPreviewData Create(Func<int, string> getMonsterTipsFunc, Func<int, bool> getMonsterPreviewStateFunc, Func<int, int> getInstanceDungeonIdFunc, Action<int> getPreviewCallBack)
	{
		return new ActivityEntranceMonsterPreviewData
		{
			GetMonsterTipsFunc = getMonsterTipsFunc,
			GetMonsterPreviewStateFunc = getMonsterPreviewStateFunc,
			GetInstanceDungeonIdFunc = getInstanceDungeonIdFunc,
			GetClickPreviewCallBack = getPreviewCallBack
		};
	}
}
