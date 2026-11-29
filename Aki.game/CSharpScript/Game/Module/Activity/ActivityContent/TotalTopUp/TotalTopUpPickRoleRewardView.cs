using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPickRoleRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPickRoleRewardView totalTopUpPickRoleRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0178;
				}
				if (totalTopUpPickRoleRewardView.OpenParam is TotalTopUpPickRoleViewModel)
				{
					totalTopUpPickRoleRewardView.ViewModel = (TotalTopUpPickRoleViewModel)totalTopUpPickRoleRewardView.OpenParam;
					List<UniTask> list = new List<UniTask>();
					totalTopUpPickRoleRewardView.CaptionItem = new PopupCaptionItem(totalTopUpPickRoleRewardView.GetItem(0));
					totalTopUpPickRoleRewardView.CaptionItem.SetCloseCallBack(totalTopUpPickRoleRewardView.OnClickedCloseButton);
					totalTopUpPickRoleRewardView.ChoicePanel = new TotalTopUpPickRoleChoicePanel(totalTopUpPickRoleRewardView.ViewModel.ItemDataList);
					totalTopUpPickRoleRewardView.ChoicePanel.SetSelectCallback(totalTopUpPickRoleRewardView.OnSelectItemCallback);
					UniTask item = totalTopUpPickRoleRewardView.ChoicePanel.CreateByActorAsync(((UActorComponent)totalTopUpPickRoleRewardView.GetItem(3)).GetOwner());
					list.Add(item);
					totalTopUpPickRoleRewardView.RolePanel = new TotalTopUpPickRoleRolePanel();
					UniTask item2 = totalTopUpPickRoleRewardView.RolePanel.CreateByActorAsync(((UActorComponent)totalTopUpPickRoleRewardView.GetItem(1)).GetOwner());
					list.Add(item2);
					totalTopUpPickRoleRewardView.ItemPanel = new TotalTopUpPickRoleItemPanel();
					UniTask item3 = totalTopUpPickRoleRewardView.ItemPanel.CreateByActorAsync(((UActorComponent)totalTopUpPickRoleRewardView.GetItem(2)).GetOwner());
					list.Add(item3);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0178;
				}
				TotalTopUpUtil.Error("角色选择界面参数错误", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0178:
				val.GetResult();
				totalTopUpPickRoleRewardView.ChoicePanel.SetUiActive(visibility: true);
				totalTopUpPickRoleRewardView.RolePanel.SetUiActive(visibility: true);
				totalTopUpPickRoleRewardView.ItemPanel.SetUiActive(visibility: true);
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

	private const string SWITCH_SEQUENCE_NAME = "Switch";

	private TotalTopUpPickRoleViewModel? ViewModel;

	private PopupCaptionItem? CaptionItem;

	private TotalTopUpPickRoleChoicePanel? ChoicePanel;

	private TotalTopUpPickRoleRolePanel? RolePanel;

	private TotalTopUpPickRoleItemPanel? ItemPanel;

	private int CurrentSelectedIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickConfirmButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ChoicePanel?.SelectItem(ViewModel?.FirstCanClaimIndex ?? 0);
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	private void OnClickConfirmButton()
	{
		ViewModel?.Claim(() =>
		{
			CloseMe();
		});
	}

	private void OnSelectItemCallback(ITotalTopUpPickRoleRewardItemData data)
	{
		bool num = CurrentSelectedIndex >= 0 && CurrentSelectedIndex != data.Index;
		CurrentSelectedIndex = data.Index;
		ViewModel?.SelectItem(data.Index);
		Refresh();
		if (num)
		{
			PlayOrReplaySequence("Switch");
		}
	}

	private void Refresh()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			bool canClaim = ViewModel.CanClaim;
			GetItem(4).SetUIActive(!canClaim);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(canClaim);
			GetItem(1).SetUIActive(ViewModel.IsRole);
			GetItem(2).SetUIActive(!ViewModel.IsRole);
			string currentRoleBackgroundPath = ViewModel.CurrentRoleBackgroundPath;
			TrySetTextureByPath((currentRoleBackgroundPath.Length > 0) ? currentRoleBackgroundPath : null, GetTexture(6));
			RolePanel?.Refresh(ViewModel);
			ItemPanel?.Refresh(ViewModel);
		}
	}
}
