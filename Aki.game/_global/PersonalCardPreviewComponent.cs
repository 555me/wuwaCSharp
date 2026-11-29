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

public class PersonalCardPreviewComponent : UiPanelBase, IItemTipsUiProxy
{
	private enum EComponent
	{
		CardTexture,
		CardDescText,
		CardTipsText,
		CardName,
		RoleHeadCardTexture,
		RoleHeadTexture,
		RoleFriendHeadTexture,
		LongCardTexture,
		PlayerNameText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalCardPreviewComponent _003C_003E4__this;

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
			PersonalCardPreviewComponent personalCardPreviewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = personalCardPreviewComponent.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__7>(ref val2, ref this);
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

	private TipsCardData? CurrentData;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIText))
		};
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

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__7))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(ItemTipsData data)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data as TipsCardData;
		Nullable cardItemConfig = InventoryConfig.Instance.GetCardItemConfig(CurrentData.ConfigId);
		if (!cardItemConfig.HasValue)
		{
			return;
		}
		UUIText? text = GetText(3);
		BackgroundCard value = cardItemConfig.Value;
		text.ShowTextNew(value.Title);
		UUIText? text2 = GetText(1);
		value = cardItemConfig.Value;
		text2.ShowTextNew(value.AttributesDescription);
		UUIText? text3 = GetText(2);
		value = cardItemConfig.Value;
		text3.ShowTextNew(value.Tips);
		value = cardItemConfig.Value;
		SetTextureShowUntilLoaded(value.CardPath, GetTexture(0));
		value = cardItemConfig.Value;
		SetTextureShowUntilLoaded(value.FunctionViewCardPath, GetTexture(4));
		value = cardItemConfig.Value;
		SetTextureShowUntilLoaded(value.LongCardPath, GetTexture(7));
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (!numberPropById.HasValue)
		{
			return;
		}
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(numberPropById.Value);
		if (playerHeadData != null)
		{
			UUITexture roleHeadTexture = GetTexture(5);
			((UUIItem)roleHeadTexture).SetUIActive(false);
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), roleHeadTexture, (bool _) =>
			{
				((UUIItem)roleHeadTexture).SetUIActive(true);
			});
			UUITexture roleFriendHeadTexture = GetTexture(6);
			((UUIItem)roleFriendHeadTexture).SetUIActive(false);
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), roleFriendHeadTexture, (bool _) =>
			{
				((UUIItem)roleFriendHeadTexture).SetUIActive(true);
			});
			GetText(8).SetText(FunctionModel.Instance.GetPlayerName(), true);
		}
	}

	public override void SetActive(bool visibility)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visibility);
		}
	}
}
