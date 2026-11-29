using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourMapItem : UiPanelBase
{
	private class EComponents
	{
		public const int ItemMarkPanel = 0;

		public const int LineRawMapPath = 1;

		public const int LineRawPathTaken = 2;

		public const int ItemEndPoint = 3;

		public const int ItemPlayer = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorParkourMapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorParkourMapItem motorParkourMapItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorParkourMapItem.UiOffset.Set((double)motorParkourMapItem.LevelData.UiOffset[0], (double)motorParkourMapItem.LevelData.UiOffset[1]);
					motorParkourMapItem.CenterOffset.Set((double)motorParkourMapItem.LevelData.CenterOffset[0], (double)motorParkourMapItem.LevelData.CenterOffset[1]);
					motorParkourMapItem.GetItem(0).SetAnchorOffset(motorParkourMapItem.UiOffset.ToUeVector2D(false));
					List<UniTask> list = new List<UniTask>();
					motorParkourMapItem.PlayerMarkItem = new MotorParkourPlayerMarkItem();
					list.Add(motorParkourMapItem.PlayerMarkItem.CreateThenShowByActorAsync(((UActorComponent)motorParkourMapItem.GetItem(4)).GetOwner()));
					motorParkourMapItem.DrawMapPathLine();
					UUIItem? item = motorParkourMapItem.GetItem(3);
					item.SetAnchorOffset(MotorParkourMapModel.Instance.EndPointOffset.ToUeVector2D(false));
					FRotator endPointRotator = MotorParkourMapModel.Instance.EndPointRotator;
					((USceneComponent)item).K2_AddRelativeRotation(endPointRotator, false, ref WorldGlobal.SweepHitResult, false);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private MotorParkourPlayerMarkItem? PlayerMarkItem;

	private readonly Vector2D UiOffset = Vector2D.Create();

	private readonly Vector2D CenterOffset = Vector2D.Create();

	public MotorParkourLevelData LevelData;

	public MotorParkourMapItem(MotorParkourLevelData levelData)
	{
		LevelData = levelData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUI2DLineRaw));
		num2++;
		span[num2] = (2, typeof(UUI2DLineRaw));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DrawMapPathLine()
	{
		MotorParkourMapModel.Instance.InitSplinePoints(LevelData.SplineId, LevelData.MapScale, CenterOffset, LevelData.SplineStartIndex, LevelData.SplineEndIndex);
		TArray<FVector2D> splinePoints = MotorParkourMapModel.Instance.SplinePoints;
		UUI2DLineRaw? uiLineRaw = GetUiLineRaw(1);
		if (uiLineRaw != null)
		{
			uiLineRaw.SetPoints(ref splinePoints, false);
		}
	}

	public void UpdatePlayerPosition()
	{
		PlayerMarkItem?.UpdatePosition(LevelData.MapScale, CenterOffset);
		TArray<FVector2D> pathTakenSplinePoints = MotorParkourMapModel.Instance.GetPathTakenSplinePoints();
		UUI2DLineRaw? uiLineRaw = GetUiLineRaw(2);
		if (uiLineRaw != null)
		{
			uiLineRaw.SetPoints(ref pathTakenSplinePoints, false);
		}
	}
}
