using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerReviveView : UiViewBase
{
	private class EComponents
	{
		public const int TitleText = 0;

		public const int TipText = 1;

		public const int SrcArtText = 2;

		public const int DestArtText = 3;

		public const int BuffItem = 4;

		public const int BuffNameText = 5;

		public const int BuffDescText = 6;

		public const int CancelButtonItem = 7;

		public const int ConfirmButtonItem = 8;

		public const int LowStarTipItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerReviveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerReviveView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				}
				CS_0024_003C_003E8__locals17.Data = CS_0024_003C_003E8__locals17.OpenParam as IBabelTowerReviveViewData;
				if (CS_0024_003C_003E8__locals17.Data != null)
				{
					CS_0024_003C_003E8__locals17.CancelButtonItem = new ButtonItem();
					CS_0024_003C_003E8__locals17.ConfirmButtonItem = new ButtonItem();
					CS_0024_003C_003E8__locals17.BuffItem = new BabelTowerBuffItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals17.CancelButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(7)).GetOwner()),
						CS_0024_003C_003E8__locals17.ConfirmButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals17.BuffItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(4)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_012c;
				}
				Log.Instance.Error((ELogModule)17, (ELogAuthor)44, "Data为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_012c:
				val.GetResult();
				CS_0024_003C_003E8__locals17.CancelButtonItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals17.OnCancelButtonClick();
				});
				CS_0024_003C_003E8__locals17.ConfirmButtonItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals17.OnConfirmButtonClick();
				});
				CS_0024_003C_003E8__locals17.Refresh();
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

	private IBabelTowerReviveViewData? Data;

	private ButtonItem? CancelButtonItem;

	private ButtonItem? ConfirmButtonItem;

	private BabelTowerBuffItem? BuffItem;

	public BabelTowerReviveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	private void OnCancelButtonClick()
	{
		BabelTowerController.Instance.BabelTowerSettlementRequest();
		CloseMe();
	}

	private void OnConfirmButtonClick()
	{
		DeadReviveController.Instance.ReviveRequest(useItem: false);
		CloseMe();
	}

	public void Refresh()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		IBabelTowerReviveViewData? data = Data;
		BabelTowerLevel value = ConfigBabelTowerLevelById.GetConfig(data.LevelId, true).Value;
		int starNum = data.StarNum;
		int reviveStar = value.ReviveStar;
		int num = Math.Max(0, starNum - reviveStar);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_BabelTowerReviveStarsNeed_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(reviveStar));
		int passStar = value.PassStar;
		bool flag = num < passStar;
		GetItem(9).SetUIActive(flag);
		GetArtText(2).SetText(starNum.ToString());
		UUIArtText artText = GetArtText(3);
		artText.SetText(num.ToString());
		bool flag2 = !flag;
		Nullable val = ((UUIItem)artText).changeColor;
		((UUIItem)artText).SetChangeColor(flag2, ref val);
		int reviveBuffId = value.ReviveBuffId;
		BabelTowerBuffItemData data2 = new BabelTowerBuffItemData
		{
			Id = reviveBuffId,
			IsDeTerm = false,
			CanClick = false,
			ShowStar = false
		};
		BuffItem.Refresh(data2, isSelected: false, 0);
		BabelTowerBuff value2 = ConfigBabelTowerBuffById.GetConfig(reviveBuffId, true).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value2.NameText);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value2.DesText);
	}
}
