using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTravelRoleItem : GridProxyAbstract<int>
{
	private static class ERoleItem
	{
		public const int RoleSpine = 0;

		public const int DialogItem = 1;

		public const int Dialog = 2;

		public const int SuccessItem = 3;

		public const int FailItem = 4;

		public const int NormalItem = 5;

		public const int MultiLevelItem = 6;

		public const int MultiLevelBefore = 7;

		public const int MultiLevelAfter = 8;

		public const int LightItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTravelRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTravelRoleItem businessTravelRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(businessTravelRoleItem.RoleId);
					UniTask val = businessTravelRoleItem.SetSpineAssetByPath(entrustRoleById.SmallSpineAtlas, entrustRoleById.SmallSpineSkeletonData, businessTravelRoleItem.GetSpine(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__17>(ref val2, ref this);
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
				businessTravelRoleItem.GetSpine(0).SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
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

	protected int RoleId;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(USpineSkeletonAnimationComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(FinishEvent);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(6);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(1);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	private void FinishEvent(string name)
	{
		if (name == "Action03")
		{
			HideDialog();
			SetSuccessItemActive(value: false);
			SetFailItemActive(value: false);
			SetNormalItemActive(value: false);
			HideFavorItem();
			SetLightItemActive(value: false);
		}
	}

	private void SwitchRoleSpineAnim(ESpineAnimation animName, float mixDuration)
	{
		UTrackEntry val = GetSpine(0).SetAnimation(0, animName.ToString(), true);
		if (val != null)
		{
			val.SetMixDuration(mixDuration);
		}
	}

	private void ShowDialog(string textId)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId);
	}

	private void HideDialog()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void SetSuccessItemActive(bool value)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	private void SetFailItemActive(bool value)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	private void SetNormalItemActive(bool value)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	private void ShowFavorItem(int lastLevel)
	{
		EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(RoleId);
		if (editTeamDataById.Level > lastLevel)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text = GetText(7);
			if (text != null)
			{
				text.SetText(lastLevel.ToString(), true);
			}
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(editTeamDataById.Level.ToString(), true);
			}
		}
	}

	private void HideFavorItem()
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void SetLightItemActive(bool value)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		RoleId = roleId;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__17))]
	public UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayStartAction()
	{
		AudioSystem.Instance.PostEvent("play_ui_zuiyuejie_loading");
		SequencePlayer.PlayLevelSequenceByName("Action01");
		SwitchRoleSpineAnim(ESpineAnimation.Working, 0.1f);
		SetLightItemActive(value: true);
	}

	public void PlayRunFinishAction(RoleSettleResult result, int lastLevel)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.ExecuteAction("play_ui_zuiyuejie_loading", (EAudioActionType)0, (Nullable)null);
		SequencePlayer.PlayLevelSequenceByName("Action02");
		EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(RoleId);
		if ((int)result == 2)
		{
			AudioSystem.Instance.PostEvent("play_ui_zhuiyuejie_positive");
			ShowDialog(entrustRoleById.SuccessDialog);
			SwitchRoleSpineAnim(ESpineAnimation.Success, 0f);
			SetSuccessItemActive(value: true);
		}
		else if ((int)result == 0)
		{
			AudioSystem.Instance.PostEvent("play_ui_zhuiyuejie_passive");
			ShowDialog(entrustRoleById.FailDialog);
			SwitchRoleSpineAnim(ESpineAnimation.Fail, 0f);
			SetFailItemActive(value: true);
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_ui_haoping");
			SwitchRoleSpineAnim(ESpineAnimation.Idle, 0f);
			SetNormalItemActive(value: true);
		}
		ShowFavorItem(lastLevel);
	}

	public void PlayEndAction()
	{
		SequencePlayer.PlayLevelSequenceByName("Action03");
	}

	public void StopRunToLastFrame()
	{
		SequencePlayer.StopSequenceByKey("Action02", needEvent: true, toLastFrame: true);
	}

	public int GetRoleId()
	{
		return RoleId;
	}
}
