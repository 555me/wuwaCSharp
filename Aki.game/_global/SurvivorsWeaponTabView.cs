using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsWeaponTabView : SurvivorsTabViewBase<SurvivorWeaponTabItem, SurvivorsHandbookWeaponData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSubComponents_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsWeaponTabView survivorsWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					survivorsWeaponTabView.WeaponEvolveScroll = new GenericScrollViewNew<SurvivorsWeaponDetailItem, int>(survivorsWeaponTabView.GetScrollViewWithScrollbar(4), survivorsWeaponTabView.CreateWeaponEvolveItem, (AUIBaseActor)((UActorComponent)survivorsWeaponTabView.GetItem(6)).GetOwner());
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubComponents_003Ed__6>(ref val, ref this);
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

	private GenericScrollViewNew<SurvivorsWeaponDetailItem, int>? WeaponEvolveScroll;

	protected override ESurvivorsRogueItemType ItemType => ESurvivorsRogueItemType.Weapon;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override int GetLoopItemIndex()
	{
		return 3;
	}

	protected override int GetLoopScrollComponentIndex()
	{
		return 1;
	}

	[AsyncStateMachine(typeof(_003CInitSubComponents_003Ed__6))]
	protected override UniTask InitSubComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubComponents_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubComponents_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTriggerSequenceStartEvent()
	{
		WeaponEvolveScroll?.GetGenericLayout().PlayGridAnim();
	}

	private SurvivorsWeaponDetailItem CreateWeaponEvolveItem()
	{
		return new SurvivorsWeaponDetailItem();
	}

	protected override SurvivorWeaponTabItem CreateLoopItem()
	{
		return new SurvivorWeaponTabItem
		{
			OnClickToggleCallBack = OnItemClick,
			OnCanToggleClicked = OnCanClickItem
		};
	}

	protected override List<SurvivorsHandbookWeaponData> GenerateItemUiDataList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int actId = SurvivorsRogueModel.Instance.ActivityData.ActId;
		IReadOnlyList<SurvivorsWeapon> allSurvivorsWeaponByActId = SurvivorsRogueConfig.Instance.GetAllSurvivorsWeaponByActId(actId);
		List<SurvivorsHandbookWeaponData> list = new List<SurvivorsHandbookWeaponData>();
		foreach (SurvivorsWeapon item2 in allSurvivorsWeaponByActId)
		{
			SurvivorsWeapon current = item2;
			bool itemIsLock = SurvivorsRogueModel.Instance.GetItemIsLock(ItemType, current.Id);
			SurvivorsHandbookWeaponData item = new SurvivorsHandbookWeaponData
			{
				Id = current.Id,
				LockState = itemIsLock,
				IsNew = SurvivorsRogueModel.Instance.GetItemIsNew(ItemType, current.Id),
				SortId = current.SortId
			};
			list.Add(item);
		}
		SortUiDataList(list);
		return list;
	}

	private void SortUiDataList(List<SurvivorsHandbookWeaponData> uiDataList)
	{
		uiDataList.Sort((SurvivorsHandbookWeaponData a, SurvivorsHandbookWeaponData b) =>
		{
			if (a.LockState != b.LockState)
			{
				if (!a.LockState.HasValue || !b.LockState.HasValue)
				{
					return 0;
				}
				if (!a.LockState.Value)
				{
					return -1;
				}
				return 1;
			}
			return (a.SortId != b.SortId) ? (a.SortId - b.SortId) : (a.Id - b.Id);
		});
	}

	protected override void OnSelectItem(SurvivorsHandbookWeaponData data, bool isFromClick = true)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsWeapon value = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(data.Id).Value;
		UUIText text = GetText(8);
		if (text != null)
		{
			if (data.LockState == true)
			{
				text.ShowTextNew("Text_Unknown_Text");
			}
			else
			{
				text.ShowTextNew(value.Name);
			}
		}
		WeaponEvolveScroll.RefreshByData(GenerateWeaponEvolveUiDataList(data), () =>
		{
			foreach (SurvivorsWeaponDetailItem scrollItem in WeaponEvolveScroll.GetScrollItemList())
			{
				scrollItem.SetIsCurrentState(state: false);
				scrollItem.SetIsLocked(isLocked: false);
			}
		}, isFromClick);
	}

	private IReadOnlyList<int> GenerateWeaponEvolveUiDataList(SurvivorsHandbookWeaponData data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int id = data.Id;
		SurvivorsWeapon value = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(id).Value;
		List<int> list;
		if (data.LockState != true)
		{
			list = new List<int>();
			for (int i = 0; i < value.EvolveIdsLength; i++)
			{
				List<int> list2 = list;
				DicIntInt value2 = value.EvolveIds(i).Value;
				list2.Add(value2.Key);
			}
		}
		else
		{
			List<int> list3 = new List<int>();
			SurvivorsWeaponEvolve value3 = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponDefaultEvolve(id).Value;
			list3.Add(value3.Id);
			list = list3;
		}
		return list;
	}
}
