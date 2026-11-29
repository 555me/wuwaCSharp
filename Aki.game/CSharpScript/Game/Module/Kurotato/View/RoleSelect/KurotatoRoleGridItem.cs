using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.RoleSelect;

public class KurotatoRoleGridItem : LoopScrollMediumItemGrid<int>
{
	private int RoleId;

	public List<int> LimitRoleList = new List<int>();

	public List<int> RecommendRoleList = new List<int>();

	public bool IsEndlessLevel;

	public bool IsHandBookContext;

	private bool IsDisableInternal;

	private Action<int>? ToggleClickCallback;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
	}

	protected override void OnRefresh(int data, bool isSelected, int gridIndex)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data;
		KurotatoRoleData kurotatoRoleData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoRoleData(data);
		int realRoleId = kurotatoRoleData.RealRoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(realRoleId);
		IsDisableInternal = !kurotatoRoleData.IsUnLock || (LimitRoleList.Count > 0 && !LimitRoleList.Contains(data));
		bool flag = (IsHandBookContext ? kurotatoRoleData.HasHandBookRedDot : kurotatoRoleData.HasRoleSelectRedDot);
		bool num = !IsDisableInternal && kurotatoRoleData.NeedPlayUnlockAnim;
		CharacterMediumItemGrid parameters = new CharacterMediumItemGrid
		{
			Data = roleConfig,
			ItemConfigId = realRoleId,
			SkinId = kurotatoRoleData.RealRoleSkinId,
			BottomTextId = kurotatoRoleData.Name,
			IsShowLock = !kurotatoRoleData.IsUnLock,
			IsDisable = IsDisableInternal,
			IsRecommendVisible = RecommendRoleList.Contains(realRoleId),
			IsShowArchive = (IsEndlessLevel && kurotatoRoleData.HasArchived),
			IsNewVisible = (!IsDisableInternal & flag)
		};
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
		if (num)
		{
			SetIsProhibit(true);
			MediumItemGridProhibitComponent? itemGridComponent = GetItemGridComponent<MediumItemGridProhibitComponent>(typeof(MediumItemGridProhibitComponent));
			if (itemGridComponent != null)
			{
				UniTaskExtensions.Forget(itemGridComponent.PlayUnlockAnim());
			}
			kurotatoRoleData.MarkUnlockAnimPlayed();
		}
		else
		{
			SetIsProhibit(false);
		}
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleClickCallback?.Invoke(RoleId);
		}
	}

	protected override void OnExtendToggleClicked()
	{
		ReadRedDot();
		if (!IsSelected)
		{
			ToggleClickCallback?.Invoke(RoleId);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		ReadRedDot();
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	private void ReadRedDot()
	{
		if (!IsDisableInternal)
		{
			KurotatoRoleData kurotatoRoleData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoRoleData(RoleId);
			if (IsHandBookContext && kurotatoRoleData.HasHandBookRedDot)
			{
				kurotatoRoleData.ReadHandBookRedDot();
				SetNewVisible(false);
			}
			else if (!IsHandBookContext && kurotatoRoleData.HasRoleSelectRedDot)
			{
				kurotatoRoleData.ReadRoleSelectRedDot();
				SetNewVisible(false);
			}
		}
	}
}
