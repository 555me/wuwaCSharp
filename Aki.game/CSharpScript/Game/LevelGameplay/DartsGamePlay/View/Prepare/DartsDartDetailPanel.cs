using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

internal class DartsDartDetailPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsDartDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsDartDetailPanel dartsDartDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					EDartDetailComponent[] array = new EDartDetailComponent[3]
					{
						EDartDetailComponent.AbilityOne,
						EDartDetailComponent.AbilityTwo,
						EDartDetailComponent.AbilityThree
					};
					foreach (EDartDetailComponent name in array)
					{
						DartsAbilityPanel dartsAbilityPanel = new DartsAbilityPanel();
						dartsDartDetailPanel.AbilityPanels.Add(dartsAbilityPanel);
						list.Add(dartsAbilityPanel.CreateThenShowByActorAsync(((UActorComponent)dartsDartDetailPanel.GetItem((int)name)).GetOwner()));
					}
					dartsDartDetailPanel.SelectButton = new ButtonItem();
					dartsDartDetailPanel.InUseButton = new ButtonItem();
					list.Add(dartsDartDetailPanel.SelectButton.CreateThenShowByActorAsync(((UActorComponent)dartsDartDetailPanel.GetItem(14)).GetOwner()));
					list.Add(dartsDartDetailPanel.InUseButton.CreateThenShowByActorAsync(((UActorComponent)dartsDartDetailPanel.GetItem(15)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private readonly List<DartsAbilityPanel> AbilityPanels = new List<DartsAbilityPanel>();

	private ButtonItem? SelectButton;

	private ButtonItem? InUseButton;

	public Action? SelectCallback;

	public Action? AccessPathCallback;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnAccessPath));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SelectButton?.SetEnableClick(state: true);
		SelectButton?.SetRedDotVisible(bVisible: false);
		SelectButton?.SetFunction((int _) =>
		{
			SelectCallback?.Invoke();
		});
		InUseButton?.SetEnableClick(state: false);
		InUseButton?.SetRedDotVisible(bVisible: false);
	}

	public void Refresh(DartsDartDisplayData? dart, bool isEquipped)
	{
		SetUiActive(dart != null);
		if (dart != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), dart.NameTextId);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), dart.DescriptionTextId);
			SetTextureByPath(dart.IconPath, GetTexture(2));
			RefreshQuality(dart.QualityId);
			for (int i = 0; i < AbilityPanels.Count; i++)
			{
				DartsDisplayAbility ability = ((i < dart.DisplayAbilities.Count) ? dart.DisplayAbilities[i] : null);
				AbilityPanels[i].Refresh(ability);
			}
			bool flag = !dart.IsUnlocked;
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(!flag && !isEquipped);
			}
			UUIItem? item3 = GetItem(15);
			if (item3 != null)
			{
				item3.SetUIActive(!flag & isEquipped);
			}
			RefreshAccessPath(dart.AccessPathId, flag);
		}
	}

	private void RefreshQuality(int qualityId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemQualityById = CommonConfig.Instance.GetItemQualityById(qualityId);
		bool hasValue = itemQualityById.HasValue;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(hasValue);
		}
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(hasValue);
		}
		if (hasValue)
		{
			QualityInfo value = itemQualityById.Value;
			FColor color = FColor.FromHex(value.ItemTipsEffectColor);
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetColor(color);
			}
			value = itemQualityById.Value;
			FColor color2 = FColor.FromHex(value.DropColor);
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetColor(color2);
			}
			value = itemQualityById.Value;
			SetTextureByPath(value.TipQualityTexture, GetTexture(1));
			LguiUtil.Instance.SetLocalTextNew(GetText(6), $"Dart_Rare{qualityId}");
		}
	}

	private void RefreshAccessPath(int? accessPathId, bool isLocked)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((accessPathId.HasValue && accessPathId.GetValueOrDefault() > 0) ? SkipInterfaceConfig.Instance.GetAccessPathConfig(accessPathId.Value) : ((Nullable)null));
		bool hasValue = val.HasValue;
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(isLocked & hasValue);
			}
		}
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(isLocked & hasValue);
		}
		UUIText? text = GetText(13);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(isLocked & hasValue);
		}
		if (hasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(13);
			AccessPath value = val.Value;
			instance.SetLocalTextNew(text2, value.Description);
		}
	}

	private void OnAccessPath()
	{
		AccessPathCallback?.Invoke();
	}
}
