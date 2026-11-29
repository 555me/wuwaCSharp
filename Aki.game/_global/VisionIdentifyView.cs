using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionIdentifyView : UiTabViewBase
{
	private enum EComponent
	{
		AttributeItem,
		CostItem,
		IdentifyItem,
		VisionName,
		LockToggle,
		DeprecateToggle
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public PhantomBattleData vision;

		public List<PhantomPropInfo> data;

		internal void _003CPlayGridAnimation_003Eb__0(float _)
		{
			ILevelUpSuccessAttributeData newSubPropSuccessData = vision.GetNewSubPropSuccessData(data);
			newSubPropSuccessData.ClickFunction = () =>
			{
				UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.VisionBreach);
			};
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(newSubPropSuccessData);
			UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: false);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionIdentifyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionIdentifyView visionIdentifyView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0105;
					}
					visionIdentifyView.LevelUpIdentifyComponent = new LevelUpIdentifyComponent(visionIdentifyView.GetItem(2));
					val2 = visionIdentifyView.LevelUpIdentifyComponent.Init(visionIdentifyView.GetViewName());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				visionIdentifyView.VisionMainAttributeComponent = new VisionMainAttributeComponent();
				val2 = visionIdentifyView.VisionMainAttributeComponent.CreateByActorAsync(((UActorComponent)visionIdentifyView.GetItem(0)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0105;
				IL_0105:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayGridAnimation_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<PhantomPropInfo> data;

		public VisionIdentifyView _003C_003E4__this;

		private _003C_003Ec__DisplayClass19_0 _003C_003E8__1;

		public int uniqueId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			VisionIdentifyView visionIdentifyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass19_0();
					_003C_003E8__1.data = data;
					UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: true);
					visionIdentifyView.OnlyRefreshNewAttribute();
					List<int> currentNeedAnimationIndex = visionIdentifyView.CurrentNeedAnimationIndex;
					if (currentNeedAnimationIndex == null || currentNeedAnimationIndex.Count <= 0)
					{
						goto IL_00cf;
					}
					UniTask val = visionIdentifyView.LevelUpIdentifyComponent.PlayUpdateAnimation(visionIdentifyView.CurrentNeedAnimationIndex.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayGridAnimation_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				goto IL_00cf;
				IL_00cf:
				_003C_003E8__1.vision = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(uniqueId);
				if (_003C_003E8__1.vision != null)
				{
					SkeletalObserverHandle visionSkeletalHandle = UiSceneManager.Instance.GetVisionSkeletalHandle();
					if (visionSkeletalHandle?.Model != null)
					{
						UiModelUtil.Instance.SetRenderingMaterial(visionSkeletalHandle.Model, "VisionChangeController");
						float num2 = PhantomBattleConfig.Instance.GetVisionIdentifyDelay();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							ILevelUpSuccessAttributeData newSubPropSuccessData = _003C_003E8__1.vision.GetNewSubPropSuccessData(_003C_003E8__1.data);
							newSubPropSuccessData.ClickFunction = () =>
							{
								UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.VisionBreach);
							};
							RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(newSubPropSuccessData);
							UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: false);
						}), num2, (Stat)null, (string)null, true, 1f);
						visionIdentifyView.RefreshView();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private LevelUpIdentifyComponent? LevelUpIdentifyComponent;

	private VisionMainAttributeComponent? VisionMainAttributeComponent;

	private int CurrentVisionUniqueId;

	private VisionIdentifyCostItem? VisionIdentifyCostItem;

	private bool EventRegistState;

	private VisionNameText? VisionNameText;

	private readonly Dictionary<int, int> CurrentCacheSubPropSlotData = new Dictionary<int, int>();

	private List<int> CurrentNeedAnimationIndex = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action<EToggleState>(OnClickLockToggle)),
			(5, new Action<EToggleState>(OnClickDeprecateToggle))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		VisionIdentifyCostItem = new VisionIdentifyCostItem(GetItem(1));
		VisionIdentifyCostItem.Init();
		VisionIdentifyCostItem.SetOnChangeValueCallBack(OnChangeSelectNumber);
		VisionNameText = new VisionNameText(GetText(3));
	}

	private void OnChangeSelectNumber()
	{
		RefreshAttributePreview();
	}

	protected override void OnBeforeShow()
	{
		AddEvent();
		CurrentVisionUniqueId = (int)(ExtraParams ?? ((object)0));
		CacheCurrentSlotState();
		RefreshView();
	}

	private void AddEvent()
	{
		EventSystem.Instance.Add(EEventName.OnVisionIdentify, (Action)OnVisionIdentify);
		EventSystem.Instance.Add<int, IReadOnlyList<PhantomPropInfo>>(EEventName.OnVisionIdentifyDoAnimation, OnVisionIdentifyDoAnimation);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventRegistState = true;
	}

	private void RemoveEvent()
	{
		if (EventRegistState)
		{
			EventRegistState = false;
			EventSystem.Instance.Remove(EEventName.OnVisionIdentify, (Action)OnVisionIdentify);
			EventSystem.Instance.Remove(EEventName.OnVisionIdentifyDoAnimation, (Delegate)new Action<int, IReadOnlyList<PhantomPropInfo>>(OnVisionIdentifyDoAnimation));
			EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
			EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		}
	}

	private void RefreshView()
	{
		RefreshMainAttribute();
		RefreshCostItem();
		RefreshName();
		RefreshToggleState();
	}

	private void RefreshName()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			VisionNameText.Update(phantomItemDataByUniqueId);
		}
	}

	private void OnVisionIdentifyDoAnimation(int uniqueId, IReadOnlyList<PhantomPropInfo> data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayGridAnimation(uniqueId, new List<PhantomPropInfo>(data)));
	}

	[AsyncStateMachine(typeof(_003CPlayGridAnimation_003Ed__19))]
	private UniTask PlayGridAnimation(int uniqueId, List<PhantomPropInfo> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGridAnimation_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uniqueId = uniqueId;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGridAnimation_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnlyRefreshNewAttribute()
	{
		if (CurrentNeedAnimationIndex.Count <= 0)
		{
			return;
		}
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return;
		}
		int currentCanIdentifyCount = phantomItemDataByUniqueId.GetCurrentCanIdentifyCount();
		List<VisionSubPropData> subPropIdentifyPreviewData = phantomItemDataByUniqueId.GetSubPropIdentifyPreviewData(phantomItemDataByUniqueId.GetPhantomLevel(), (currentCanIdentifyCount != 0) ? VisionIdentifyCostItem.CurrentConsumeSelectNum() : 0);
		if (subPropIdentifyPreviewData.Count > 0)
		{
			VisionSubPropData[] array = new VisionSubPropData[subPropIdentifyPreviewData.Count];
			for (int i = 0; i < subPropIdentifyPreviewData.Count; i++)
			{
				array[i] = subPropIdentifyPreviewData[i];
			}
			LevelUpIdentifyComponent.Update(array, ifPreCache: true);
		}
	}

	private void OnVisionIdentify()
	{
		CacheCurrentSlotState();
	}

	private void CacheCurrentSlotState()
	{
		CurrentNeedAnimationIndex = new List<int>();
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return;
		}
		int currentCanIdentifyCount = phantomItemDataByUniqueId.GetCurrentCanIdentifyCount();
		List<VisionSubPropData> subPropIdentifyPreviewData = phantomItemDataByUniqueId.GetSubPropIdentifyPreviewData(phantomItemDataByUniqueId.GetPhantomLevel(), (currentCanIdentifyCount != 0) ? VisionIdentifyCostItem.CurrentConsumeSelectNum() : 0);
		int count = subPropIdentifyPreviewData.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				int? num = null;
				CurrentCacheSubPropSlotData.TryGetValue(i, out var value);
				num = value;
				if ((num == 5 || num == 1) && num != (int?)subPropIdentifyPreviewData[i].SlotState && subPropIdentifyPreviewData[i].SlotState == EVisionSlotState.UnlockAndHaveProp)
				{
					CurrentNeedAnimationIndex.Add(i);
				}
			}
		}
		for (int j = 0; j < count; j++)
		{
			int slotState = (int)subPropIdentifyPreviewData[j].SlotState;
			CurrentCacheSubPropSlotData[j] = slotState;
		}
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		if (uniqueId == CurrentVisionUniqueId)
		{
			RefreshToggleState();
		}
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		RefreshView();
	}

	private void RefreshCostItem()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			VisionIdentifyCostItem.Update(phantomItemDataByUniqueId);
		}
	}

	private void RefreshMainAttribute()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			List<AttrListScrollData> levelUpPreviewData = phantomItemDataByUniqueId.GetLevelUpPreviewData(phantomItemDataByUniqueId.GetPhantomLevel());
			VisionMainAttributeComponent.Update(levelUpPreviewData.ToArray());
		}
	}

	private void RefreshAttributePreview()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return;
		}
		int currentCanIdentifyCount = phantomItemDataByUniqueId.GetCurrentCanIdentifyCount();
		List<VisionSubPropData> subPropIdentifyPreviewData = phantomItemDataByUniqueId.GetSubPropIdentifyPreviewData(phantomItemDataByUniqueId.GetPhantomLevel(), (currentCanIdentifyCount != 0) ? VisionIdentifyCostItem.CurrentConsumeSelectNum() : 0);
		bool flag = subPropIdentifyPreviewData.Count > 0;
		if (flag)
		{
			VisionSubPropData[] array = new VisionSubPropData[subPropIdentifyPreviewData.Count];
			for (int i = 0; i < subPropIdentifyPreviewData.Count; i++)
			{
				array[i] = subPropIdentifyPreviewData[i];
			}
			LevelUpIdentifyComponent.Update(array, ifPreCache: false);
		}
		LevelUpIdentifyComponent.SetActive(flag);
	}

	private void RefreshToggleState()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			EToggleState val = (EToggleState)(!attributeItemData.GetIsLock());
			GetExtendToggle(4).SetToggleState(val, false, false, false);
			EToggleState val2 = (EToggleState)(attributeItemData.GetIsDeprecated() ? 1 : 0);
			GetExtendToggle(5).SetToggleState(val2, false, false, false);
		}
	}

	protected override void OnBeforeHide()
	{
		RemoveEvent();
		UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: false);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvent();
		LevelUpIdentifyComponent.Destroy();
		VisionMainAttributeComponent.Destroy();
		VisionIdentifyCostItem.Destroy();
	}

	protected void OnClickLockToggle(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemLockRequest(CurrentVisionUniqueId, !attributeItemData.GetIsLock());
		}
	}

	protected void OnClickDeprecateToggle(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemDeprecateRequest(CurrentVisionUniqueId, !attributeItemData.GetIsDeprecated());
		}
	}
}
