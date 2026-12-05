using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractGrid : GridProxyAbstract<IPanelPos>
{
	private class EComponentDefine
	{
		public const int BgSprite = 0;

		public const int QuicklySellItem = 1;
	}

	private DockyardInteractGridData InteractGridData;

	private UUISprite BgSprite;

	private readonly DockyardInteractPanelModel ParentModel;

	private EDockyardInteractGridShowType ShowTypeInternal;

	private Dictionary<EDockyardInteractGridShowType, Action> StateFunc;

	public EDockyardInteractGridShowType ShowType
	{
		get
		{
			return ShowTypeInternal;
		}
		set
		{
			if (ShowTypeInternal != value)
			{
				ShowTypeInternal = value;
				StateFunc[value]();
			}
		}
	}

	public bool IsFinishInteract => InteractGridData.IsFinish;

	private void SetEmptyState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridEmpty");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetOutlineState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridFinsh");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetPreviewErrorState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridError");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetPreviewOccupancyState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridReplace");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetPreviewMatchState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridFinsh");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetMatchState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridFinsh");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	public DockyardInteractGrid(DockyardInteractPanelModel parentModel)
	{
		ParentModel = parentModel;
		StateFunc = new Dictionary<EDockyardInteractGridShowType, Action>
		{
			{
				EDockyardInteractGridShowType.None,
				null
			},
			{
				EDockyardInteractGridShowType.Empty,
				SetEmptyState
			},
			{
				EDockyardInteractGridShowType.Outline,
				SetOutlineState
			},
			{
				EDockyardInteractGridShowType.PreviewError,
				SetPreviewErrorState
			},
			{
				EDockyardInteractGridShowType.PreviewOccupancy,
				SetPreviewOccupancyState
			},
			{
				EDockyardInteractGridShowType.PreviewMatch,
				SetPreviewMatchState
			},
			{
				EDockyardInteractGridShowType.Match,
				SetMatchState
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BgSprite = GetSprite(0);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(IPanelPos pos, bool isSelected, int gridIndex)
	{
		InteractGridData = ParentModel.GetInteractGridData(pos);
		ShowType = ((!InteractGridData.IsFinish) ? EDockyardInteractGridShowType.Empty : EDockyardInteractGridShowType.Match);
	}

	public void RefreshBgSprite(bool isAllMatch)
	{
		if (!isAllMatch)
		{
			ShowType = EDockyardInteractGridShowType.PreviewError;
		}
		else if (InteractGridData.IsFinish)
		{
			ShowType = EDockyardInteractGridShowType.PreviewOccupancy;
		}
		else
		{
			ShowType = EDockyardInteractGridShowType.PreviewMatch;
		}
	}

	public void ResetPreviewBg()
	{
		if (InteractGridData.IsFinish)
		{
			ShowType = EDockyardInteractGridShowType.Match;
		}
		else
		{
			ShowType = EDockyardInteractGridShowType.Empty;
		}
	}

	public int GetTargetItemId()
	{
		return InteractGridData.TargetId;
	}

	public override object GetKey(IPanelPos data, int displayIndex)
	{
		return data;
	}
}
