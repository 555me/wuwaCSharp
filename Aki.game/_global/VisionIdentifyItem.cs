using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionIdentifyItem : GridProxyAbstract<VisionSubPropViewData>
{
	private enum EComponent
	{
		AttributeText,
		NumText,
		ArrowItem,
		BgSprite,
		PointText,
		Button,
		PointTextTransition,
		ArrowSpriteTransition,
		AttributeTextTransition,
		HighLightItem,
		SprPointTransition
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAndUpdate_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionIdentifyItem _003C_003E4__this;

		public float delayTime;

		public float animateTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionIdentifyItem CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals14.AnimationCustomPromise = new CustomPromise();
					if (delayTime > 0f)
					{
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							CS_0024_003C_003E8__locals14.LevelSequence?.PlaySequencePurely("Update");
						}), delayTime, (Stat)null, (string)null, true, 1f);
					}
					else
					{
						CS_0024_003C_003E8__locals14.LevelSequence?.PlaySequencePurely("Update");
					}
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						CustomPromise? animationCustomPromise = CS_0024_003C_003E8__locals14.AnimationCustomPromise;
						if (animationCustomPromise != null)
						{
							animationCustomPromise.SetResult();
						}
					}), delayTime + animateTime, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals14.AnimationCustomPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAndUpdate_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				VisionSubPropData currentData = CS_0024_003C_003E8__locals14.CurrentData;
				if (currentData != null)
				{
					CS_0024_003C_003E8__locals14.RefreshAttributeName(currentData);
					CS_0024_003C_003E8__locals14.RefreshAttributeNum(currentData);
					CS_0024_003C_003E8__locals14.RefreshButtonJumpState(currentData);
					CS_0024_003C_003E8__locals14.RefreshSpriteBg(currentData);
					CS_0024_003C_003E8__locals14.RefreshTransitionColor(currentData);
					CS_0024_003C_003E8__locals14.RefreshHighLight(CS_0024_003C_003E8__locals14.ViewData);
					CS_0024_003C_003E8__locals14.RefreshTextColor(currentData);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private const string NORMALCOLOR = "F9FFFFCC";

	private const string GREENCOLOR = "F7EBA6FF";

	private const string WHITECOLOR = "F9FFFFCC";

	private const string GRAYCOLOR = "F9FFFF66";

	private string SourceViewName = "";

	private VisionSubPropData? CurrentData;

	private LevelSequencePlayer? LevelSequence;

	private CustomPromise? AnimationCustomPromise;

	private PhantomDataBase? VisionData;

	private VisionSubPropViewData? ViewData;

	public override void Refresh(VisionSubPropViewData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			Update(data, data.SourceView);
		}
	}

	public override object GetKey(VisionSubPropViewData data, int displayIndex)
	{
		return GridIndex;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickButton)) };
	}

	private void OnClickButton()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.VisionIntensifyView))
		{
			EventSystem.Instance.Emit(EEventName.OnClickVisionIntensifyItemJump);
		}
		else if (VisionData != null)
		{
			VisionIntensifyViewPassData visionIntensifyViewPassData = new VisionIntensifyViewPassData();
			visionIntensifyViewPassData.UniqueId = VisionData.GetIncrId();
			UiManager.Instance.OpenView(EUiViewName.VisionIntensifyView, visionIntensifyViewPassData, (bool _1, int _2) =>
			{
				EventSystem.Instance.Emit(EEventName.OnClickVisionIntensifyItemJump);
			});
		}
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(GetRootItem());
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAndUpdate_003Ed__16))]
	public UniTask PlaySequenceAndUpdate(float delayTime, float animateTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAndUpdate_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.delayTime = delayTime;
		obj.animateTime = animateTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAndUpdate_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Update(VisionSubPropViewData data, string sourceView)
	{
		ViewData = data;
		VisionSubPropData data2 = data.Data;
		SourceViewName = sourceView;
		VisionData = data.CurrentVisionData;
		CurrentData = data2;
		if (!data.IfPreCache)
		{
			RefreshAttributeName(data2);
			RefreshAttributeNum(data2);
			RefreshButtonJumpState(data2);
			RefreshSpriteBg(data2);
			RefreshTransitionColor(data2);
			RefreshHighLight(data);
			RefreshTextColor(data2);
		}
	}

	private void RefreshButtonJumpState(VisionSubPropData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.SlotState == EVisionSlotState.UnlockAndNoProp && CheckCanJump();
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetRaycastTarget(flag);
		GetItem(2).SetUIActive(flag);
	}

	private bool CheckCanJump()
	{
		bool flag = PhantomBattleModel.Instance.GetVisionLevelUpIdentify() == EVisionLevelUpIdentify.EnableIdentify;
		if (!(SourceViewName == "VisionLevelUpView") || flag)
		{
			return SourceViewName == "VisionEquipmentView";
		}
		return true;
	}

	private string GetColor(VisionSubPropData data)
	{
		string result = "";
		if (data.SlotState == EVisionSlotState.Lock)
		{
			result = "F9FFFF66";
		}
		else if (data.SlotState == EVisionSlotState.UnlockAndNoProp)
		{
			result = ((!IfShowLikeLevelUpView()) ? "F9FFFFCC" : "F7EBA6FF");
		}
		else if (data.SlotState == EVisionSlotState.UnlockAndHaveProp)
		{
			result = "F9FFFFCC";
		}
		else if (data.SlotState == EVisionSlotState.PreviewUnLock)
		{
			result = "F9FFFFCC";
		}
		else if (data.SlotState == EVisionSlotState.PrepareToIdentify)
		{
			result = "F7EBA6FF";
		}
		else if (data.SlotState == EVisionSlotState.PreviewCanIdentify)
		{
			result = "F7EBA6FF";
		}
		return result;
	}

	private void RefreshTextColor(VisionSubPropData data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(GetColor(data));
		((UUIItem)GetText(0)).SetColor(color);
		((UUIItem)GetText(1)).SetColor(color);
		GetItem(2).SetColor(color);
	}

	private void RefreshTransitionColor(VisionSubPropData data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		FColor val = FColor.FromHex(GetColor(data));
		UUIItem? item = GetItem(7);
		UActorComponent componentByClass = ((UActorComponent)item).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		FSpriteTransitionInfo transitionInfo = ((UUISpriteTransition)((componentByClass is UUISpriteTransition) ? componentByClass : null)).TransitionInfo;
		transitionInfo.HighlightedTransition.Color = val;
		transitionInfo.NormalTransition.Color = val;
		transitionInfo.DisabledTransition.Color = val;
		item.SetColor(val);
		UUIItem? item2 = GetItem(8);
		UActorComponent componentByClass2 = ((UActorComponent)item2).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextTransition.StaticClass()));
		FTextTransitionInfo transitionInfo2 = ((UUITextTransition)((componentByClass2 is UUITextTransition) ? componentByClass2 : null)).TransitionInfo;
		transitionInfo2.HighlightedTransition.FontColor = val;
		transitionInfo2.DisabledTransition.FontColor = val;
		transitionInfo2.NormalTransition.FontColor = val;
		item2.SetColor(val);
		UUIItem? item3 = GetItem(10);
		UActorComponent componentByClass3 = ((UActorComponent)item3).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		FSpriteTransitionInfo transitionInfo3 = ((UUISpriteTransition)((componentByClass3 is UUISpriteTransition) ? componentByClass3 : null)).TransitionInfo;
		transitionInfo3.HighlightedTransition.Color = val;
		transitionInfo3.DisabledTransition.Color = val;
		transitionInfo3.NormalTransition.Color = val;
		item3.SetColor(val);
	}

	private void RefreshAttributeName(VisionSubPropData data)
	{
		bool flag = PhantomBattleModel.Instance.GetVisionLevelUpIdentify() == EVisionLevelUpIdentify.EnableIdentify;
		bool flag2 = (SourceViewName == "VisionLevelUpView") & flag;
		string text = null;
		int? num = null;
		switch (data.SlotState)
		{
		case EVisionSlotState.Lock:
			text = (flag2 ? "TuneEchoesProject_Warning01" : "LevelUpAndIdentify");
			num = data.GetUnlockLevel();
			break;
		case EVisionSlotState.UnlockAndNoProp:
			text = (flag2 ? "TuneEchoesProject_Tips01" : "WaitForIdentify");
			break;
		case EVisionSlotState.UnlockAndHaveProp:
			text = data.GetSubPropName();
			break;
		case EVisionSlotState.PreviewUnLock:
			text = (flag2 ? "TuneEchoesProject_Warning01" : "LevelUpAndIdentify");
			num = data.GetUnlockLevel();
			break;
		case EVisionSlotState.PrepareToIdentify:
			text = "CurrentIdentifyUnlockText";
			break;
		case EVisionSlotState.PreviewCanIdentify:
			text = "CurrentIdentifyUnlockText";
			break;
		default:
			text = "";
			break;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), text, new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	private void RefreshAttributeNum(VisionSubPropData data)
	{
		bool flag = data.SlotState == EVisionSlotState.UnlockAndHaveProp;
		((UUIItem)GetText(1)).SetUIActive(flag);
		if (flag)
		{
			GetText(1).SetText(data.GetAttributeValueString(), true);
		}
	}

	private void RefreshHighLight(VisionSubPropViewData data)
	{
		GetItem(9).SetUIActive(data.NeedHighLight);
	}

	private bool IfShowLikeLevelUpView()
	{
		if (!(SourceViewName == "VisionLevelUpView"))
		{
			return SourceViewName == "VisionEquipmentView";
		}
		return true;
	}

	private void RefreshSpriteBg(VisionSubPropData data)
	{
		GetItem(3).SetUIActive(data.SlotState == EVisionSlotState.UnlockAndNoProp && IfShowLikeLevelUpView());
	}
}
