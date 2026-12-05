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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffGridItem : GridProxyAbstract<IMowingBuffGridItemData>
{
	private class EItemComponent
	{
		public const int QualitySprite = 0;

		public const int ItemTexture = 1;

		public const int BottomText = 2;

		public const int BgSprite = 3;

		public const int TopAdditionItem = 4;

		public const int BottomAdditionItem = 5;

		public const int ExtendToggle = 6;

		public const int UnlockBlueEffectItem = 7;

		public const int UnlockPurpleEffectItem = 8;

		public const int UnlockGoldEffectItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffGridItem _003C_003E4__this;

		private UiPanelBase _003CtempLock_003E5__2;

		private MowingBuffLevelPanel _003CtempLevel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffGridItem mowingBuffGridItem = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					_003CtempLock_003E5__2 = new UiPanelBase();
					_003CtempLevel_003E5__3 = new MowingBuffLevelPanel();
					UniTask val = _003CtempLock_003E5__2.CreateByResourceIdAsync("UiItem_ItemLock", mowingBuffGridItem.GetItem(4), usePool: true);
					UniTask val2 = _003CtempLevel_003E5__3.CreateByResourceIdAsync("UiItem_ItemState", mowingBuffGridItem.GetItem(4), usePool: true);
					UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				_003CtempLock_003E5__2.SetUiActive(visibility: false);
				_003CtempLevel_003E5__3.SetUiActive(visibility: false);
				mowingBuffGridItem.LockPanel = _003CtempLock_003E5__2;
				mowingBuffGridItem.LevelPanel = _003CtempLevel_003E5__3;
				UUIText? text = mowingBuffGridItem.GetText(2);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtempLock_003E5__2 = null;
				_003CtempLevel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtempLock_003E5__2 = null;
			_003CtempLevel_003E5__3 = null;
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

	private IMowingBuffGridItemData PassData;

	private UiPanelBase? LockPanel;

	private MowingBuffLevelPanel? LevelPanel;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetExtendToggle(6).CanExecuteChange.Bind((Func<bool>)HandleCanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(6).CanExecuteChange).Unbind();
	}

	public override void Refresh(IMowingBuffGridItemData data, bool isSelected, int gridIndex)
	{
		PassData = data;
		SetSpriteByPath(data.QualityPath, GetSprite(0), setSize: false);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.IconPath != null);
		}
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, texture);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.NameTextId);
		((UUIItem)GetSprite(3)).SetUIActive(data.IsShowBackground);
		GetItem(5).SetUIActive(false);
		GetExtendToggle(6).SetToggleStateForce((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
		GetItem(4).SetUIActive(true);
		LockPanel?.SetUiActive(!data.IsUnlock);
		LevelPanel?.SetUiActive(data.LevelContent != null);
		LevelPanel?.RefreshByLevelContent(data.LevelContent);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
	}

	private void OnClick(EToggleState _)
	{
		MowingRiskModel.Instance.CurrentChosenOverviewBuffId = PassData.BuffId;
		EventSystem.Instance.Emit(EEventName.MowingBasicBuffGridItemClick);
	}

	private bool HandleCanExecuteChange()
	{
		return !PassData.IsChosen;
	}

	public bool CheckNeedPlayUnlockSequence()
	{
		return !MowingRiskModel.Instance.HasBuffIdRecord(PassData.BuffId);
	}

	public void PlayUnlockEffect()
	{
		MowingRiskModel instance = MowingRiskModel.Instance;
		instance.RecordBuffId(PassData.BuffId);
		EMowingBuffType? buffTypeByBuffId = instance.GetBuffTypeByBuffId(PassData.BuffId);
		int? num = null;
		switch (buffTypeByBuffId)
		{
		case EMowingBuffType.BasicLow:
			num = 7;
			break;
		case EMowingBuffType.BasicHigh:
			num = 8;
			break;
		case EMowingBuffType.Super:
			num = 9;
			break;
		}
		if (num.HasValue)
		{
			GetItem(num.Value).SetUIActive(true);
		}
	}
}
