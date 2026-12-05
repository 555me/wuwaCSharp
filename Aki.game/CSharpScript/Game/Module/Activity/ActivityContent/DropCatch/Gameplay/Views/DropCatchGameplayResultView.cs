using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayResultView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleView_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayResultView _003C_003E4__this;

		private DropCatchGameplayRoleView _003CroleView_003E5__2;

		private DropCatchGameplayRoleView _003CroleViewTwo_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayResultView dropCatchGameplayResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IDropCatchGameplayRoleViewParams dropCatchGameplayRoleViewParams = new IDropCatchGameplayRoleViewParams();
					DropCatchGameplay value = dropCatchGameplayResultView.Proxy.GetGameplayConfig().Value;
					dropCatchGameplayRoleViewParams.RoleId = value.RoleId;
					IDropCatchGameplayRoleViewParams parameters = dropCatchGameplayRoleViewParams;
					_003CroleView_003E5__2 = new DropCatchGameplayRoleView();
					_003CroleViewTwo_003E5__3 = new DropCatchGameplayRoleView();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						_003CroleView_003E5__2.CreateThenShowByActorAsync(((UActorComponent)dropCatchGameplayResultView.GetItem(10)).GetOwner(), parameters),
						_003CroleViewTwo_003E5__3.CreateThenShowByActorAsync(((UActorComponent)dropCatchGameplayResultView.GetItem(11)).GetOwner(), parameters)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleView_003Ed__11>(ref val2, ref this);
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
				_003CroleView_003E5__2.PlayAnimation(EDropCatchRoleAnimState.IdleBowlRight);
				_003CroleViewTwo_003E5__3.PlayAnimation(EDropCatchRoleAnimState.IdleBowlRight);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleView_003E5__2 = null;
				_003CroleViewTwo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleView_003E5__2 = null;
			_003CroleViewTwo_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayResultView dropCatchGameplayResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dropCatchGameplayResultView.InitRoleView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private DropCatchGameplayProxy Proxy;

	private GenericLayout<DropCatchStarItemView, bool>? StarLayout;

	private GenericLayout<DropItemListItem, IDropItemListItemData>? DropItemListLayout;

	public DropCatchGameplayResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnButtonBackClick)),
			(7, new Action(OnButtonNextClick)),
			(8, new Action(OnButtonRestartClick))
		};
		Proxy = OpenParam as DropCatchGameplayProxy;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshGameplayName();
		RefreshResultScore();
		InitStarLayout();
		InitDropItemListLayout();
		RefreshButtonState();
	}

	private void RefreshGameplayName()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取关卡配置失败", new ReadOnlySpan<(string, object)>(("Id", (object)Proxy.GetCurGameplayId())));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		DropCatchGameplay value = gameplayConfig.Value;
		instance.TrySetLocalTextNew(text, value.Name);
	}

	private void RefreshResultScore()
	{
		UUIArtText? artText = GetArtText(3);
		if (artText != null)
		{
			artText.SetText(Proxy.GetCurScore().ToString());
		}
	}

	private void InitStarLayout()
	{
		List<float> list = Proxy.GetGameplayViewModel()?.GetScoreLevels();
		if (list == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取关卡配置失败", new ReadOnlySpan<(string, object)>(("Id", (object)Proxy.GetCurGameplayId())));
			return;
		}
		StarLayout = new GenericLayout<DropCatchStarItemView, bool>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new DropCatchStarItemView());
		List<bool> list2 = new List<bool>();
		foreach (float item in list)
		{
			list2.Add(Proxy.GetCurScore() >= item);
		}
		StarLayout.RefreshByData(list2);
	}

	private void InitDropItemListLayout()
	{
		DropItemListLayout = new GenericLayout<DropItemListItem, IDropItemListItemData>((UUILayoutBase)(object)GetVerticalLayout(4), () => new DropItemListItem());
		DropCatchGameplayProxy obj = OpenParam as DropCatchGameplayProxy;
		List<IDropItemListItemData> list = new List<IDropItemListItemData>();
		Dictionary<int, int> dropItemRecord = obj.GetDropItemRecord();
		if (dropItemRecord != null)
		{
			foreach (KeyValuePair<int, int> item in dropItemRecord)
			{
				list.Add(new IDropItemListItemData
				{
					Id = item.Key,
					Count = item.Value
				});
			}
		}
		DropItemListLayout.RefreshByData(list, null, playGridAnim: true);
	}

	[AsyncStateMachine(typeof(_003CInitRoleView_003Ed__11))]
	private UniTask InitRoleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleView_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleView_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshButtonState()
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		List<float> list = Proxy.GetGameplayViewModel()?.GetScoreLevels();
		if (list == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取关卡配置失败", new ReadOnlySpan<(string, object)>(("Id", (object)Proxy.GetCurGameplayId())));
			return;
		}
		bool flag = true;
		foreach (float item in list)
		{
			if (Proxy.GetCurScore() < item)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			Nullable gameplayConfig = Proxy.GetGameplayConfig();
			int? num;
			if (!gameplayConfig.HasValue)
			{
				num = null;
			}
			else
			{
				DropCatchGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
				num = valueOrDefault.NextGameplayId;
			}
			int? num2 = num;
			DropCatchActivityController dropCatchActivityController = ActivityManager.GetActivityController((ActivityType)90) as DropCatchActivityController;
			UUIButtonComponent? button2 = GetButton(6);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button3 = GetButton(7);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(num2.HasValue && dropCatchActivityController.CheckLevelUnlock(num2.Value));
			}
		}
		else
		{
			UUIButtonComponent? button4 = GetButton(6);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button5 = GetButton(8);
			if (button5 != null)
			{
				((ULGUIBehaviour)button5).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button6 = GetButton(7);
			if (button6 != null)
			{
				((ULGUIBehaviour)button6).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	private void OnButtonBackClick()
	{
		MarkOpenLevelId();
		Proxy?.EndGameplay();
		CloseMe();
	}

	private void OnButtonNextClick()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIfActivityClose())
		{
			Nullable gameplayConfig = Proxy.GetGameplayConfig();
			int? num;
			if (!gameplayConfig.HasValue)
			{
				num = null;
			}
			else
			{
				DropCatchGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
				num = valueOrDefault.NextGameplayId;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				Proxy?.StartGameplay(num2.Value);
			}
			else
			{
				MarkOpenLevelId();
				Proxy?.EndGameplay();
			}
			CloseMe();
		}
	}

	private void MarkOpenLevelId()
	{
		(ActivityManager.GetActivityController((ActivityType)90) as DropCatchActivityController)?.SetPreferredOpenLevel(Proxy.GetCurGameplayId());
	}

	private void OnButtonRestartClick()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIfActivityClose())
		{
			Proxy?.StartGameplay(Proxy.GetCurGameplayId());
			CloseMe();
		}
	}

	private bool CheckIfActivityClose()
	{
		return (ActivityManager.GetActivityController((ActivityType)90) as DropCatchActivityController).CheckIfActivityClose(isShowTips: true);
	}
}
