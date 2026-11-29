using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.ResManager.Model;

[Model(0)]
public class ResourceManagerModel : ModelBase
{
	private readonly Dictionary<int, string> BlockIdToPackName = new Dictionary<int, string>();

	private readonly HashSet<int> LoginQuestsInternal = new HashSet<int>();

	private readonly List<ConfirmResourceSceneInfo> LoginSceneInfosInternal = new List<ConfirmResourceSceneInfo>();

	private readonly Dictionary<int, bool> BlockDownloadState = new Dictionary<int, bool>();

	public readonly Dictionary<int, int[]> QuestsRefBlocks = new Dictionary<int, int[]>();

	public readonly HashSet<int> BlockNeedReOpenMap = new HashSet<int>();

	private static ResourceManagerModel? _Instance;

	public List<ConfirmResourceSceneInfo> LoginSceneInfos => LoginSceneInfosInternal;

	public Dictionary<int, string> MapBlockIdToPackName => BlockIdToPackName;

	public HashSet<int> LoginQuests => LoginQuestsInternal;

	public static ResourceManagerModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MapBlockInfo> configList = ConfigMapBlockInfoAll.GetConfigList(false);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)71, "找不到地块配置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		foreach (MapBlockInfo item in configList)
		{
			MapBlockInfo current = item;
			BlockIdToPackName[current.BlockId] = current.PakName;
		}
		IReadOnlyList<QuestRefMapBlockConfig> configList2 = ConfigQuestRefMapBlockConfigAll.GetConfigList(false);
		if (configList2 == null)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)71, "找不到任务地块引用配置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		foreach (QuestRefMapBlockConfig item2 in configList2)
		{
			QuestRefMapBlockConfig current2 = item2;
			QuestsRefBlocks[current2.QuestId] = current2.GetMapBlockIdArray();
		}
		return true;
	}

	public void FillLoginInfo(int[] quests, ConfirmResourceSceneInfo[] sceneInfos)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("quests", quests);
		buffer[1] = ("sceneInfos", sceneInfos);
		instance.Info((ELogModule)107, (ELogAuthor)71, "填充登录资源信息", (ReadOnlySpan<(string, object)>)buffer);
		LoginQuestsInternal.Clear();
		foreach (int item in quests)
		{
			LoginQuestsInternal.Add(item);
		}
		LoginSceneInfosInternal.Clear();
		LoginSceneInfosInternal.AddRange(sceneInfos);
	}

	public void SetBlockDownloadState(int blockId, bool state)
	{
		Log.Instance.Info((ELogModule)107, (ELogAuthor)71, $"设置地块下载状态: {blockId} => {state}", default(ReadOnlySpan<(string, object)>));
		BlockDownloadState[blockId] = state;
	}

	public bool GetBlockDownloadState(int blockId)
	{
		if (!BlockDownloadState.TryGetValue(blockId, out var value))
		{
			Log.Instance.Warn((ELogModule)107, (ELogAuthor)71, $"未知或未分包的地块ID: {blockId}", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		return value;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	protected override bool OnChangeMode()
	{
		return true;
	}

	public static ResourceManagerModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ResourceManagerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResourceManagerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
