using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class FurnitureSceneItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndShowAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureSceneItemBase _003C_003E4__this;

		public Transform rootTransform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSceneItemBase furnitureSceneItemBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = furnitureSceneItemBase.LoadAsync(rootTransform).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAndShowAsync_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult() && furnitureSceneItemBase.Show();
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
	private struct _003CLoadAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureSceneItemBase _003C_003E4__this;

		public Transform rootTransform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSceneItemBase CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (CS_0024_003C_003E8__locals8.State == EFurnitureSceneItemState.None)
				{
					CS_0024_003C_003E8__locals8.RootTransform = rootTransform;
					CS_0024_003C_003E8__locals8.State = EFurnitureSceneItemState.Loading;
					CS_0024_003C_003E8__locals8.LoadingPromise = new CustomPromise<bool>();
					UniTaskExtensions.ContinueWith<bool>(CS_0024_003C_003E8__locals8.LoadAsyncImplement(rootTransform), (Action<bool>)((bool result2) =>
					{
						CS_0024_003C_003E8__locals8.LoadingPromise?.SetResult(result2);
						CS_0024_003C_003E8__locals8.State = EFurnitureSceneItemState.Loaded;
					}));
					val = CS_0024_003C_003E8__locals8.LoadingPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00b9;
				}
				result = false;
				goto end_IL_000e;
				IL_00b9:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLevelInstanceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureLevelContext context;

		public FurnitureSceneItemBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Expected Obj, but got Unknown
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSceneItemBase furnitureSceneItemBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a6;
				}
				Transform transform = context.Transform;
				string prefabPath = context.PrefabPath;
				if (StringUtils.IsBlank(prefabPath))
				{
					result = false;
				}
				else
				{
					bool flag = false;
					MathUtils.Instance.CommonTempVector.Reset();
					MathUtils.Instance.CommonTempRotator.Reset();
					ULevelStreamingDynamic levelStreamingDynamic = ULevelStreamingDynamic.LoadLevelInstance((UObject)(object)GlobalData.World, prefabPath, transform.GetLocation().ToUeVectorOld(), transform.GetRotation().Rotator((Rotator)null).ToUeRotator(), ref flag, "", default(TSubclassOf<ULevelStreamingDynamic>));
					context.LevelStreamingDynamic = levelStreamingDynamic;
					if (levelStreamingDynamic == null)
					{
						furnitureSceneItemBase.State = EFurnitureSceneItemState.None;
						result = false;
					}
					else
					{
						levelStreamingDynamic.bInitiallyLoaded = true;
						levelStreamingDynamic.bInitiallyVisible = false;
						((ULevelStreaming)levelStreamingDynamic).SetShouldBeLoaded(true);
						((ULevelStreaming)levelStreamingDynamic).SetShouldBeVisible(false);
						if (flag)
						{
							CustomPromise levelLoadingPromise = new CustomPromise();
							Action levelLoadedCallback = null;
							levelLoadedCallback = () =>
							{
								if (levelStreamingDynamic != null)
								{
									((ULevelStreaming)levelStreamingDynamic).OnLevelLoaded.Remove(levelLoadedCallback);
								}
								levelLoadingPromise.SetResult();
							};
							((ULevelStreaming)levelStreamingDynamic).OnLevelLoaded.Add(levelLoadedCallback);
							UniTask promise = levelLoadingPromise.Promise;
							val = promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLevelInstanceAsync_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_01a6;
						}
						furnitureSceneItemBase.State = EFurnitureSceneItemState.None;
						result = false;
					}
				}
				goto end_IL_000e;
				IL_01a6:
				val.GetResult();
				result = true;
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

	public readonly int FurnitureConfigId;

	protected EFurnitureSceneItemType SceneItemType;

	private CustomPromise<bool>? LoadingPromise;

	private EFurnitureSceneItemState State;

	protected Transform? RootTransform;

	private bool NeedUnload;

	public FurnitureSceneItemBase(int furnitureConfigId)
	{
		FurnitureConfigId = furnitureConfigId;
	}

	[AsyncStateMachine(typeof(_003CLoadAndShowAsync_003Ed__7))]
	public UniTask<bool> LoadAndShowAsync(Transform rootTransform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAndShowAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.rootTransform = rootTransform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAndShowAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__8))]
	public UniTask<bool> LoadAsync(Transform rootTransform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.rootTransform = rootTransform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UniTask<bool> LoadAsyncImplement(Transform transform);

	public bool Show()
	{
		if (State != EFurnitureSceneItemState.Loaded && State != EFurnitureSceneItemState.Hide)
		{
			return false;
		}
		ShowImplement();
		State = EFurnitureSceneItemState.Show;
		return true;
	}

	protected abstract void ShowImplement();

	public bool Hide()
	{
		if (State != EFurnitureSceneItemState.Show)
		{
			return false;
		}
		HideImplement();
		State = EFurnitureSceneItemState.Hide;
		return true;
	}

	protected abstract void HideImplement();

	[AsyncStateMachine(typeof(_003CLoadLevelInstanceAsync_003Ed__14))]
	protected UniTask<bool> LoadLevelInstanceAsync(FurnitureLevelContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelInstanceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelInstanceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void UnloadLevelInstance(FurnitureLevelContext context)
	{
		ULevelStreamingDynamic levelStreamingDynamic = context.LevelStreamingDynamic;
		if (levelStreamingDynamic != null && ((UnrealObject)levelStreamingDynamic).IsValid())
		{
			((FMulticastScriptDelegate)((ULevelStreaming)levelStreamingDynamic).OnLevelLoaded).Clear();
			((ULevelStreaming)levelStreamingDynamic).SetShouldBeLoaded(false);
			((ULevelStreaming)levelStreamingDynamic).SetShouldBeVisible(false);
			((ULevelStreaming)levelStreamingDynamic).SetIsRequestingUnloadAndRemoval(true);
			context.LevelStreamingDynamic = null;
		}
	}

	protected void ShowLevelInstance(FurnitureLevelContext context)
	{
		if (context.LevelStreamingDynamic != null)
		{
			((ULevelStreaming)context.LevelStreamingDynamic).SetShouldBeVisible(true);
		}
	}

	protected void HideLevelInstance(FurnitureLevelContext context)
	{
		if (context.LevelStreamingDynamic != null)
		{
			((ULevelStreaming)context.LevelStreamingDynamic).SetShouldBeVisible(false);
		}
	}

	public void Unload()
	{
		if (State != EFurnitureSceneItemState.None && State != EFurnitureSceneItemState.Unloaded)
		{
			UnloadImplement();
			if (State == EFurnitureSceneItemState.Loading)
			{
				LoadingPromise?.SetResult(false);
			}
			State = EFurnitureSceneItemState.Unloaded;
		}
	}

	protected abstract void UnloadImplement();

	public void MarkAsNeedUnload()
	{
		NeedUnload = true;
	}

	public bool IsNeedUnload()
	{
		return NeedUnload;
	}

	public bool IsLoaded()
	{
		return State == EFurnitureSceneItemState.Loaded;
	}

	public bool IsUnloaded()
	{
		return State == EFurnitureSceneItemState.Unloaded;
	}

	public bool IsLoading()
	{
		return State == EFurnitureSceneItemState.Loading;
	}

	public EFurnitureSceneItemType GetSceneItemType()
	{
		return SceneItemType;
	}

	public bool IsEntityType()
	{
		if (SceneItemType != EFurnitureSceneItemType.SingleEntity)
		{
			return SceneItemType == EFurnitureSceneItemType.GroupEntity;
		}
		return true;
	}
}
