using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomBattleTaskItem : GridProxyAbstract<PhantomArenaTaskData>
{
	private class EItemComponents
	{
		public const int JumpBtn = 0;

		public const int GetBtn = 1;

		public const int PanelDone = 2;

		public const int TxtName = 3;

		public const int ProgressText = 4;

		public const int RewardScroll = 5;

		public const int DoingText = 6;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private PhantomArenaTaskData? Data;

	private int JumpId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickJumpButton)),
			(1, new Action(OnClickGetButton))
		};
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(5), CreatePropItem);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickGetButton()
	{
		PhantomArenaController.Instance.TaskAllRewardRequest(Data.TaskConfig.Id);
	}

	private void OnClickJumpButton()
	{
		if (Data != null && JumpId != 0)
		{
			SkipTaskManager.RunByConfigId(JumpId);
		}
	}

	public override void Refresh(PhantomArenaTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Invalid comparison between Unknown and I4
		Data = data;
		RewardScrollView.RefreshByData(data.Reward);
		Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(Data.TaskConfig.Id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		PhantomBattleTask value = taskConfigById.Value;
		instance.SetLocalTextNew(text, value.Desc);
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText($"{Data.TaskConfig.Current}/{Data.TaskConfig.Target}", true);
		}
		ActivityTaskState status = Data.TaskConfig.Status;
		value = taskConfigById.Value;
		JumpId = value.AccessPath;
		if ((int)status == 0)
		{
			value = taskConfigById.Value;
			if (value.AccessPath != 0)
			{
				UUIButtonComponent? button = GetButton(0);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
				}
				goto IL_0135;
			}
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		goto IL_0135;
		IL_0135:
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive((int)status == 2);
		}
		UUIButtonComponent? button3 = GetButton(1);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive((int)status == 1);
		}
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive((int)status == 0);
		}
	}
}
