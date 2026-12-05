using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorParkourMapItem : UiPanelBase
{
	private class EComponents
	{
		public const int ItemMarkPanel = 0;

		public const int LineRawMapPath = 1;

		public const int LineRawPathTaken = 2;

		public const int ItemEndPoint = 3;

		public const int ItemPlayer = 4;

		public const int ItemPlayer2P = 5;

		public const int ItemPlayer3P = 6;

		public const int ItemPlayer1P = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorParkourMapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorParkourMapItem multiMotorParkourMapItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					Vector2D uiOffset = multiMotorParkourMapItem.UiOffset;
					OnlineMotorLevel value = multiMotorParkourMapItem.LevelData.Config.Value;
					double num2 = value.UiOffset(0);
					value = multiMotorParkourMapItem.LevelData.Config.Value;
					uiOffset.Set(num2, (double)value.UiOffset(1));
					Vector2D centerOffset = multiMotorParkourMapItem.CenterOffset;
					value = multiMotorParkourMapItem.LevelData.Config.Value;
					double num3 = value.CenterOffset(0);
					value = multiMotorParkourMapItem.LevelData.Config.Value;
					centerOffset.Set(num3, (double)value.CenterOffset(1));
					multiMotorParkourMapItem.GetItem(0).SetAnchorOffset(multiMotorParkourMapItem.UiOffset.ToUeVector2D(false));
					List<UniTask> list = new List<UniTask>();
					multiMotorParkourMapItem.PlayerMarkItem = new MotorParkourPlayerMarkItem();
					list.Add(multiMotorParkourMapItem.PlayerMarkItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorParkourMapItem.GetItem(4)).GetOwner()));
					List<OnlineTeamData> teamList = OnlineModel.Instance.GetTeamList();
					int? id = PlayerInfoModel.Instance.GetId();
					int num4 = 0;
					List<OnlineTeamData>.Enumerator enumerator = teamList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							OnlineTeamData current = enumerator.Current;
							if (current.PlayerId == id)
							{
								num4 = current.PlayerNumber;
								break;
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
					multiMotorParkourMapItem.SelfPlayerNumber = num4;
					for (int i = 0; i < NumberToComponent.Length; i++)
					{
						int num5 = i + 1;
						UUIItem item = multiMotorParkourMapItem.GetItem(NumberToComponent[i]);
						if (num5 == num4)
						{
							item.SetUIActive(false);
							continue;
						}
						int? num6 = null;
						enumerator = teamList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								OnlineTeamData current2 = enumerator.Current;
								if (current2.PlayerNumber == num5)
								{
									num6 = current2.PlayerId;
									break;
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
						MotorParkourPlayerMarkItem motorParkourPlayerMarkItem = new MotorParkourPlayerMarkItem();
						list.Add(motorParkourPlayerMarkItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						motorParkourPlayerMarkItem.PlayerId = num6.GetValueOrDefault();
						multiMotorParkourMapItem.PlayerMarkItemOthers.Add(motorParkourPlayerMarkItem);
					}
					multiMotorParkourMapItem.DrawMapPathLine();
					UUIItem? item2 = multiMotorParkourMapItem.GetItem(3);
					item2.SetAnchorOffset(MotorParkourMapModel.Instance.EndPointOffset.ToUeVector2D(false));
					FRotator endPointRotator = MotorParkourMapModel.Instance.EndPointRotator;
					FHitResult val = null;
					((USceneComponent)item2).K2_AddRelativeRotation(endPointRotator, false, ref val, false);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				EventSystem.Instance.Add(EEventName.OnRefreshOnlineTeamList, (Action)multiMotorParkourMapItem.OnRefreshOnlineTeamList);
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

	private static readonly int[] NumberToComponent;

	private MotorParkourPlayerMarkItem? PlayerMarkItem;

	private readonly List<MotorParkourPlayerMarkItem> PlayerMarkItemOthers = new List<MotorParkourPlayerMarkItem>();

	private readonly Vector2D UiOffset = Vector2D.Create();

	private readonly Vector2D CenterOffset = Vector2D.Create();

	private int MaxPointsCount;

	private int CurrentPointsCount;

	private int SelfPlayerNumber;

	public MultiMotorLevelData LevelData;

	static MultiMotorParkourMapItem()
	{
		NumberToComponent = new int[3] { 7, 5, 6 };
	}

	public MultiMotorParkourMapItem(MultiMotorLevelData levelData)
	{
		LevelData = levelData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUI2DLineRaw));
		num2++;
		span[num2] = (2, typeof(UUI2DLineRaw));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshOnlineTeamList, (Action)OnRefreshOnlineTeamList);
	}

	private void OnRefreshOnlineTeamList()
	{
		List<OnlineTeamData> teamList = OnlineModel.Instance.GetTeamList();
		int num = 0;
		for (int i = 0; i < NumberToComponent.Length; i++)
		{
			int num2 = i + 1;
			if (num2 == SelfPlayerNumber)
			{
				continue;
			}
			int playerId = 0;
			foreach (OnlineTeamData item in teamList)
			{
				if (item.PlayerNumber == num2)
				{
					playerId = item.PlayerId;
					break;
				}
			}
			if (num < PlayerMarkItemOthers.Count)
			{
				PlayerMarkItemOthers[num].PlayerId = playerId;
			}
			num++;
		}
	}

	public void DrawMapPathLine()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		MotorParkourMapModel instance = MotorParkourMapModel.Instance;
		OnlineMotorLevel value = LevelData.Config.Value;
		int splineId = value.SplineId;
		value = LevelData.Config.Value;
		float scale = (int)value.MapScale;
		Vector2D centerOffset = CenterOffset;
		value = LevelData.Config.Value;
		int splineStartIndex = value.SplineStartIndex;
		value = LevelData.Config.Value;
		instance.InitSplinePoints(splineId, scale, centerOffset, splineStartIndex, value.SplineEndIndex);
		TArray<FVector2D> splinePoints = MotorParkourMapModel.Instance.SplinePoints;
		UUI2DLineRaw? uiLineRaw = GetUiLineRaw(1);
		if (uiLineRaw != null)
		{
			uiLineRaw.SetPoints(ref splinePoints, false);
		}
		MaxPointsCount = splinePoints.Num();
	}

	public void UpdatePlayerPosition()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		MotorParkourPlayerMarkItem? playerMarkItem = PlayerMarkItem;
		OnlineMotorLevel value;
		if (playerMarkItem != null)
		{
			value = LevelData.Config.Value;
			playerMarkItem.UpdatePosition((int)value.MapScale, CenterOffset);
		}
		foreach (MotorParkourPlayerMarkItem playerMarkItemOther in PlayerMarkItemOthers)
		{
			value = LevelData.Config.Value;
			playerMarkItemOther.UpdateOthersPosition(value.MapScale, CenterOffset);
		}
		TArray<FVector2D> pathTakenSplinePoints = MotorParkourMapModel.Instance.GetPathTakenSplinePoints();
		UUI2DLineRaw? uiLineRaw = GetUiLineRaw(2);
		if (uiLineRaw != null)
		{
			uiLineRaw.SetPoints(ref pathTakenSplinePoints, false);
		}
		if (CurrentPointsCount != pathTakenSplinePoints.Num())
		{
			CurrentPointsCount = pathTakenSplinePoints.Num();
			MultiMotorController instance = MultiMotorController.Instance;
			value = LevelData.Config.Value;
			instance.MotorOnlineProgressReportPush(value.InstId, (float)CurrentPointsCount / (float)MaxPointsCount * 10000f);
		}
	}
}
