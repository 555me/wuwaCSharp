using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefensePauseView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefensePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefensePauseView trapDefensePauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					trapDefensePauseView.BtnBuff = new TrapDefenseResultInfoBtn();
					trapDefensePauseView.BtnBuff.ClickCb = trapDefensePauseView.OnClickBuff;
					list.Add(trapDefensePauseView.BtnBuff.CreateThenShowByActorAsync(((UActorComponent)trapDefensePauseView.GetItem(5)).GetOwner()));
					trapDefensePauseView.BtnMonster = new TrapDefenseResultInfoBtn();
					trapDefensePauseView.BtnMonster.ClickCb = trapDefensePauseView.OnClickMonsterInfo;
					list.Add(trapDefensePauseView.BtnMonster.CreateThenShowByActorAsync(((UActorComponent)trapDefensePauseView.GetItem(6)).GetOwner()));
					trapDefensePauseView.BtnSave = new TrapDefenseResultInfoBtn();
					trapDefensePauseView.BtnSave.ClickCb = trapDefensePauseView.OnClickSaveAndLeave;
					list.Add(trapDefensePauseView.BtnSave.CreateThenShowByActorAsync(((UActorComponent)trapDefensePauseView.GetItem(7)).GetOwner()));
					trapDefensePauseView.BtnEnd = new TrapDefenseResultInfoBtn();
					trapDefensePauseView.BtnEnd.ClickCb = trapDefensePauseView.OnClickEndAndLeave;
					list.Add(trapDefensePauseView.BtnEnd.CreateThenShowByActorAsync(((UActorComponent)trapDefensePauseView.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				trapDefensePauseView.BtnBuff.SetUiActive(TrapDefenseModel.Instance.GetCurInstIsRogue());
				TrapDefenseLevelData curInstToLevelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
				trapDefensePauseView.BtnSave.SetUiActive(curInstToLevelData.Config.IsCanSave);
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

	protected GenericLayout<TrapDefenseResultInfoItem, ITrapDefensePauseInfo> Layout;

	protected TrapDefenseResultInfoBtn BtnBuff;

	protected TrapDefenseResultInfoBtn BtnMonster;

	protected TrapDefenseResultInfoBtn BtnSave;

	protected TrapDefenseResultInfoBtn BtnEnd;

	public TrapDefensePauseView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		num++;
		span2[num] = (1, new Action(OnClickSetting));
		BtnBindInfo = list2;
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
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<TrapDefenseResultInfoItem> gridProxyCreateFunction = CreateItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		Layout = new GenericLayout<TrapDefenseResultInfoItem, ITrapDefensePauseInfo>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{0}", true);
		}
		List<ITrapDefensePauseInfo> list = new List<ITrapDefensePauseInfo>();
		list.Add(new TrapDefensePauseInfo
		{
			Type = ETrapDefensePauseInfoType.Health
		});
		list.Add(new TrapDefensePauseInfo
		{
			Type = ETrapDefensePauseInfoType.BatchCur
		});
		Layout.RefreshByData(list, null, playGridAnim: true);
		bool needStarWhenPause = TrapDefenseModel.Instance.GetCurInstToLevelData().Config.NeedStarWhenPause;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(needStarWhenPause);
		}
		if (!needStarWhenPause)
		{
			return;
		}
		UniTaskExtensions.ContinueWith<int>(TrapDefenseController.Instance.RequestTrapDefenseCurChallengeInfo(), (Action<int>)((int task) =>
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText($"{task}", true);
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		BtnBuff = null;
		BtnMonster = null;
		BtnSave = null;
		BtnEnd = null;
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickSetting()
	{
		TrapDefenseModel.Instance.OpenViewKeySetting();
	}

	private void OnClickBuff()
	{
		if (TrapDefenseModel.Instance.GetCurInstIsRogue())
		{
			TrapDefenseModel.Instance.OpenViewBdSum();
		}
	}

	private void OnClickMonsterInfo()
	{
		TrapDefenseModel.Instance.OpenViewMonster(null, ETrapDefenseMonsterTabType.MonsterWave);
	}

	private void OnClickSaveAndLeave()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (TrapDefenseModel.Instance.GetCurInstToLevelData().Config.IsCanSave)
		{
			TrapDefenseModel.Instance.NeedOpenMainView = true;
			TrapDefenseController.Instance.RequestTrapDefenseChallengeQuit(needSettle: false);
		}
	}

	private void OnClickEndAndLeave()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(TrapDefenseController.Instance.RequestTrapDefenseChallengeQuit(needSettle: true), (Action<bool>)((bool task) =>
		{
			if (task)
			{
				CloseMe();
			}
		}));
	}

	private TrapDefenseResultInfoItem CreateItem()
	{
		return new TrapDefenseResultInfoItem();
	}
}
