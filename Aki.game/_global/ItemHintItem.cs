using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemHintItem : ItemHintItemBase<ItemRewardInfo>
{
	private enum EItemHintItemCom
	{
		ItemIcon,
		ItemNameText,
		ItemCountText,
		ItemXText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncLoadUiResource_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemHintItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemHintItem itemHintItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					itemHintItem.Data = itemHintItem.ShiftData?.Invoke() ?? ItemHintModel.Instance.ShiftMainInterfaceData();
					CustomPromise<bool> texturePromise = new CustomPromise<bool>();
					itemHintItem.SetItemIcon(itemHintItem.GetTexture(0), itemHintItem.Data.ItemId.Value, null, (bool _) =>
					{
						texturePromise.SetResult(true);
					});
					val = texturePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAsyncLoadUiResource_003Ed__10>(ref val, ref this);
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

	private const int AUDIO_EFFECT_RARE_LEVEL = 4;

	private const int AUDIO_HINT_CD_MS = 500;

	protected string? CurSequencePlayer;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private int? ItemAudioQuality;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(3, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			FinishPlayStart();
			break;
		case "Move":
			FinishPlayHalfway();
			break;
		case "Close":
			FinishPlayEnd();
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CAsyncLoadUiResource_003Ed__10))]
	public override UniTask AsyncLoadUiResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncLoadUiResource_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncLoadUiResource_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void InitData()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(Data.ItemId.GetValueOrDefault());
		if (itemConfigData != null)
		{
			string name = itemConfigData.Name;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
			int? itemCount = Data.ItemCount;
			GetText(2).SetText(itemCount.ToString(), true);
			TItemQualityConfig itemQualityByItemIdAndQuality = InventoryConfig.Instance.GetItemQualityByItemIdAndQuality(Data.ItemId, itemConfigData.QualityId);
			if (itemQualityByItemIdAndQuality != null)
			{
				FColor color = FColor.FromHex(itemQualityByItemIdAndQuality.TextColor);
				((UUIItem)GetText(1)).SetColor(color);
				((UUIItem)GetText(3)).SetColor(color);
				((UUIItem)GetText(2)).SetColor(color);
				ItemAudioQuality = itemConfigData.QualityId;
			}
		}
		CurSequencePlayer = null;
	}

	protected override void PlayStart()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		CurSequencePlayer = "Start";
		PlayItemHintAudio();
	}

	private void PlayItemHintAudio()
	{
		if (ItemAudioQuality.HasValue && ItemAudioQuality >= 4)
		{
			if (!ItemController.Instance.LastItemHintAudioPlayedTime.HasValue || Time.Instance.Now - ItemController.Instance.LastItemHintAudioPlayedTime > 500.0 || ItemController.Instance.LastItemHintAudioLevel < 2)
			{
				AudioSystem.Instance.PostEvent("play_ui_item_hint_in_list_rare");
				ItemController.Instance.LastItemHintAudioLevel = 2;
				Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[Item] 播放高品质物品提示音效", default(ReadOnlySpan<(string, object)>));
				ItemController.Instance.LastItemHintAudioPlayedTime = Time.Instance.Now;
			}
			else
			{
				Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[Item] 物品音效冷却中，不播放音效", default(ReadOnlySpan<(string, object)>));
			}
		}
		else if (!ItemController.Instance.LastItemHintAudioPlayedTime.HasValue || Time.Instance.Now - ItemController.Instance.LastItemHintAudioPlayedTime > 500.0)
		{
			AudioSystem.Instance.PostEvent("play_ui_item_hint_in_list_normal");
			ItemController.Instance.LastItemHintAudioLevel = 1;
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[Item] 播放普通品质物品提示音效", default(ReadOnlySpan<(string, object)>));
			ItemController.Instance.LastItemHintAudioPlayedTime = Time.Instance.Now;
		}
		else
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[Item] 物品提示音效冷却中，跳过播放", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void PlayHalfway()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Move");
		CurSequencePlayer = "Move";
	}

	public override void PlayEnd()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
		CurSequencePlayer = "Close";
	}

	protected override void OnActiveStatusChange(bool value)
	{
		if (CurSequencePlayer != null)
		{
			if (value)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("itemId", Data?.ItemId);
				buffer[1] = ("status", Status);
				buffer[2] = ("sequence", CurSequencePlayer);
				instance.Info((ELogModule)53, (ELogAuthor)44, "[ItemHintItem]奖励列表重新可见时暂停条目动画", (ReadOnlySpan<(string, object)>)buffer);
				LevelSequencePlayer.PauseSequence();
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("itemId", Data?.ItemId);
				buffer2[1] = ("status", Status);
				buffer2[2] = ("sequence", CurSequencePlayer);
				instance2.Info((ELogModule)53, (ELogAuthor)44, "[ItemHintItem]奖励列表不可见时恢复条目动画", (ReadOnlySpan<(string, object)>)buffer2);
				LevelSequencePlayer.ResumeSequence();
			}
		}
	}
}
