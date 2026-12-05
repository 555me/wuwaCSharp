using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalPlayerTitlePreviewComponent : UiPanelBase, IItemTipsUiProxy
{
	private enum EComponent
	{
		TxtDesc,
		TxtGetWay,
		TxtTitleName,
		TexCard,
		TexRole,
		TexRoleInList,
		TexCardInList,
		TxtPlayerNameInList,
		ItemTitleInMid,
		TxtPlayerNameInMid,
		ItemTitleInRight,
		ItemTitleInList
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalPlayerTitlePreviewComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalPlayerTitlePreviewComponent personalPlayerTitlePreviewComponent = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					personalPlayerTitlePreviewComponent.ItemTitleInMid = new PlayerTitleItem();
					personalPlayerTitlePreviewComponent.ItemTitleInRight = new PlayerTitleItem();
					personalPlayerTitlePreviewComponent.ItemTitleInList = new PlayerTitleItem();
					val2 = personalPlayerTitlePreviewComponent.ItemTitleInMid.CreateThenShowByActorAsync(((UActorComponent)personalPlayerTitlePreviewComponent.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011d:
					val.GetResult();
					val2 = personalPlayerTitlePreviewComponent.ItemTitleInList.CreateThenShowByActorAsync(((UActorComponent)personalPlayerTitlePreviewComponent.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_00ab:
					val.GetResult();
					val2 = personalPlayerTitlePreviewComponent.ItemTitleInRight.CreateThenShowByActorAsync(((UActorComponent)personalPlayerTitlePreviewComponent.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_011d;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalPlayerTitlePreviewComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalPlayerTitlePreviewComponent personalPlayerTitlePreviewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = personalPlayerTitlePreviewComponent.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__10>(ref val2, ref this);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private PlayerTitleItem? ItemTitleInMid;

	private PlayerTitleItem? ItemTitleInRight;

	private PlayerTitleItem? ItemTitleInList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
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
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	private void PlayStartSequence()
	{
		LevelSequencePlayer?.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__10))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int titleId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Nullable playerTitleItemConfig = InventoryConfig.Instance.GetPlayerTitleItemConfig(titleId);
		int curCardId = PersonalModel.Instance.GetCurCardId();
		Nullable cardItemConfig = InventoryConfig.Instance.GetCardItemConfig(curCardId);
		int value = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto).Value;
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(value);
		UUIText? text = GetText(0);
		PlayerTitle value2 = playerTitleItemConfig.Value;
		text.ShowTextNew(value2.Description);
		value2 = playerTitleItemConfig.Value;
		if (value2.IsShowProgress)
		{
			PersonalModel instance = PersonalModel.Instance;
			value2 = playerTitleItemConfig.Value;
			int? num = instance.GetPlayerTitleData(value2.Id)?.CurProgress;
			PersonalModel instance2 = PersonalModel.Instance;
			value2 = playerTitleItemConfig.Value;
			int? num2 = instance2.GetPlayerTitleData(value2.Id)?.TargetProgress;
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value2 = playerTitleItemConfig.Value;
			instance3.SetLocalTextNew(text2, value2.ItemAccess, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		}
		else
		{
			UUIText? text3 = GetText(1);
			value2 = playerTitleItemConfig.Value;
			text3.ShowTextNew(value2.ItemAccess);
		}
		UUIText? text4 = GetText(2);
		value2 = playerTitleItemConfig.Value;
		text4.ShowTextNew(value2.TitleName);
		GetText(7).SetText(FunctionModel.Instance.GetPlayerName(), true);
		GetText(9).SetText(FunctionModel.Instance.GetPlayerName(), true);
		BackgroundCard value3 = cardItemConfig.Value;
		SetTextureShowUntilLoaded(value3.FunctionViewCardPath, GetTexture(3));
		SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), GetTexture(4));
		SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), GetTexture(5));
		value3 = cardItemConfig.Value;
		SetTextureShowUntilLoaded(value3.LongCardPath, GetTexture(6));
		RefreshPlayerTitle(playerTitleItemConfig.Value);
	}

	private void RefreshPlayerTitle(PlayerTitle titleConfig)
	{
		ItemTitleInMid?.Refresh(titleConfig.Id, PersonalModel.Instance.GetPlayerTitleStarLevel(titleConfig.Id), PersonalModel.Instance.GetSex());
		ItemTitleInRight?.Refresh(titleConfig.Id, PersonalModel.Instance.GetPlayerTitleStarLevel(titleConfig.Id), PersonalModel.Instance.GetSex());
		ItemTitleInList?.Refresh(titleConfig.Id, PersonalModel.Instance.GetPlayerTitleStarLevel(titleConfig.Id), PersonalModel.Instance.GetSex());
	}
}
