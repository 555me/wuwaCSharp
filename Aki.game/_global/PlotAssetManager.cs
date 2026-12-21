using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;

public class PlotAssetManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadExtraAsset_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotAssetManager _003C_003E4__this;

		public PlotAssetExtra extraData;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAssetManager plotAssetManager = _003C_003E4__this;
			bool result;
			try
			{
				bool flag;
				Awaiter<bool> val;
				if (num != 0)
				{
					plotAssetManager.ExtraAssetMap[extraData.PlotId] = extraData;
					flag = true;
					if (string.IsNullOrEmpty(extraData.VideoPath))
					{
						goto IL_00c9;
					}
					val = plotAssetManager.LoadVideoViewAsync(extraData.VideoPath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadExtraAsset_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = val.GetResult();
				if (flag)
				{
					plotAssetManager.VideoPathSet.Add(extraData.VideoPath);
				}
				goto IL_00c9;
				IL_00c9:
				result = flag;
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
	private struct _003CLoadVideoViewAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotAssetManager _003C_003E4__this;

		public string videoPath;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAssetManager plotAssetManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				if (plotAssetManager.VideoViewActor == null)
				{
					string uiPath = UiConfig.Instance.TryGetViewInfo(EUiViewName.VideoView).UiPath;
					val = UiActorPool.Instance.GetAsync(uiPath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CLoadVideoViewAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				Log.Instance.Error((ELogModule)25, (ELogAuthor)27, "[预加载][Plot] 不支持重复预加载视频", new ReadOnlySpan<(string, object)>(("视频路径", (object)videoPath)));
				result = false;
				goto end_IL_000e;
				IL_00c5:
				UiPoolActor result2 = val.GetResult();
				plotAssetManager.VideoViewActor = result2;
				UActorComponent componentByClass = ((UActorComponent)PlotAssetManager.TryGetComponentByIndex<UUIButtonComponent>(plotAssetManager.VideoViewActor?.Actor, 0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
				UTexture texture = ((UUITextureBase)((componentByClass is UUITexture) ? componentByClass : null)).GetTexture();
				UMediaPlayer mediaPlayer = ((UMediaTexture)((texture is UMediaTexture) ? texture : null)).GetMediaPlayer();
				UMediaSource assetInternal = plotAssetManager.GetAssetInternal<UMediaSource>(videoPath);
				if (assetInternal == null)
				{
					Log.Instance.Error((ELogModule)25, (ELogAuthor)27, "[预加载][Plot] 获取视频资源失败", new ReadOnlySpan<(string, object)>(("视频路径", (object)videoPath)));
					result = false;
				}
				else
				{
					mediaPlayer.PlayOnOpen = false;
					if (!mediaPlayer.OpenSource(assetInternal))
					{
						Log.Instance.Error((ELogModule)25, (ELogAuthor)27, "[预加载][Plot] 打开视频失败", new ReadOnlySpan<(string, object)>(("视频路径", (object)videoPath)));
						result = false;
					}
					else
					{
						result = true;
					}
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenVideoViewAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public PlotAssetManager _003C_003E4__this;

		public object param;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAssetManager plotAssetManager = _003C_003E4__this;
			int? result;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					if (plotAssetManager.VideoViewActor != null)
					{
						UiActorPool.Instance.RecycleAsync(plotAssetManager.VideoViewActor, plotAssetManager.VideoViewActor.Path);
						plotAssetManager.VideoViewActor = null;
					}
					CustomPromise<int?> promise = new CustomPromise<int?>();
					UiManager.Instance.OpenViewByPlot(EUiViewName.VideoView, param, (bool succeed, int viewId) =>
					{
						promise.SetResult(succeed ? new int?(viewId) : ((int?)null));
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenVideoViewAsync_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	public readonly Dictionary<string, ELoadResultType> LoadStateMap = new Dictionary<string, ELoadResultType>();

	private readonly Dictionary<string, AssetElement> IdAssetElementMap = new Dictionary<string, AssetElement>();

	private readonly Dictionary<string, int> PathKeyMap = new Dictionary<string, int>();

	private int AssetKey = 1;

	private UHoldPreloadObject? HoldPreloadObject;

	public Dictionary<string, IPreloadPlot> IdPendingMap = new Dictionary<string, IPreloadPlot>();

	public readonly PriorityQueue<IPreloadPlot> PendingList = new PriorityQueue<IPreloadPlot>((Comparison<IPreloadPlot>)((IPreloadPlot a, IPreloadPlot b) => b.Priority - a.Priority));

	private readonly Dictionary<string, PlotAssetExtra> ExtraAssetMap = new Dictionary<string, PlotAssetExtra>();

	private readonly HashSet<string> VideoPathSet = new HashSet<string>();

	public UiPoolActor? VideoViewActor;

	private HashSet<int> QteIdSet = new HashSet<int>();

	public void Init()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		HoldPreloadObject = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
	}

	public bool CheckCanLoad(string id, int priority)
	{
		if (priority > 100)
		{
			return true;
		}
		return LoadStateMap.Count == 0;
	}

	public void AddPending(string id, int priority)
	{
		if (!IdAssetElementMap.ContainsKey(id))
		{
			if (IdPendingMap.ContainsKey(id))
			{
				IPreloadPlot preloadPlot = IdPendingMap[id];
				((PreloadPlot)preloadPlot).Priority = priority;
				PendingList.Update(preloadPlot);
			}
			else
			{
				PreloadPlot preloadPlot2 = new PreloadPlot
				{
					Id = id,
					Priority = priority
				};
				IdPendingMap[id] = preloadPlot2;
				PendingList.Push((IPreloadPlot)preloadPlot2);
			}
		}
	}

	public void RemovePending(string id)
	{
		if (IdPendingMap.ContainsKey(id))
		{
			PendingList.Remove(IdPendingMap[id]);
			IdPendingMap.Remove(id);
		}
	}

	public IPreloadPlot? CheckAndGetPendingPreload()
	{
		if (PendingList.Size == 0)
		{
			return null;
		}
		IPreloadPlot top = PendingList.Top;
		if (top != null && CheckCanLoad(top.Id, top.Priority))
		{
			IdPendingMap.Remove(top.Id);
			return PendingList.Pop();
		}
		return null;
	}

	public AssetElement? AddPlotAssetElement(string id)
	{
		if (IdAssetElementMap.ContainsKey(id))
		{
			return null;
		}
		AssetElement assetElement = new AssetElement(null);
		assetElement.AddObjectCallback = OnObjectCallback;
		IdAssetElementMap[id] = assetElement;
		return assetElement;
	}

	public bool RemovePlotAssetElement(string id)
	{
		if (!IdAssetElementMap.ContainsKey(id))
		{
			return false;
		}
		AssetElement assetElement = IdAssetElementMap[id];
		foreach (string item in assetElement.LoadingSet)
		{
			PathKeyMap.Remove(item);
		}
		foreach (string item2 in assetElement.LoadedSet)
		{
			if (!PathKeyMap.TryGetValue(item2, out var value))
			{
				Log.Instance.Warn((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 卸载资源时Key已丢失，跳过", new ReadOnlySpan<(string, object)>(("path", (object)item2)));
				continue;
			}
			HoldPreloadObject.RemoveEntityAssets(value);
			PathKeyMap.Remove(item2);
		}
		IdAssetElementMap.Remove(id);
		PlotAssetExtra valueOrDefault = ExtraAssetMap.GetValueOrDefault(id);
		ExtraAssetMap.Remove(id);
		if (!string.IsNullOrEmpty(valueOrDefault?.VideoPath))
		{
			VideoPathSet.Remove(valueOrDefault.VideoPath);
		}
		bool flag = true;
		foreach (PlotAssetExtra value2 in ExtraAssetMap.Values)
		{
			if (!string.IsNullOrEmpty(value2.VideoPath))
			{
				flag = false;
				break;
			}
		}
		if (flag && VideoViewActor != null)
		{
			UiActorPool.Instance.RecycleAsync(VideoViewActor, VideoViewActor.Path);
			VideoViewActor = null;
		}
		if (valueOrDefault?.QteIds != null)
		{
			foreach (int qteId in valueOrDefault.QteIds)
			{
				QteIdSet.Remove(qteId);
			}
		}
		CommonQteController.Instance.ClearPreloadQteRes(valueOrDefault?.QteIds ?? new List<int>());
		return true;
	}

	public void AddPath(AssetElement assetElement, string path)
	{
		if (assetElement.AddOther(path))
		{
			int value = AssetKey++;
			PathKeyMap[path] = value;
		}
	}

	private void OnObjectCallback(UObject @object, string path)
	{
		if (PathKeyMap.ContainsKey(path))
		{
			int num = PathKeyMap[path];
			HoldPreloadObject.AddEntityAsset(num, @object);
		}
	}

	public void RemoveAllPreload()
	{
		ExtraAssetMap.Clear();
		QteIdSet.Clear();
		CommonQteController.Instance.ClearPreloadQteRes();
		VideoPathSet.Clear();
		VideoViewActor?.Clear();
		VideoViewActor = null;
		PendingList.Clear();
		IdPendingMap.Clear();
		IdAssetElementMap.Clear();
		PathKeyMap.Clear();
		if (HoldPreloadObject != null)
		{
			HoldPreloadObject.Clear();
		}
	}

	public void Clear()
	{
		RemoveAllPreload();
		HoldPreloadObject = null;
	}

	public int GetAsset<T>(string path, Action<T?, string> callback) where T : UObject
	{
		T assetInternal = GetAssetInternal<T>(path);
		if (assetInternal != null)
		{
			callback(assetInternal, path);
			return -1;
		}
		return ResourceSystem.Instance.LoadAsync<T>(path, callback, 100, "js_undefined");
	}

	private T? GetAssetInternal<T>(string path) where T : UObject
	{
		if (PathKeyMap.ContainsKey(path))
		{
			int num = PathKeyMap[path];
			FPreloadObjectCollection val = default;
			if (HoldPreloadObject.EntityAssetMap.TryGetValue(num, ref val) && (UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null && val.Assets.Num() > 0)
			{
				return (T)(object)val.Assets.Get(0);
			}
		}
		return default;
	}

	public List<UObject> GetAllLoadedAssets(string id)
	{
		List<UObject> list = new List<UObject>();
		AssetElement valueOrDefault = IdAssetElementMap.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			return list;
		}
		FPreloadObjectCollection val = default;
		foreach (string item in valueOrDefault.LoadedSet)
		{
			if (PathKeyMap.TryGetValue(item, out var value) && HoldPreloadObject != null && HoldPreloadObject.EntityAssetMap.TryGetValue(value, ref val) && (UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null && val.Assets.Num() > 0)
			{
				list.Add(val.Assets.Get(0));
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CLoadExtraAsset_003Ed__25))]
	public UniTask<bool> LoadExtraAsset(PlotAssetExtra extraData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadExtraAsset_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.extraData = extraData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadExtraAsset_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static T? TryGetComponentByIndex<T>(AActor? actor, int index) where T : UActorComponent, IUnrealUObject
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null)
		{
			return default;
		}
		AUIBaseActor val = (AUIBaseActor)actor;
		ULGUIComponentsRegistry componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val);
		AUIBaseActor val2 = val;
		if (componentsRegistry == null)
		{
			val2 = LguiUtil.Instance.GetChildActorByHierarchyIndex(val);
			if (val2 != null)
			{
				componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val2);
				if (componentsRegistry == null)
				{
					val2 = LguiUtil.Instance.GetChildActorByHierarchyIndex(val2);
					if (val2 != null)
					{
						componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val2);
					}
				}
			}
		}
		if (componentsRegistry == null)
		{
			return default;
		}
		AActor val3 = componentsRegistry.Components.Get(index);
		UActorComponent obj = ((val3 != null) ? val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(((IUnrealUObject)T/*cast due to constrained. prefix*/).StaticClass())) : null);
		return (T)(object)((obj is T) ? obj : null);
	}

	[AsyncStateMachine(typeof(_003CLoadVideoViewAsync_003Ed__27))]
	public UniTask<bool> LoadVideoViewAsync(string videoPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVideoViewAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.videoPath = videoPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVideoViewAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenVideoViewAsync_003Ed__28))]
	public UniTask<int?> OpenVideoViewAsync(object? param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenVideoViewAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenVideoViewAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool HasPreloadVideo(string cgPath)
	{
		return VideoPathSet.Contains(cgPath);
	}

	public bool HasPreloadQte(List<int> qteIds)
	{
		foreach (int qteId in qteIds)
		{
			if (!QteIdSet.Contains(qteId))
			{
				return false;
			}
		}
		return true;
	}

	public void DebugLog()
	{
	}
}
