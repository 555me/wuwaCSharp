using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingItem : UiPanelBase
{
	private class EComponents
	{
		public const int Arrow = 0;

		public const int RingBg = 1;

		public const int RingQte = 2;

		public const int TexArrow = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitRing_003Eb__20_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteRingItem _003C_003E4__this;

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
			FishingQteRingItem fishingQteRingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = fishingQteRingItem.RingBg.SpawnBgArea();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInitRing_003Eb__20_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteRingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteRingItem fishingQteRingItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = fishingQteRingItem.GetItem(1);
					fishingQteRingItem.RingBg = new FishingQteRingBgItem(fishingQteRingItem.RingInfo, fishingQteRingItem.RingConfig);
					list.Add(fishingQteRingItem.RingBg.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = fishingQteRingItem.GetItem(2);
					fishingQteRingItem.RingQte = new FishingQteRingQteItem(fishingQteRingItem.GameInfo, fishingQteRingItem.RingInfo, fishingQteRingItem.RingConfig);
					list.Add(fishingQteRingItem.RingQte.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					fishingQteRingItem.Arrow = fishingQteRingItem.GetItem(0);
					UUIItem? arrow = fishingQteRingItem.Arrow;
					FRotator val = Rotator.Create().ToUeRotator();
					arrow.SetUIRelativeRotation(ref val);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val3, ref this);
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

	private const float YAW_MAX_ANGLE = 720f;

	protected IFishingQteConfig RingConfig;

	protected FishingQteGameInfo GameInfo;

	protected FishingQteRingInfo RingInfo;

	protected FishingQteRingBgItem? RingBg;

	protected FishingQteRingQteItem? RingQte;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private UUIItem? Arrow;

	private Rotator CurrentRotator = Rotator.Create();

	private float ArrowActiveStartYawAngle;

	private float ArrowActiveEndYawAngle;

	protected float PeriodAlphaTotalTime;

	protected float PeriodAlphaCurrentTime;

	protected EFishingRotateMode RotateMode;

	public void Init(IFishingQteConfig config, FishingQteGameInfo gameInfo)
	{
		GameInfo = gameInfo;
		RingConfig = config;
		RingInfo = gameInfo.GetRingInfo();
		float num = RingConfig.HiddenInterval[0];
		float num2 = RingConfig.HiddenInterval[1];
		float num3 = 2f * num + num2;
		if (num3 > 0f)
		{
			PeriodAlphaTotalTime = num3;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void InitRing()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		RingInfo.ClearValidAreas();
		UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003CInitRing_003Eb__20_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CInitRing_003Eb__20_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CInitRing_003Eb__20_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
		RingQte.InitAllQteAreas();
		float cursorSpeed = GameInfo.CursorSpeed;
		float ringSpeed = GameInfo.RingSpeed;
		if (cursorSpeed > 0f && ringSpeed > 0f)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)38, "[FishingQte] 速度配置错误,同时存在指针速度和转盘速度", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UpdateRotateMode((!(cursorSpeed > 0f)) ? EFishingRotateMode.Ring : EFishingRotateMode.Arrow);
		}
	}

	public void OnAreaClick(EFishingAreaType areaType, ContinuousRingArea? area)
	{
		switch (areaType)
		{
		case EFishingAreaType.BlankArea:
			RingBg.PlayAnim("Fail");
			RingQte.PlayAnim("Fail");
			break;
		case EFishingAreaType.QteArea:
			RingQte.PlayAnim("Success");
			PeriodAlphaCurrentTime = 0f;
			break;
		case EFishingAreaType.PerfectArea:
			RingQte.PlayAnim("PerfectQte");
			PeriodAlphaCurrentTime = 0f;
			break;
		}
	}

	public void OnArrowStayAreaUpdate(int relativeValidAreaIndex)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		List<RingArea> validAreas = RingInfo.GetValidAreas();
		if (relativeValidAreaIndex >= 0 && relativeValidAreaIndex < validAreas.Count)
		{
			RingArea ringArea = validAreas[relativeValidAreaIndex];
			ArrowActiveStartYawAngle = -Math.Max(ringArea.StartCellIndex - 1, 0) * 10;
			ArrowActiveEndYawAngle = -ringArea.EndCellIndex * 10;
			if (ArrowActiveEndYawAngle >= ArrowActiveStartYawAngle)
			{
				ArrowActiveEndYawAngle -= 360f;
			}
			switch (ringArea.ArrowDirection)
			{
			case EArrowDirection.Clockwise:
				CurrentRotator.Yaw = ArrowActiveStartYawAngle;
				break;
			case EArrowDirection.Anticlockwise:
				CurrentRotator.Yaw = ArrowActiveEndYawAngle;
				break;
			}
			UUIItem? arrow = Arrow;
			if (arrow != null)
			{
				FRotator val = CurrentRotator.ToUeRotator();
				arrow.SetUIRelativeRotation(ref val);
			}
		}
	}

	public void OnTick(float delta)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (GameInfo.IsGamePause())
		{
			return;
		}
		float cursorSpeed = GameInfo.CursorSpeed;
		float ringSpeed = GameInfo.RingSpeed;
		float cursorSpeed2 = ((RotateMode == EFishingRotateMode.Arrow) ? cursorSpeed : ringSpeed);
		int direction = ((RingInfo.ArrowDirection != EArrowDirection.Clockwise) ? 1 : (-1));
		float deltaSecond = delta / 1000f;
		CurrentRotator.Yaw = GetRotatorYaw(direction, cursorSpeed2, deltaSecond);
		switch (RotateMode)
		{
		case EFishingRotateMode.Arrow:
		{
			UUIItem? arrow = Arrow;
			if (arrow != null)
			{
				FRotator val = CurrentRotator.ToUeRotator();
				arrow.SetUIRelativeRotation(ref val);
			}
			RingInfo.CurrentArrowStayCellIndex = GetCurrentArrowStayCellIndex();
			break;
		}
		case EFishingRotateMode.Ring:
		{
			UUIItem? rootItem = RingQte.GetRootItem();
			FRotator val = CurrentRotator.ToUeRotator();
			rootItem.SetUIRelativeRotation(ref val);
			RingInfo.CurrentArrowStayCellIndex = 36 - GetCurrentArrowStayCellIndex() + 1;
			break;
		}
		}
		if (!(PeriodAlphaTotalTime > 0f))
		{
			return;
		}
		float alphaInAlphaPeriod = GetAlphaInAlphaPeriod(PeriodAlphaCurrentTime);
		foreach (int key in RingInfo.GetQteAreas().Keys)
		{
			RingQte.GetQteAreaTexture(key).SetAlpha(alphaInAlphaPeriod);
		}
		foreach (int key2 in RingInfo.GetPerfectAreas().Keys)
		{
			RingQte.GetPerfectAreaTexture(key2).SetAlpha(alphaInAlphaPeriod);
		}
		PeriodAlphaCurrentTime += delta;
		if (PeriodAlphaCurrentTime >= PeriodAlphaTotalTime)
		{
			PeriodAlphaCurrentTime = 0f;
		}
	}

	private float GetRotatorYaw(int direction, float cursorSpeed, float deltaSecond)
	{
		float yaw = CurrentRotator.Yaw;
		if (RingInfo.IsWholeRing)
		{
			yaw += (float)direction * (cursorSpeed * deltaSecond);
		}
		else
		{
			yaw += (float)direction * (cursorSpeed * deltaSecond);
			if (yaw < ArrowActiveEndYawAngle)
			{
				yaw = ArrowActiveEndYawAngle + 1f;
				RingInfo.OnArrowDirectionReverse();
			}
			if (yaw > ArrowActiveStartYawAngle)
			{
				yaw = ArrowActiveStartYawAngle;
				RingInfo.OnArrowDirectionReverse();
			}
		}
		if (yaw > 0f)
		{
			yaw -= 360f;
		}
		return yaw % 720f;
	}

	private int GetCurrentArrowStayCellIndex()
	{
		return (int)Math.Floor(Math.Abs(CurrentRotator.Yaw) % 360f / 10f) + 1;
	}

	private float GetAlphaInAlphaPeriod(float currentTime)
	{
		float num = RingConfig.HiddenInterval[0];
		float num2 = RingConfig.HiddenInterval[1];
		float num3 = RingConfig.HiddenInterval[2];
		float num4 = (num2 - num3) / 2f;
		if (currentTime < num)
		{
			return 1f;
		}
		if (currentTime < num + num4)
		{
			return 1f - (currentTime - num) / num4;
		}
		if (currentTime < num + num4 + num3)
		{
			return 0f;
		}
		if (currentTime < num + num2)
		{
			return (currentTime - num - num4 - num3) / num4;
		}
		return 1f;
	}

	private void UpdateRotateMode(EFishingRotateMode mode)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		RotateMode = mode;
		if (mode != EFishingRotateMode.Arrow && mode == EFishingRotateMode.Ring)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_ControlPointLock");
			SetTextureByPath(resourcePath, GetTexture(3));
			UUIItem? rootItem = RingQte.GetRootItem();
			FRotator val = Rotator.Create().ToUeRotator();
			rootItem.SetUIRelativeRotation(ref val);
		}
	}

	public void SpawnContinuousArea(int continuousIndex, EFishingAreaType type = EFishingAreaType.QteArea)
	{
		RingQte.SpawnContinuousArea(continuousIndex, type);
	}
}
