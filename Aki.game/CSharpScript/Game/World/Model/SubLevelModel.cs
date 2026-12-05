using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.World.Model;

public class SubLevelModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRemoveSubLevel_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SubLevelModel _003C_003E4__this;

		public string path;

		public bool bForceRemove;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelModel subLevelModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_037d;
				}
				SubLevel subLevel = null;
				if (subLevelModel.SubLevelMap.ContainsKey(path))
				{
					subLevel = subLevelModel.SubLevelMap[path];
					subLevelModel.SubLevelMap.Remove(path);
				}
				else if (subLevelModel.PreloadLevelMap.ContainsKey(path))
				{
					subLevel = subLevelModel.PreloadLevelMap[path];
					subLevelModel.PreloadLevelMap.Remove(path);
				}
				if (subLevel == null)
				{
					result = false;
				}
				else
				{
					if (subLevel.LoadState != ELoadLevelType.Destroy)
					{
						int num2 = 0;
						Nullable dynamicFName = FNameUtil.GetDynamicFName(path);
						int count = subLevelModel.UnloadLevelMap.Count;
						bool flag = false;
						ELoadLevelType loadState = subLevel.LoadState;
						if (bForceRemove)
						{
							if (subLevel.LoadState == ELoadLevelType.Loading)
							{
								subLevel.LoadPromise.SetResult(value: false);
								subLevel.UnLoadPromise.SetResult(value: true);
							}
							else if (subLevel.LoadState == ELoadLevelType.Done)
							{
								ULoadMapNotify 场景加载通知器 = GlobalData.GameInstance.场景加载通知器;
								FName val2 = dynamicFName ?? FNameUtil.EMPTY;
								num2 = (subLevel.UnLoadLinkId = 场景加载通知器.UnloadStreamLevel(ref val2, true));
								subLevelModel.AddUnloadSubLevel(path, subLevel);
							}
							else
							{
								subLevel.LoadPromise.SetResult(value: false);
								subLevel.UnLoadPromise.SetResult(value: true);
							}
						}
						else if (subLevel.LoadState == ELoadLevelType.Loading)
						{
							SubLevel unloadSubLevel = subLevelModel.GetUnloadSubLevel(path);
							if (unloadSubLevel != null)
							{
								unloadSubLevel.UnLoadPromise?.SetResult(value: true);
								flag = true;
							}
							subLevelModel.AddUnloadSubLevel(path, subLevel);
						}
						else if (subLevel.LoadState == ELoadLevelType.Done)
						{
							ULoadMapNotify 场景加载通知器2 = GlobalData.GameInstance.场景加载通知器;
							FName val2 = dynamicFName ?? FNameUtil.EMPTY;
							num2 = (subLevel.UnLoadLinkId = 场景加载通知器2.UnloadStreamLevel(ref val2, true));
							subLevelModel.AddUnloadSubLevel(path, subLevel);
						}
						else
						{
							subLevel.LoadPromise.SetResult(value: false);
							subLevel.UnLoadPromise.SetResult(value: true);
						}
						subLevel.LoadState = ELoadLevelType.Destroy;
						subLevel.Dispose();
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray7<(string, object)> buffer = default;
						buffer[0] = ("Path", path);
						buffer[1] = ("LinkId", num2);
						buffer[2] = ("需要释放数量(前)", count);
						buffer[3] = ("需要释放数量(后)", subLevelModel.UnloadLevelMap.Count);
						buffer[4] = ("loadType", loadState);
						buffer[5] = ("foreceRemove", bForceRemove);
						buffer[6] = ("isInUnloadLevel", flag);
						instance.Info((ELogModule)81, (ELogAuthor)3, "切换子关卡:卸载子关卡。", (ReadOnlySpan<(string, object)>)buffer);
						val = subLevel.UnLoadPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRemoveSubLevel_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_037d;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_037d:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<string, SubLevel> PreloadLevelMap = new Dictionary<string, SubLevel>();

	private readonly Dictionary<string, SubLevel> SubLevelMap = new Dictionary<string, SubLevel>();

	private readonly Dictionary<string, SubLevel> UnloadLevelMap = new Dictionary<string, SubLevel>();

	private bool IsInSubLevelSwitchingInternal;

	private bool IsBlockingInputInSwitchingInternal;

	private static SubLevelModel? _Instance;

	public static SubLevelModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (string key in PreloadLevelMap.Keys)
		{
			list.Add(key);
		}
		foreach (string key2 in SubLevelMap.Keys)
		{
			list.Add(key2);
		}
		foreach (string item in list)
		{
			RemoveSubLevel(item, bForceRemove: true);
		}
		list.Clear();
		IsInSubLevelSwitchingInternal = false;
		IsBlockingInputInSwitchingInternal = false;
		return true;
	}

	public void SetSubLevelSwitching(bool bBlockInput)
	{
		IsInSubLevelSwitchingInternal = true;
		IsBlockingInputInSwitchingInternal = bBlockInput;
	}

	public void UnsetSubLevelSwitching()
	{
		IsInSubLevelSwitchingInternal = false;
		IsBlockingInputInSwitchingInternal = false;
	}

	public bool IsInSubLevelSwitching()
	{
		return IsInSubLevelSwitchingInternal;
	}

	public bool IsInSubLevelSwitchingAndBlockingInput()
	{
		if (IsInSubLevelSwitchingInternal)
		{
			return IsBlockingInputInSwitchingInternal;
		}
		return false;
	}

	public Dictionary<string, SubLevel> GetAllPreloadSubLevels()
	{
		return PreloadLevelMap;
	}

	public Dictionary<string, SubLevel> GetAllSubLevels()
	{
		return SubLevelMap;
	}

	public Dictionary<string, SubLevel> GetAllUnloadSubLevels()
	{
		return UnloadLevelMap;
	}

	public SubLevel? AddPreloadSubLevel(string path)
	{
		if (PreloadLevelMap.ContainsKey(path))
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[GameModeModel.AddPreloadSubLevel] 重复添加预加载的Level，因为存在于this.PreloadLevelMap中", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return null;
		}
		if (SubLevelMap.ContainsKey(path))
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[GameModeModel.AddPreloadSubLevel] 重复添加预加载Level，因为存在于SubLevelMap中", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return null;
		}
		SubLevel subLevel = new SubLevel(path, visibleAfterLoad: false);
		PreloadLevelMap[path] = subLevel;
		return subLevel;
	}

	public bool RemovePreloadSubLevel(string path)
	{
		return PreloadLevelMap.Remove(path);
	}

	public SubLevel? GetPreloadSubLevel(string path)
	{
		if (!PreloadLevelMap.TryGetValue(path, out SubLevel value))
		{
			return null;
		}
		return value;
	}

	public SubLevel? GetPreloadOrLoadedSubLevel(string path)
	{
		if (PreloadLevelMap.TryGetValue(path, out SubLevel value))
		{
			return value;
		}
		if (!SubLevelMap.TryGetValue(path, out value))
		{
			return null;
		}
		return value;
	}

	public SubLevel? GetSubLevel(string path)
	{
		if (!SubLevelMap.TryGetValue(path, out SubLevel value))
		{
			return null;
		}
		return value;
	}

	public SubLevel? AddSubLevel(string path, bool visibleAfterLoad)
	{
		if (SubLevelMap.ContainsKey(path))
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[GameModeModel.AddSubLevel] 重复添加子关卡。", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return null;
		}
		SubLevel subLevel = new SubLevel(path, visibleAfterLoad);
		SubLevelMap[path] = subLevel;
		return subLevel;
	}

	[AsyncStateMachine(typeof(_003CRemoveSubLevel_003Ed__19))]
	public UniTask<bool> RemoveSubLevel(string path, bool bForceRemove = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveSubLevel_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.bForceRemove = bForceRemove;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveSubLevel_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void MovePreloadSubLevelToSubLevel(string path)
	{
		SubLevel preloadSubLevel = GetPreloadSubLevel(path);
		if (preloadSubLevel != null)
		{
			RemovePreloadSubLevel(path);
			AddSubLevelInstance(preloadSubLevel);
		}
	}

	private bool AddSubLevelInstance(SubLevel level)
	{
		if (SubLevelMap.ContainsKey(level.Path))
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[GameModeModel.AddSubLevelInstance] 重复添加子关卡。", new ReadOnlySpan<(string, object)>(("Path", (object)level.Path)));
			return false;
		}
		SubLevelMap[level.Path] = level;
		return true;
	}

	public SubLevel? GetUnloadSubLevel(string path)
	{
		if (!UnloadLevelMap.TryGetValue(path, out SubLevel value))
		{
			return null;
		}
		return value;
	}

	public void AddUnloadSubLevel(string path, SubLevel subLevel)
	{
		UnloadLevelMap[path] = subLevel;
	}

	public bool RemoveUnloadSubLevel(string path)
	{
		return UnloadLevelMap.Remove(path);
	}

	public static SubLevelModel GetOrCreateInstance()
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
		_Instance = new SubLevelModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SubLevelModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
