using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

public class ResDownLoadViewTabItem : GridProxyAbstract<int>
{
	private enum EResDownLoadViewTabItem
	{
		Toggle,
		NameText,
		SpaceText
	}

	private int TabIndex;

	private int ResType;

	public Action<int, int, UUIExtendToggle> OnClickExtendToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle toggle = GetExtendToggle(0);
		toggle.OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1 && OnClickExtendToggleCallBack != null)
			{
				OnClickExtendToggleCallBack(TabIndex, ResType, toggle);
			}
		}));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TabIndex = data;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		if (TabIndex == 3)
		{
			if (playerGender == EPlayerGender.Male)
			{
				ResType = 4;
			}
			else
			{
				ResType = 3;
			}
		}
		else if (playerGender == EPlayerGender.Male)
		{
			ResType = 3;
		}
		else
		{
			ResType = 4;
		}
		Nullable config = ConfigDownLoadTabById.GetConfig(TabIndex, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		DownLoadTab value = config.Value;
		instance.SetLocalTextNew(text, value.Title);
		long videoResSize = VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)ResType);
		if (videoResSize == VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)ResType))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "HaveDownLoadRes");
		}
		else
		{
			GetText(2).SetText(HotFixManager.ByteConverter(videoResSize), true);
		}
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
