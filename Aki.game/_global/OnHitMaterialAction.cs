using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class OnHitMaterialAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDpAsset_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PD_CharacterControllerData_C?[] materialCtrl;

		public int index;

		public string pathDp;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PD_CharacterControllerData_C?[] materialCtrl = this.materialCtrl;
					int index = this.index;
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(pathDp, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? asset, string path) =>
					{
						materialCtrl[index] = asset;
						promise.TrySetResult();
					}), 100, "js_undefined");
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDpAsset_003Ed__31>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnHitMaterialAction _003C_003E4__this;

		public string pathDp;

		public string pathPartDp;

		public int id;

		private PD_CharacterControllerData_C?[] _003CloadedDpAsset_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnHitMaterialAction onHitMaterialAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CloadedDpAsset_003E5__2 = new PD_CharacterControllerData_C[2];
					List<UniTask> list = new List<UniTask> { onHitMaterialAction.LoadDpAsset(pathDp, _003CloadedDpAsset_003E5__2, 0) };
					if (pathPartDp != null)
					{
						list.Add(onHitMaterialAction.LoadDpAsset(pathPartDp, _003CloadedDpAsset_003E5__2, 1));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsync_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (_003CloadedDpAsset_003E5__2[0] == null)
				{
					onHitMaterialAction.IsPlayingInternal = false;
					Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "无法找到材质效果", new ReadOnlySpan<(string, object)>(("materialDataPath", (object)onHitMaterialAction.PathDpInternal)));
				}
				else if (id == onHitMaterialAction.IdInternal)
				{
					PD_CharacterControllerData_C pD_CharacterControllerData_C = _003CloadedDpAsset_003E5__2[0];
					SMaterialControllerLoopTime loopTime = pD_CharacterControllerData_C.LoopTime;
					onHitMaterialAction.DurationMsInternal = 1000f * (loopTime.Start + loopTime.Loop + loopTime.End) + (float)onHitMaterialAction.ElapsedMs - (float)onHitMaterialAction.DelayMsInternal;
					PD_CharacterControllerData_C pD_CharacterControllerData_C2 = _003CloadedDpAsset_003E5__2[1];
					if (onHitMaterialAction.IsDelayFinish())
					{
						onHitMaterialAction.Play((UObject?)(object)pD_CharacterControllerData_C, (UObject?)(object)pD_CharacterControllerData_C2, "OnHitMaterialAction 加载完已经Delay完成, 直接播放");
					}
					else
					{
						onHitMaterialAction.AssetDpPreload = (UObject?)(object)pD_CharacterControllerData_C;
						onHitMaterialAction.AssetPartDpPreload = (UObject?)(object)pD_CharacterControllerData_C2;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CloadedDpAsset_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CloadedDpAsset_003E5__2 = null;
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

	private const int MILLIONSECOND_PER_SECOND = 1000;

	private const int SECOND_TO_MILLISECOND = 1000;

	private TimerHandle? TimerHandle;

	private readonly CharRenderingComponent RenderingCompInternal;

	private readonly PawnTimeScaleComponent? TimeScaleComp;

	private const int INVALID_HANDLE = -1;

	private int Handle = -1;

	private int PartHandle = -1;

	private string? PathDpInternal;

	private int ElapsedMs;

	private float DurationMsInternal;

	private int DelayMsInternal;

	private bool IsPlayingInternal;

	private long BulletIdInternal;

	private int AttackerIdInternal;

	private UObject? AssetDpPreload;

	private UObject? AssetPartDpPreload;

	private bool IsBeginInternal;

	private int IdInternal;

	public bool IsPlaying => IsPlayingInternal;

	public long BulletId => BulletIdInternal;

	public int AttackerId => AttackerIdInternal;

	public OnHitMaterialAction(CharRenderingComponent RenderingCompInternal, PawnTimeScaleComponent? TimeScaleComp = null)
	{
		this.RenderingCompInternal = RenderingCompInternal;
		this.TimeScaleComp = TimeScaleComp;
	}

	public bool IsDelayFinish()
	{
		return ElapsedMs >= DelayMsInternal;
	}

	private bool IsFinish()
	{
		return (float)ElapsedMs > DurationMsInternal + (float)DelayMsInternal;
	}

	public bool ComparePriority(long bulletId, int attackerId)
	{
		if (!IsBeginInternal)
		{
			return true;
		}
		if (AttackerIdInternal == attackerId)
		{
			return true;
		}
		if (SceneTeamModel.Instance.GetCurrentEntity.Id == AttackerIdInternal)
		{
			return false;
		}
		return true;
	}

	public void Start(string pathDp, int delay, long bulletId, int attackerId, string? pathPartDp = null)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		IsBeginInternal = true;
		PathDpInternal = pathDp;
		DurationMsInternal = 1000f;
		DelayMsInternal = delay;
		BulletIdInternal = bulletId;
		AttackerIdInternal = attackerId;
		IsPlayingInternal = false;
		AssetDpPreload = null;
		AssetPartDpPreload = null;
		ElapsedMs = 0;
		IdInternal++;
		StartAsync(IdInternal, pathDp, pathPartDp);
		if (!TimerSystem.Instance.Has(TimerHandle))
		{
			TimerHandle = TimerSystem.Instance.Forever((TTimerAction)Loop, 20f, 1f, (Stat)null, "[OnHitMaterial.Loop]", true);
		}
	}

	[AsyncStateMachine(typeof(_003CStartAsync_003Ed__30))]
	private UniTask StartAsync(int id, string pathDp, string? pathPartDp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.pathDp = pathDp;
		obj.pathPartDp = pathPartDp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDpAsset_003Ed__31))]
	private UniTask LoadDpAsset(string pathDp, PD_CharacterControllerData_C?[] materialCtrl, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDpAsset_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.pathDp = pathDp;
		obj.materialCtrl = materialCtrl;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDpAsset_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Loop(float deltaMs)
	{
		if (!((UnrealObject)RenderingCompInternal).IsValid())
		{
			End();
			Clear();
			return;
		}
		ElapsedMs += (int)(deltaMs * (TimeScaleComp?.CurrentTimeScale ?? 1f));
		if (!IsPlayingInternal && IsDelayFinish())
		{
			Play(AssetDpPreload, AssetPartDpPreload);
		}
		else if (IsPlayingInternal && IsFinish())
		{
			Stop();
			End();
			RemoveTimer();
		}
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
		}
		TimerHandle = null;
	}

	private void Play(UObject? assetDp, UObject? assetPartDp, string reason = "OnHitMaterialAction 开始播放")
	{
		IsPlayingInternal = true;
		if (((UnrealObject)RenderingCompInternal).IsValid())
		{
			if (assetDp != null)
			{
				Handle = RenderingCompInternal.AddMaterialControllerData(assetDp);
			}
			if (assetPartDp != null)
			{
				PartHandle = RenderingCompInternal.AddMaterialControllerData(assetPartDp);
			}
		}
	}

	public void Stop(bool force = false)
	{
		if (!((UnrealObject)RenderingCompInternal).IsValid())
		{
			Clear();
			return;
		}
		if (Handle != -1)
		{
			RenderingCompInternal.RemoveMaterialControllerData(Handle);
		}
		if (PartHandle != -1)
		{
			RenderingCompInternal.RemoveMaterialControllerData(PartHandle);
		}
		Handle = -1;
		PartHandle = -1;
		AssetDpPreload = null;
		AssetPartDpPreload = null;
		IsPlayingInternal = false;
	}

	private void Clear()
	{
		Handle = -1;
		PartHandle = -1;
		AssetDpPreload = null;
		AssetPartDpPreload = null;
		IsPlayingInternal = false;
		RemoveTimer();
	}

	public void Dispose()
	{
		Stop(force: true);
		End();
		RemoveTimer();
	}

	public void End()
	{
		IsBeginInternal = false;
	}
}
