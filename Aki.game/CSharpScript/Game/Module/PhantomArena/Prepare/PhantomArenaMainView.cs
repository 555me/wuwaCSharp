using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public class PhantomArenaMainView(UiViewInfo viewInfo) : PhantomArenaRootViewBase<PhantomArenaMainViewModel>(viewInfo)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int ContentItem = 1;

		public const int LightTextureA = 2;

		public const int SwitchItem = 3;

		public const int FrameItem = 4;

		public const int LightTextureB = 5;

		public const int RoleRootItem = 6;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshRoleTexture_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass21_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass21_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshRoleTextureAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRoleTexture_003Eb__0_003Ed>(ref val2, ref this);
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
					if (obj.bPlayAnim)
					{
						obj._003C_003E4__this.PlayRoleTextureChangeAnim();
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

		public PhantomArenaMainView _003C_003E4__this;

		public bool bPlayAnim;

		[AsyncStateMachine(typeof(_003C_003CRefreshRoleTexture_003Eb__0_003Ed))]
		internal UniTask _003CRefreshRoleTexture_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshRoleTexture_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshRoleTexture_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMainView phantomArenaMainView = _003C_003E4__this;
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
						goto IL_017d;
					}
					val2 = ((PhantomArenaRootViewBase<PhantomArenaMainViewModel>)phantomArenaMainView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				phantomArenaMainView.SwitchItem = new PhantomArenaMainViewSwitchItem();
				phantomArenaMainView.CaptionItem = new PopupCaptionItem();
				phantomArenaMainView.CaptionItem.SetCloseCallBack(phantomArenaMainView.OnBackBtnClick);
				phantomArenaMainView.SequencePlayer = new LevelSequencePlayer(phantomArenaMainView.GetRootItem());
				phantomArenaMainView.SequencePlayer.BindSequenceStartEvent(phantomArenaMainView.OnSeqStart);
				phantomArenaMainView.SequencePlayer.BindSequenceCloseEvent(phantomArenaMainView.OnSeqEnd);
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					phantomArenaMainView.SwitchItem.CreateByActorAsync(((UActorComponent)phantomArenaMainView.GetItem(3)).GetOwner()),
					phantomArenaMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaMainView.GetItem(0)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_017d;
				IL_017d:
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
	private struct _003CRefreshRoleTextureAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMainView _003C_003E4__this;

		private int _003CnewTextureCardRoleId_003E5__2;

		private PhantomArenaMainViewRoleSpineItem _003CroleSpineItem_003E5__3;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMainView phantomArenaMainView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val2;
				Awaiter val;
				UniTask val3;
				AActor result;
				switch (num)
				{
				default:
					_003CnewTextureCardRoleId_003E5__2 = phantomArenaMainView.ViewModel.TextureCardRoleId;
					if (_003CnewTextureCardRoleId_003E5__2 > 0)
					{
						PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(_003CnewTextureCardRoleId_003E5__2);
						if (phantomBattleCardRole.LightTextureColor != null)
						{
							((UUIItem)phantomArenaMainView.GetTexture(2)).SetColor(FColor.FromHex(phantomBattleCardRole.LightTextureColor));
						}
						if (phantomArenaMainView.RoleSpineMap.TryGetValue(_003CnewTextureCardRoleId_003E5__2, out _003CroleSpineItem_003E5__3))
						{
							break;
						}
						val2 = LguiUtil.Instance.LoadPrefabByAsync(phantomBattleCardRole.RoleSpinePrefabPath, phantomArenaMainView.GetItem(6), null, (EResourceLoadPriority)100).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CRefreshRoleTextureAsync_003Ed__22>(ref val2, ref this);
							return;
						}
						goto IL_0102;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d6;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0242;
					}
					IL_01d6:
					val.GetResult();
					val3 = TimerSystem.GameplayTimeInstance.Wait(100f, (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleTextureAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0242;
					IL_0102:
					result = val2.GetResult();
					if (result != null && ((UnrealObject)result).IsValid())
					{
						if (phantomArenaMainView.RoleSpineMap.TryGetValue(_003CnewTextureCardRoleId_003E5__2, out _003CroleSpineItem_003E5__3))
						{
							break;
						}
						_003CroleSpineItem_003E5__3 = new PhantomArenaMainViewRoleSpineItem();
						phantomArenaMainView.RoleSpineMap[_003CnewTextureCardRoleId_003E5__2] = _003CroleSpineItem_003E5__3;
						UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(false);
						val3 = _003CroleSpineItem_003E5__3.CreateByActorAsync(result);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleTextureAsync_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_01d6;
					}
					goto end_IL_000e;
					IL_0242:
					val.GetResult();
					break;
				}
				if (_003CnewTextureCardRoleId_003E5__2 == phantomArenaMainView.ViewModel.TextureCardRoleId)
				{
					phantomArenaMainView.ChangeToShowRoleSpine(_003CnewTextureCardRoleId_003E5__2);
				}
				else
				{
					PhantomArenaMainViewRoleSpineItem phantomArenaMainViewRoleSpineItem = _003CroleSpineItem_003E5__3;
					if (phantomArenaMainViewRoleSpineItem != null)
					{
						phantomArenaMainViewRoleSpineItem.GetRootItem().SetUIActive(false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleSpineItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleSpineItem_003E5__3 = null;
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

	private PhantomArenaMainViewSwitchItem? SwitchItem;

	protected PopupCaptionItem? CaptionItem;

	protected LevelSequencePlayer SequencePlayer;

	protected Dictionary<int, PhantomArenaMainViewRoleSpineItem> RoleSpineMap = new Dictionary<int, PhantomArenaMainViewRoleSpineItem>();

	protected PhantomArenaMainViewRoleSpineItem? CurShowRoleSpine;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnRegisterViewData()
	{
		IPhantomArenaMainViewOpenParam phantomArenaMainViewOpenParam = OpenParam as IPhantomArenaMainViewOpenParam;
		ViewModel = new PhantomArenaMainViewModel();
		ActivityId = phantomArenaMainViewOpenParam.ActivityId;
		ViewModel.ActivityId = ActivityId;
		ViewModel.RecommendDeck = phantomArenaMainViewOpenParam.RecommendDeck;
		ViewModel.Init(phantomArenaMainViewOpenParam.ChallengeId);
		ViewModel.SetGetSwitchItemFunc(GetSwitchItem);
		ViewModel.RefreshRoleTexture = RefreshRoleTextureWithoutAnim;
		ViewModel.ChangeRoleTexture = ChangeRoleTexture;
		ViewModel.ShowRoleTexture = ShowRoleTexture;
		ViewModel.HideRoleTexture = HideRoleTexture;
		ViewModel.PlayRoleTextureShowAnim = PlayRoleTextureShowAnim;
		ViewModel.SetViewTitle = SetViewTitle;
		ViewModel.SetViewIcon = SetViewIcon;
		ViewModel.SetViewHelpId = SetViewHelpId;
		ViewModel.SetViewHelpBtnActive = SetViewHelpBtnActive;
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.GuideFocusNeedUiTabView, (Delegate)new Action<GuideStepInfo, GuideFocusNew>(OnGuideFocusNeedUiTabView));
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.GuideFocusNeedUiTabView, (Delegate)new Action<GuideStepInfo, GuideFocusNew>(OnGuideFocusNeedUiTabView));
	}

	protected override void OnRegisterDefaultChildView()
	{
		IPhantomArenaMainViewOpenParam phantomArenaMainViewOpenParam = OpenParam as IPhantomArenaMainViewOpenParam;
		DefaultChildViewName = phantomArenaMainViewOpenParam.OpenView;
	}

	protected override void OnRegisterContentItem()
	{
		ContentItem = GetItem(1);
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

	private void ChangeRoleTexture(int newTextureCardRoleId, bool bPlayAnim)
	{
		if (ViewModel.TextureCardRoleId != newTextureCardRoleId)
		{
			ViewModel.TextureCardRoleId = newTextureCardRoleId;
			RefreshRoleTexture(bPlayAnim);
		}
	}

	private void RefreshRoleTextureWithoutAnim()
	{
		RefreshRoleTexture(bPlayAnim: false);
	}

	public void ShowRoleTexture(bool bPlayAnim)
	{
		if (ViewModel.RoleTextureActive || ViewModel.TextureCardRoleId <= 0)
		{
			return;
		}
		ViewModel.RoleTextureActive = true;
		SetRoleTextureUiActive(active: true);
		if (bPlayAnim)
		{
			string sequenceName = "RoleShow";
			if (SequencePlayer.CheckSeqActorIsSeqPlaying(sequenceName))
			{
				SequencePlayer.ReplaySequenceByKey(sequenceName);
			}
			else
			{
				SequencePlayer.PlaySequencePurely(sequenceName);
			}
		}
	}

	public void PlayRoleTextureChangeAnim()
	{
		string sequenceName = "RoleShow";
		if (SequencePlayer.CheckSeqActorIsSeqPlaying(sequenceName))
		{
			SequencePlayer.ReplaySequenceByKey(sequenceName);
		}
		else
		{
			SequencePlayer.PlaySequencePurely(sequenceName);
		}
	}

	public void PlayRoleTextureShowAnim()
	{
		string sequenceName = "RoleShow";
		if (SequencePlayer.CheckSeqActorIsSeqPlaying(sequenceName))
		{
			SequencePlayer.ReplaySequenceByKey(sequenceName);
		}
		else
		{
			SequencePlayer.PlaySequencePurely(sequenceName);
		}
	}

	public void HideRoleTexture(bool bPlayAnim)
	{
		if (!ViewModel.RoleTextureActive)
		{
			return;
		}
		ViewModel.RoleTextureActive = false;
		if (bPlayAnim)
		{
			string sequenceName = "RoleHide";
			if (SequencePlayer.CheckSeqActorIsSeqPlaying(sequenceName))
			{
				SequencePlayer.ReplaySequenceByKey(sequenceName);
			}
			else
			{
				SequencePlayer.PlaySequencePurely(sequenceName);
			}
		}
	}

	public void SetRoleTextureUiActive(bool active)
	{
		((UUIItem)GetTexture(2)).SetUIActive(active);
		GetItem(6).SetUIActive(active);
	}

	public void RefreshRoleTexture(bool bPlayAnim)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.bPlayAnim = bPlayAnim;
		UiAsyncTask task = new UiAsyncTask("PhantomArenaMainView", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass21_0._003C_003CRefreshRoleTexture_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass21_0._003C_003CRefreshRoleTexture_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass21_0._003C_003CRefreshRoleTexture_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleTextureAsync_003Ed__22))]
	public UniTask RefreshRoleTextureAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleTextureAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleTextureAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ChangeToShowRoleSpine(int newTextureCardRoleId)
	{
		if (CurShowRoleSpine != null)
		{
			CurShowRoleSpine.GetRootItem().SetUIActive(false);
		}
		if (RoleSpineMap.TryGetValue(newTextureCardRoleId, out PhantomArenaMainViewRoleSpineItem value))
		{
			value.GetRootItem().SetUIActive(true);
			CurShowRoleSpine = value;
		}
	}

	private void OnSeqStart(string seqName)
	{
	}

	private void OnSeqEnd(string seqName)
	{
		if (seqName == "RoleHide".ToString())
		{
			SetRoleTextureUiActive(active: false);
		}
	}

	private void OnBackBtnClick()
	{
		Action overrideCloseFunc = ViewModel.GetOverrideCloseFunc();
		if (overrideCloseFunc != null)
		{
			overrideCloseFunc();
		}
		else
		{
			Back();
		}
	}

	public PhantomArenaMainViewSwitchItem? GetSwitchItem()
	{
		return SwitchItem;
	}

	public void SetViewTitle(string title)
	{
		CaptionItem.SetTitleLocalText(title);
	}

	public void SetViewIcon(string icon)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetTitleIconByResourceId(icon);
	}

	public void SetViewHelpId(int helpId)
	{
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(helpId);
		});
	}

	public void SetViewHelpBtnActive(bool bActive)
	{
		CaptionItem.SetHelpBtnActive(bActive);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SwitchItem")
		{
			return GetSwitchItem()?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return GetCurChildView().GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void OnGuideFocusNeedUiTabView(GuideStepInfo stepInfo, GuideFocusNew focusConf)
	{
		PhantomArenaChildViewBase curChildView = GetCurChildView();
		if (!(curChildView.ViewName?.ToString() != focusConf.DynamicTabName))
		{
			stepInfo.ViewData.SetAttachedView(curChildView);
		}
	}
}
