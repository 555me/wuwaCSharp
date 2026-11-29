using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

namespace CSharpScript.Game.Module.Launcher.Action;

public class SubPackageDownLoadMobileClearItem : LaunchComponentsAction, IHotFixLayoutItem
{
	private static class ESubPackageDownLoadMobileClearItem
	{
		public const int TitleItem = 0;

		public const int Layout = 1;

		public const int InfoItem = 2;
	}

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	public Action<int?, bool, EToggleState, string?>? OnClickToggleCallBack;

	private SubPackageDownLoadMobileClearTitleItem? TitleItem;

	private HotFixLayout<SubPackageDownLoadMobileClearInfoItem, SubPackageDownLoadMobileClearInfoItemData>? InfoItemLayout;

	public void SetRootActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		TitleItem = new SubPackageDownLoadMobileClearTitleItem();
		TitleItem.SetRootActorLaunchComponentsAction(((UActorComponent)GetItem(0)).GetOwner());
		TitleItem.OnClickHelpBtnCallBack = OnClickHelpBtnCallBack;
		UUILayoutBase layout = GetLayout(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		InfoItemLayout = new HotFixLayout<SubPackageDownLoadMobileClearInfoItem, SubPackageDownLoadMobileClearInfoItemData>(layout, () => new SubPackageDownLoadMobileClearInfoItem
		{
			OnClickToggleCallBack = OnClickToggleCallBack
		}, gridActor);
	}

	public virtual void Refresh(IHotFixLayoutData data)
	{
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData = (ISubPackageDownLoadMobileClearData)data;
		TitleItem?.RefreshItem(subPackageDownLoadMobileClearData.TitleId);
		TitleItem?.SetActive(visibility: true);
		List<SubPackageDownLoadMobileClearInfoItemData> list = new List<SubPackageDownLoadMobileClearInfoItemData>();
		if (subPackageDownLoadMobileClearData.TitleId == 3)
		{
			SubPackageDownLoadMobileClearInfoItemData item = new SubPackageDownLoadMobileClearInfoItemData
			{
				Type = ESubPackageDownLoadPackageType.OptionalPlot,
				HaveVideoCanClear = subPackageDownLoadMobileClearData.HaveVideoCanClear
			};
			list.Add(item);
		}
		else if (subPackageDownLoadMobileClearData.TitleId == 2)
		{
			foreach (int item4 in subPackageDownLoadMobileClearData.SceneIdList ?? new List<int>())
			{
				SubPackageDownLoadMobileClearInfoItemData item2 = new SubPackageDownLoadMobileClearInfoItemData
				{
					Type = ESubPackageDownLoadPackageType.OptionalScene,
					SceneId = item4
				};
				list.Add(item2);
			}
		}
		else if (subPackageDownLoadMobileClearData.TitleId == 5)
		{
			foreach (string item5 in subPackageDownLoadMobileClearData.VoiceLanguageCodeList ?? new List<string>())
			{
				SubPackageDownLoadMobileClearInfoItemData item3 = new SubPackageDownLoadMobileClearInfoItemData
				{
					Type = ESubPackageDownLoadPackageType.Voice,
					VoiceLanguageCode = item5
				};
				list.Add(item3);
			}
		}
		InfoItemLayout?.RefreshByData(list);
	}

	public void UnSelectItem()
	{
		TitleItem?.UnSelectItem();
		if (!(InfoItemLayout?.GetLayoutItemList() is List<SubPackageDownLoadMobileClearInfoItem> list))
		{
			return;
		}
		foreach (SubPackageDownLoadMobileClearInfoItem item in list)
		{
			item.UnSelectItem();
		}
	}

	public void SelectItem(int subIndex)
	{
		if (subIndex == 0)
		{
			TitleItem?.SelectItem();
			if (!(InfoItemLayout?.GetLayoutItemList() is List<SubPackageDownLoadMobileClearInfoItem> list))
			{
				return;
			}
			{
				foreach (SubPackageDownLoadMobileClearInfoItem item in list)
				{
					item.UnSelectItem();
				}
				return;
			}
		}
		TitleItem?.UnSelectItem();
		(InfoItemLayout?.GetLayoutItemByIndex(subIndex - 1) as SubPackageDownLoadMobileClearInfoItem)?.SelectItem();
	}

	public void OnClickItem(int subIndex)
	{
		if (subIndex == 0)
		{
			TitleItem.ClickItemOnGamePad();
		}
		else
		{
			(InfoItemLayout?.GetLayoutItemByIndex(subIndex - 1) as SubPackageDownLoadMobileClearInfoItem)?.ClickItemOnGamePad();
		}
	}
}
