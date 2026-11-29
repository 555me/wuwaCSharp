using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleBattleBuff : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Self = 0;

		public const int ButtItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleBattleBuff _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleBattleBuff motorcycleBattleBuff = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string sequenceName = (motorcycleBattleBuff.IsUp ? "UpClose" : "Close");
					UniTask val = motorcycleBattleBuff.SequencePlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__17>(ref val2, ref this);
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
				motorcycleBattleBuff.IsFree = true;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleBattleBuff _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleBattleBuff motorcycleBattleBuff = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e8;
					}
					val2 = ((UiPanelBase)motorcycleBattleBuff).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				motorcycleBattleBuff.ButtItem = new MotorcycleBuffItem();
				val2 = motorcycleBattleBuff.ButtItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleBattleBuff.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_00e8;
				IL_00e8:
				val.GetResult();
				if (motorcycleBattleBuff.BuffInfo != null)
				{
					motorcycleBattleBuff.ButtItem.SetDesc(motorcycleBattleBuff.BuffInfo);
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

	private const int SHOW_DURATION = 2000;

	private IBuffGateDesc? BuffInfo;

	private MotorcycleBuffItem? ButtItem;

	private LevelSequencePlayer? SequencePlayer;

	public bool IsFree = true;

	public bool IsUp;

	public float CloseTime;

	private readonly Vector Offset = Vector.Create(0.0, 0.0, 0.0);

	protected virtual string GetResourceId()
	{
		return "MotorcycleBattleBuff";
	}

	public void CreateHeadStateView(USceneComponent parentComponent, IBuffGateDesc buffInfo)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = GetResourceId();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		UniTaskExtensions.Forget(CreateByPathAsync(resourcePath, (UUIItem)parentComponent, usePool: true));
		BuffInfo = buffInfo;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("MotorBuffItemOffset");
		if (intArrayConfig != null && intArrayConfig.Count >= 3)
		{
			Offset.Set((double)intArrayConfig[0], (double)intArrayConfig[1], (double)intArrayConfig[2]);
		}
	}

	public void UpdateBuffInfo(IBuffGateDesc buffInfo)
	{
		BuffInfo = buffInfo;
		if (ButtItem != null)
		{
			ButtItem.SetDesc(BuffInfo);
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlaySequencePurely("Start");
		IsFree = false;
		IsUp = false;
		CloseTime = (float)Time.Instance.WorldTimeSeconds + 2000f;
		RefreshHeadStateRotation();
	}

	public void SetUp()
	{
		IsUp = true;
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlaySequencePurely("Up");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__17))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (IsFree)
		{
			return;
		}
		if ((float)Time.Instance.WorldTimeSeconds > CloseTime)
		{
			SetActive(visibility: false);
		}
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null && entityHandle.Valid)
		{
			Vector actorLocationProxy = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			actorLocationProxy.Addition(Offset, commonTempVector);
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIRelativeLocation(commonTempVector.ToUeVectorOld());
			}
		}
	}

	protected void RefreshHeadStateRotation()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
		commonTempRotator.Yaw = cameraRotator.Yaw + 90f;
		commonTempRotator.Roll = cameraRotator.Pitch - 90f;
		commonTempRotator.Pitch = 0f;
		UUIItem? rootItem = RootItem;
		FRotator val = commonTempRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}
}
