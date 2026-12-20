using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographGuessPointItem : UiPanelBase
{
	private class OutOfScreenArrowItem : UiPanelBase
	{
		protected override void OnRegisterComponent()
		{
			int num = 1;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = (0, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		public void SetDirection(float angle)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				FRotator val = new FRotator(0f, angle, 0f);
				item.SetUIRelativeRotation(ref val);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateOutOfScreenArrowAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographGuessPointItem _003C_003E4__this;

		private OutOfScreenArrowItem _003Carrow_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographGuessPointItem geographGuessPointItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				if (!geographGuessPointItem.IsCreatingOutOfScreenArrow && geographGuessPointItem.RootItem != null)
				{
					geographGuessPointItem.IsCreatingOutOfScreenArrow = true;
					_003Carrow_003E5__2 = new OutOfScreenArrowItem();
					UniTask val2 = _003Carrow_003E5__2.CreateThenShowByResourceIdAsync("UiItem_MarkOut_Prefab", geographGuessPointItem.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateOutOfScreenArrowAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00cd:
				_003Carrow_003E5__2.Destroy();
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				geographGuessPointItem.IsCreatingOutOfScreenArrow = false;
				if (geographGuessPointItem.IsDestroyOrDestroying)
				{
					goto IL_00cd;
				}
				UUIItem? rootItem = geographGuessPointItem.RootItem;
				if (rootItem == null || !((UnrealObject)rootItem).IsValid())
				{
					goto IL_00cd;
				}
				geographGuessPointItem.OutOfScreenArrow = _003Carrow_003E5__2;
				geographGuessPointItem.ApplyOutOfScreenArrow();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Carrow_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Carrow_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private OutOfScreenArrowItem? OutOfScreenArrow;

	private bool IsCreatingOutOfScreenArrow;

	private float? PendingArrowAngle;

	private bool IsOutOfScreenArrowVisible = true;

	private const float CluePicFadeDuration = 0.2f;

	private ULTweener? CluePicTweener;

	private FLTweenFloatSetterDynamic? CluePicTweenDelegate;

	private bool? CluePicTargetVisible;

	private int CluePicTweenVersion;

	private Nullable CluePicPadding;

	private const float AnswerLineFadeDuration = 0.2f;

	private ULTweener? AnswerLineTweener;

	private FLTweenFloatSetterDynamic? AnswerLineTweenDelegate;

	private bool? AnswerLineTargetVisible;

	private int AnswerLineTweenVersion;

	public FVector2D DisplayAnchor
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		CacheCluePicLayout();
		SetCluePicVisible(visible: false, immediate: true);
		UUIText? text = GetText(10);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		KillCluePicTween();
		if (CluePicTweenDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnCluePicTweenUpdate));
			CluePicTweenDelegate = null;
		}
		KillAnswerLineTween();
		if (AnswerLineTweenDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnAnswerLineTweenUpdate));
			AnswerLineTweenDelegate = null;
		}
		OutOfScreenArrow?.Destroy();
		OutOfScreenArrow = null;
		base.OnBeforeDestroy();
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUI2DLineRaw));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetPosition(FVector2D localPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		DisplayAnchor = localPosition;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(localPosition);
		}
	}

	public bool SetPositionClampToRect(FVector2D screenAnchor, float minX, float maxX, float minY, float maxY)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (minX > maxX)
		{
			minX = (maxX = (minX + maxX) * 0.5f);
		}
		if (minY > maxY)
		{
			minY = (maxY = (minY + maxY) * 0.5f);
		}
		float x = screenAnchor.X;
		float y = screenAnchor.Y;
		if (x >= minX && x <= maxX && y >= minY && y <= maxY)
		{
			SetPosition(screenAnchor);
			SetOutOfScreenArrow(null);
			return false;
		}
		float num = (minX + maxX) * 0.5f;
		float num2 = (minY + maxY) * 0.5f;
		float num3 = x - num;
		float num4 = y - num2;
		float val;
		if (num3 > 0f)
		{
			val = (maxX - num) / num3;
		}
		else
		{
			val = ((num3 < 0f) ? ((minX - num) / num3) : float.MaxValue);
		}
		float val2;
		if (num4 > 0f)
		{
			val2 = (maxY - num2) / num4;
		}
		else
		{
			val2 = ((num4 < 0f) ? ((minY - num2) / num4) : float.MaxValue);
		}
		float num5 = Math.Min(val, val2);
		SetPosition(new FVector2D(num + num3 * num5, num2 + num4 * num5));
		SetOutOfScreenArrow((float)(Math.Atan2(num4, num3) * 180.0 / Math.PI) - 90f);
		return true;
	}

	private void SetOutOfScreenArrow(float? angle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PendingArrowAngle = angle;
		if (OutOfScreenArrow == null)
		{
			if (angle.HasValue)
			{
				UniTaskExtensions.Forget(CreateOutOfScreenArrowAsync());
			}
		}
		else
		{
			ApplyOutOfScreenArrow();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateOutOfScreenArrowAsync_003Ed__25))]
	private UniTask CreateOutOfScreenArrowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateOutOfScreenArrowAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateOutOfScreenArrowAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyOutOfScreenArrow()
	{
		if (PendingArrowAngle.HasValue)
		{
			OutOfScreenArrow?.SetDirection(PendingArrowAngle.Value);
		}
		OutOfScreenArrow?.SetUiActive(IsOutOfScreenArrowVisible && PendingArrowAngle.HasValue);
	}

	protected void SetOutOfScreenArrowVisible(bool visible)
	{
		IsOutOfScreenArrowVisible = visible;
		ApplyOutOfScreenArrow();
	}

	public virtual void SetCluePicVisible(bool visible, bool immediate = false)
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		UUIItem panel = GetItem(7);
		if (panel == null || !((UnrealObject)panel).IsValid())
		{
			OnCluePicVisibilitySettled(visible);
			return;
		}
		if (!immediate && CluePicTargetVisible == visible)
		{
			if (CluePicTweener == null)
			{
				OnCluePicVisibilitySettled(visible);
			}
			return;
		}
		KillCluePicTween();
		CluePicTargetVisible = visible;
		float targetAlpha = (visible ? 1f : 0f);
		float num = (panel.IsUIActiveSelf() ? panel.GetAlpha() : 0f);
		if (immediate || Math.Abs(num - targetAlpha) < 0.001f)
		{
			panel.SetAlpha(targetAlpha);
			panel.SetUIActive(visible);
			OnCluePicVisibilitySettled(visible);
			return;
		}
		panel.SetAlpha(num);
		panel.SetUIActive(true);
		if (CluePicTweenDelegate == null)
		{
			CluePicTweenDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnCluePicTweenUpdate));
		}
		int version = CluePicTweenVersion;
		CluePicTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, CluePicTweenDelegate, num, targetAlpha, 0.2f * Math.Abs(targetAlpha - num), 0f, (LTweenEase)0);
		CluePicTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			if (version == CluePicTweenVersion && !IsDestroyOrDestroying && ((UnrealObject)panel).IsValid())
			{
				CluePicTweener = null;
				panel.SetAlpha(targetAlpha);
				panel.SetUIActive(visible);
				OnCluePicVisibilitySettled(visible);
			}
		}));
	}

	protected virtual void OnCluePicVisibilitySettled(bool visible)
	{
	}

	private void OnCluePicTweenUpdate(float alpha)
	{
		if (!IsDestroyOrDestroying)
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetAlpha(alpha);
			}
		}
	}

	private void KillCluePicTween()
	{
		CluePicTweenVersion++;
		ULTweener? cluePicTweener = CluePicTweener;
		if (cluePicTweener != null && ((UnrealObject)cluePicTweener).IsValid())
		{
			CluePicTweener.Kill(false);
		}
		CluePicTweener = null;
	}

	protected void SetClueMarkVisible(bool visible)
	{
		UUIItem item = GetItem(6);
		if (item == null)
		{
			return;
		}
		if (!visible)
		{
			UUIItem val = GetItem(7);
			while (val != null && val != RootItem)
			{
				if (val == item)
				{
					return;
				}
				val = val.GetParentAsUIItem();
			}
		}
		item.SetUIActive(visible);
	}

	private void CacheCluePicLayout()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!CluePicPadding.HasValue)
		{
			UUIItem item = GetItem(7);
			UUITexture cluePicTexture = GetCluePicTexture();
			if (item != null && cluePicTexture != null)
			{
				CluePicPadding = new FVector2D(item.GetWidth() - ((UUIItem)cluePicTexture).GetWidth(), item.GetHeight() - ((UUIItem)cluePicTexture).GetHeight());
			}
		}
	}

	protected void SetCluePicSize(float width, float height)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		UUITexture cluePicTexture = GetCluePicTexture();
		if (item != null && cluePicTexture != null && !(width <= 0f) && !(height <= 0f))
		{
			CacheCluePicLayout();
			FVector2D val = CluePicPadding ?? new FVector2D(0f, 0f);
			FVector val2 = new FVector(1f, 1f, 1f);
			item.SetUIRelativeScale3D(ref val2);
			item.SetWidth(width + val.X);
			item.SetHeight(height + val.Y);
			((UUIItem)cluePicTexture).SetWidth(width);
			((UUIItem)cluePicTexture).SetHeight(height);
		}
	}

	protected UUITexture? GetCluePicTexture()
	{
		return GetTexture(8);
	}

	public void SetAlpha(float alpha)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(alpha);
		}
	}

	public void BringToFront()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAsLastHierarchy();
		}
	}

	public void SetRootSubLayerOrder(int order)
	{
		ULGUICanvas? ownCanvas = GetOwnCanvas(RootItem);
		if (ownCanvas != null)
		{
			ownCanvas.SetSubLayerOrder(order);
		}
		ULGUICanvas? ownCanvas2 = GetOwnCanvas(GetItem(11));
		if (ownCanvas2 != null)
		{
			ownCanvas2.SetSubLayerOrder(order);
		}
	}

	private static ULGUICanvas? GetOwnCanvas(UUIItem? item)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass())) : null);
		}
		return (ULGUICanvas?)((obj is ULGUICanvas) ? obj : null);
	}

	public void SetScore(int score)
	{
		string text = score.ToString();
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(text, true);
		}
	}

	public void SetAnswerLine(Nullable offsetToAnswer)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UUI2DLineRaw uiLineRaw = GetUiLineRaw(9);
		if (uiLineRaw != null)
		{
			if (!offsetToAnswer.HasValue)
			{
				((UUIItem)uiLineRaw).SetUIActive(false);
				return;
			}
			TArray<FVector2D> val = new TArray<FVector2D>();
			val.Add(new FVector2D(0f, 0f));
			val.Add(offsetToAnswer.Value);
			((UUI2DLineRendererBase)uiLineRaw).SetEndType((EUI2DLineRenderer_EndType)0);
			uiLineRaw.SetPoints(ref val, false);
			((UUIItem)uiLineRaw).SetUIActive(true);
		}
	}

	public void SetAnswerLineFadeVisible(bool visible)
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		UUI2DLineRaw line = GetUiLineRaw(9);
		if (line == null || !((UnrealObject)line).IsValid() || AnswerLineTargetVisible == visible)
		{
			return;
		}
		KillAnswerLineTween();
		AnswerLineTargetVisible = visible;
		float targetAlpha = (visible ? 1f : 0f);
		float alpha = ((UUIItem)line).GetAlpha();
		if (Math.Abs(alpha - targetAlpha) < 0.001f)
		{
			((UUIItem)line).SetAlpha(targetAlpha);
			return;
		}
		if (AnswerLineTweenDelegate == null)
		{
			AnswerLineTweenDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnAnswerLineTweenUpdate));
		}
		int version = AnswerLineTweenVersion;
		AnswerLineTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, AnswerLineTweenDelegate, alpha, targetAlpha, 0.2f * Math.Abs(targetAlpha - alpha), 0f, (LTweenEase)0);
		AnswerLineTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			if (version == AnswerLineTweenVersion && !IsDestroyOrDestroying && ((UnrealObject)line).IsValid())
			{
				AnswerLineTweener = null;
				((UUIItem)line).SetAlpha(targetAlpha);
			}
		}));
	}

	private void OnAnswerLineTweenUpdate(float alpha)
	{
		if (!IsDestroyOrDestroying)
		{
			UUI2DLineRaw? uiLineRaw = GetUiLineRaw(9);
			if (uiLineRaw != null)
			{
				((UUIItem)uiLineRaw).SetAlpha(alpha);
			}
		}
	}

	private void KillAnswerLineTween()
	{
		AnswerLineTweenVersion++;
		ULTweener? answerLineTweener = AnswerLineTweener;
		if (answerLineTweener != null && ((UnrealObject)answerLineTweener).IsValid())
		{
			AnswerLineTweener.Kill(false);
		}
		AnswerLineTweener = null;
	}

	public void ShowAs(EGeographPointMarkType type)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(type == EGeographPointMarkType.History);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(type == EGeographPointMarkType.New);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(type == EGeographPointMarkType.True);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(type == EGeographPointMarkType.Clue);
		}
	}

	protected void SetNumText(int stage)
	{
		UUIText? text = GetText(10);
		if (text != null)
		{
			text.SetText(stage.ToString(), true);
		}
	}

	public void SetCheckVisible(bool visible)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}

	protected void SetNumTextVisible(bool visible)
	{
		UUIText? text = GetText(10);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(visible);
		}
	}
}
