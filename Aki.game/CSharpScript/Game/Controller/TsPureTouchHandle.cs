using System;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class TsPureTouchHandle
{
	private TsBasePlayerController? PlayerController;

	private PlayerInputHandle? PlayerInputHandle;

	private FTouchBindingDelegate? OnTouchBeginDelegate;

	private FTouchBindingDelegate? OnTouchEndDelegate;

	private FTouchBindingDelegate? OnTouchMoveDelegate;

	public void Initialize(TsBasePlayerController? playerController, PlayerInputHandle? playerInputHandle)
	{
		PlayerController = playerController;
		PlayerInputHandle = playerInputHandle;
	}

	public void Reset()
	{
		PlayerController = null;
		PlayerInputHandle = null;
		if (OnTouchBeginDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchBegin));
			OnTouchBeginDelegate = null;
		}
		if (OnTouchEndDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchEnd));
			OnTouchEndDelegate = null;
		}
		if (OnTouchMoveDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchMove));
			OnTouchMoveDelegate = null;
		}
	}

	public void BindTouch()
	{
		if (PlayerController == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)37, "[TsPureTouchHandle::BindTouch]PlayerController为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (OnTouchBeginDelegate == null)
		{
			OnTouchBeginDelegate = DelegateUtils.ToManualReleaseDelegate<FTouchBindingDelegate>((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchBegin));
		}
		UKuroInputDelegateLibrary.RegisterTouchBinding((EInputEvent)0, (AActor)(object)PlayerController, ref OnTouchBeginDelegate);
		if (OnTouchEndDelegate == null)
		{
			OnTouchEndDelegate = DelegateUtils.ToManualReleaseDelegate<FTouchBindingDelegate>((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchEnd));
		}
		UKuroInputDelegateLibrary.RegisterTouchBinding((EInputEvent)1, (AActor)(object)PlayerController, ref OnTouchEndDelegate);
		if (OnTouchMoveDelegate == null)
		{
			OnTouchMoveDelegate = DelegateUtils.ToManualReleaseDelegate<FTouchBindingDelegate>((Delegate)new Action<TEnumAsByte<ETouchIndex>, FVector>(OnTouchMove));
		}
		UKuroInputDelegateLibrary.RegisterTouchBinding((EInputEvent)2, (AActor)(object)PlayerController, ref OnTouchMoveDelegate);
	}

	protected void OnTouchBegin(TEnumAsByte<ETouchIndex> touchIndex, FVector position)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerInputHandle != null)
		{
			PlayerInputHandle.TouchBegin(TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex), position);
			LogReportModel.Instance.RecordOperateTime();
		}
	}

	protected void OnTouchEnd(TEnumAsByte<ETouchIndex> touchIndex, FVector position)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerInputHandle != null)
		{
			PlayerInputHandle.TouchEnd(TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex), position);
		}
	}

	protected void OnTouchMove(TEnumAsByte<ETouchIndex> touchIndex, FVector position)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerInputHandle != null)
		{
			PlayerInputHandle.TouchMove(TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex), position);
		}
	}
}
