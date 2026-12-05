using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryActivitySubView : ActivitySubViewBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public AnniversaryActivitySubView _003C_003E4__this;

		public int subId;

		internal void _003CInitActivityEnterItemsAsync_003Eb__0(int _)
		{
			_003C_003E4__this.ClickSubEnter((EAnniversarySubId)subId);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public AnniversaryActivitySubView _003C_003E4__this;

		public int cfgId;

		internal void _003CInitAnniversaryWorldRewardItemsAsync_003Eb__0(int _)
		{
			_003C_003E4__this.ClickWorldRewardItem(cfgId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitActivityEnterItemsAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		public int subId;

		public int compId;

		private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

		private AnniversaryActivityEnterItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass31_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.subId = subId;
					UUIItem? item = anniversaryActivitySubView.GetItem(compId);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					AUIBaseActor actor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					_003Citem_003E5__2 = anniversaryActivitySubView.GetAnniversaryActivityEnterItem(_003C_003E8__1.subId);
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync((AActor)(object)actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitActivityEnterItemsAsync_003Ed__31>(ref val2, ref this);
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
				_003Citem_003E5__2.SetClickCallback((int _) =>
				{
					_003C_003E8__1._003C_003E4__this.ClickSubEnter((EAnniversarySubId)_003C_003E8__1.subId);
				});
				anniversaryActivitySubView.ActivityEnterItemMap[(EAnniversarySubId)_003C_003E8__1.subId] = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Citem_003E5__2 = null;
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
	private struct _003CInitAnniversaryWorldRewardItemsAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		public int cfgId;

		public int compId;

		private _003C_003Ec__DisplayClass33_0 _003C_003E8__1;

		private AnniversaryWorldRewardItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass33_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.cfgId = cfgId;
					UUIItem? item = anniversaryActivitySubView.GetItem(compId);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					AUIBaseActor actor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					_003Citem_003E5__2 = new AnniversaryWorldRewardItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync((AActor)(object)actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAnniversaryWorldRewardItemsAsync_003Ed__33>(ref val2, ref this);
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
				_003Citem_003E5__2.SetClickCallback((int _) =>
				{
					_003C_003E8__1._003C_003E4__this.ClickWorldRewardItem(_003C_003E8__1.cfgId);
				});
				anniversaryActivitySubView.WorldRewardItems.Add(_003Citem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Citem_003E5__2 = null;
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
	private struct _003CInitPersonRewardItemAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		private AnniversaryPersonalRewardItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = anniversaryActivitySubView.GetItem(21);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					AUIBaseActor actor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					_003Citem_003E5__2 = new AnniversaryPersonalRewardItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync((AActor)(object)actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPersonRewardItemAsync_003Ed__34>(ref val2, ref this);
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
				_003Citem_003E5__2.SetClickCallback(anniversaryActivitySubView.OnClickRewardItem);
				anniversaryActivitySubView.LastPersonalRewardDisplay = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003COnBeforeHideSelfAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					anniversaryActivitySubView.PendingWorldProgressTextTween = null;
					anniversaryActivitySubView.WorldProgressTextTween.KillTween();
					if (anniversaryActivitySubView.LoopBgmHandle != 0)
					{
						AudioSystem.Instance.ExecuteAction(anniversaryActivitySubView.LoopBgmHandle, (EAudioActionType)0, (Nullable)null);
						anniversaryActivitySubView.LoopBgmHandle = 0;
					}
					anniversaryActivitySubView.ShowRewardProgressDisplay = false;
					anniversaryActivitySubView.SetVisibleRewardProgressDisplay(anniversaryActivitySubView.ShowRewardProgressDisplay);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideSelfAsync_003Ed__24>(ref val, ref this);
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
	private struct _003COnBeforeShowSelfAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					anniversaryActivitySubView.WorldProgressStartSequenceClosed = false;
					ActivityController.Instance.EnableRefreshTimer(TimeUtil.Instance.InverseMillisecond);
					SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.AnniversaryActivity);
					anniversaryActivitySubView.SetVisibleRewardProgressDisplay(anniversaryActivitySubView.ShowRewardProgressDisplay);
					anniversaryActivitySubView.RefreshTaskItemLayout();
					anniversaryActivitySubView.RefreshTimeMachineRedDot();
					anniversaryActivitySubView.LoopBgmHandle = AudioSystem.Instance.PostEvent("map_huodong_2ndanni_main");
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowSelfAsync_003Ed__23>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivitySubView anniversaryActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					anniversaryActivitySubView.PersonalRewardLayout = new GenericLayout<AnniversaryPersonalRewardItem, AnniversaryPersonalRewardItemData>((UUILayoutBase)(object)anniversaryActivitySubView.GetHorizontalLayout(15), anniversaryActivitySubView.CreateRewardItem);
					anniversaryActivitySubView.RewardProgressItemLayout = new GenericLayout<AnniversaryEnterRewardProgressItem, AnniversarySubActivityDataBase>((UUILayoutBase)(object)anniversaryActivitySubView.GetVerticalLayout(24), anniversaryActivitySubView.CreateTaskItem);
					List<UniTask> list = new List<UniTask>();
					IReadOnlyList<WorldProgressCurve> readOnlyList = AnniversaryActivityConfig.Instance.GetWorldProgressCurveHadReward() ?? new List<WorldProgressCurve>();
					for (int i = 0; i < readOnlyList.Count; i++)
					{
						if (i < 3)
						{
							WorldProgressCurve val = readOnlyList[i];
							list.Add(anniversaryActivitySubView.InitAnniversaryWorldRewardItemsAsync(val.Id, 6 + i));
						}
					}
					for (int j = 0; j < 4; j++)
					{
						list.Add(anniversaryActivitySubView.InitActivityEnterItemsAsync(j + 1, 9 + j));
					}
					list.Add(anniversaryActivitySubView.InitPersonRewardItemAsync());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val3, ref this);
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
				anniversaryActivitySubView.BindWorldProgressTextTween();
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

	private const int MAX_WORLD_REWARD_COUNT = 3;

	private const int MAX_SUB_ACTIVITY_ENTER_COUNT = 4;

	private const string LOOP_ANNIVERSARY_ACTIVITY_BGM = "map_huodong_2ndanni_main";

	private const float WORLD_PROGRESS_TEXT_TWEEN_DURATION = 1.25f;

	protected AnniversaryActivityData? AnniversaryData;

	private readonly List<AnniversaryWorldRewardItem> WorldRewardItems = new List<AnniversaryWorldRewardItem>();

	private readonly Dictionary<EAnniversarySubId, AnniversaryActivityEnterItem> ActivityEnterItemMap = new Dictionary<EAnniversarySubId, AnniversaryActivityEnterItem>();

	private readonly FName ParameterName = new FName("percent");

	private readonly FRotator OpenRotation = new FRotator(0f, 180f, 0f);

	private readonly FRotator CloseRotation = new FRotator(0f, 0f, 0f);

	private bool ShowRewardProgressDisplay;

	private GenericLayout<AnniversaryPersonalRewardItem, AnniversaryPersonalRewardItemData>? PersonalRewardLayout;

	private GenericLayout<AnniversaryEnterRewardProgressItem, AnniversarySubActivityDataBase>? RewardProgressItemLayout;

	private AnniversaryPersonalRewardItem? LastPersonalRewardDisplay;

	private readonly LguiFloatTween WorldProgressTextTween = new LguiFloatTween();

	private bool WorldProgressStartSequenceClosed;

	private (float StartPercent, float EndPercent)? PendingWorldProgressTextTween;

	private int LoopBgmHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUIHorizontalLayout)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUITexture)),
			(19, typeof(UUITexture)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIButtonComponent)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIVerticalLayout)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(OnClickTimeMachine)),
			(22, new Action(OnClickPersonalRewardDisplay)),
			(27, new Action(OnClickPersonalRewardDisplay))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAnniversaryActivityRewardUpdate, (Action)RefreshAnniversaryActivityReward);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshActivityRedDot);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)RefreshCrossDay);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAnniversaryActivityRewardUpdate, (Action)RefreshAnniversaryActivityReward);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshActivityRedDot));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)RefreshCrossDay);
	}

	protected override void OnSetData()
	{
		AnniversaryData = ActivityBaseData as AnniversaryActivityData;
		AnniversaryActivityController.Instance.SetCheckedOpenActivity(value: false);
	}

	protected override void OnStart()
	{
		RefreshTitleDeco();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowSelfAsync_003Ed__23))]
	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowSelfAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowSelfAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__24))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		WorldProgressTextTween.Destroy();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName != "Start")
		{
			return;
		}
		IReadOnlyList<AnniversaryEntrance> anniversaryEntranceAll = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceAll();
		if (anniversaryEntranceAll == null)
		{
			return;
		}
		foreach (AnniversaryEntrance item in anniversaryEntranceAll)
		{
			AnniversaryEntrance current = item;
			AnniversarySubActivityDataBase anniversarySubActivityDataBase = AnniversaryData?.GetTargetSubActivityData((EAnniversarySubId)current.Id);
			if (anniversarySubActivityDataBase != null && anniversarySubActivityDataBase.NeedPlayUnlockSequence() && ActivityEnterItemMap.TryGetValue((EAnniversarySubId)current.Id, out AnniversaryActivityEnterItem value))
			{
				UniTaskExtensions.Forget(value.PlayUnlockSequence());
			}
		}
	}

	protected override void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName != "Start"))
		{
			WorldProgressStartSequenceClosed = true;
			TryPlayPendingWorldProgressTextTween();
		}
	}

	private AnniversaryPersonalRewardItem CreateRewardItem()
	{
		AnniversaryPersonalRewardItem anniversaryPersonalRewardItem = new AnniversaryPersonalRewardItem();
		anniversaryPersonalRewardItem.SetClickCallback(OnClickRewardItem);
		return anniversaryPersonalRewardItem;
	}

	private AnniversaryEnterRewardProgressItem CreateTaskItem()
	{
		return new AnniversaryEnterRewardProgressItem();
	}

	[AsyncStateMachine(typeof(_003CInitActivityEnterItemsAsync_003Ed__31))]
	private UniTask InitActivityEnterItemsAsync(int subId, int compId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitActivityEnterItemsAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subId = subId;
		obj.compId = compId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitActivityEnterItemsAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AnniversaryActivityEnterItem GetAnniversaryActivityEnterItem(int subId)
	{
		return (EAnniversarySubId)subId switch
		{
			EAnniversarySubId.AnniversaryGift => new AnniversarySubActivityAnniversaryGiftUiItem(), 
			EAnniversarySubId.Pinball => new AnniversarySubActivityPinballUiItem(), 
			EAnniversarySubId.WuWuPack => new AnniversarySubActivityWuWuPackUiItem(), 
			EAnniversarySubId.DangoRun => new AnniversarySubActivityDangoRunUiItem(), 
			_ => new AnniversaryActivityEnterItem(), 
		};
	}

	[AsyncStateMachine(typeof(_003CInitAnniversaryWorldRewardItemsAsync_003Ed__33))]
	private UniTask InitAnniversaryWorldRewardItemsAsync(int cfgId, int compId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAnniversaryWorldRewardItemsAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cfgId = cfgId;
		obj.compId = compId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAnniversaryWorldRewardItemsAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPersonRewardItemAsync_003Ed__34))]
	private UniTask InitPersonRewardItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPersonRewardItemAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPersonRewardItemAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		if (AnniversaryData != null)
		{
			RefreshActivityTime();
			RefreshWorldProgress();
			RefreshPersonalProgress();
			RefreshWorldProgressRewards();
			RefreshPersonalRewards();
			RefreshSubActivityButtons();
		}
	}

	private void RefreshTitleDeco()
	{
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		string resourceId = "T_AnniversaryCelebrationLogo_EN";
		if (!(packageLanguage == "zh-Hans"))
		{
			if (packageLanguage == "en")
			{
				resourceId = "T_AnniversaryCelebrationLogo_EN";
			}
		}
		else
		{
			resourceId = "T_AnniversaryCelebrationLogo_CN";
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		TrySetTextureByPath(resourcePath, GetTexture(0));
	}

	protected override void OnTimer(float gap)
	{
		RefreshActivityTime();
		RefreshSubActivityTips();
	}

	private void OnClickRewardItem(int cfgId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (AnniversaryData == null)
		{
			return;
		}
		if (AnniversaryData.TargetPersonalCanReceive(cfgId))
		{
			AnniversaryActivityController.Instance.RequestThemePersonalScore(AnniversaryData);
			return;
		}
		Nullable personProgressCurveById = AnniversaryActivityConfig.Instance.GetPersonProgressCurveById(cfgId);
		if (personProgressCurveById.HasValue)
		{
			PersonProgressCurve value = personProgressCurveById.Value;
			int motorPreviewId = value.MotorPreviewId;
			value = personProgressCurveById.Value;
			OpenRewardPreviewView(motorPreviewId, value.DropId);
		}
	}

	private void OpenDropRewardItemTips(int dropId)
	{
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(dropId);
		if (dropPackagePreview == null || dropPackagePreview.Count == 0)
		{
			return;
		}
		using Dictionary<int, int>.Enumerator enumerator = dropPackagePreview.GetEnumerator();
		if (enumerator.MoveNext())
		{
			int key = enumerator.Current.Key;
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(key);
			if (itemConfigData != null && itemConfigData.ItemType == InventoryDefine.EItemType.Ornament)
			{
				RoleController.Instance.OpenOrnamentPreviewView(key, null);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(key);
			}
		}
	}

	private void RefreshActivityTime()
	{
		if (ActivityBaseData != null)
		{
			(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
			bool item = timeVisibleAndRemainTime.Item1;
			string item2 = timeVisibleAndRemainTime.Item2;
			UUIText text = GetText(1);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(item);
				text.SetText(item2, true);
			}
		}
	}

	private void BindWorldProgressTextTween()
	{
		WorldProgressTextTween.BindUpdateTween(OnWorldProgressTextTweenUpdate);
		WorldProgressTextTween.BindCompleteTween(OnWorldProgressTextTweenComplete);
	}

	private void OnWorldProgressTextTweenUpdate(float value)
	{
		SetWorldProgressTextPercentRaw(value);
	}

	private void OnWorldProgressTextTweenComplete()
	{
		AnniversaryData?.MarkWorldProgressNumberTweenPlayedToday();
	}

	private void SetWorldProgressTextPercentRaw(float percentRaw)
	{
		UUIText text = GetText(2);
		if (text != null)
		{
			string text2 = (percentRaw / 100f).ToString("F1");
			text.SetText(text2 + "%", true);
		}
	}

	private float GetPreviousWorldProgressPercent(int worldProgressId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (worldProgressId <= 0)
		{
			return 0f;
		}
		IReadOnlyList<WorldProgressCurve> worldProgressCurveAll = AnniversaryActivityConfig.Instance.GetWorldProgressCurveAll();
		if (worldProgressCurveAll == null)
		{
			return 0f;
		}
		int num = -1;
		int num2 = 0;
		foreach (WorldProgressCurve item in worldProgressCurveAll)
		{
			WorldProgressCurve current = item;
			if (current.Id < worldProgressId && current.Id > num)
			{
				num = current.Id;
				num2 = current.Percent;
			}
		}
		return num2;
	}

	private void TryPlayPendingWorldProgressTextTween()
	{
		if (!PendingWorldProgressTextTween.HasValue || !WorldProgressStartSequenceClosed)
		{
			return;
		}
		if (AnniversaryData == null || !AnniversaryData.NeedPlayWorldProgressNumberTweenToday())
		{
			float item = PendingWorldProgressTextTween.Value.EndPercent;
			PendingWorldProgressTextTween = null;
			SetWorldProgressTextPercentRaw(item);
			return;
		}
		float item2 = PendingWorldProgressTextTween.Value.StartPercent;
		float item3 = PendingWorldProgressTextTween.Value.EndPercent;
		PendingWorldProgressTextTween = null;
		if (item2 != item3)
		{
			WorldProgressTextTween.PlayTween(item2, item3, 1.25f);
		}
	}

	private void RefreshWorldProgress()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if (AnniversaryData == null || GetText(2) == null)
		{
			return;
		}
		int worldCurProgressId = AnniversaryData.GetWorldCurProgressId();
		Nullable worldProgressCurveById = AnniversaryActivityConfig.Instance.GetWorldProgressCurveById(worldCurProgressId);
		int num;
		WorldProgressCurve val;
		if (!worldProgressCurveById.HasValue)
		{
			num = 0;
		}
		else
		{
			val = worldProgressCurveById.Value;
			num = val.Percent;
		}
		int num2 = num;
		float previousWorldProgressPercent = GetPreviousWorldProgressPercent(worldCurProgressId);
		WorldProgressTextTween.KillTween();
		bool flag = AnniversaryData.NeedPlayWorldProgressNumberTweenToday();
		bool flag2 = AnniversaryData.IsPreviousProgressFull();
		if ((!flag || previousWorldProgressPercent == (float)num2) | flag2)
		{
			PendingWorldProgressTextTween = null;
			SetWorldProgressTextPercentRaw(num2);
			if (flag2 & flag)
			{
				AnniversaryData.MarkWorldProgressNumberTweenPlayedToday();
			}
		}
		else
		{
			SetWorldProgressTextPercentRaw(previousWorldProgressPercent);
			PendingWorldProgressTextTween = (previousWorldProgressPercent, num2);
			TryPlayPendingWorldProgressTextTween();
		}
		IReadOnlyList<WorldProgressCurve> worldProgressCurveHadReward = AnniversaryActivityConfig.Instance.GetWorldProgressCurveHadReward();
		if (worldProgressCurveHadReward == null || worldProgressCurveHadReward.Count == 0)
		{
			return;
		}
		int num3 = num2;
		int num4 = 0;
		for (int i = 0; i < 3; i++)
		{
			int num5 = 10000;
			if (i < worldProgressCurveHadReward.Count)
			{
				val = worldProgressCurveHadReward[i];
				num5 = val.Percent;
			}
			float val2 = 0f;
			if (num3 >= num5)
			{
				val2 = 1f;
			}
			else if (num5 > num4)
			{
				val2 = (float)(num3 - num4) / (float)(num5 - num4);
			}
			float num6 = Math.Max(0f, Math.Min(val2, 1f));
			UUITexture? texture = GetTexture(3 + i);
			if (texture != null)
			{
				texture.SetFillAmount(num6);
			}
			UUITexture? texture2 = GetTexture(18 + i);
			if (texture2 != null)
			{
				((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(ParameterName, num6);
			}
			num4 = num5;
		}
	}

	private void RefreshPersonalProgress()
	{
		int num = AnniversaryData?.GetPersonalCurProgress() ?? 0;
		UUIText? text = GetText(14);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}

	private void RefreshWorldProgressRewards()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (AnniversaryData != null)
		{
			IReadOnlyList<WorldProgressCurve> readOnlyList = AnniversaryActivityConfig.Instance.GetWorldProgressCurveHadReward() ?? new List<WorldProgressCurve>();
			int worldCurProgressId = AnniversaryData.GetWorldCurProgressId();
			List<int> worldRewardIds = AnniversaryData.GetWorldRewardIds();
			for (int i = 0; i < WorldRewardItems.Count; i++)
			{
				AnniversaryWorldRewardItem anniversaryWorldRewardItem = WorldRewardItems[i];
				WorldProgressCurve val = readOnlyList[i];
				bool flag = worldCurProgressId >= val.Id;
				bool flag2 = worldRewardIds.Contains(val.Id);
				EAnniversaryProgressRewardState value = (flag ? ((!flag2) ? EAnniversaryProgressRewardState.CanReceive : EAnniversaryProgressRewardState.Rewarded) : EAnniversaryProgressRewardState.Lock);
				AnniversaryWorldRewardItemData data = new AnniversaryWorldRewardItemData
				{
					CfgId = val.Id,
					State = value
				};
				anniversaryWorldRewardItem.Refresh(data, isSelected: false, i);
			}
		}
	}

	private void RefreshPersonalRewards()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (AnniversaryData == null)
		{
			return;
		}
		IReadOnlyList<PersonProgressCurve> personProgressCurveAll = AnniversaryActivityConfig.Instance.GetPersonProgressCurveAll();
		if (personProgressCurveAll == null || personProgressCurveAll.Count == 0)
		{
			return;
		}
		List<int> personalRewardIds = AnniversaryData.GetPersonalRewardIds();
		int personalCurProgress = AnniversaryData.GetPersonalCurProgress();
		int num = 0;
		List<AnniversaryPersonalRewardItemData> list = new List<AnniversaryPersonalRewardItemData>();
		for (int i = 0; i < personProgressCurveAll.Count; i++)
		{
			PersonProgressCurve val = personProgressCurveAll[i];
			Nullable personProgressCurveById = AnniversaryActivityConfig.Instance.GetPersonProgressCurveById(val.Id);
			if (!personProgressCurveById.HasValue)
			{
				continue;
			}
			bool flag = personalRewardIds.Contains(val.Id);
			EAnniversaryProgressRewardState value = EAnniversaryProgressRewardState.Lock;
			PersonProgressCurve value2;
			if (flag)
			{
				value = EAnniversaryProgressRewardState.Rewarded;
			}
			else
			{
				value2 = personProgressCurveById.Value;
				if (personalCurProgress >= value2.Progress)
				{
					value = EAnniversaryProgressRewardState.CanReceive;
				}
			}
			value2 = personProgressCurveById.Value;
			float curProgress;
			if (personalCurProgress >= value2.Progress)
			{
				curProgress = 1f;
			}
			else
			{
				float num2 = personalCurProgress - num;
				value2 = personProgressCurveById.Value;
				curProgress = num2 / (float)(value2.Progress - num);
			}
			AnniversaryPersonalRewardItemData anniversaryPersonalRewardItemData = new AnniversaryPersonalRewardItemData
			{
				CfgId = val.Id,
				State = value,
				CurProgress = curProgress
			};
			if (i == personProgressCurveAll.Count - 1)
			{
				LastPersonalRewardDisplay?.Refresh(anniversaryPersonalRewardItemData, isSelected: false, i);
				break;
			}
			list.Add(anniversaryPersonalRewardItemData);
			value2 = personProgressCurveById.Value;
			num = value2.Progress;
		}
		PersonalRewardLayout?.RefreshByData(list);
	}

	private void RefreshSubActivityButtons()
	{
		if (AnniversaryData == null)
		{
			return;
		}
		foreach (KeyValuePair<EAnniversarySubId, AnniversaryActivityEnterItem> item in ActivityEnterItemMap)
		{
			AnniversarySubActivityDataBase targetSubActivityData = AnniversaryData.GetTargetSubActivityData(item.Key);
			if (targetSubActivityData != null)
			{
				item.Value.Refresh(targetSubActivityData);
			}
		}
	}

	private void RefreshSubActivityTips()
	{
		if (AnniversaryData == null)
		{
			return;
		}
		foreach (KeyValuePair<EAnniversarySubId, AnniversaryActivityEnterItem> item in ActivityEnterItemMap)
		{
			item.Value?.OnTipsTimerTick();
		}
	}

	private void OnClickTimeMachine()
	{
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(108400002);
		if (activityById == null || !activityById.IsUnLock())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Activity_Anniversary2_Lock");
		}
		else
		{
			ActivityController.Instance.OpenActivityById(108400002);
		}
	}

	private void OnClickPersonalRewardDisplay()
	{
		ShowRewardProgressDisplay = !ShowRewardProgressDisplay;
		SetVisibleRewardProgressDisplay(ShowRewardProgressDisplay);
	}

	private void SetVisibleRewardProgressDisplay(bool visible)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		FRotator val = (visible ? OpenRotation : CloseRotation);
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIRelativeRotation(ref val);
			}
		}
		if (visible)
		{
			RefreshTaskItemLayout();
		}
	}

	private void RefreshCrossDay()
	{
		if (AnniversaryData != null && !AnniversaryData.IsPreviousProgressFull() && !AnniversaryData.IsCurrentProgressFull())
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
			return;
		}
		RefreshWorldProgress();
		RefreshWorldProgressRewards();
		RefreshPersonalRewards();
		RefreshPersonalProgress();
	}

	private void RefreshAnniversaryActivityReward()
	{
		RefreshWorldProgressRewards();
		RefreshPersonalRewards();
		RefreshPersonalProgress();
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		RefreshAnniversaryActivityReward();
	}

	private void OnRefreshActivityRedDot(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (id == 108400002)
		{
			RefreshTimeMachineRedDot();
			return;
		}
		foreach (KeyValuePair<EAnniversarySubId, AnniversaryActivityEnterItem> item in ActivityEnterItemMap)
		{
			Nullable anniversaryEntranceById = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceById((int)item.Key);
			if (anniversaryEntranceById.HasValue)
			{
				AnniversaryEntrance value = anniversaryEntranceById.Value;
				if (value.ActivityId == id)
				{
					item.Value?.RefreshRedDotItem();
					item.Value?.RefreshFinished();
				}
			}
		}
	}

	private void ClickWorldRewardItem(int id)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = AnniversaryData?.GetWorldCanReceiveRewardIds();
		if (list != null && list.Contains(id))
		{
			if (AnniversaryData != null)
			{
				AnniversaryActivityController.Instance.RequestThemeWorldScore(AnniversaryData);
			}
			return;
		}
		Nullable worldProgressCurveById = AnniversaryActivityConfig.Instance.GetWorldProgressCurveById(id);
		if (worldProgressCurveById.HasValue)
		{
			WorldProgressCurve value = worldProgressCurveById.Value;
			int motorPreviewId = value.MotorPreviewId;
			value = worldProgressCurveById.Value;
			OpenRewardPreviewView(motorPreviewId, value.DropId);
		}
	}

	private void OpenRewardPreviewView(int motorPreviewId, int dropId)
	{
		if (motorPreviewId > 0)
		{
			MotorcycleDiyController.Instance?.OpenMotorGeneralPreviewView(motorPreviewId);
		}
		else if (dropId > 0)
		{
			OpenDropRewardItemTips(dropId);
		}
	}

	private void ClickSubEnter(EAnniversarySubId id)
	{
		if (AnniversaryData == null)
		{
			return;
		}
		AnniversarySubActivityDataBase targetSubActivityData = AnniversaryData.GetTargetSubActivityData(id);
		if (targetSubActivityData != null)
		{
			switch (targetSubActivityData.GetCurrentState())
			{
			case EAnniversaryActivityState.Lock:
				ScrollingTipsController.Instance.ShowTipsByTextId("Activity_Anniversary2_Lock");
				break;
			case EAnniversaryActivityState.Close:
				ScrollingTipsController.Instance.ShowTipsByTextId("Activity_Anniversary2_Finish");
				break;
			default:
				targetSubActivityData.FirstClickOpenView();
				break;
			}
		}
	}

	private void RefreshTaskItemLayout()
	{
		if (AnniversaryData == null)
		{
			return;
		}
		List<AnniversarySubActivityDataBase> list = new List<AnniversarySubActivityDataBase>();
		for (int i = 1; i <= 4; i++)
		{
			AnniversarySubActivityDataBase targetSubActivityData = AnniversaryData.GetTargetSubActivityData((EAnniversarySubId)i);
			if (targetSubActivityData != null)
			{
				list.Add(targetSubActivityData);
			}
		}
		RewardProgressItemLayout?.RefreshByData(list);
	}

	private void RefreshTimeMachineRedDot()
	{
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(108400002);
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(activityById?.RedPointShowState ?? false);
		}
	}

	public AnniversaryActivitySubView()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
	}
}
