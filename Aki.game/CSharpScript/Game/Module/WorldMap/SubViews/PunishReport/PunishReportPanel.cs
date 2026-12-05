using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.PunishReport;

public class PunishReportPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int PunishReportPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public object[] param;

		public PunishReportPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PunishReportPanel punishReportPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d1;
				}
				MapMark value;
				UniTask val2;
				if (param.Length != 0 && param[0] is LevelPlayReportMarkItem levelPlayReportMarkItem)
				{
					punishReportPanel.SelectedMarkItem = OneOf<LevelPlayReportMarkItem, PunishReportMarkItem>.op_Implicit(levelPlayReportMarkItem);
					if (levelPlayReportMarkItem.MarkType == EMarkType.LevelPlayReport)
					{
						punishReportPanel.SetActive(visibility: false);
						value = levelPlayReportMarkItem.MarkConfig.Value;
						int relativeDungeonId = value.RelativeDungeonId;
						value = levelPlayReportMarkItem.MarkConfig.Value;
						int relativeId = value.RelativeId;
						val2 = LevelPlayReportController.Instance.CheckAndRequestLevelPlayVarAsync(relativeDungeonId, relativeId);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00f5;
					}
				}
				else if (param.Length != 0 && param[0] is PunishReportMarkItem { MarkType: EMarkType.LevelPlayReport } punishReportMarkItem)
				{
					punishReportPanel.SetActive(visibility: false);
					Nullable markConfig = punishReportMarkItem.MarkConfig;
					if (markConfig.HasValue)
					{
						value = markConfig.Value;
						int relativeDungeonId2 = value.RelativeDungeonId;
						value = markConfig.Value;
						int relativeId2 = value.RelativeId;
						val2 = LevelPlayReportController.Instance.CheckAndRequestLevelPlayVarAsync(relativeDungeonId2, relativeId2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_01d1;
					}
				}
				goto end_IL_000e;
				IL_00f5:
				val.GetResult();
				goto end_IL_000e;
				IL_01d1:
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

	private Nullable SelectedMarkItem;

	private PunishReportTargetListPanel? TargetListPanel;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void OnStart()
	{
		TargetListPanel = new PunishReportTargetListPanel();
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
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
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
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (parameters.Length == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		bool flag = false;
		if (parameters[0] is LevelPlayReportMarkItem levelPlayReportMarkItem)
		{
			SelectedMarkItem = OneOf<LevelPlayReportMarkItem, PunishReportMarkItem>.op_Implicit(levelPlayReportMarkItem);
			LayoutContext.MarkItem = levelPlayReportMarkItem;
			num = levelPlayReportMarkItem.MarkConfigId;
			num2 = (levelPlayReportMarkItem.IsPunishReportFinish() ? 1 : 0);
			flag = levelPlayReportMarkItem.CanGetReward();
		}
		if (parameters[0] is PunishReportMarkItem punishReportMarkItem)
		{
			SelectedMarkItem = OneOf<LevelPlayReportMarkItem, PunishReportMarkItem>.op_Implicit(punishReportMarkItem);
			LayoutContext.MarkItem = punishReportMarkItem;
			num = punishReportMarkItem.MarkConfigId;
			num2 = (punishReportMarkItem.IsPunishReportFinish() ? 1 : 0);
			flag = punishReportMarkItem.CanGetReward();
		}
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonEnableClickByTeleportState(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		Nullable config = ConfigMapMarkByMarkId.GetConfig(num, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "缺少标记配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)num)));
			return;
		}
		MapMark value = config.Value;
		string[] array = value.MarkDesc?.Split('|') ?? Array.Empty<string>();
		string textStringId = ((num2 < array.Length) ? array[num2] : "");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
		UpdateMultiMap();
		UpdateTopRightIconActive();
		UpdateHidePlayMapTipPanel();
		bool flag2 = UpdateQuickGoto();
		LayoutContext?.SetConfirmBtnActive(!flag2);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(16);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		GetItem(25).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(30), "DarkShoreBossRewardNotGet");
		}
		RefreshLayout();
	}

	protected override void OnConfirmBtnClick(int index)
	{
		HandleTeleport();
	}

	private void RefreshLayout()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!SelectedMarkItem.HasValue || TargetListPanel == null)
		{
			return;
		}
		PunishReportTarget punishReportTarget = null;
		if (SelectedMarkItem.Value.IsT1)
		{
			punishReportTarget = SelectedMarkItem.Value.AsT1.GetPunishReportTarget();
		}
		if (SelectedMarkItem.Value.IsT2)
		{
			punishReportTarget = SelectedMarkItem.Value.AsT2.GetPunishReportTarget();
		}
		if (punishReportTarget?.States != null)
		{
			for (int i = 0; i < punishReportTarget.States.Count; i++)
			{
				EPunishReportTargetState ePunishReportTargetState = punishReportTarget.States[i];
				string descLocalNewTxt = ((i < punishReportTarget.ConditionTxtIds.Count) ? punishReportTarget.ConditionTxtIds[i] : "");
				PunishReportTargetListItemPanel punishReportTargetListItemPanel = TargetListPanel.AddItemByKey($"Target_{i}");
				punishReportTargetListItemPanel.SetDescLocalNewTxt(descLocalNewTxt);
				punishReportTargetListItemPanel.SetNumTxt("x1");
				EPunishReportTargetListItemPanelState state = ((ePunishReportTargetState == EPunishReportTargetState.Achieve) ? EPunishReportTargetListItemPanelState.Selected : EPunishReportTargetListItemPanelState.Lock);
				punishReportTargetListItemPanel.SetState(state);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TargetListPanel.Clear();
		base.OnBeforeDestroy();
	}
}
