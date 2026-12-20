using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedRingItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int FlagCurrentTexture = 0;

		public const int ContentRoot = 1;

		public const int Arrow = 2;

		public const int RingBg = 3;

		public const int RingSpecialArea = 4;

		public const int RingLight = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedRingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedRingItem bigStuffedRingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = bigStuffedRingItem.CreateThenShowByActorAsync(bigStuffedRingItem.MyRootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__31>(ref val2, ref this);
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
				if (bigStuffedRingItem.RingConfig.HasValue)
				{
					if (bigStuffedRingItem.RingConfig.IsT1)
					{
						BrokenRockRing asT = bigStuffedRingItem.RingConfig.AsT1;
						Span<int> offsetBytes = asT.GetOffsetBytes();
						if (offsetBytes.Length > 0)
						{
							bigStuffedRingItem.RootItem.SetAnchorOffsetX((float)offsetBytes[0]);
						}
						if (offsetBytes.Length > 1)
						{
							bigStuffedRingItem.RootItem.SetAnchorOffsetY((float)offsetBytes[1]);
						}
					}
					else if (bigStuffedRingItem.RingConfig.IsT2)
					{
						int[] offset = bigStuffedRingItem.RingConfig.AsT2.Offset;
						if (offset.Length != 0)
						{
							bigStuffedRingItem.RootItem.SetAnchorOffsetX((float)offset[0]);
						}
						if (offset.Length > 1)
						{
							bigStuffedRingItem.RootItem.SetAnchorOffsetY((float)offset[1]);
						}
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedRingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedRingItem bigStuffedRingItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				switch (num)
				{
				default:
				{
					UUIItem item = bigStuffedRingItem.GetItem(3);
					val2 = bigStuffedRingItem.RingBg.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0090;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0107:
					val.GetResult();
					item2 = bigStuffedRingItem.GetItem(5);
					val2 = bigStuffedRingItem.RingLight.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					break;
					IL_0090:
					val.GetResult();
					item3 = bigStuffedRingItem.GetItem(4);
					val2 = bigStuffedRingItem.RingSpecialArea.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				val.GetResult();
				bigStuffedRingItem.Arrow = bigStuffedRingItem.GetItem(2);
				UUIItem? arrow = bigStuffedRingItem.Arrow;
				FRotator val3 = Rotator.Create().ToUeRotator();
				arrow.SetUIRelativeRotation(ref val3);
				bigStuffedRingItem.Arrow.SetUIActive(false);
				((UUIItem)bigStuffedRingItem.GetTexture(0)).SetAlpha(0f);
				bigStuffedRingItem.LevelSequencePlayer = new LevelSequencePlayer(bigStuffedRingItem.RootItem);
				bigStuffedRingItem.LevelSequencePlayer.BindSequenceStartEvent(bigStuffedRingItem.OnSequenceStart);
				bigStuffedRingItem.LevelSequencePlayer.BindSequenceCloseEvent(bigStuffedRingItem.OnSequenceClose);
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

	private const string BLANK_QTE_ANIM = "Miss";

	private const string GOODAREA_QTE_ANIM = "Press01";

	private const string BONUSAREA_QTE_ANIM = "Press02";

	private const string SWITCH_IN_CURRENT = "In";

	private const string SWITCH_OUT_CURRENT = "Out";

	private const string CURRENT_RING_SHOW = "Start01";

	private const string NOT_CURRENT_RING_SHOW = "Start02";

	private const string COMMON_LIGHT = "Light01";

	private const string PERFECT_LIGHT = "Light02";

	public readonly int Id = -1;

	private readonly OneOf<BrokenRockRing, BrokenRockRingConfig> RingConfig;

	private readonly BigStuffedRingInfo? RingInfo;

	private readonly AActor? MyRootActor;

	private readonly BigStuffedRingBgItem? RingBg;

	private readonly BigStuffedRingSpecialAreaItem? RingSpecialArea;

	private readonly BigStuffedRingLightItem? RingLight;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private UUIItem? Arrow;

	private bool IsArrowStayHere;

	private readonly Rotator CurrentRotator = Rotator.Create();

	private float ArrowActiveStartYawAngle;

	private float ArrowActiveEndYawAngle;

	private readonly bool IsWholeRing;

	private bool InitAnimPlay;

	private EAreaType CurrentAreaType;

	private int CurrentContinuousIndex = -1;

	public OneOf<BrokenRockRing, BrokenRockRingConfig> Config
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return RingConfig;
		}
	}

	public BigStuffedRingItem(int id, AActor actor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		MyRootActor = actor;
		RingConfig = BigStuffedDollModel.Instance.GetRingConfig(id);
		if (!RingConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)19, "[BigStuffedDoll]环配置找不到", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		BrokenRockRing asT;
		if (RingConfig.IsT1)
		{
			asT = RingConfig.AsT1;
			IsWholeRing = asT.InvalidBoxLength == 0;
		}
		else if (RingConfig.IsT2)
		{
			IsWholeRing = RingConfig.AsT2.InvalidBox.Count == 0;
		}
		EArrowDirection arrowDirection = EArrowDirection.Clockwise;
		if (RingConfig.IsT1)
		{
			asT = RingConfig.AsT1;
			arrowDirection = (asT.IsAnticlockwise ? EArrowDirection.Anticlockwise : EArrowDirection.Clockwise);
		}
		else if (RingConfig.IsT2)
		{
			arrowDirection = (RingConfig.AsT2.IsAnticlockwise ? EArrowDirection.Anticlockwise : EArrowDirection.Clockwise);
		}
		RingInfo = BigStuffedDollModel.Instance.GameInfo.AddRingInfo(id, arrowDirection);
		RingBg = new BigStuffedRingBgItem(Id, RingConfig, RingInfo);
		RingSpecialArea = new BigStuffedRingSpecialAreaItem(Id, RingConfig, RingInfo);
		RingLight = new BigStuffedRingLightItem(Id, RingConfig);
	}

	public BigStuffedRingItem(int id, AActor actor, BrokenRockRingConfig? config)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		MyRootActor = actor;
		if (config == null)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)19, "[BigStuffedDoll]环配置找不到", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		IsWholeRing = config.InvalidBox.Count == 0;
		EArrowDirection arrowDirection = (config.IsAnticlockwise ? EArrowDirection.Anticlockwise : EArrowDirection.Clockwise);
		RingInfo = BigStuffedDollModel.Instance.GameInfo.AddRingInfo(id, arrowDirection);
		RingBg = new BigStuffedRingBgItem(Id, OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit(config), RingInfo);
		RingSpecialArea = new BigStuffedRingSpecialAreaItem(Id, OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit(config), RingInfo);
		RingLight = new BigStuffedRingLightItem(Id, OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit(config));
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__31))]
	public UniTask InitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void OnAreaClick(EAreaType areaType, ContinuousArea? area)
	{
		CurrentAreaType = areaType;
		CurrentContinuousIndex = area?.ContinuousIndex ?? (-1);
		string text = null;
		string text2 = null;
		switch (areaType)
		{
		case EAreaType.BlankArea:
			text = "Miss";
			break;
		case EAreaType.GoodArea:
			text = "Press01";
			text2 = "Light01";
			break;
		case EAreaType.PerfectArea:
		case EAreaType.BonusArea:
			text = "Press02";
			text2 = "Light02";
			break;
		}
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		if (text != null)
		{
			LevelSequencePlayer.PlayLevelSequenceByName(text);
		}
		if (text2 != null)
		{
			LevelSequencePlayer.PlayLevelSequenceByName(text2);
		}
	}

	private void OnSequenceStart(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Miss":
		case "Press01":
		case "Press02":
			EventSystem.Instance.Emit(EEventName.OnBigStuffedDollRingItemSequencePlayStart, Id, CurrentAreaType, CurrentContinuousIndex);
			break;
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Miss":
		case "Press01":
		case "Press02":
			EventSystem.Instance.Emit(EEventName.OnBigStuffedDollRingItemSequencePlayEnd, Id, CurrentAreaType, CurrentContinuousIndex);
			break;
		}
	}

	public void OnArrowEnter()
	{
		IsArrowStayHere = true;
		UUIItem? arrow = Arrow;
		if (arrow != null)
		{
			arrow.SetUIActive(true);
		}
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		if (!InitAnimPlay)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Start01");
			InitAnimPlay = true;
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("In");
		}
	}

	public void OnArrowExit()
	{
		IsArrowStayHere = false;
		UUIItem? arrow = Arrow;
		if (arrow != null)
		{
			arrow.SetUIActive(false);
		}
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		if (!InitAnimPlay)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Start02");
			InitAnimPlay = true;
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Out");
		}
	}

	public void OnArrowStayAreaUpdate(int relativeValidAreaIndex)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if (!IsArrowStayHere)
		{
			return;
		}
		List<Area> validAreas = RingInfo.GetValidAreas();
		if (validAreas == null)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)19, "[BigStuffedDoll]初始化Arrow时：找不到有效区域", new ReadOnlySpan<(string, object)>(("id", (object)Id)));
			return;
		}
		if (relativeValidAreaIndex < 0 || relativeValidAreaIndex >= validAreas?.Count)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)19, "[BigStuffedDoll]初始化Arrow时：相对有效区域索引越界", new ReadOnlySpan<(string, object)>(("relativeValidAreaIndex", (object)relativeValidAreaIndex)));
			return;
		}
		Area area = validAreas[relativeValidAreaIndex];
		ArrowActiveStartYawAngle = (float)(-Math.Max(area.StartCellIndex - 1, 0)) * 10f;
		ArrowActiveEndYawAngle = (float)(-area.EndCellIndex) * 10f;
		if (ArrowActiveEndYawAngle >= ArrowActiveStartYawAngle)
		{
			ArrowActiveEndYawAngle -= 360f;
		}
		switch (area.ArrowDirection)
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

	public void OnTick(float delta)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		if (!IsArrowStayHere || RingConfig == OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit((BrokenRockRingConfig)null) || instance.GetGameStage() != EGameStage.GamePlaying)
		{
			return;
		}
		int arrowSpeed = instance.GetArrowSpeed(RingConfig);
		if (arrowSpeed == 0)
		{
			return;
		}
		int num = -1;
		switch (instance.CurrentArrowDirection)
		{
		case EArrowDirection.Clockwise:
			num = -1;
			break;
		case EArrowDirection.Anticlockwise:
			num = 1;
			break;
		}
		float num2 = delta / 1000f;
		float yaw = CurrentRotator.Yaw;
		if (IsWholeRing)
		{
			yaw = CurrentRotator.Yaw + (float)num * ((float)arrowSpeed * num2);
		}
		else
		{
			yaw = CurrentRotator.Yaw + (float)num * ((float)arrowSpeed * num2);
			if (yaw < ArrowActiveEndYawAngle)
			{
				yaw = ArrowActiveEndYawAngle;
				instance.ArrowDirectionReverse();
			}
			if (yaw > ArrowActiveStartYawAngle)
			{
				yaw = ArrowActiveStartYawAngle;
				instance.ArrowDirectionReverse();
			}
		}
		CurrentRotator.Yaw = yaw;
		UUIItem? arrow = Arrow;
		if (arrow != null)
		{
			FRotator val = CurrentRotator.ToUeRotator();
			arrow.SetUIRelativeRotation(ref val);
		}
	}

	public void SpawnContinuousArea(int continuousIndex)
	{
		RingSpecialArea.SpawnSingleContinuousArea(continuousIndex);
	}

	public int GetCurrentArrowStayCellIndex()
	{
		if (!IsArrowStayHere)
		{
			return 0;
		}
		return (int)Math.Floor(Math.Abs(CurrentRotator.Yaw) % 360f / 10f) + 1;
	}
}
