using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsItemTabView : SurvivorsTabViewBase<SurvivorsItemTabItem, SurvivorsRogueItemCard>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnSelectItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0082;
					}
					if (obj._003C_003E4__this.PropDetailItem != null)
					{
						UniTask val2 = obj._003C_003E4__this.PropDetailItem.Apply(obj.data);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSelectItem_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0082;
					}
					goto end_IL_000e;
					IL_0082:
					val.GetResult();
					end_IL_000e:;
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

		public SurvivorsItemTabView _003C_003E4__this;

		public SurvivorsRogueItemCard data;

		[AsyncStateMachine(typeof(_003C_003COnSelectItem_003Eb__0_003Ed))]
		internal UniTask _003COnSelectItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSelectItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSelectItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSubComponents_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsItemTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsItemTabView survivorsItemTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsItemTabView.PropDetailItem = new SurvivorsRogueCardBase();
					UniTask val = survivorsItemTabView.PropDetailItem.CreateThenShowByActorAsync(((UActorComponent)survivorsItemTabView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubComponents_003Ed__4>(ref val2, ref this);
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

	private SurvivorsRogueCardBase? PropDetailItem;

	protected override ESurvivorsRogueItemType ItemType => ESurvivorsRogueItemType.Normal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003CInitSubComponents_003Ed__4))]
	protected override UniTask InitSubComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubComponents_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubComponents_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		PropDetailItem?.Destroy();
		PropDetailItem = null;
	}

	protected override int GetLoopItemIndex()
	{
		return 3;
	}

	protected override int GetLoopScrollComponentIndex()
	{
		return 1;
	}

	protected override SurvivorsItemTabItem CreateLoopItem()
	{
		SurvivorsItemTabItem survivorsItemTabItem = new SurvivorsItemTabItem();
		survivorsItemTabItem.BindOnCanExecuteChange(OnCanClickItem);
		survivorsItemTabItem.OnClickCallBack = OnItemClick;
		return survivorsItemTabItem;
	}

	protected override IReadOnlyList<SurvivorsRogueItemCard> GenerateItemUiDataList()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int actId = SurvivorsRogueModel.Instance.ActivityData.ActId;
		IReadOnlyList<SurvivorsItem> allSurvivorsItemByActId = SurvivorsRogueConfig.Instance.GetAllSurvivorsItemByActId(actId);
		List<SurvivorsRogueItemCard> list = new List<SurvivorsRogueItemCard>();
		foreach (SurvivorsItem item in allSurvivorsItemByActId)
		{
			SurvivorsItem current = item;
			SurvivorsRogueItemCard survivorsRogueItemCard = SurvivorsRogueCardDataFactory.CreateGeneralItem(current.Id);
			if (survivorsRogueItemCard == null)
			{
				return Array.Empty<SurvivorsRogueItemCard>();
			}
			survivorsRogueItemCard.LockState = SurvivorsRogueModel.Instance.GetItemIsLock(ItemType, current.Id);
			survivorsRogueItemCard.IsNew = SurvivorsRogueModel.Instance.GetItemIsNew(ItemType, current.Id);
			if (survivorsRogueItemCard.LockState == true)
			{
				survivorsRogueItemCard.TitleId = "Text_Unknown_Text";
				survivorsRogueItemCard.DescId = "SurvivorsItem_Lock_Desc";
			}
			list.Add(survivorsRogueItemCard);
		}
		SortUiDataList(list);
		return list;
	}

	protected override void OnSelectItem(SurvivorsRogueItemCard data, bool isFromClick = true)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		UiAsyncTask task = new UiAsyncTask("SurvivorsRogueCardBase.Apply", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003COnSelectItem_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass10_0._003C_003COnSelectItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003COnSelectItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
		if (isFromClick)
		{
			UiViewSequence?.StopSequenceByKey("Switch");
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void SortUiDataList(List<SurvivorsRogueItemCard> uiDataList)
	{
		uiDataList?.Sort((SurvivorsRogueItemCard a, SurvivorsRogueItemCard b) =>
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
			return (a.QualityId != b.QualityId) ? (b.QualityId - a.QualityId) : (a.Id - b.Id);
		});
	}
}
