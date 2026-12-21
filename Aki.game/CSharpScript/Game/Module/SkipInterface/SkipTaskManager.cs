using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SkipInterface;

public class SkipTaskManager : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncRun_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESkipTaskFinishType?> _003C_003Et__builder;

		public ESkipName name;

		public object?[] @params;

		private Awaiter<ESkipTaskFinishType> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ESkipTaskFinishType? result;
			try
			{
				Awaiter<ESkipTaskFinishType> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (CheckSkipForbidden())
				{
					result = null;
				}
				else
				{
					global::SkipTask skipTask = GetSkipTask(name);
					if (skipTask == null)
					{
						skipTask = NewSkipTask(name);
					}
					if (skipTask != null)
					{
						val = skipTask.AsyncRun(@params).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESkipTaskFinishType>, _003CAsyncRun_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00aa;
					}
					result = null;
				}
				goto end_IL_0007;
				IL_00aa:
				ESkipTaskFinishType result2 = val.GetResult();
				result = result2;
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunByConfigIdAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public object @params;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				int? num2;
				Awaiter<int?> val;
				if (num != 0)
				{
					num2 = SkipInterfaceModel.Instance.GetCachedResolvedAccessPathId(id);
					if (num2.HasValue)
					{
						goto IL_0091;
					}
					val = SkipInterfaceModel.Instance.ResolveAccessPathIdAsync(id).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CRunByConfigIdAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				num2 = val.GetResult();
				goto IL_0091;
				IL_0091:
				if (num2.HasValue)
				{
					Nullable accessPathConfigWithoutResolve = SkipInterfaceConfig.Instance.GetAccessPathConfigWithoutResolve(num2.Value);
					if (!accessPathConfigWithoutResolve.HasValue)
					{
						Log.Instance.Error((ELogModule)222, (ELogAuthor)10, "开始跳转任务时,没有在途径表中找到对应配置", new ReadOnlySpan<(string, object)>(("id", (object)num2.Value)));
					}
					else
					{
						AccessPath value = accessPathConfigWithoutResolve.Value;
						ESkipName skipName = (ESkipName)value.SkipName;
						if (skipName != ESkipName.NoSkip && !CheckSkipForbidden())
						{
							FunctionModel instance = FunctionModel.Instance;
							value = accessPathConfigWithoutResolve.Value;
							Dictionary<int, string>.Enumerator enumerator = value.FunctionOpenCheckMap().GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									KeyValuePair<int, string> current = enumerator.Current;
									int key = current.Key;
									string value2 = current.Value;
									if (instance.IsOpen(key))
									{
										continue;
									}
									Log instance2 = Log.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer = default;
									buffer[0] = ("skipTaskName", skipName);
									buffer[1] = ("functionId", key);
									instance2.Info((ELogModule)222, (ELogAuthor)10, "开始跳转任务时,对应功能未开启，不会跳转", (ReadOnlySpan<(string, object)>)buffer);
									GenericPromptController.Instance.ShowPromptByCode(value2);
									goto end_IL_0007;
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							global::SkipTask skipTask = GetSkipTask(skipName);
							if (skipTask == null)
							{
								skipTask = NewSkipTask(skipName);
							}
							if (skipTask == null)
							{
								Log.Instance.Error((ELogModule)222, (ELogAuthor)10, "开始跳转任务时,没有配对应的跳转任务", new ReadOnlySpan<(string, object)>(("途径表Id", (object)id)));
							}
							else
							{
								global::SkipTask skipTask2 = skipTask;
								object[] array = new object[4];
								value = accessPathConfigWithoutResolve.Value;
								array[0] = value.Val1;
								value = accessPathConfigWithoutResolve.Value;
								array[1] = value.Val2;
								value = accessPathConfigWithoutResolve.Value;
								array[2] = value.Val3;
								array[3] = @params;
								skipTask2.Run(array);
							}
						}
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private static Dictionary<ESkipName, global::SkipTask> SkipTaskMap;

	private static HashSet<EUiViewName> LimitRingViewNameList;

	private static HashSet<EUiViewName> SkipForbiddenViewNameList;

	static SkipTaskManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SkipTaskMap = new Dictionary<ESkipName, global::SkipTask>();
		LimitRingViewNameList = new HashSet<EUiViewName>
		{
			EUiViewName.RoleRootView,
			EUiViewName.RoleDevelopRootView,
			EUiViewName.CalabashRootView,
			EUiViewName.SkinBuyDetailView,
			EUiViewName.FlySkinBuyDetailView,
			EUiViewName.MechaSkinBuyDetailView,
			EUiViewName.SkinRootView,
			EUiViewName.MotorcycleRootView,
			EUiViewName.MechaRootView,
			EUiViewName.MechaPartRootView,
			EUiViewName.SpringManorAtmosphereLevelView,
			EUiViewName.FurnitureAreaSelectView,
			EUiViewName.CumulativeShopTaskView,
			EUiViewName.AdventureGuideView,
			EUiViewName.ActivityRecommendView,
			EUiViewName.RoleOrnamentShowView,
			EUiViewName.CommonActivityView,
			EUiViewName.GachaMainView,
			EUiViewName.MoonChasingTaskView,
			EUiViewName.BuildingTipsInfoView
		};
		SkipForbiddenViewNameList = new HashSet<EUiViewName>
		{
			EUiViewName.SolarSchoolRootView,
			EUiViewName.SolarSchoolGalleryView,
			EUiViewName.DiceGameBattleMainView
		};
	}

	public static void ResetStaticDefaultValue()
	{
		SkipTaskMap = null;
		LimitRingViewNameList = null;
		SkipForbiddenViewNameList = null;
	}

	public static void CheckContainRingView(EUiViewName viewName)
	{
		if (CheckContainLimitViewName(viewName))
		{
			UiManager.Instance.CloseHistoryRingView(viewName);
		}
	}

	public static bool CheckContainLimitViewName(EUiViewName viewName)
	{
		return LimitRingViewNameList.Contains(viewName);
	}

	private static bool CheckSkipForbidden()
	{
		foreach (EUiViewName skipForbiddenViewName in SkipForbiddenViewNameList)
		{
			if (UiManager.Instance.GetViewByName(skipForbiddenViewName) != null)
			{
				Log.Instance.Info((ELogModule)222, (ELogAuthor)38, "存在黑名单界面，禁止跳转", new ReadOnlySpan<(string, object)>(("viewName", (object)skipForbiddenViewName)));
				ScrollingTipsController.Instance.ShowTipsByTextId("SkipTask_Prevent");
				return true;
			}
		}
		return false;
	}

	public static void RunByConfigId(int id, object? @params = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RunByConfigIdAsync(id, @params));
	}

	[AsyncStateMachine(typeof(_003CRunByConfigIdAsync_003Ed__10))]
	private static UniTask RunByConfigIdAsync(int id, object? @params = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunByConfigIdAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunByConfigIdAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void Run(ESkipName name, params object?[] @params)
	{
		if (!CheckSkipForbidden())
		{
			global::SkipTask skipTask = GetSkipTask(name);
			if (skipTask == null)
			{
				skipTask = NewSkipTask(name);
			}
			skipTask?.Run(@params);
		}
	}

	[AsyncStateMachine(typeof(_003CAsyncRun_003Ed__12))]
	public static UniTask<ESkipTaskFinishType?> AsyncRun(ESkipName name, params object?[] @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncRun_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESkipTaskFinishType?>.Create();
		obj.name = name;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncRun_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static global::SkipTask? NewSkipTask(ESkipName name)
	{
		if (name < ESkipName.SkipToWorldMapView)
		{
			return null;
		}
		Dictionary<ESkipName, Type> skipClassMap = SkipInterfaceDefine.GetSkipClassMap();
		if (skipClassMap == null || !skipClassMap.TryGetValue(name, out var value))
		{
			Log.Instance.Error((ELogModule)222, (ELogAuthor)10, "创建跳转任务时，skipClassMap中找不到对应类", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
			return null;
		}
		global::SkipTask skipTask = (global::SkipTask)Activator.CreateInstance(value);
		if (skipTask == null)
		{
			return null;
		}
		SkipTaskMap[name] = skipTask;
		skipTask.Initialize();
		return skipTask;
	}

	private static global::SkipTask? GetSkipTask(ESkipName name)
	{
		SkipTaskMap.TryGetValue(name, out global::SkipTask value);
		return value;
	}

	public static void Stop(ESkipName name)
	{
		if (SkipTaskMap.TryGetValue(name, out global::SkipTask value) && value.GetIsRunning())
		{
			value.Stop();
		}
	}

	public static void Clear()
	{
		foreach (global::SkipTask value in SkipTaskMap.Values)
		{
			value.Destroy();
		}
		SkipTaskMap.Clear();
		Log.Instance.Info((ELogModule)222, (ELogAuthor)16, "[Clear] 清理所有跳转任务", default(ReadOnlySpan<(string, object)>));
	}
}
