using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineGuideLineHost
{
	private readonly ICombineLineOwner Owner;

	private readonly EDragSourceKind OwnerSource;

	private readonly ActivityDangoBrawlData ActData;

	private readonly UUIItem LineTemplate;

	private readonly UUIItem LineContainer;

	private readonly List<UUIItem> LinePool = new List<UUIItem>();

	private CombineItem[] Partners = Array.Empty<CombineItem>();

	private readonly List<ICombineLineOwner> CurrentPartnerOwners = new List<ICombineLineOwner>();

	private readonly Dictionary<int, int> PartnerRequesterUids = new Dictionary<int, int>();

	private ECombineLineShowReason ShowReasonMask;

	private readonly int OwnerUid;

	public bool IsShowing => ShowReasonMask != ECombineLineShowReason.None;

	public int GetCachedUid()
	{
		return OwnerUid;
	}

	public DangoBrawlCombineGuideLineHost(ICombineLineOwner owner, EDragSourceKind ownerSource, ActivityDangoBrawlData actData, UUIItem lineTemplate, UUIItem lineContainer)
	{
		Owner = owner;
		OwnerSource = ownerSource;
		ActData = actData;
		LineTemplate = lineTemplate;
		LineContainer = lineContainer;
		LineTemplate.SetUIActive(false);
		OwnerUid = owner.GetOwnerUid();
		EventSystem.Instance.Add<EInteractionState>(EEventName.OnDangoBrawlInteractionStateChanged, OnInteractionStateChanged);
	}

	public void Destroy()
	{
		EventSystem.Instance.Remove<EInteractionState>(EEventName.OnDangoBrawlInteractionStateChanged, OnInteractionStateChanged);
		HideAll();
		PartnerRequesterUids.Clear();
		LinePool.Clear();
	}

	public void SetReason(ECombineLineShowReason reason, bool on)
	{
		ECombineLineShowReason showReasonMask = ShowReasonMask;
		ECombineLineShowReason eCombineLineShowReason = (on ? (showReasonMask | reason) : (showReasonMask & ~reason));
		if (eCombineLineShowReason == showReasonMask)
		{
			return;
		}
		ShowReasonMask = eCombineLineShowReason;
		if (eCombineLineShowReason == ECombineLineShowReason.None)
		{
			HideAll();
			return;
		}
		bool flag = (showReasonMask & ~ECombineLineShowReason.Partner) != 0;
		bool flag2 = (eCombineLineShowReason & ~ECombineLineShowReason.Partner) != 0;
		bool flag3 = OwnerSource == EDragSourceKind.Shop && HasHotzoneReason(showReasonMask) != HasHotzoneReason(eCombineLineShowReason);
		if ((showReasonMask == ECombineLineShowReason.None || flag != flag2) | flag3)
		{
			bool cascadeToPartners = HasHotzoneReason(eCombineLineShowReason);
			RebuildLines(cascadeToPartners);
		}
	}

	private static bool HasHotzoneReason(ECombineLineShowReason mask)
	{
		return (mask & (ECombineLineShowReason.Hover | ECombineLineShowReason.Drag | ECombineLineShowReason.Holding)) != 0;
	}

	public void SetPartnerReason(int requesterUid, bool on)
	{
		int num = (PartnerRequesterUids.TryGetValue(requesterUid, out var value) ? value : 0);
		int num2 = (on ? (num + 1) : (num - 1));
		if (num2 <= 0)
		{
			PartnerRequesterUids.Remove(requesterUid);
		}
		else
		{
			PartnerRequesterUids[requesterUid] = num2;
		}
		bool flag = num == 0 != num2 <= 0;
		SetReason(ECombineLineShowReason.Partner, PartnerRequesterUids.Count > 0);
		if (flag && ShowReasonMask != ECombineLineShowReason.None)
		{
			RebuildLines(cascadeToPartners: false);
		}
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		if (state == EInteractionState.Idle)
		{
			SetReason(ECombineLineShowReason.Holding, on: false);
			return;
		}
		IDragVisual dragVisual = (DangoBrawlModel.Instance.GetTouchController()?.GetInteractionFsm().GetPayLoad())?.Visual;
		bool flag = dragVisual != null && dragVisual.Source == OwnerSource && dragVisual.SourceUid == OwnerUid;
		SetReason(ECombineLineShowReason.Holding, flag);
	}

	public void RefreshAnglesAndPartners()
	{
		RefreshAngles();
		foreach (ICombineLineOwner currentPartnerOwner in CurrentPartnerOwners)
		{
			currentPartnerOwner.RefreshLineAngles();
		}
	}

	public void RebuildSelf()
	{
		if (ShowReasonMask == ECombineLineShowReason.None)
		{
			return;
		}
		RebuildLines(cascadeToPartners: false);
		foreach (ICombineLineOwner currentPartnerOwner in CurrentPartnerOwners)
		{
			currentPartnerOwner.RefreshLineAngles();
		}
	}

	public void RebuildShowing()
	{
		if (ShowReasonMask != ECombineLineShowReason.None)
		{
			bool cascadeToPartners = HasHotzoneReason(ShowReasonMask);
			RebuildLines(cascadeToPartners);
		}
	}

	public void RefreshAngles()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (ShowReasonMask == ECombineLineShowReason.None || Partners.Length == 0)
		{
			return;
		}
		Nullable ownerStartLgui = GetOwnerStartLgui();
		if (!ownerStartLgui.HasValue)
		{
			return;
		}
		DangoBrawlItemViewRegistry viewRegistry = DangoBrawlModel.Instance.GetViewRegistry();
		for (int i = 0; i < Partners.Length; i++)
		{
			CombineItem combineItem = Partners[i];
			if (i >= LinePool.Count)
			{
				break;
			}
			UUIItem val = LinePool[i];
			if (((UnrealObject)val).IsValid())
			{
				Nullable partnerStartLgui = GetPartnerStartLgui(combineItem.Uid, viewRegistry);
				if (!partnerStartLgui.HasValue)
				{
					val.SetUIActive(false);
					continue;
				}
				val.SetUIActive(true);
				float num = DangoBrawlCombineUtil.CalcCombineLineAngleDeg(ownerStartLgui.Value, partnerStartLgui.Value);
				FRotator val2 = new FRotator(0f, num, 0f);
				val.SetUIRelativeRotation(ref val2);
				float num2 = partnerStartLgui.Value.X - ownerStartLgui.Value.X;
				float num3 = partnerStartLgui.Value.Y - ownerStartLgui.Value.Y;
				float value = (float)Math.Sqrt(num2 * num2 + num3 * num3) * 0.5f;
				val.SetWidth(Math.Clamp(value, 60f, 136f));
			}
		}
	}

	private void RebuildLines(bool cascadeToPartners = true)
	{
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = OwnerSource == EDragSourceKind.Shop && !HasHotzoneReason(ShowReasonMask);
		CombineItem[] array2;
		if (ShowReasonMask == ECombineLineShowReason.Partner && PartnerRequesterUids.Count > 0)
		{
			CombineItem[] array = new CombineItem[PartnerRequesterUids.Count];
			int num = 0;
			foreach (int key in PartnerRequesterUids.Keys)
			{
				array[num++] = new CombineItem
				{
					Uid = key
				};
			}
			array2 = array;
		}
		else
		{
			EDragSourceKind[] validSources = ((!flag) ? null : new EDragSourceKind[2]
			{
				EDragSourceKind.Bag,
				EDragSourceKind.Bench
			});
			array2 = DangoBrawlCombineUtil.GetCombinePartnerUids(OwnerUid, ActData, OwnerSource, validSources);
			if (flag && PartnerRequesterUids.Count > 0)
			{
				List<CombineItem> list = new List<CombineItem>(array2);
				foreach (int key2 in PartnerRequesterUids.Keys)
				{
					bool flag2 = false;
					CombineItem[] array3 = array2;
					for (int i = 0; i < array3.Length; i++)
					{
						if (array3[i].Uid == key2)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						list.Add(new CombineItem
						{
							Uid = key2
						});
					}
				}
				array2 = list.ToArray();
			}
		}
		Partners = array2;
		foreach (ICombineLineOwner currentPartnerOwner in CurrentPartnerOwners)
		{
			currentPartnerOwner.NotifyAsPartner(OwnerUid, show: false);
		}
		CurrentPartnerOwners.Clear();
		EnsurePoolSize(array2.Length);
		foreach (UUIItem item in LinePool)
		{
			item.SetUIActive(false);
		}
		if (array2.Length == 0)
		{
			return;
		}
		LineContainer.SetUIActive(true);
		FVector2D ownerStartLocalPos = GetOwnerStartLocalPos();
		DangoBrawlItemViewRegistry viewRegistry = DangoBrawlModel.Instance.GetViewRegistry();
		for (int j = 0; j < array2.Length && j < LinePool.Count; j++)
		{
			UUIItem val = LinePool[j];
			if (val == null || !((UnrealObject)val).IsValid())
			{
				continue;
			}
			val.SetUIRelativeLocation(new FVector(ownerStartLocalPos.X, ownerStartLocalPos.Y, 0f));
			val.SetUIActive(true);
			if (cascadeToPartners)
			{
				ICombineLineOwner combineLineOwner = viewRegistry?.GetLineOwner(array2[j].Uid);
				if (combineLineOwner != null)
				{
					combineLineOwner.NotifyAsPartner(OwnerUid, show: true);
					CurrentPartnerOwners.Add(combineLineOwner);
				}
			}
		}
		RefreshAngles();
	}

	private void HideAll()
	{
		foreach (UUIItem item in LinePool)
		{
			item.SetUIActive(false);
		}
		LineContainer.SetUIActive(false);
		foreach (ICombineLineOwner currentPartnerOwner in CurrentPartnerOwners)
		{
			currentPartnerOwner.NotifyAsPartner(OwnerUid, show: false);
		}
		CurrentPartnerOwners.Clear();
		Partners = Array.Empty<CombineItem>();
	}

	private void EnsurePoolSize(int size)
	{
		while (LinePool.Count < size)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(LineTemplate, (USceneComponent?)(object)LineContainer);
			val.SetUIActive(false);
			LinePool.Add(val);
		}
	}

	private Nullable GetOwnerStartLgui()
	{
		UUIItem ownerRootItem = Owner.GetOwnerRootItem();
		if (ownerRootItem == null || !((UnrealObject)ownerRootItem).IsValid())
		{
			return null;
		}
		return DangoBrawlCombineUtil.GetItemStartLguiPos(ownerRootItem, Owner.GetOwnerConfigId());
	}

	private static Nullable GetPartnerStartLgui(int partnerUid, DangoBrawlItemViewRegistry? registry)
	{
		ICombineLineOwner combineLineOwner = registry?.GetLineOwner(partnerUid);
		UUIItem val = combineLineOwner?.GetOwnerRootItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return DangoBrawlCombineUtil.GetItemStartLguiPos(val, combineLineOwner.GetOwnerConfigId());
		}
		IDangoBrawlDraggableView dangoBrawlDraggableView = registry?.GetView(partnerUid);
		if (dangoBrawlDraggableView == null)
		{
			return null;
		}
		UUIItem draggableRootItem = dangoBrawlDraggableView.GetDraggableRootItem();
		if (!((UnrealObject)draggableRootItem).IsValid())
		{
			return null;
		}
		return DangoBrawlCombineUtil.GetItemStartLguiPos(draggableRootItem, dangoBrawlDraggableView.MyConfigId);
	}

	private FVector2D GetOwnerStartLocalPos()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int ownerConfigId = Owner.GetOwnerConfigId();
		if (ownerConfigId <= 0)
		{
			return new FVector2D(0f, 0f);
		}
		FVector2D linkCenterOffset = DangoBrawlCombineUtil.GetLinkCenterOffset(DangoBrawlUtil.GetTemplateId(ownerConfigId));
		return new FVector2D(linkCenterOffset.X, linkCenterOffset.Y);
	}
}
