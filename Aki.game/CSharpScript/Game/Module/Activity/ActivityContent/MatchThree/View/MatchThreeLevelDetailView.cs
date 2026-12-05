using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeLevelDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDifficultyTabsAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeLevelDetailView _003C_003E4__this;

		private int _003CnormalLevelId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailView matchThreeLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0183;
					}
					_003CnormalLevelId_003E5__2 = matchThreeLevelDetailView.ViewModel?.ChapterData.NormalLevelId ?? 0;
					UUIExtendToggle? extendToggle = matchThreeLevelDetailView.GetExtendToggle(2);
					AActor val2 = ((extendToggle != null) ? ((UActorComponent)extendToggle).GetOwner() : null);
					if (val2 == null)
					{
						goto IL_00e2;
					}
					matchThreeLevelDetailView.EasyTab = new MatchThreeDifficultyTabItem();
					matchThreeLevelDetailView.EasyTab.GridIndex = 0;
					matchThreeLevelDetailView.EasyTab.SetNormalLevelId(_003CnormalLevelId_003E5__2);
					val3 = matchThreeLevelDetailView.EasyTab.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDifficultyTabsAsync_003Ed__12>(ref val, ref this);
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
				goto IL_00e2;
				IL_0183:
				val.GetResult();
				goto end_IL_000e;
				IL_00e2:
				UUIExtendToggle? extendToggle2 = matchThreeLevelDetailView.GetExtendToggle(14);
				AActor val4 = ((extendToggle2 != null) ? ((UActorComponent)extendToggle2).GetOwner() : null);
				if (val4 != null)
				{
					matchThreeLevelDetailView.HardTab = new MatchThreeDifficultyTabItem();
					matchThreeLevelDetailView.HardTab.GridIndex = 1;
					matchThreeLevelDetailView.HardTab.SetNormalLevelId(_003CnormalLevelId_003E5__2);
					val3 = matchThreeLevelDetailView.HardTab.CreateThenShowByActorAsync(val4);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDifficultyTabsAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0183;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndPlayRoleSpine_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public USpineSkeletonAnimationComponent spine;

		public MatchThreeRole roleConfig;

		public Func<int> nextSerial;

		public MatchThreeLevelDetailView _003C_003E4__this;

		public Func<int> currentSerial;

		private int _003Cserial_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailView matchThreeLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (spine != null && !string.IsNullOrEmpty(roleConfig.SpineAtlasPath) && !string.IsNullOrEmpty(roleConfig.SpineSkeletonDataPath))
				{
					_003Cserial_003E5__2 = nextSerial();
					UniTask val2 = matchThreeLevelDetailView.SetSpineAssetByPath(roleConfig.SpineAtlasPath, roleConfig.SpineSkeletonDataPath, spine);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAndPlayRoleSpine_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				goto end_IL_000e;
				IL_00c9:
				val.GetResult();
				if (_003Cserial_003E5__2 == currentSerial() && ((UnrealObject)spine).IsValid())
				{
					spine.SetTimeScale(1f);
					spine.SetAnimation(0, "idle", true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailView matchThreeLevelDetailView = _003C_003E4__this;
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
						goto IL_01ad;
					}
					matchThreeLevelDetailView.ViewModel = matchThreeLevelDetailView.OpenParam as MatchThreeLevelDetailViewModel;
					matchThreeLevelDetailView.ActivityData = ActivityMatchThreeController.Instance.GetMatchThreeData();
					matchThreeLevelDetailView.CaptionItem = new PopupCaptionItem(matchThreeLevelDetailView.GetItem(0));
					matchThreeLevelDetailView.CaptionItem.SetCloseCallBack(matchThreeLevelDetailView.OnClickClose);
					matchThreeLevelDetailView.CaptionItem.SetHelpBtnActive(state: true);
					matchThreeLevelDetailView.CaptionItem.SetHelpCallBack(matchThreeLevelDetailView.OnClickHelp);
					if (matchThreeLevelDetailView.ActivityData != null)
					{
						matchThreeLevelDetailView.CaptionItem.SetTitle(matchThreeLevelDetailView.ActivityData.GetTitle() ?? string.Empty);
					}
					matchThreeLevelDetailView.TipsPanel = new MatchThreeLevelDetailTipsPanel();
					matchThreeLevelDetailView.TipsPanel.SetConfirmCallback(matchThreeLevelDetailView.OnClickChallenge);
					matchThreeLevelDetailView.TipsPanel.SetLevelDetailCallback(matchThreeLevelDetailView.OnClickPopupInfo);
					val2 = matchThreeLevelDetailView.TipsPanel.CreateThenShowByActorAsync(((UActorComponent)matchThreeLevelDetailView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				val2 = matchThreeLevelDetailView.InitDifficultyTabsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01ad;
				IL_01ad:
				val.GetResult();
				matchThreeLevelDetailView.InitDefaultRole();
				UUIItem? item = matchThreeLevelDetailView.GetItem(17);
				if (item != null)
				{
					item.SetUIActive(false);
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
	private struct _003CRefreshRoleSpine_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeLevelDetailView _003C_003E4__this;

		public MatchThreeRole roleConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.LoadAndPlayRoleSpine(CS_0024_003C_003E8__locals4.GetSpine(9), roleConfig, () => ++CS_0024_003C_003E8__locals4.SpineLoadSerial, () => CS_0024_003C_003E8__locals4.SpineLoadSerial);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpine_003Ed__28>(ref val2, ref this);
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
	private struct _003CRefreshRoleSpineBack_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeLevelDetailView _003C_003E4__this;

		public MatchThreeRole roleConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.LoadAndPlayRoleSpine(CS_0024_003C_003E8__locals4.GetSpine(15), roleConfig, () => ++CS_0024_003C_003E8__locals4.SpineBackLoadSerial, () => CS_0024_003C_003E8__locals4.SpineBackLoadSerial);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpineBack_003Ed__29>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private MatchThreeLevelDetailTipsPanel? TipsPanel;

	private MatchThreeDifficultyTabItem? EasyTab;

	private MatchThreeDifficultyTabItem? HardTab;

	private MatchThreeLevelDetailViewModel? ViewModel;

	private ActivityMatchThreeData? ActivityData;

	private int SpineLoadSerial;

	private int SpineBackLoadSerial;

	private bool IsEnteringChallenge;

	public MatchThreeLevelDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (15, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickSelectRole));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDifficultyTabsAsync_003Ed__12))]
	private UniTask InitDifficultyTabsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDifficultyTabsAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDifficultyTabsAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SetEnteringChallenge(entering: false);
		RefreshAll();
		ActivityMatchThreeController.Instance.TryShowPendingRoleUnlockTips(RefreshSelectRoleRedDot);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
		EventSystem.Instance.Add(EEventName.OnMatchThreeRoleNewRedDotUpdate, (Action)RefreshSelectRoleRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
		EventSystem.Instance.Remove(EEventName.OnMatchThreeRoleNewRedDotUpdate, (Action)RefreshSelectRoleRedDot);
	}

	private void InitDefaultRole()
	{
		if (ViewModel != null && ActivityData != null && (ViewModel.SelectedRoleId <= 0 || !ActivityData.IsRoleUnlocked(ViewModel.SelectedRoleId)))
		{
			ViewModel.SelectedRoleId = ActivityData.ResolvePreferredRoleId(ViewModel.CurrentLevelId);
		}
	}

	private void RefreshAll()
	{
		if (ViewModel != null && ActivityData != null)
		{
			ApplyDefaultDifficulty();
			RefreshDifficultyArea();
			RefreshScore();
			RefreshModeVisual();
			TipsPanel?.Refresh(ViewModel, ActivityData);
			InitDefaultRole();
			RefreshRoleInfo();
			RefreshSelectRoleRedDot();
		}
	}

	private void RefreshSelectRoleRedDot()
	{
		bool uIActive = ActivityData != null && (ActivityData.HasSelectRoleBtnRedDot() || ActivityData.HasAnyNewRoleRedDot());
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void ApplyDefaultDifficulty()
	{
		if (ViewModel != null && ActivityData != null)
		{
			ViewModel.DifficultyIndex = ActivityMatchThreeController.ResolveDefaultDifficultyIndex(ViewModel.ChapterData, ActivityData);
		}
	}

	private void RefreshModeVisual()
	{
		if (ViewModel != null)
		{
			bool isEndless = ViewModel.ChapterData.IsEndless;
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(!isEndless);
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(isEndless);
			}
		}
	}

	private void RefreshDifficultyArea()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || ActivityData == null)
		{
			return;
		}
		bool isEndless = ViewModel.ChapterData.IsEndless;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isEndless);
		}
		if (isEndless)
		{
			return;
		}
		bool flag = ViewModel.ChapterData.LevelIds.Count > 1;
		MatchThreeDifficultyTabItem? hardTab = HardTab;
		if (hardTab != null)
		{
			UUIItem? rootItem = hardTab.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(flag);
			}
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(14);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (!flag && ViewModel.DifficultyIndex > 0)
		{
			ViewModel.DifficultyIndex = 0;
		}
		int normalLevelId = ViewModel.ChapterData.NormalLevelId;
		EasyTab?.SetNormalLevelId(normalLevelId);
		HardTab?.SetNormalLevelId(normalLevelId);
		Nullable levelConfig = ActivityData.GetLevelConfig(normalLevelId);
		if (levelConfig.HasValue && EasyTab != null)
		{
			EasyTab.Refresh(levelConfig.Value, ViewModel.DifficultyIndex == 0, 0);
		}
		int hardLevelId = ViewModel.ChapterData.HardLevelId;
		Nullable val2 = (flag ? ActivityData.GetLevelConfig(hardLevelId) : ((Nullable)null));
		if (val2.HasValue && HardTab != null)
		{
			HardTab.Refresh(val2.Value, ViewModel.DifficultyIndex > 0, 1);
		}
		RefreshDifficultyToggleState();
	}

	private void RefreshDifficultyToggleState()
	{
		if (ViewModel != null)
		{
			bool flag = ViewModel.DifficultyIndex > 0;
			EasyTab?.SetToggleActive(!flag);
			HardTab?.SetToggleActive(flag);
		}
	}

	public void ChangeDifficultyIndex(int index)
	{
		if (!IsEnteringChallenge && ViewModel != null && ActivityData != null && index >= 0 && index < ViewModel.ChapterData.LevelIds.Count)
		{
			if (index == ViewModel.DifficultyIndex)
			{
				RefreshDifficultyToggleState();
				return;
			}
			ViewModel.DifficultyIndex = index;
			PlaySwitchSequence();
			RefreshDifficultyToggleState();
			TipsPanel?.Refresh(ViewModel, ActivityData);
			InitDefaultRole();
			RefreshRoleInfo();
		}
	}

	private void PlaySwitchSequence()
	{
		UiViewSequence?.StopPrevSequence(needEvent: false, toLastFrame: true);
		PlayOrReplaySequence("Switch");
	}

	private void RefreshScore()
	{
		if (ViewModel == null || ActivityData == null)
		{
			return;
		}
		bool isEndless = ViewModel.ChapterData.IsEndless;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isEndless);
		}
		if (!isEndless)
		{
			return;
		}
		UUIText text = GetText(4);
		if (text != null)
		{
			int endlessBestScore = ActivityData.GetEndlessBestScore(ViewModel.ChapterData);
			if (endlessBestScore > 0)
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_BestRecord", new _003C_003Ez__ReadOnlySingleElementList<object>(endlessBestScore.ToString()));
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_NoRecord");
			}
		}
	}

	private void RefreshRoleInfo()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			Nullable roleConfig = ActivityMatchThreeConfig.Instance.GetRoleConfig(ViewModel.SelectedRoleId);
			if (roleConfig.HasValue)
			{
				RefreshRoleName(roleConfig.Value);
				UniTaskExtensions.Forget(RefreshRoleSpine(roleConfig.Value));
				UniTaskExtensions.Forget(RefreshRoleSpineBack(roleConfig.Value));
				RefreshSkillIcons(roleConfig.Value);
			}
		}
	}

	private void RefreshRoleName(MatchThreeRole roleConfig)
	{
		UUIText text = GetText(10);
		if (text != null)
		{
			if (string.IsNullOrEmpty(roleConfig.Name))
			{
				text.SetText(string.Empty, true);
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, roleConfig.Name);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpine_003Ed__28))]
	private UniTask RefreshRoleSpine(MatchThreeRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpine_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpine_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpineBack_003Ed__29))]
	private UniTask RefreshRoleSpineBack(MatchThreeRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpineBack_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpineBack_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAndPlayRoleSpine_003Ed__30))]
	private UniTask LoadAndPlayRoleSpine(USpineSkeletonAnimationComponent? spine, MatchThreeRole roleConfig, Func<int> nextSerial, Func<int> currentSerial)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAndPlayRoleSpine_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spine = spine;
		obj.roleConfig = roleConfig;
		obj.nextSerial = nextSerial;
		obj.currentSerial = currentSerial;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAndPlayRoleSpine_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSkillIcons(MatchThreeRole roleConfig)
	{
		RefreshOneSkillIcon(7, (roleConfig.SkillsLength > 0) ? roleConfig.Skills(0) : 0);
		RefreshOneSkillIcon(8, (roleConfig.SkillsLength > 1) ? roleConfig.Skills(1) : 0);
	}

	private void RefreshOneSkillIcon(int componentIndex, int skillId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(componentIndex);
		if (sprite == null)
		{
			return;
		}
		Nullable val = ((skillId > 0) ? ActivityMatchThreeConfig.Instance.GetSkillConfig(skillId) : ((Nullable)null));
		if (val.HasValue)
		{
			MatchThreeSkill value = val.Value;
			if (!string.IsNullOrEmpty(value.Icon))
			{
				((UUIItem)sprite).SetUIActive(true);
				value = val.Value;
				SetSpriteByPath(value.Icon, sprite, setSize: false);
				return;
			}
		}
		((UUIItem)sprite).SetUIActive(false);
	}

	private void OnClickSelectRole()
	{
		if (ViewModel != null && !IsEnteringChallenge)
		{
			ActivityData?.MarkSelectRoleBtnRedDotClicked();
			RefreshSelectRoleRedDot();
			ActivityMatchThreeController.Instance.OpenRoleSelect(new MatchThreeRoleSelectViewParams
			{
				Mode = EMatchThreeRolePopupMode.Select,
				ViewModel = ViewModel,
				OnRoleSelected = OnRoleSelectedFromPopup
			});
		}
	}

	private void OnRoleSelectedFromPopup()
	{
		PlaySwitchSequence();
		RefreshRoleInfo();
		RefreshSelectRoleRedDot();
	}

	private void OnClickPopupInfo()
	{
		if (ViewModel != null && !IsEnteringChallenge)
		{
			ActivityMatchThreeController.Instance.OpenPopupInfoByLevel(ViewModel.CurrentLevelId, ViewModel.SelectedRoleId, includeTiles: false);
		}
	}

	private void OnClickChallenge()
	{
		if (ViewModel == null || ActivityData == null || IsEnteringChallenge)
		{
			return;
		}
		if (ViewModel.SelectedRoleId <= 0)
		{
			OnClickSelectRole();
		}
		else
		{
			if (ViewModel.DifficultyIndex > 0 && !ActivityData.CheckChallengeComplete(ViewModel.ChapterData.NormalLevelId))
			{
				return;
			}
			SetEnteringChallenge(entering: true);
			ActivityMatchThreeController.Instance.TryEnterLevel(ViewModel.CurrentLevelId, ViewModel.SelectedRoleId, (bool success) =>
			{
				if (!success && !IsDestroyOrDestroying)
				{
					SetEnteringChallenge(entering: false);
				}
			});
		}
	}

	private void SetEnteringChallenge(bool entering)
	{
		IsEnteringChallenge = entering;
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(entering);
		}
	}

	private void OnClickClose()
	{
		if (!IsEnteringChallenge)
		{
			UiManager.Instance.CloseView(EUiViewName.MatchThreeLevelDetailView);
		}
	}

	private void OnClickHelp()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnteringChallenge)
		{
			ActivityMatchThreeData? activityData = ActivityData;
			if (activityData != null && activityData.LocalConfig.HasValue)
			{
				HelpController instance = HelpController.Instance;
				Activity value = ActivityData.LocalConfig.Value;
				instance.OpenHelpById(value.HelpId);
			}
		}
	}

	private void OnChallengeStateUpdate(int challengeId)
	{
		RefreshAll();
	}
}
