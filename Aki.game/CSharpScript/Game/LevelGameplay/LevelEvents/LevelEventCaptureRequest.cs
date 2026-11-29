using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCaptureRequest(int id) : LevelEventBase(id)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQuickCollect_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<int> entityIds;

		private Awaiter<List<int>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<List<int>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				if (entityIds.Count != 0)
				{
					val = BattleNetController.RequestBatchCaptureEntity(entityIds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<int>>, _003CQuickCollect_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				result = false;
				goto end_IL_0007;
				IL_007b:
				List<int> result2 = val.GetResult();
				if (result2.Count > 0 && result2.Count > 0)
				{
					List<int>.Enumerator enumerator = result2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							Entity val2 = EntitySystem.Instance.Get(current);
							if (val2 != null && ((ObjectBase)val2).Valid)
							{
								val2.GetComponent<SceneItemCaptureComponent>()?.AfterCapture(removeImmediately: true);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				result = true;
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

	private string? SuccessEventGroup = "";

	private int EntityId;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		List<Vector> tmpPositions;
		List<Vector> visionPositions;
		List<int> visionEntityIds;
		int huluDistanceMax;
		Vector playerLocation;
		if (context.Type == EGeneralContextType.Entity && context is EntityContext entityContext)
		{
			ActionCaptureRequest actionCaptureRequest = inParams as ActionCaptureRequest;
			if (actionCaptureRequest != null)
			{
				Entity val = EntitySystem.Instance.Get(entityContext.EntityId.GetValueOrDefault());
				if (val == null || !((ObjectBase)val).Valid)
				{
					FinishExecute(value: false);
					return;
				}
				EntityId = entityContext.EntityId.Value;
				tmpPositions = new List<Vector>();
				visionPositions = new List<Vector>();
				visionEntityIds = new List<int>();
				int huluDistanceMin = SceneItemCaptureComponent.SceneItemCaptureUtility.Instance.HuluDistanceMin;
				huluDistanceMax = SceneItemCaptureComponent.SceneItemCaptureUtility.Instance.HuluDistanceMax;
				int huluAltitude = SceneItemCaptureComponent.SceneItemCaptureUtility.Instance.HuluAltitude;
				int absorbRadius = SceneItemCaptureComponent.SceneItemCaptureUtility.Instance.GetAbsorbRadius();
				playerLocation = Vector.Create(0.0, 0.0, 0.0);
				WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
				if (entity == null || !((ObjectBase)entity).Valid)
				{
					FinishExecute(value: false);
					return;
				}
				CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
				playerLocation.DeepCopy(component.ActorLocationProxy);
				Vector val2 = Vector.Create((IVector)(object)playerLocation);
				val2.Z -= (double)component.ScaledHalfHeight;
				UpdateVisionInfo(EntityId);
				Dictionary<int, bool> dictionary = VisionCaptureModel.Instance?.AllVisionEntityIds;
				if (dictionary != null)
				{
					foreach (int key in dictionary.Keys)
					{
						UpdateVisionInfo(key);
					}
				}
				Vector actorLocationProxy = EntitySystem.Instance.Get(EntityId).GetComponent<SceneItemActorComponent>().ActorLocationProxy;
				double num = Vector.Distance(actorLocationProxy, val2);
				double num2 = MathUtils.Instance.Clamp(num, (double)huluDistanceMin, (double)huluDistanceMax);
				Vector huluLocation = MathUtils.Instance.GetNextPointWithDistance(val2, actorLocationProxy, num2);
				Vector val3 = huluLocation;
				val3.Z += (double)huluAltitude;
				UTraceLineElement lineTrace = TraceElementModel.Instance.GetLineTrace();
				((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
				((UTraceBaseElement)lineTrace).ActorsToIgnore.Empty(true);
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)playerLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)huluLocation);
				if (TraceElementCommon.Instance.LineTrace(lineTrace, "VisionCaptureTest"))
				{
					TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)lineTrace).HitResult, 0, (IVector)(object)huluLocation);
					double num3 = Vector.Distance(playerLocation, huluLocation) - (double)SceneItemCaptureComponent.SceneItemCaptureUtility.Instance.HuluOffsetOnHit;
					huluLocation = MathUtils.Instance.GetNextPointWithDistance(playerLocation, huluLocation, num3);
				}
				else
				{
					((UTraceBaseElement)lineTrace).ClearCacheData(false);
				}
				List<int> list = new List<int>();
				for (int i = 0; i < visionEntityIds.Count; i++)
				{
					int item = visionEntityIds[i];
					if (Vector.Distance(visionPositions[i], huluLocation) <= (double)absorbRadius)
					{
						list.Add(item);
					}
				}
				UniTaskExtensions.ContinueWith<List<int>>(BattleNetController.RequestBatchCaptureEntity(list), (Action<List<int>>)((List<int> succeedEntityIds) =>
				{
					if (succeedEntityIds.Count > 0)
					{
						bool flag = true;
						foreach (int succeedEntityId in succeedEntityIds)
						{
							Entity val4 = EntitySystem.Instance.Get(succeedEntityId);
							if (val4 != null && ((ObjectBase)val4).Valid)
							{
								SendGameplayEvent(actionCaptureRequest, succeedEntityId);
								SceneItemCaptureComponent component2 = val4.GetComponent<SceneItemCaptureComponent>();
								if (component2 != null)
								{
									if (flag)
									{
										flag = false;
										component2.ExecuteCapture(SuccessEventGroup, huluLocation);
									}
									else
									{
										component2.AfterCapture();
									}
								}
							}
						}
						FinishExecute(value: true);
					}
					else
					{
						FinishExecute(value: false);
					}
				}));
				return;
			}
		}
		FinishExecute(value: false);
		void UpdateVisionInfo(int entityId)
		{
			Entity val4 = EntitySystem.Instance.Get(entityId);
			if (!visionEntityIds.Contains(entityId) && val4 != null && ((ObjectBase)val4).Valid)
			{
				Vector actorLocationProxy2 = val4.GetComponent<BaseActorComponent>().ActorLocationProxy;
				visionPositions.Add(actorLocationProxy2);
				visionEntityIds.Add(entityId);
				if (Vector.Distance(actorLocationProxy2, playerLocation) <= (double)huluDistanceMax)
				{
					tmpPositions.Add(actorLocationProxy2);
				}
			}
		}
	}

	private void SendGameplayEvent(ActionCaptureRequest config, int entityId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		ActionInfo val = new ActionInfo();
		val.Params = (ActionParams)(object)config.SuccessEvent;
		List<ActionInfo> list = new List<ActionInfo>();
		list.Add(val);
		LevelGeneralController.Instance.ExecuteActionsNew(list, EntityContext.Create(entityId));
	}

	private void HandleCaptureSuccess(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			val.GetComponent<SceneItemCaptureComponent>()?.ExecuteCapture(SuccessEventGroup);
		}
	}

	protected override void OnReset()
	{
		SuccessEventGroup = null;
		EntityId = 0;
	}

	public static void CollectInViewport()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		List<int> list = new List<int>();
		Dictionary<int, bool> dictionary = VisionCaptureModel.Instance?.AllVisionEntityIds;
		if (dictionary != null)
		{
			FVector2D val = new FVector2D(0f, 0f);
			foreach (int key in dictionary.Keys)
			{
				if (list.Contains(key))
				{
					continue;
				}
				Entity val2 = EntitySystem.Instance.Get(key);
				if (val2 != null && ((ObjectBase)val2).Valid)
				{
					FVectorDouble actorLocation = val2.GetComponent<BaseActorComponent>().ActorLocation;
					if (UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref actorLocation, ref val, false))
					{
						list.Add(((ObjectBase)val2).Id);
					}
				}
			}
		}
		QuickCollect(list);
	}

	[AsyncStateMachine(typeof(_003CQuickCollect_003Ed__8))]
	private static UniTask<bool> QuickCollect(List<int> entityIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQuickCollect_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.entityIds = entityIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQuickCollect_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
