using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoOverview : UiPanelBase
{
	private class ERogueInfoOverviewDefine
	{
		public const int PhantomItem = 0;

		public const int RoleItem = 1;

		public const int AttrPanelItem = 2;

		public const int AttrItem = 3;

		public const int BtnMore = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueInfoOverview _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueInfoOverview rogueInfoOverview = _003C_003E4__this;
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
						goto IL_0103;
					}
					rogueInfoOverview.RoleItem = new RoleSelectItem();
					val2 = rogueInfoOverview.RoleItem.CreateThenShowByActorAsync(((UActorComponent)rogueInfoOverview.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				rogueInfoOverview.PhantomItem = new PhantomSelectItem(isRaycastTarget: false);
				val2 = rogueInfoOverview.PhantomItem.CreateThenShowByActorAsync(((UActorComponent)rogueInfoOverview.GetItem(0)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0103;
				IL_0103:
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

	public PhantomSelectItem? PhantomItem;

	public RoleSelectItem? RoleItem;

	public List<AttributeItem> AttributeItemList = new List<AttributeItem>();

	public UiBehaviorLevelSequence? UiViewSequence;

	private RogueInfoViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnMore));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PhantomItem?.SetToggleRaycastTarget(isRaycastTarget: false);
		InitAttributeItemList();
		RefreshByViewModel();
	}

	private void OnBtnMore()
	{
		if (Vm != null)
		{
			List<AttrListScrollData> attrList = Vm.GetAttrList();
			UiManager.Instance.OpenView(EUiViewName.RogueAttributeDetailView, attrList);
		}
	}

	private void InitAttributeItemList()
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(3);
		List<UniTask> list = new List<UniTask>();
		int length = intArrayConfig.Count;
		int index = 0;
		while (index < length)
		{
			UUIItem val = null;
			val = ((index != 0) ? LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item) : item2);
			int attributeId = intArrayConfig[index];
			AttributeItem attributeItem = new AttributeItem();
			UniTask item3 = UniTaskExtensions.ContinueWith(attributeItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()), (Action)(() =>
			{
				CSharpScript.Game.Module.Common.AttributeData data = new CSharpScript.Game.Module.Common.AttributeData
				{
					Id = attributeId,
					IsRatio = false,
					CurValue = 0f,
					BgActive = (length > 2 && index % 2 == 0)
				};
				attributeItem.Refresh(data, isSelected: false, index);
			}));
			AttributeItemList.Add(attributeItem);
			list.Add(item3);
			int num = index + 1;
			index = num;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UniTask.WhenAll((IEnumerable<UniTask>)list), (Action)UpdateAttribute));
	}

	protected void UpdateAttribute()
	{
		if (Vm != null)
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
			for (int i = 0; i < AttributeItemList.Count; i++)
			{
				AttributeItem attributeItem = AttributeItemList[i];
				int attrId = intArrayConfig[i];
				float attributeValue = Vm.RogueInfo.GetAttributeValue(attrId);
				attributeItem.SetCurrentValue(attributeValue);
				attributeItem.SetActive(visibility: true);
			}
		}
	}

	public void SetViewModel(RogueInfoViewModel vm)
	{
		Vm = vm;
		RefreshByViewModel();
		UpdateAttribute();
	}

	public void RefreshPanel()
	{
		RefreshByViewModel();
	}

	private void RefreshByViewModel()
	{
		if (Vm == null)
		{
			return;
		}
		RogueGainEntry phantomEntry = Vm.PhantomEntry;
		if (phantomEntry != null)
		{
			PhantomSelectItemContextData data = new PhantomSelectItemContextData
			{
				RogueGainEntry = phantomEntry,
				RoguelikeInfo = Vm.RogueInfo
			};
			PhantomItem?.Update(data);
			Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(phantomEntry.ConfigId);
			PhantomSelectItem? phantomItem = PhantomItem;
			if (phantomItem != null)
			{
				phantomItem.GetRootItem().SetUIActive(roguePhantomConfig.HasValue);
			}
		}
		else
		{
			PhantomSelectItem? phantomItem2 = PhantomItem;
			if (phantomItem2 != null)
			{
				phantomItem2.GetRootItem().SetUIActive(false);
			}
		}
		RogueGainEntry roleEntry = Vm.RoleEntry;
		RoleItem?.Update(roleEntry);
		Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(roleEntry.ConfigId);
		RoleSelectItem? roleItem = RoleItem;
		if (roleItem != null)
		{
			roleItem.GetRootItem().SetUIActive(rogueCharacterConfig.HasValue);
		}
	}
}
