using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiPureModeData
{
	private static readonly IReadOnlyList<EBattleUiChild> DesktopHideChildren = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[6]
	{
		EBattleUiChild.MiniMap,
		EBattleUiChild.BossState,
		EBattleUiChild.HeadState,
		EBattleUiChild.PartState,
		EBattleUiChild.DamageView,
		EBattleUiChild.BattleHud
	});

	private static readonly IReadOnlyList<EBattleUiChild> PadHideChildren = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[6]
	{
		EBattleUiChild.MiniMap,
		EBattleUiChild.BossState,
		EBattleUiChild.HeadState,
		EBattleUiChild.PartState,
		EBattleUiChild.DamageView,
		EBattleUiChild.BattleHud
	});

	private bool IsOpenInternal;

	private EOperationType CurOperationType;

	public bool IsSkipConfirmBox;

	public bool IsSkipConfirmBoxTmp;

	public int GuideId;

	public bool IsOpen
	{
		get
		{
			return IsOpenInternal;
		}
		set
		{
			if (IsOpenInternal != value)
			{
				IsOpenInternal = value;
				Refresh(!value);
				UiManager.Instance.RefreshByPureModeChanged();
				EventSystem.Instance.Emit(EEventName.BattleUiPureModeChanged, value);
				EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.UIPureMode);
			}
		}
	}

	public void Init()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CurOperationType = Info.Instance.OperationType;
		GuideId = ConfigCommonParamById.GetIntConfig("PureModeGuideId").Value;
	}

	public void Clear()
	{
		IsOpen = false;
	}

	public void ShowTypeChange(EOperationType last, EOperationType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)now != 0 && CurOperationType != now)
		{
			if (IsOpen)
			{
				Refresh(bVisible: false);
				CurOperationType = now;
				Refresh(bVisible: false);
			}
			else
			{
				CurOperationType = now;
			}
		}
	}

	private void Refresh(bool bVisible)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)CurOperationType != 0)
		{
			if ((int)CurOperationType == 2)
			{
				BattleUiModel.Instance.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.PureMode, DesktopHideChildren, bVisible);
			}
			else
			{
				BattleUiModel.Instance.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.PureMode, PadHideChildren, bVisible);
			}
		}
	}
}
