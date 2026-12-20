using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Render.Effect.ScreenEffectSystem;

[Model(0)]
public class ScreenEffectModel : ModelBase
{
	public class ScreenEffectHandle
	{
		public HashSet<int> HandleIds = new HashSet<int>();

		public string? Path;

		public EffectScreenPlayData_C? EffectData;

		public int LoadResId = -1;

		public bool WaitingRootInit;

		public E_SE_RootType RootType;

		public List<CustomPromise> PlayedPromises = new List<CustomPromise>();
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeScreenEffectStateAfterPlayed_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CustomPromise playedPromise;

		public ScreenEffectModel _003C_003E4__this;

		public int handleId;

		public string path;

		public int state;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScreenEffectModel screenEffectModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTask promise = playedPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeScreenEffectStateAfterPlayed_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (screenEffectModel.HandleMap.ContainsKey(handleId))
				{
					screenEffectModel.ChangeScreenEffectState(path, state);
				}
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

	public int HandleIdGenerator = 1;

	public Dictionary<int, ScreenEffectHandle> HandleMap = new Dictionary<int, ScreenEffectHandle>();

	public Dictionary<string, ScreenEffectHandle> PathToHandleMap = new Dictionary<string, ScreenEffectHandle>();

	public List<ScreenEffectHandle> HandlePool = new List<ScreenEffectHandle>();

	public bool FightRootInited;

	public bool GeneralRootInited;

	public bool CoverLoadingRootInited;

	private AUIContainerActor? ScreenEffectGeneralRoot;

	private AUIContainerActor? ScreenEffectCoverLoadingRoot;

	private static ScreenEffectModel? _Instance;

	public static ScreenEffectModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	public int PlayScreenEffect(string path, string? memoryTag = null, CustomPromise? playedPromise = null)
	{
		if (!PathToHandleMap.TryGetValue(path, out ScreenEffectHandle value))
		{
			value = GetHandle();
			value.Path = path;
			PathToHandleMap.Add(path, value);
		}
		int num = HandleIdGenerator++;
		value.HandleIds.Add(num);
		HandleMap.Add(num, value);
		if (playedPromise != null)
		{
			if (value.EffectData != null && !value.WaitingRootInit)
			{
				playedPromise.SetResult();
			}
			else
			{
				value.PlayedPromises.Add(playedPromise);
			}
		}
		if (value.HandleIds.Count == 1)
		{
			value.LoadResId = LoadAndPlayScreenEffect(path, memoryTag);
		}
		return num;
	}

	public void PlayScreenEffectForce(string path, string? memoryTag = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (PathToHandleMap.TryGetValue(path, out ScreenEffectHandle value) && value.EffectData != null)
		{
			BP_ScreenEffectPlayer_C bP_ScreenEffectPlayer_C = ScreenEffectSystem.GetInstance()?.Effects.Get(value.EffectData);
			if (bP_ScreenEffectPlayer_C != null && ((UnrealObject)bP_ScreenEffectPlayer_C).IsValid() && !(bP_ScreenEffectPlayer_C.State == TEnumAsByte<E_SE_PlayState>.op_Implicit(E_SE_PlayState.Over)))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", path);
				buffer[1] = ("playerState", bP_ScreenEffectPlayer_C.State);
				instance.Warn((ELogModule)79, (ELogAuthor)101, "屏幕特效强制播放: 上次特效未结束", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			EndScreenEffectByPath(path);
		}
		PlayScreenEffect(path, memoryTag);
	}

	private void FlushPlayedPromises(ScreenEffectHandle handle)
	{
		if (handle.PlayedPromises.Count == 0)
		{
			return;
		}
		List<CustomPromise> playedPromises = handle.PlayedPromises;
		handle.PlayedPromises = new List<CustomPromise>();
		foreach (CustomPromise item in playedPromises)
		{
			item.SetResult();
		}
	}

	private int LoadAndPlayScreenEffect(string path, string? memoryTag = null)
	{
		return ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(path, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? resObj, string _) =>
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			if (PathToHandleMap.TryGetValue(path, out ScreenEffectHandle value) && value.HandleIds.Count != 0 && resObj != null)
			{
				value.EffectData = resObj;
				value.RootType = TEnumAsByte<E_SE_RootType>.op_Implicit(resObj.RootType);
				if (resObj.bUsedForSequence)
				{
					value.RootType = E_SE_RootType.Plot;
				}
				else
				{
					switch (TEnumAsByte<E_SE_RootType>.op_Implicit(resObj.RootType))
					{
					case E_SE_RootType.Fight:
						if (!FightRootInited)
						{
							value.WaitingRootInit = true;
							return;
						}
						break;
					case E_SE_RootType.General:
						if (!GeneralRootInited)
						{
							value.WaitingRootInit = true;
							return;
						}
						break;
					case E_SE_RootType.CoverLoading:
						if (!CoverLoadingRootInited)
						{
							value.WaitingRootInit = true;
							return;
						}
						break;
					}
				}
				ScreenEffectSystem.GetInstance().PlayScreenEffect(resObj);
				FlushPlayedPromises(value);
			}
		}), (EResourceLoadPriority)102, memoryTag ?? "js_undefined");
	}

	public void EndScreenEffectByPath(string path)
	{
		if (!PathToHandleMap.TryGetValue(path, out ScreenEffectHandle value))
		{
			Log.Instance.Info((ELogModule)79, (ELogAuthor)17, "调用停止镜头特效接口时找不到path对应的Handle，尝试直接获取已加载的PlayData来停止特效", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			EffectScreenPlayData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<EffectScreenPlayData_C>(path);
			if (loadedAsset != null)
			{
				ScreenEffectSystem.GetInstance().EndScreenEffect(loadedAsset);
			}
		}
		else
		{
			PathToHandleMap.Remove(value.Path);
			ClearEffect(value);
		}
	}

	public int? ChangeScreenEffectState(string path, int state, bool playIfAbsent = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!PathToHandleMap.TryGetValue(path, out ScreenEffectHandle value) || value.EffectData == null)
		{
			if (playIfAbsent)
			{
				CustomPromise playedPromise = new CustomPromise();
				int num = PlayScreenEffect(path, null, playedPromise);
				UniTaskExtensions.Forget(ChangeScreenEffectStateAfterPlayed(playedPromise, num, path, state));
				return num;
			}
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)75, "ChangeScreenEffectState: 找不到目标特效", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return null;
		}
		ScreenEffectSystem.GetInstance()?.SetEffectExtraState(value.EffectData, state);
		return null;
	}

	[AsyncStateMachine(typeof(_003CChangeScreenEffectStateAfterPlayed_003Ed__15))]
	private UniTask ChangeScreenEffectStateAfterPlayed(CustomPromise playedPromise, int handleId, string path, int state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeScreenEffectStateAfterPlayed_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playedPromise = playedPromise;
		obj.handleId = handleId;
		obj.path = path;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeScreenEffectStateAfterPlayed_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EndScreenEffect(int handleId)
	{
		if (HandleMap.TryGetValue(handleId, out ScreenEffectHandle value) && value.HandleIds.Contains(handleId))
		{
			value.HandleIds.Remove(handleId);
			HandleMap.Remove(handleId);
			if (value.HandleIds.Count == 0)
			{
				PathToHandleMap.Remove(value.Path);
				ClearEffect(value);
			}
		}
	}

	public bool TrySetScreenEffectPosition(int handleId, float position)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!HandleMap.TryGetValue(handleId, out ScreenEffectHandle value))
		{
			return false;
		}
		if (!value.HandleIds.Contains(handleId))
		{
			return false;
		}
		if (value.EffectData == null)
		{
			return true;
		}
		BP_ScreenEffectPlayer_C bP_ScreenEffectPlayer_C = ScreenEffectSystem.GetInstance()?.Effects.Get(value.EffectData);
		if (bP_ScreenEffectPlayer_C == null || !((UnrealObject)bP_ScreenEffectPlayer_C).IsValid())
		{
			return true;
		}
		Enumerator<AActor> enumerator = bP_ScreenEffectPlayer_C.CachedUIActors.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				if (current != null && ((UnrealObject)current).IsValid())
				{
					USceneComponent rootComponent = current.RootComponent;
					UUINiagara val = (UUINiagara)(object)((rootComponent is UUINiagara) ? rootComponent : null);
					if (val != null && ((UnrealObject)val).IsValid())
					{
						val.SetNiagaraVarFloat("User.Position", position);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	public bool TrySetScreenEffectAlpha(int handleId, float alpha)
	{
		if (!HandleMap.TryGetValue(handleId, out ScreenEffectHandle value))
		{
			return false;
		}
		if (!value.HandleIds.Contains(handleId))
		{
			return false;
		}
		if (value.EffectData == null)
		{
			return true;
		}
		BP_ScreenEffectPlayer_C bP_ScreenEffectPlayer_C = ScreenEffectSystem.GetInstance()?.Effects.Get(value.EffectData);
		if (bP_ScreenEffectPlayer_C == null || !((UnrealObject)bP_ScreenEffectPlayer_C).IsValid())
		{
			return true;
		}
		bP_ScreenEffectPlayer_C.Alpha = alpha;
		bP_ScreenEffectPlayer_C.UpdateComponentsAlpha();
		bP_ScreenEffectPlayer_C.BeforeStart();
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		HandleIdGenerator = 0;
		ClearAllEffect();
		return true;
	}

	private void ClearAllEffect()
	{
		foreach (ScreenEffectHandle value in PathToHandleMap.Values)
		{
			ClearEffect(value);
		}
		PathToHandleMap.Clear();
		HandleMap.Clear();
	}

	private void ClearEffect(ScreenEffectHandle handle)
	{
		foreach (int handleId in handle.HandleIds)
		{
			HandleMap.Remove(handleId);
		}
		handle.HandleIds.Clear();
		FlushPlayedPromises(handle);
		if (handle.EffectData != null)
		{
			ScreenEffectSystem.GetInstance().EndScreenEffect(handle.EffectData);
			handle.EffectData = null;
		}
		if (handle.LoadResId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(handle.LoadResId);
			handle.LoadResId = -1;
		}
		handle.Path = null;
		handle.RootType = E_SE_RootType.Fight;
		handle.WaitingRootInit = false;
		ReleaseHandle(handle);
	}

	public void SetFightRootInited(bool isInit)
	{
		if (FightRootInited == isInit)
		{
			return;
		}
		FightRootInited = isInit;
		if (!isInit)
		{
			return;
		}
		foreach (ScreenEffectHandle value in PathToHandleMap.Values)
		{
			if (value.WaitingRootInit && value.RootType == E_SE_RootType.Fight)
			{
				value.WaitingRootInit = false;
				if (value.EffectData != null)
				{
					ScreenEffectSystem.GetInstance().PlayScreenEffect(value.EffectData);
					FlushPlayedPromises(value);
				}
			}
		}
	}

	public void SetGeneralRootInited(bool isInit)
	{
		if (GeneralRootInited == isInit)
		{
			return;
		}
		GeneralRootInited = isInit;
		if (!isInit)
		{
			return;
		}
		foreach (ScreenEffectHandle value in PathToHandleMap.Values)
		{
			if (value.WaitingRootInit && value.RootType == E_SE_RootType.General)
			{
				value.WaitingRootInit = false;
				if (value.EffectData != null)
				{
					ScreenEffectSystem.GetInstance().PlayScreenEffect(value.EffectData);
					FlushPlayedPromises(value);
				}
			}
		}
	}

	public void SetCoverLoadingRootInited(bool isInit)
	{
		if (CoverLoadingRootInited == isInit)
		{
			return;
		}
		CoverLoadingRootInited = isInit;
		if (!isInit)
		{
			return;
		}
		foreach (ScreenEffectHandle value in PathToHandleMap.Values)
		{
			if (value.WaitingRootInit && value.RootType == E_SE_RootType.CoverLoading)
			{
				value.WaitingRootInit = false;
				if (value.EffectData != null)
				{
					ScreenEffectSystem.GetInstance().PlayScreenEffect(value.EffectData);
					FlushPlayedPromises(value);
				}
			}
		}
	}

	public ScreenEffectHandle GetHandle()
	{
		ScreenEffectHandle result = default;
		if (ListExtensions.TryPop<ScreenEffectHandle>((IList<ScreenEffectHandle>)HandlePool, ref result))
		{
			return result;
		}
		return new ScreenEffectHandle();
	}

	public void ReleaseHandle(ScreenEffectHandle target)
	{
		if (HandlePool.Contains(target))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)17, "镜头特效Handel重复入池", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			HandlePool.Add(target);
		}
	}

	private void OnWorldDone()
	{
		LoadScreenEffectRoot();
		LoadCoverLoadingRoot();
	}

	private void LoadScreenEffectRoot()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		AUIContainerActor ScreenEffectGeneralRoot = null;
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.ScreenEffect);
		if (instance == null || !((UnrealObject)instance).IsValid() || layerRootUiItem == null)
		{
			return;
		}
		instance.GetScreenEffectGeneralRoot(ref ScreenEffectGeneralRoot);
		if (ScreenEffectGeneralRoot == null)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)40, "ScreenEffectUiRoot获取失败", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (ScreenEffectGeneralRoot == this.ScreenEffectGeneralRoot)
			{
				return;
			}
			AUIContainerActor? screenEffectGeneralRoot = this.ScreenEffectGeneralRoot;
			if (screenEffectGeneralRoot != null && ((UnrealObject)screenEffectGeneralRoot).IsValid())
			{
				Log.Instance.Info((ELogModule)17, (ELogAuthor)40, "ScreenEffectUiRoot被替换", default(ReadOnlySpan<(string, object)>));
				((AUIBaseActor)this.ScreenEffectGeneralRoot).OnPreDestroyed.Remove((Action<AActor>)OnScreenEffectGeneralRootDestroyed);
				AUIContainerActor? screenEffectGeneralRoot2 = this.ScreenEffectGeneralRoot;
				if (screenEffectGeneralRoot2 != null)
				{
					((AActor)screenEffectGeneralRoot2).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
				}
				SetGeneralRootInited(isInit: false);
			}
			this.ScreenEffectGeneralRoot = ScreenEffectGeneralRoot;
			((AUIBaseActor)this.ScreenEffectGeneralRoot).OnPreDestroyed.Add((Action<AActor>)OnScreenEffectGeneralRootDestroyed);
			((AActor)this.ScreenEffectGeneralRoot).K2_AttachRootComponentTo((USceneComponent)(object)layerRootUiItem, default(FName), (EAttachLocation)0, true);
			UKuroStaticLibrary.SetActorPermanent((AActor)(object)instance, true, false);
			UKuroStaticLibrary.SetActorPermanent((AActor)(object)ScreenEffectGeneralRoot, true, false);
			SetGeneralRootInited(isInit: true);
		}
	}

	private void OnScreenEffectGeneralRootDestroyed(AActor? _)
	{
		Log.Instance.Info((ELogModule)17, (ELogAuthor)40, "ScreenEffectUiRoot被销毁", default(ReadOnlySpan<(string, object)>));
		AUIContainerActor? screenEffectGeneralRoot = ScreenEffectGeneralRoot;
		if (screenEffectGeneralRoot != null)
		{
			((AActor)screenEffectGeneralRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		SetGeneralRootInited(isInit: false);
	}

	public bool GetIsGeneralScreenEffectActive()
	{
		foreach (ScreenEffectHandle value in PathToHandleMap.Values)
		{
			if (value.RootType == E_SE_RootType.General)
			{
				return true;
			}
		}
		return false;
	}

	private void LoadCoverLoadingRoot()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		AUIContainerActor ScreenEffectCoverLoadingRoot = null;
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		UUIItem floatUnit = UiLayer.Instance.GetFloatUnit(ELayerType.Loading, 1);
		if (instance == null || !((UnrealObject)instance).IsValid() || floatUnit == null)
		{
			return;
		}
		instance.GetScreenEffectCoverLoadingRoot(ref ScreenEffectCoverLoadingRoot);
		if (ScreenEffectCoverLoadingRoot == null)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)40, "CoverLoadingUiRoot获取失败", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (ScreenEffectCoverLoadingRoot == this.ScreenEffectCoverLoadingRoot)
			{
				return;
			}
			AUIContainerActor? screenEffectCoverLoadingRoot = this.ScreenEffectCoverLoadingRoot;
			if (screenEffectCoverLoadingRoot != null && ((UnrealObject)screenEffectCoverLoadingRoot).IsValid())
			{
				Log.Instance.Info((ELogModule)17, (ELogAuthor)40, "ScreenEffectUiRoot被替换", default(ReadOnlySpan<(string, object)>));
				((AActor)this.ScreenEffectCoverLoadingRoot).OnDestroyed.Remove((Action<AActor>)OnScreenEffectCoverLoadingRootDestroyed);
				AUIContainerActor? screenEffectCoverLoadingRoot2 = this.ScreenEffectCoverLoadingRoot;
				if (screenEffectCoverLoadingRoot2 != null)
				{
					((AActor)screenEffectCoverLoadingRoot2).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
				}
				SetCoverLoadingRootInited(isInit: false);
			}
			this.ScreenEffectCoverLoadingRoot = ScreenEffectCoverLoadingRoot;
			((AActor)this.ScreenEffectCoverLoadingRoot).OnDestroyed.Add((Action<AActor>)OnScreenEffectCoverLoadingRootDestroyed);
			((AActor)this.ScreenEffectCoverLoadingRoot).K2_AttachRootComponentTo((USceneComponent)(object)floatUnit, default(FName), (EAttachLocation)0, true);
			UKuroStaticLibrary.SetActorPermanent((AActor)(object)instance, true, false);
			UKuroStaticLibrary.SetActorPermanent((AActor)(object)ScreenEffectCoverLoadingRoot, true, false);
			SetCoverLoadingRootInited(isInit: true);
		}
	}

	private void OnScreenEffectCoverLoadingRootDestroyed(AActor? _)
	{
		Log.Instance.Info((ELogModule)17, (ELogAuthor)40, "CoverLoadingUiRoot被销毁", default(ReadOnlySpan<(string, object)>));
		AUIContainerActor? screenEffectCoverLoadingRoot = ScreenEffectCoverLoadingRoot;
		if (screenEffectCoverLoadingRoot != null)
		{
			((AActor)screenEffectCoverLoadingRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		SetCoverLoadingRootInited(isInit: false);
	}

	public static ScreenEffectModel GetOrCreateInstance()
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
		_Instance = new ScreenEffectModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ScreenEffectModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
