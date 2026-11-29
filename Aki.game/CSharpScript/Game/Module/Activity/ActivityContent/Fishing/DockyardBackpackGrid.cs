using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardBackpackGrid : GridProxyAbstract<IPanelPos>
{
	private class EComponentDefine
	{
		public const int BgSprite = 0;

		public const int QuicklySellSprite = 1;

		public const int SpriteMask = 2;
	}

	private DockyardBackpackGridData BackpackGridData;

	private IPanelPos BackpackGridPos;

	private readonly DockyardBackpackPanelModelBase ParentModel;

	private EFishingGridShowType ShowTypeInternal;

	private UUISprite BgSprite;

	private UUISprite QuicklySellSprite;

	private UiSequencePlayer SequencePlayer;

	private UiSequencePlayer RootSequence;

	private readonly Dictionary<EFishingGridShowType, Action> StateFunc;

	public EFishingGridShowType ShowType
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

	private void SetDisableState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridSellDisable");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetEmptyState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridEmpty");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetPreviewState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridFinsh");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetSingleOccupancyState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridReplace");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetMultiOccupancyState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridError");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetProhibitState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridError");
		SetSpriteByPath(resourcePath, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	private void SetFinishState()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int previewBackpackData = ParentModel.GetPreviewBackpackData(BackpackGridPos);
		DockyardItemBlockData itemBlockData = ParentModel.BackpackData.GetItemBlockData(previewBackpackData);
		FishingQuality fishingQualityConfig = FishingConfig.Instance.GetFishingQualityConfig(itemBlockData.Data.Quality);
		SetSpriteByPath(fishingQualityConfig.GridSprite, BgSprite, setSize: false);
		((UUIItem)BgSprite).SetUIActive(true);
	}

	public DockyardBackpackGrid(DockyardBackpackPanelModelBase parentModel)
	{
		ParentModel = parentModel;
		StateFunc = new Dictionary<EFishingGridShowType, Action>
		{
			{
				EFishingGridShowType.None,
				null
			},
			{
				EFishingGridShowType.Disable,
				SetDisableState
			},
			{
				EFishingGridShowType.Empty,
				SetEmptyState
			},
			{
				EFishingGridShowType.Preview,
				SetPreviewState
			},
			{
				EFishingGridShowType.SingleOccupancy,
				SetSingleOccupancyState
			},
			{
				EFishingGridShowType.MultiOccupancy,
				SetMultiOccupancyState
			},
			{
				EFishingGridShowType.Prohibit,
				SetProhibitState
			},
			{
				EFishingGridShowType.Finish,
				SetFinishState
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BgSprite = GetSprite(0);
		QuicklySellSprite = GetSprite(1);
		SequencePlayer = new UiSequencePlayer((UUIItem)(object)QuicklySellSprite);
		RootSequence = new UiSequencePlayer(RootItem);
		SetSpriteMaskActive(value: false);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
		RootSequence.Clear();
	}

	private void SetQuicklySellSuccessState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)QuicklySellSprite).SetColor(FColor.FromHex("#DAC8AC"));
		((UUIItem)QuicklySellSprite).SetUIActive(true);
		if (!SequencePlayer.IsSequenceInPlaying("Activate"))
		{
			SequencePlayer.PlaySequencePurely("Activate");
		}
	}

	private void SetQuicklySellFailureState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)QuicklySellSprite).SetColor(FColor.FromHex("#F88D99"));
		((UUIItem)QuicklySellSprite).SetUIActive(true);
		if (!SequencePlayer.IsSequenceInPlaying("Activate"))
		{
			SequencePlayer.PlaySequencePurely("Activate");
		}
	}

	private void SetQuicklySellNormalState()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)QuicklySellSprite).SetUIActive(BackpackGridData.IsQuicklySell);
		SequencePlayer.StopSequenceByKey("Activate", needEvent: true, toLastFrame: true);
		if (BackpackGridData.IsQuicklySell)
		{
			((UUIItem)QuicklySellSprite).SetColor(FColor.FromHex("#FFFFFF"));
		}
	}

	public bool InDisable()
	{
		return !BackpackGridData.IsValid;
	}

	public bool IsQuicklySell()
	{
		return BackpackGridData.IsQuicklySell;
	}

	public override void Refresh(IPanelPos pos, bool isSelected, int gridIndex)
	{
		BackpackGridPos = pos;
		BackpackGridData = ParentModel.BackpackData.GetBackpackGridData(pos);
		((UUIItem)QuicklySellSprite).SetUIActive(BackpackGridData.IsQuicklySell);
		ShowType = (InDisable() ? EFishingGridShowType.Disable : EFishingGridShowType.Empty);
	}

	public void RefreshPreview(int id, EFishingGridShowType showType)
	{
		if (InDisable())
		{
			ShowType = EFishingGridShowType.Prohibit;
			return;
		}
		if (ParentModel.IsInSelectState)
		{
			SetSpriteMaskActive(value: false);
		}
		switch (showType)
		{
		case EFishingGridShowType.Preview:
			ParentModel.SetPreviewBackpackData(BackpackGridPos, id);
			ShowType = EFishingGridShowType.Preview;
			break;
		case EFishingGridShowType.Finish:
			ParentModel.SetPreviewBackpackData(BackpackGridPos, id);
			ShowType = EFishingGridShowType.Finish;
			break;
		default:
			ShowType = showType;
			break;
		}
	}

	public void RefreshQuicklySell(EFishingQuicklySellType showType)
	{
		switch (showType)
		{
		case EFishingQuicklySellType.QuicklySellSuccess:
			SetQuicklySellSuccessState();
			break;
		case EFishingQuicklySellType.QuicklySellFailure:
			SetQuicklySellFailureState();
			break;
		case EFishingQuicklySellType.Normal:
			SetQuicklySellNormalState();
			break;
		}
	}

	public void ResetQuicklySell()
	{
		RefreshQuicklySell(EFishingQuicklySellType.Normal);
	}

	public void ResetPreviewBgForce()
	{
		if (InDisable())
		{
			ShowType = EFishingGridShowType.Disable;
			return;
		}
		ParentModel.SetPreviewBackpackData(BackpackGridPos, -1);
		ShowType = EFishingGridShowType.Empty;
	}

	public void ResetPreviewBg(int id)
	{
		if (InDisable())
		{
			ShowType = EFishingGridShowType.Disable;
			return;
		}
		int previewBackpackData = ParentModel.GetPreviewBackpackData(BackpackGridPos);
		if (previewBackpackData == id || previewBackpackData == -1)
		{
			ParentModel.SetPreviewBackpackData(BackpackGridPos, -1);
			ShowType = EFishingGridShowType.Empty;
			SetSpriteMaskActive(value: false);
		}
		else
		{
			ShowType = EFishingGridShowType.Finish;
			SetSpriteMaskActive(ParentModel.IsInSelectState);
		}
	}

	public void SetItemBlockId(int id)
	{
		ParentModel.SetPreviewBackpackData(BackpackGridPos, id);
	}

	public int GetItemBlockId()
	{
		return ParentModel.GetPreviewBackpackData(BackpackGridPos);
	}

	public override object GetKey(IPanelPos data, int displayIndex)
	{
		return data;
	}

	public void SetSpriteMaskActive(bool value)
	{
		((UUIItem)GetSprite(2)).SetUIActive(value);
	}

	public void PlaySequence(string sequenceName)
	{
		RootSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		RootSequence.PlaySequencePurely(sequenceName);
	}
}
