using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MechaMusicPlayerPanel : BattleVisibleChildView
{
	private enum EChildType
	{
		MusicTitleButton,
		MusicTitleNode,
		MusicTitleText,
		MusicBtnPrev,
		MusicTogPlay,
		MusicBtnNext,
		AniPlayerIn,
		AniPlayerOut,
		AniPlayerPlay,
		AniPlayerPause,
		PnlPlayer,
		PnlKey,
		AniExploreIn,
		AniAnnIn,
		AniExp2Ann,
		AniAnn2Exp,
		AniSprintIn,
		AniSprintOut,
		AniReset,
		KeyItem1,
		KeyItem2,
		KeyItem3
	}

	private enum EScrollState
	{
		NoScroll,
		Begin,
		Scrolling,
		End
	}

	private enum EColorModeState
	{
		None,
		Explore,
		Ann
	}

	private enum EVisibleReason
	{
		BossStateArea = 1,
		MechaMusicEnable,
		MechaHudVisible,
		MechaInFight,
		MechaInShoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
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
						goto IL_0126;
					}
					IReadOnlyList<float> readOnlyList = ConfigCommonParamById.GetFloatArrayConfig("MechaMusicPlayerAlpha") ?? Array.Empty<float>();
					mechaMusicPlayerPanel.IdleAlpha = ListExtensions.GetValueOrDefault<float>(readOnlyList, 0, mechaMusicPlayerPanel.IdleAlpha);
					mechaMusicPlayerPanel.NormalAlpha = ListExtensions.GetValueOrDefault<float>(readOnlyList, 1, mechaMusicPlayerPanel.NormalAlpha);
					mechaMusicPlayerPanel.InitChildType(EBattleUiChild.MechaMusicPlayer);
					val2 = mechaMusicPlayerPanel.CreateByResourceIdAsync(resourceId, parentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__37>(ref val, ref this);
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
				mechaMusicPlayerPanel.Initialize();
				val2 = mechaMusicPlayerPanel.InitializeAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__37>(ref val, ref this);
					return;
				}
				goto IL_0126;
				IL_0126:
				val.GetResult();
				mechaMusicPlayerPanel.ShowBattleVisibleChildView();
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
	private struct _003CInitKeyItem_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InputMultiKeyItem inputMultiKeyItem = new InputMultiKeyItem();
					mechaMusicPlayerPanel.KeyItemList.Add(inputMultiKeyItem);
					UniTask val = inputMultiKeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__40>(ref val2, ref this);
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
	private struct _003COnBeforeHideAsync_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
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
						goto IL_00e2;
					}
					mechaMusicPlayerPanel.StopTweenAnim(6);
					mechaMusicPlayerPanel.StopTweenAnim(18);
					if (mechaMusicPlayerPanel.WaitToDestroy)
					{
						goto IL_008e;
					}
					val2 = mechaMusicPlayerPanel.PlayTweenAnimAsync(7);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__95>(ref val, ref this);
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
				goto IL_008e;
				IL_00e2:
				val.GetResult();
				goto end_IL_000e;
				IL_008e:
				val2 = ((UiPanelBase)mechaMusicPlayerPanel).OnBeforeHideAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__95>(ref val, ref this);
					return;
				}
				goto IL_00e2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (!Info.Instance.IsInTouch())
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(19)),
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(20)),
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(21))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_00bd;
				}
				goto end_IL_000e;
				IL_00bd:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTweenAnimAsync_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		public int componentType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mechaMusicPlayerPanel.TweenAnimPlayer.PlayTweenAnimAsync(componentType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAnimAsync_003Ed__87>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNameList = new string[3] { "载具音乐上一首", "载具音乐播放暂停", "载具音乐下一首" };

	private const float DEFAULT_SCROLL_SPEED = 0.1f;

	private const float DEFAULT_SCROLL_BEGIN_TIME = 1000f;

	private const float DEFAULT_SCROLL_END_TIME = 1000f;

	private const float ALPHA_IDLE_DELAY = 5000f;

	private const float ALPHA_CHANGE_DURATION = 300f;

	private float NormalAlpha = 1f;

	private float IdleAlpha = 0.3f;

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private UUIText? MusicTitleText;

	private float MusicTitleViewWidth;

	private float MusicTitleTextWidth;

	private EScrollState MusicTitleScrollState;

	private float MusicTitleScrollTime;

	private float MusicTitleScrollSpeed = 0.1f;

	private float MusicTitleScrollBeginTime = 1000f;

	private float MusicTitleScrollEndTime = 1000f;

	private float MusicTitleTextCurX;

	private BaseTagComponent? TagComp;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private EColorModeState ColorModeState;

	private bool? SprintColorState;

	private readonly MotorcyclePercentMachine AlphaMachine = new MotorcyclePercentMachine();

	private float AlphaTimeCountdown = -1f;

	private bool IsEnableAlphaUpdate;

	private bool IsShootTagDirty;

	private bool? PlayAnimPlaying;

	private bool HasBindEvents;

	private static MotorcycleMusicPlayerModel Model => MotorcycleMusicPlayerModel.Instance;

	private static MotorcycleMusicPlayerController Controller => MotorcycleMusicPlayerController.Instance;

	[AsyncStateMachine(typeof(_003CInit_003Ed__37))]
	public UniTask Init(UUIItem parentItem, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((19, typeof(UUIItem)));
			ComponentRegisterInfos.Add((20, typeof(UUIItem)));
			ComponentRegisterInfos.Add((21, typeof(UUIItem)));
		}
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickMusicTitleButton));
		num++;
		span2[num] = (3, new Action(OnClickMusicBtnPrev));
		num++;
		span2[num] = (5, new Action(OnClickMusicBtnNext));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__39))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__40))]
	private UniTask InitKeyItem(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		MusicTitleText = GetText(2);
		UUIItem? item = GetItem(1);
		MusicTitleViewWidth = ((item != null) ? item.GetWidth() : 0f);
		MusicTitleScrollSpeed = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollSpeed") ?? 0.1f;
		MusicTitleScrollBeginTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollBeginTime") ?? 1000f;
		MusicTitleScrollEndTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollEndTime") ?? 1000f;
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		InitTweenAnim(18);
		AlphaMachine.Init(NormalAlpha, 300f);
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAlpha(NormalAlpha);
		}
		AddEvents();
		ListenMechaTags();
		RefreshKeyNodeVisible();
		RefreshKeyItems();
		RefreshMusicTitle();
		RefreshMusicPlayState();
		RefreshMusicVisible();
		RefreshBossStateAreaVisible();
		if (Info.Instance.IsInTouch())
		{
			ApplyTouchUiEditData();
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		ClearMechaTags();
		TweenAnimPlayer.Clear();
		MusicTitleText = null;
		PlayAnimPlaying = null;
		ColorModeState = EColorModeState.None;
		SprintColorState = null;
		IsEnableAlphaUpdate = false;
		AlphaTimeCountdown = -1f;
	}

	public override void Reset()
	{
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: false);
		base.Reset();
	}

	public void Tick(float delta)
	{
		TickShootVisible();
		if (IsShowOrShowing)
		{
			TickMusicTitleScroll(delta);
			TickAlpha(delta);
		}
	}

	private void RefreshKeyNodeVisible()
	{
		if (Info.Instance.IsInGamepad())
		{
			bool uIActive = SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Normal)?.GetIsPressCombineButton() ?? false;
			GetItem(11).SetUIActive(uIActive);
		}
		else
		{
			GetItem(11).SetUIActive(false);
		}
	}

	private void RefreshKeyItems()
	{
		if (!Info.Instance.IsInTouch())
		{
			for (int i = 0; i < KeyItemList.Count; i++)
			{
				InputMultiKeyItem inputMultiKeyItem = KeyItemList[i];
				string actionOrAxisName = ActionNameList[i];
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = actionOrAxisName
				};
				inputMultiKeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem, hideMainKey: true);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: true);
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		StopTweenAnim(7);
		PlayTweenAnim(18);
		PlayTweenAnim(6);
		RefreshColorModeAnim(force: true);
		SprintColorState = false;
		RefreshSprintColorAnim();
		RefreshMusicTitle();
		RefreshMusicPlayState();
		ResetAlpha(force: true);
	}

	protected override void OnHideBattleChildView()
	{
		base.OnHideBattleChildView();
		IsEnableAlphaUpdate = false;
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: false);
	}

	private void AddEvents()
	{
		if (!HasBindEvents)
		{
			HasBindEvents = true;
			UUIExtendToggle? componentIfValid = GetComponentIfValid<UUIExtendToggle>(4);
			if (componentIfValid != null)
			{
				componentIfValid.OnStateChange.Add((Action<EToggleState>)OnMusicTogPlayStateChanged);
			}
			EventSystem.Instance.Add<EBossStateAreaType, EBossStateAreaType>(EEventName.BattleUiBossStateAreaChanged, OnBattleUiBossStateAreaChanged);
			EventSystem.Instance.Add(EEventName.OnMotorSwitchMusic, (Action)OnMechaSwitchMusic);
			EventSystem.Instance.Add<bool>(EEventName.OnMotorMusicEnableStateChanged, OnMechaMusicEnableStateChanged);
			EventSystem.Instance.Add(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRoleCompleted));
			if (!Info.Instance.IsInTouch())
			{
				EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
				EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
				EventSystem.Instance.Add(EEventName.OnInputSettingResponse, (Action)RefreshKeyItems);
				EventSystem.Instance.Add(EEventName.OnInputSettingUpdateNotify, (Action)RefreshKeyItems);
				InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
			}
			else
			{
				EventSystem.Instance.Add<ECommonTouchUiEditGroup>(EEventName.OnTouchUiEditSave, OnTouchUiEditSave);
			}
		}
	}

	private void RemoveEvents()
	{
		if (HasBindEvents)
		{
			HasBindEvents = false;
			UUIExtendToggle? componentIfValid = GetComponentIfValid<UUIExtendToggle>(4);
			if (componentIfValid != null)
			{
				componentIfValid.OnStateChange.Remove((Action<EToggleState>)OnMusicTogPlayStateChanged);
			}
			EventSystem.Instance.Remove(EEventName.BattleUiBossStateAreaChanged, (Delegate)new Action<EBossStateAreaType, EBossStateAreaType>(OnBattleUiBossStateAreaChanged));
			EventSystem.Instance.Remove(EEventName.OnMotorSwitchMusic, (Action)OnMechaSwitchMusic);
			EventSystem.Instance.Remove<bool>(EEventName.OnMotorMusicEnableStateChanged, OnMechaMusicEnableStateChanged);
			EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRoleCompleted));
			if (!Info.Instance.IsInTouch())
			{
				EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
				EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
				EventSystem.Instance.Remove(EEventName.OnInputSettingResponse, (Action)RefreshKeyItems);
				EventSystem.Instance.Remove(EEventName.OnInputSettingUpdateNotify, (Action)RefreshKeyItems);
				InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
			}
			else
			{
				EventSystem.Instance.Remove(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
			}
		}
	}

	protected override void OnAutoDestroy()
	{
		RemoveEvents();
		ClearMechaTags();
		base.OnAutoDestroy();
	}

	private void OnChangeRoleCompleted(int newEntityId, int oldEntityId)
	{
		ListenMechaTags();
	}

	private void OnBattleUiBossStateAreaChanged(EBossStateAreaType lastType, EBossStateAreaType curType)
	{
		RefreshBossStateAreaVisible();
	}

	private void OnMechaSwitchMusic()
	{
		RefreshMusicTitle();
		RefreshMusicPlayState();
	}

	private void OnMechaMusicEnableStateChanged(bool isEnable)
	{
		RefreshMusicPlayState();
		RefreshMusicVisible();
		RefreshFightVisible();
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowOrShowing || !Controller.CheckIsEnable() || actionType != InputDistributeDefine.EActionType.Press)
		{
			return;
		}
		switch (actionName)
		{
		case "载具音乐上一首":
			OnClickMusicBtnPrev();
			break;
		case "载具音乐下一首":
			OnClickMusicBtnNext();
			break;
		case "载具音乐播放暂停":
		{
			UUIExtendToggle componentIfValid = GetComponentIfValid<UUIExtendToggle>(4);
			if (componentIfValid != null)
			{
				bool flag = (int)componentIfValid.GetToggleState() == 1;
				componentIfValid.SetToggleState((EToggleState)(!flag), true, false, false);
			}
			break;
		}
		}
	}

	private void OnClickMusicTitleButton()
	{
		ResetAlpha();
		Controller.OpenMusicPlayerView();
	}

	private void OnClickMusicBtnPrev()
	{
		ResetAlpha();
		Controller.QuickPlayMusic(isNext: false);
	}

	private void OnClickMusicBtnNext()
	{
		ResetAlpha();
		Controller.QuickPlayMusic();
	}

	private void OnMusicTogPlayStateChanged(EToggleState state)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		ResetAlpha();
		if (!Controller.CheckIsEnable())
		{
			RefreshMusicPlayState();
			return;
		}
		bool flag = (int)state == 1;
		if (Model.GetCurPlayMusicId() > 0)
		{
			if (!Model.GetIsPause() != flag)
			{
				if (flag)
				{
					Controller.ResumeMusic();
				}
				else
				{
					Controller.PauseMusic();
				}
			}
		}
		else
		{
			Controller.QuickPlayMusic();
		}
		RefreshPlayAnim(flag);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyNodeVisible();
	}

	private void OnInputCombineButton(bool isPress)
	{
		RefreshKeyNodeVisible();
	}

	private void ListenMechaTags()
	{
		ClearMechaTags();
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null || curRoleData.CreatureDataComponent?.IsMecha() != true)
		{
			SprintColorState = false;
			return;
		}
		TagComp = curRoleData.GameplayTagComponent;
		if (TagComp != null)
		{
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"], OnHudVisibleTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"], OnShootTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"], OnShootTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.探索模式"], OnColorModeTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.歼灭模式"], OnColorModeTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"], OnSprintTagChanged);
			RefreshHudVisible();
			RefreshFightVisible();
			RefreshShootVisible();
			RefreshColorModeAnim();
			RefreshSprintColorAnim();
		}
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(tagId, callback.Invoke);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void ClearMechaTags()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		TagComp = null;
	}

	private void OnHudVisibleTagChanged(int tagId, bool tagExist)
	{
		RefreshHudVisible();
	}

	private void OnFightTagChanged(int tagId, bool tagExist)
	{
		RefreshFightVisible();
	}

	private void OnShootTagChanged(int tagId, bool tagExist)
	{
		IsShootTagDirty = true;
	}

	private void OnColorModeTagChanged(int tagId, bool tagExist)
	{
		RefreshColorModeAnim();
	}

	private void OnSprintTagChanged(int tagId, bool tagExist)
	{
		RefreshSprintColorAnim();
	}

	private void RefreshBossStateAreaVisible()
	{
		bool bVisible = BattleUiModel.Instance.GetBossStateAreaType() >= EBossStateAreaType.MechaMusicPlayer;
		SetVisible(1, bVisible);
	}

	private void RefreshMusicVisible()
	{
		SetVisible(2, Model.IsEnable);
	}

	private void RefreshHudVisible()
	{
		BaseTagComponent? tagComp = TagComp;
		bool bVisible = tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"]);
		SetVisible(3, bVisible);
	}

	private void RefreshFightVisible()
	{
		bool flag = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]) ?? false;
		if (Controller.IsInMecha)
		{
			SetVisible(4, Controller.FightMusicEnable);
		}
		else
		{
			SetVisible(4, !flag);
		}
	}

	private void RefreshShootVisible()
	{
		bool flag = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"]) ?? false;
		bool flag2 = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"]) ?? false;
		SetVisible(5, !flag && !flag2);
		IsShootTagDirty = false;
	}

	private EColorModeState GetColorModeStateByTag()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.歼灭模式"]))
		{
			return EColorModeState.Ann;
		}
		BaseTagComponent? tagComp2 = TagComp;
		if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.探索模式"]))
		{
			return EColorModeState.Explore;
		}
		return EColorModeState.None;
	}

	private void RefreshColorModeAnim(bool force = false)
	{
		EColorModeState colorModeStateByTag = GetColorModeStateByTag();
		if (colorModeStateByTag != EColorModeState.None && (ColorModeState != colorModeStateByTag || force))
		{
			EColorModeState colorModeState = ColorModeState;
			ColorModeState = colorModeStateByTag;
			switch (colorModeStateByTag)
			{
			case EColorModeState.Explore:
				StopTweenAnim(13);
				StopTweenAnim(14);
				PlayTweenAnim((colorModeState == EColorModeState.Ann) ? 15 : 12);
				break;
			case EColorModeState.Ann:
				StopTweenAnim(12);
				StopTweenAnim(15);
				PlayTweenAnim((colorModeState == EColorModeState.Explore) ? 14 : 13);
				break;
			}
		}
	}

	private void RefreshSprintColorAnim(bool force = false)
	{
		bool flag = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"]) ?? false;
		if (SprintColorState != flag || force)
		{
			SprintColorState = flag;
			if (flag)
			{
				StopTweenAnim(17);
				PlayTweenAnim(16);
			}
			else
			{
				StopTweenAnim(16);
				PlayTweenAnim(17);
			}
		}
	}

	private void RefreshMusicTitle()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		UUIText? musicTitleText = MusicTitleText;
		if (musicTitleText == null || !((UnrealObject)musicTitleText).IsValid())
		{
			return;
		}
		int curPlayMusicId = Model.GetCurPlayMusicId();
		if (curPlayMusicId > 0)
		{
			Nullable config = ConfigPhonographMusicById.GetConfig(curPlayMusicId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhonographMusic valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string text = (string)obj;
			MusicTitleText.ShowTextNew(text);
		}
		else
		{
			MusicTitleText.SetText(string.Empty, true);
		}
		ResetMusicTitleScroll();
	}

	private void RefreshMusicPlayState()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (Model.GetCurPlayMusicId() > 0)
		{
			flag = !Model.GetIsPause() && Model.IsEnable;
		}
		UUIExtendToggle? componentIfValid = GetComponentIfValid<UUIExtendToggle>(4);
		if (componentIfValid != null)
		{
			componentIfValid.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		RefreshPlayAnim(flag);
	}

	private void RefreshPlayAnim(bool isPlaying)
	{
		if (PlayAnimPlaying != isPlaying)
		{
			PlayAnimPlaying = isPlaying;
			if (isPlaying)
			{
				StopTweenAnim(9);
				PlayTweenAnim(8);
			}
			else
			{
				StopTweenAnim(8);
				PlayTweenAnim(9);
			}
		}
	}

	private void InitTweenAnim(int componentType)
	{
		UUIItem componentIfValid = GetComponentIfValid<UUIItem>(componentType);
		if (componentIfValid != null)
		{
			AActor owner = ((UActorComponent)componentIfValid).GetOwner();
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				TweenAnimPlayer.InitTweenAnim(componentType, componentIfValid);
			}
		}
	}

	private void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	private void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer.StopTweenAnim(componentType);
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAnimAsync_003Ed__87))]
	public UniTask PlayTweenAnimAsync(int componentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAnimAsync_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentType = componentType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAnimAsync_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetMusicTitleScroll()
	{
		MusicTitleScrollState = EScrollState.Begin;
		MusicTitleScrollTime = MusicTitleScrollBeginTime;
		MusicTitleTextCurX = 0f;
		UUIText? musicTitleText = MusicTitleText;
		if (musicTitleText != null)
		{
			((UUIItem)musicTitleText).SetAnchorOffsetX(0f);
		}
	}

	private void TickMusicTitleScroll(float delta)
	{
		UUIText? musicTitleText = MusicTitleText;
		if (musicTitleText == null || !((UnrealObject)musicTitleText).IsValid())
		{
			return;
		}
		switch (MusicTitleScrollState)
		{
		case EScrollState.Begin:
			MusicTitleScrollTime -= delta;
			if (MusicTitleScrollTime <= 0f)
			{
				MusicTitleScrollTime = MusicTitleScrollEndTime;
				MusicTitleTextWidth = ((UUIItem)MusicTitleText).GetWidth();
				if (MusicTitleTextWidth > MusicTitleViewWidth)
				{
					MusicTitleScrollState = EScrollState.Scrolling;
					MusicTitleTextCurX = 0f;
				}
				else
				{
					MusicTitleScrollState = EScrollState.NoScroll;
				}
			}
			break;
		case EScrollState.Scrolling:
		{
			MusicTitleTextCurX -= delta * MusicTitleScrollSpeed;
			float num = MusicTitleViewWidth - MusicTitleTextWidth;
			if (MusicTitleTextCurX <= num)
			{
				MusicTitleTextCurX = num;
				MusicTitleScrollState = EScrollState.End;
			}
			((UUIItem)MusicTitleText).SetAnchorOffsetX(MusicTitleTextCurX);
			break;
		}
		case EScrollState.End:
			MusicTitleScrollTime -= delta;
			if (MusicTitleScrollTime <= 0f)
			{
				MusicTitleScrollTime = MusicTitleScrollBeginTime;
				MusicTitleScrollState = EScrollState.Begin;
				((UUIItem)MusicTitleText).SetAnchorOffsetX(0f);
			}
			break;
		}
	}

	private void ResetAlpha(bool force = false)
	{
		AlphaTimeCountdown = 5000f;
		IsEnableAlphaUpdate = true;
		if (force)
		{
			AlphaMachine.Init(NormalAlpha, 300f);
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(NormalAlpha);
			}
		}
		else
		{
			AlphaMachine.SetTargetPercent(NormalAlpha);
		}
	}

	private void TickAlpha(float delta)
	{
		if (!IsEnableAlphaUpdate)
		{
			return;
		}
		if (AlphaTimeCountdown >= 0f)
		{
			AlphaTimeCountdown -= delta;
			if (AlphaTimeCountdown <= 0f)
			{
				AlphaTimeCountdown = -1f;
				AlphaMachine.SetTargetPercent(IdleAlpha);
			}
		}
		if (AlphaMachine.Update(delta))
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(AlphaMachine.GetCurPercent());
			}
		}
	}

	private void TickShootVisible()
	{
		if (IsShootTagDirty)
		{
			RefreshShootVisible();
		}
	}

	private void ApplyTouchUiEditData()
	{
		TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(ECommonTouchUiEditGroup.Mecha, this, "UiItem_MechaMusicPlayerEdit");
	}

	private void OnTouchUiEditSave(ECommonTouchUiEditGroup group)
	{
		if (group == ECommonTouchUiEditGroup.Mecha)
		{
			ApplyTouchUiEditData();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__95))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
