using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchToyGridItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int QualitySprite = 1;

		public const int IconTexture = 2;

		public const int CountDownPanel = 3;

		public const int CountdownText = 4;

		public const int NumPanel = 5;

		public const int NumText = 6;

		public const int LockSprite = 7;

		public const int InfoPanel = 8;

		public const int BgSprite = 9;

		public const int IconMaskTexture = 10;

		public const int UnknownPanel = 11;

		public const int ItemPhantomIcon = 12;

		public const int ItemNew = 13;

		public const int ToyRaceItem = 14;

		public const int ToyRaceIcon = 15;

		public const int ToyLevelItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchToyGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchToyGridItem floroRanchToyGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchToyGridItem.ToyLevelItem = new FloroRanchToyLevelItem();
					UniTask val = floroRanchToyGridItem.ToyLevelItem.CreateByActorAsync(((UActorComponent)floroRanchToyGridItem.GetItem(16)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private FloroRanchEntityBase Entity;

	public UiBehaviorLevelSequence UiLevelSequence;

	public FloroRanchToyLevelItem ToyLevelItem;

	private Action<int> OnClickCallback = (int point) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetInfoPanelActive(isActive: false);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(false);
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		int obj = (Entity?.CheckGetComponent<FloroRanchEntityDataComponent>())?.Point ?? (-1);
		OnClickCallback?.Invoke(obj);
	}

	public void BindClickCallback(Action<int> callback)
	{
		OnClickCallback = callback;
	}

	public void RefreshItemGrid(FloroRanchEntityBase entity)
	{
		if (entity == null)
		{
			SetInfoPanelActive(isActive: false);
			return;
		}
		Entity = entity;
		FloroRanchEntityDataComponent? floroRanchEntityDataComponent = entity.CheckGetComponent<FloroRanchEntityDataComponent>();
		FloroRanchToyDataComponent floroRanchToyDataComponent = entity.CheckGetComponent<FloroRanchToyDataComponent>();
		FloroRanchToyData floroRanchToyData = floroRanchToyDataComponent?.ToyData;
		GetItem(3).SetUIActive(false);
		FloroRanchRarityData toyQualityData = floroRanchToyData.GetToyQualityData();
		if (toyQualityData != null)
		{
			SetSpriteByPath(toyQualityData.GetRaritySmallBg(), GetSprite(1), setSize: true);
		}
		bool isUnique = floroRanchToyData.GetIsUnique();
		int num = floroRanchEntityDataComponent?.Count ?? 1;
		if (!isUnique)
		{
			GetText(6).SetText(num.ToString(), true);
		}
		GetItem(5).SetUIActive(!isUnique && num > 1);
		SetTextureByPath(floroRanchToyData.GetIcon(), GetTexture(2));
		bool flag = FloroRanchGamePlayModel.Instance.GetCurrentActivityData()?.IsToyUnlocked(floroRanchToyData.Id) ?? true;
		((UUIItem)GetSprite(7)).SetUIActive(!flag);
		SetInfoPanelActive(isActive: true);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(true);
		FloroRanchRaceData toyRaceData = floroRanchToyData.GetToyRaceData();
		if (toyRaceData != null)
		{
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SetTextureShowUntilLoaded(toyRaceData.SmallIcon, GetTexture(15));
		}
		else
		{
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		int level = floroRanchToyDataComponent.Level;
		if (level > 0)
		{
			ToyLevelItem.Refresh(level);
			ToyLevelItem.SetActive(visibility: true);
		}
		else
		{
			ToyLevelItem.SetActive(visibility: false);
		}
	}

	public void SetInfoPanelActive(bool isActive)
	{
		GetItem(8).SetUIActive(isActive);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(isActive);
	}

	public void PlayShowAnim(FloroRanchEntityBase entity)
	{
		RefreshItemGrid(entity);
		if (UiLevelSequence.IsInSequence())
		{
			UiLevelSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		}
		UiLevelSequence.PlaySequence("Start", blockClick: false, FloroRanchGamePlayModel.Instance.GetTimeDilation());
	}

	public void SetSelectState(bool isSelect)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
	}
}
