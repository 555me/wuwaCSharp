using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.GreatSword;

public class GreatSwordMarkPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int GreatSwordChallengePanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public object[] param;

		public GreatSwordMarkPanel _003C_003E4__this;

		private Awaiter<ITrialChallenge?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GreatSwordMarkPanel greatSwordMarkPanel = _003C_003E4__this;
			try
			{
				Awaiter<ITrialChallenge> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				}
				if (param.Length != 0 && param[0] is GreatSwordChallengeMarkItem greatSwordChallengeMarkItem)
				{
					greatSwordMarkPanel.SelectedMarkItem = greatSwordChallengeMarkItem;
					greatSwordMarkPanel.LayoutContext.MarkItem = greatSwordChallengeMarkItem;
					if (greatSwordChallengeMarkItem.MarkType == EMarkType.GreatSwordChallenge)
					{
						greatSwordMarkPanel.SetActive(visibility: false);
						int num2;
						if (greatSwordChallengeMarkItem == null)
						{
							num2 = 0;
						}
						else
						{
							MapMark value = greatSwordChallengeMarkItem.MarkConfig.Value;
							num2 = value.RelativeId;
						}
						int challengeId = num2;
						val = GreatSwordController.Instance.RequestGreatSwordChallengeMarkItemPanelInfo(challengeId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ITrialChallenge>, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
				}
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				val2 = UniTask.CompletedTask.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5>(ref val2, ref this);
					return;
				}
				goto IL_013c;
				IL_013c:
				val2.GetResult();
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

	private GreatSwordChallengeMarkItem? SelectedMarkItem;

	private GreatSwordMarkTargetListPanel? TargetListPanel;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void OnStart()
	{
		TargetListPanel = new GreatSwordMarkTargetListPanel();
		TargetListPanel.Initialize((UUILayoutBase)(object)GetVerticalLayout(16));
		base.OnStart();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5))]
	protected override UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item2 = GetItem(32);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		LayoutContext?.SetConfirmBtnActive(active: true);
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is GreatSwordChallengeMarkItem))
		{
			return;
		}
		int num = SelectedMarkItem?.MarkConfigId ?? 0;
		Nullable config = ConfigMapMarkByMarkId.GetConfig(num, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "缺少标记配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)num)));
			return;
		}
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonEnableClickByTeleportState(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		MapMark value = config.Value;
		instance.SetLocalTextNew(text, value.MarkDesc);
		UpdateMultiMap();
		UpdateTopRightIconActive();
		UpdateHidePlayMapTipPanel();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(16);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		RefreshLayout();
	}

	protected override void OnConfirmBtnClick(int index)
	{
		HandleTeleport();
	}

	private void RefreshLayout()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ITrialChallenge challenge = GreatSwordChallengeModel.Instance.GetChallenge();
		if (challenge == null)
		{
			return;
		}
		for (int i = 0; i < challenge.SubChallenges.Count; i++)
		{
			ITrialSubChallenge trialSubChallenge = challenge.SubChallenges[i];
			GreatSwordMarkTargetListItemPanel greatSwordMarkTargetListItemPanel = TargetListPanel?.AddItemByKey($"Target_{i}");
			if (greatSwordMarkTargetListItemPanel != null)
			{
				BlackSwordGameplay config = trialSubChallenge.Config;
				greatSwordMarkTargetListItemPanel.SetDescTxt(config.MapGoalText);
				greatSwordMarkTargetListItemPanel.SetState(trialSubChallenge.Completed);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TargetListPanel?.Clear();
		base.OnBeforeDestroy();
	}
}
