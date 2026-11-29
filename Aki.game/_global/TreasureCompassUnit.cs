using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TreasureHunt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TreasureCompassUnit : HudUnitBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddArrowItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TreasureCompassUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TreasureCompassUnit treasureCompassUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TreasureCompassArrow treasureCompassArrow = new TreasureCompassArrow();
					treasureCompassUnit.ArrowItems.Add(treasureCompassArrow);
					UniTask val = treasureCompassArrow.CreateByResourceIdAsync("UiItem_ShipRingArrow");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddArrowItem_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TreasureCompassUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TreasureCompassUnit treasureCompassUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 5; i++)
					{
						list.Add(treasureCompassUnit.AddArrowItem());
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__9>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TreasureCompassUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TreasureCompassUnit treasureCompassUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (treasureCompassUnit.LevelSequencePlayer != null)
				{
					UniTask val2 = treasureCompassUnit.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				if (!treasureCompassUnit.IsVisible)
				{
					((UiPanelBase)treasureCompassUnit).SetActive(false);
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

	private const int MAX_ARROW_COUNT = 5;

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshStatsObject = Stat.Create("TreasureCompassUnitRefresh", "", "");

	private UUIItem? RingItem;

	private readonly Vector TempLocation = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly List<TreasureCompassArrow> ArrowItems = new List<TreasureCompassArrow>();

	private bool IsVisible = true;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__9))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (TreasureCompassArrow arrowItem in ArrowItems)
		{
			arrowItem.Clean();
			arrowItem.Destroy();
		}
		ArrowItems.Clear();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003CAddArrowItem_003Ed__11))]
	private UniTask AddArrowItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddArrowItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddArrowItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		IsVisible = false;
		RingItem = GetItem(0);
		foreach (TreasureCompassArrow arrowItem in ArrowItems)
		{
			arrowItem.GetRootItem().SetUIParent(RingItem, false);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void SetActive(bool visibility)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (visibility != IsVisible)
		{
			IsVisible = visibility;
			if (visibility)
			{
				base.SetActive(visibility: true);
				LevelSequencePlayer?.StopCurrentSequence();
				LevelSequencePlayer?.PlaySequencePurely("Start");
			}
			else
			{
				LevelSequencePlayer?.StopCurrentSequence();
				UniTaskExtensions.Forget(PlayCloseAsync());
			}
			EventSystem.Instance.Emit(EEventName.OnTreasureCompassUnitVisibleChange, visibility);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__14))]
	private UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitHide()
	{
		base.SetActive(visibility: false);
		IsVisible = false;
	}

	public void RefreshCompass(List<ITreasureData> treasureList, Vector actorLocation)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		int count = treasureList.Count;
		int count2 = ArrowItems.Count;
		ITreasureData treasureData = null;
		TreasureCompassArrow treasureCompassArrow = null;
		bool flag = false;
		int num = -1;
		for (int i = 0; i < count; i++)
		{
			treasureData = treasureList[i];
			if (treasureData.IsEnableCompassTracking != true)
			{
				continue;
			}
			num++;
			if (num >= count2 || i >= 5)
			{
				break;
			}
			treasureCompassArrow = ArrowItems[num];
			if (treasureData.IsNearbyTracking == true)
			{
				treasureCompassArrow.SetVisible(isVisible: false);
				continue;
			}
			flag = true;
			treasureData.Location.Subtraction(actorLocation, TempLocation);
			float num2 = (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)TempLocation);
			TempRotator.Yaw = 0f - num2 + CameraController.Instance.MainModel.CameraRotator.Yaw;
			treasureCompassArrow.SetRotation(TempRotator.ToUeRotator());
			if (treasureData.DistSquared < treasureData.HighlightRangeSquared)
			{
				treasureCompassArrow.SetHighLight(isHighLight: true);
				treasureCompassArrow.GetRootItem().SetAsLastHierarchy();
			}
			else
			{
				double num3 = (1.0 - 0.5 * (treasureData.DistSquared - treasureData.HighlightRangeSquared) / (treasureData.RangeSquared - treasureData.HighlightRangeSquared)) ?? 1.0;
				double arrowScale = MathUtils.Instance.Clamp(num3, 0.5, 1.0);
				treasureCompassArrow.SetArrowScale(arrowScale);
				treasureCompassArrow.SetHighLight(isHighLight: false);
			}
			treasureCompassArrow.SetVisible(isVisible: true);
		}
		if (num < 0)
		{
			num = 0;
		}
		for (int j = num; j < count2; j++)
		{
			ArrowItems[j].SetVisible(isVisible: false);
		}
		if (flag && !IsVisible)
		{
			SetActive(visibility: true);
		}
		else if (!flag && IsVisible)
		{
			SetActive(visibility: false);
		}
	}
}
