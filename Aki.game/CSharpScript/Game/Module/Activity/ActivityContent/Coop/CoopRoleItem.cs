using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopRoleItem : GridProxyAbstract<CoopRoleData>
{
	public CoopRoleData? Data;

	public Action<int, CoopRoleData>? OnTogClickCallBack;

	public Func<int, bool>? CanExecuteChangeFunc;

	private LevelSequencePlayer? SeqPlayer;

	private readonly CoopActivityData? ActivityData;

	public CoopRoleItem(CoopActivityData activityData)
	{
		ActivityData = activityData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnTogClick)) };
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChangeFunc == null || CanExecuteChangeFunc(GridIndex)));
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
	}

	private void OnTogClick(EToggleState _)
	{
		OnTogClickCallBack?.Invoke(GridIndex, Data);
	}

	public override void Refresh(CoopRoleData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool isUnLock = data.IsUnLock;
		if (isUnLock)
		{
			SetTextureByPath(data.IconPath, GetTexture(1));
		}
		GetItem(5).SetUIActive(ActivityData.IsRoleHasRedDot(data.RoleId));
		GetItem(2).SetUIActive(isUnLock);
		GetItem(3).SetUIActive(!isUnLock);
		GetItem(4).SetUIActive(data.IsMaxLevel);
	}

	public override void OnSelected(bool fireEvent)
	{
		SeqPlayer?.PlayLevelSequenceByName("Select");
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SeqPlayer?.StopSequenceByKey("Select");
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
