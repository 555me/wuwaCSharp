using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerScoreItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadScoreItemAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EScoreLevel scoreLevel;

		public WheelTowerScoreItem _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerScoreItem wheelTowerScoreItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string scoreResourceIdByLevel = WheelTowerModel.Instance.GetScoreResourceIdByLevel(scoreLevel);
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(scoreResourceIdByLevel);
					val = wheelTowerScoreItem.ContextObject.LoadPrefabAsync(resourcePath, wheelTowerScoreItem.ParentItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadScoreItemAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UActorComponent componentByClass = val.GetResult().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem val2 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
				LevelSequencePlayer levelSequencePlayer = new LevelSequencePlayer(val2);
				levelSequencePlayer.PlayOrReplaySequenceByName("Start");
				wheelTowerScoreItem.CachedScoreItemMap[scoreLevel] = val2;
				wheelTowerScoreItem.SeqPlayerMap[scoreLevel] = levelSequencePlayer;
				wheelTowerScoreItem.Unlock();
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

	private readonly Dictionary<EScoreLevel, UUIItem> CachedScoreItemMap = new Dictionary<EScoreLevel, UUIItem>();

	private readonly Dictionary<EScoreLevel, LevelSequencePlayer> SeqPlayerMap = new Dictionary<EScoreLevel, LevelSequencePlayer>();

	private readonly Queue<EScoreLevel> RefreshQueue = new Queue<EScoreLevel>(4);

	private readonly UiPanelBase ContextObject;

	private readonly UUIItem ParentItem;

	private EScoreLevel? CurrentShowLevel;

	private bool IsLock;

	public WheelTowerScoreItem(UiPanelBase contextObject, UUIItem parentItem)
	{
		ContextObject = contextObject;
		ParentItem = parentItem;
		AActor? rootActor = ContextObject.GetRootActor();
		AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
		if (obj != null)
		{
			((AUIBaseActor)obj).OnPreDestroyed.Add((Action<AActor>)OnDestroy);
		}
	}

	public void Refresh(EScoreLevel scoreLevel)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			RefreshQueue.Push(scoreLevel);
			return;
		}
		IsLock = true;
		if (CurrentShowLevel == scoreLevel)
		{
			Unlock();
			return;
		}
		if (CurrentShowLevel.HasValue && CachedScoreItemMap.TryGetValue(CurrentShowLevel.Value, out UUIItem value))
		{
			value.SetUIActive(false);
		}
		CurrentShowLevel = scoreLevel;
		UUIItem value2;
		if (scoreLevel == EScoreLevel.None)
		{
			Unlock();
		}
		else if (CachedScoreItemMap.TryGetValue(scoreLevel, out value2))
		{
			value2.SetUIActive(true);
			if (SeqPlayerMap.TryGetValue(scoreLevel, out LevelSequencePlayer value3))
			{
				value3.PlayOrReplaySequenceByName("Start");
			}
			Unlock();
		}
		else
		{
			UniTaskExtensions.Forget(LoadScoreItemAsync(scoreLevel));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadScoreItemAsync_003Ed__9))]
	private UniTask LoadScoreItemAsync(EScoreLevel scoreLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadScoreItemAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.scoreLevel = scoreLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadScoreItemAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Unlock()
	{
		IsLock = false;
		if (RefreshQueue.Size > 0)
		{
			Refresh(RefreshQueue.Pop());
		}
	}

	private void OnDestroy(AActor? _)
	{
		foreach (LevelSequencePlayer value in SeqPlayerMap.Values)
		{
			value.Clear();
		}
		SeqPlayerMap.Clear();
	}
}
