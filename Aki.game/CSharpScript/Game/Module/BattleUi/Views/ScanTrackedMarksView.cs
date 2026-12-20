using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ScanTrackedMarksView : BattleChildView
{
	private readonly Dictionary<int, ScanTrackedMarks> TrackedMarks = new Dictionary<int, ScanTrackedMarks>();

	private readonly HashSet<int> TrackedMarksLoaded = new HashSet<int>();

	private readonly Dictionary<int, int> SpriteLoadIds = new Dictionary<int, int>();

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		BindEvents();
	}

	public override void Reset()
	{
		base.Reset();
		UnbindEvents();
		foreach (int value in SpriteLoadIds.Values)
		{
			LguiSpriteManager.Instance.CancelAsyncLoad(value);
		}
		SpriteLoadIds.Clear();
		TrackedMarks.Clear();
	}

	public void Update()
	{
		foreach (ScanTrackedMarks value in TrackedMarks.Values)
		{
			value.Update();
		}
	}

	private void ScanTrackedStart(int entityId, IScanCompositeResult? scanComposite)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (scanComposite == null || scanComposite.ScanInfos.Count <= 0)
		{
			return;
		}
		Entity entity = EntitySystem.Instance.Get(entityId);
		if (entity == null)
		{
			return;
		}
		TrackedMarksLoaded.Add(entityId);
		AActor actor = entity.GetComponent<BaseActorComponent>()?.Owner;
		GamePlayScanComposite scanCompositeConfig = scanComposite.ScanCompositeConfig;
		bool showDistance = scanCompositeConfig.ShowDistance;
		scanCompositeConfig = scanComposite.ScanCompositeConfig;
		bool needClampToEllipse = scanCompositeConfig.ClampToEllipse;
		foreach (GamePlayScan scanInfo in scanComposite.ScanInfos)
		{
			GamePlayScan scanInfoConfig = scanInfo;
			int level = scanInfoConfig.Color;
			if (scanInfoConfig.IconPath.Length == 0)
			{
				continue;
			}
			CancelSpriteLoad(entityId);
			bool isCompleted = false;
			int value = LguiSpriteManager.Instance.LoadAsync(scanInfoConfig.IconPath, (ULGUISpriteData_BaseObject? sprite) =>
			{
				isCompleted = true;
				SpriteLoadIds.Remove(entityId);
				if (sprite != null && ((UnrealObject)sprite).IsValid() && actor != null && TrackedMarksLoaded.Contains(entityId))
				{
					Vector val = Vector.Create(scanInfoConfig.Offset);
					BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
					GravityUtils.Instance.RotatedVectorByActorInitGravity(component, val);
					InnerAddTrackMark(entityId, sprite, 0f, string.Empty, null, actor, Vector.Create((IVector)(object)val), level, showDistance, needClampToEllipse);
				}
			}, 100);
			if (!isCompleted)
			{
				SpriteLoadIds[entityId] = value;
			}
			break;
		}
	}

	private void ScanTrackedEnd(int entityId)
	{
		TrackedMarksLoaded.Remove(entityId);
		CancelSpriteLoad(entityId);
		if (TrackedMarks.Remove(entityId, out ScanTrackedMarks value))
		{
			value.ToClose();
		}
	}

	private void CancelSpriteLoad(int entityId)
	{
		if (SpriteLoadIds.Remove(entityId, out var value))
		{
			LguiSpriteManager.Instance.CancelAsyncLoad(value);
		}
	}

	private void InnerAddTrackMark(int id, ULGUISpriteData_BaseObject markIconSprite, float markHideDis, string effectPath, Nullable originPosition = null, AActor? trackActor = null, Vector? offset = null, int? level = null, bool? showDistance = null, bool? needClampToEllipse = null)
	{
		if (!TrackedMarks.ContainsKey(id))
		{
			ScanTrackedMarks value = new ScanTrackedMarks(RootItem, markIconSprite, markHideDis, effectPath, originPosition, trackActor, offset, level, showDistance, needClampToEllipse);
			TrackedMarks[id] = value;
		}
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add<int, IScanCompositeResult>(EEventName.ScanTrackedStart, ScanTrackedStart);
		EventSystem.Instance.Add<int>(EEventName.ScanTrackedEnd, ScanTrackedEnd);
	}

	private void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.ScanTrackedStart, (Delegate)new Action<int, IScanCompositeResult>(ScanTrackedStart));
		EventSystem.Instance.Remove(EEventName.ScanTrackedEnd, (Delegate)new Action<int>(ScanTrackedEnd));
	}

	protected override bool DestroyOverride()
	{
		return true;
	}
}
