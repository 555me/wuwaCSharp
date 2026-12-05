using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class AdviceExpressionSwitchItem : CommonTabItemBase
{
	private static class EChildType
	{
		public const int SwitchToggle = 0;

		public const int ExpressionImg = 1;
	}

	private int ExpressionGroupId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnExtendToggleToggle)) };
	}

	protected override void OnStart()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnExtendToggleToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && SelectedCallBack != null)
		{
			SelectedCallBack(ExpressionGroupId);
		}
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, bFire, false, false);
		}
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data?.GetIcon());
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void UpdateView(int groupId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ExpressionGroupId = groupId;
		Nullable expressionGroupConfig = ChatConfig.Instance.GetExpressionGroupConfig(groupId);
		if (expressionGroupConfig.HasValue)
		{
			ChatExpressionGroup value = expressionGroupConfig.Value;
			string groupTexturePath = value.GroupTexturePath;
			SetTextureByPath(groupTexturePath, GetTexture(1));
		}
	}
}
