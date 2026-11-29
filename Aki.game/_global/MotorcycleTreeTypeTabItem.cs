using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MotorcycleTreeTypeTabItem : CommonTabItemBase
{
	private class EMotorTreeTypeTabItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int TxtName = 2;

		public const int FinishItem = 3;

		public const int RedDotItem = 4;

		public const int NewItem = 5;

		public const int NewSeqItem = 6;
	}

	private ERedDotName? RedDotName;

	private ERedDotName? NewRedDotName;

	private int TreeType;

	private int NewTreeType;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		base.OnStart();
		SeqPlayer = new LevelSequencePlayer(GetItem(6));
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleTreeTypeTabItemData obj = data as MotorcycleTreeTypeTabItemData;
		int treeType = obj.TreeType;
		bool isFinish = obj.IsFinish;
		bool flag = MotorcycleDevelopModel.Instance.RedDotHasNewTechTree(treeType);
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(treeType);
		if (motorTechTreeConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			MotorTechTree value = motorTechTreeConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = motorTechTreeConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			GetItem(3).SetUIActive(isFinish);
			GetItem(6).SetUIActive(flag);
			if (flag)
			{
				SeqPlayer.StopSequenceByKey("Loop");
				SeqPlayer.PlayLevelSequenceByName("Loop");
			}
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(GridIndex);
			GetItem(6).SetUIActive(false);
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, bFire, false, true);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void BindRedDot(ERedDotName redDotName, int treeType)
	{
		UnBindRedDot();
		UUIItem item = GetItem(4);
		RedDotName = redDotName;
		TreeType = treeType;
		RedDotController.Instance.BindRedDot(redDotName, item, null, treeType);
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(4), TreeType);
			RedDotName = null;
			TreeType = 0;
		}
	}

	public void BindNewRedDot(ERedDotName redDotName, int treeType)
	{
		UnBindNewRedDot();
		UUIItem item = GetItem(5);
		NewRedDotName = redDotName;
		NewTreeType = treeType;
		RedDotController.Instance.BindRedDot(redDotName, item, null, treeType);
	}

	public void UnBindNewRedDot()
	{
		if (NewRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(NewRedDotName.Value, GetItem(5), NewTreeType);
			NewRedDotName = null;
			NewTreeType = 0;
		}
	}
}
