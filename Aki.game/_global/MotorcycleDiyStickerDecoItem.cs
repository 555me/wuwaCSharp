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

public class MotorcycleDiyStickerDecoItem : GridProxyAbstract<MotorcycleDiyStickerDecoItemData>
{
	private class EStickerDecoItemComponent
	{
		public const int TogItem = 0;

		public const int SprQuality = 1;

		public const int PnlNone = 2;

		public const int TexIcon = 3;

		public const int PnlBan = 4;

		public const int PnlLock = 5;

		public const int PnlSelect = 6;

		public const int NewItem = 7;

		public const int PreviewItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyStickerDecoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyStickerDecoItem motorcycleDiyStickerDecoItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					motorcycleDiyStickerDecoItem.SeqPlayer = new LevelSequencePlayer(motorcycleDiyStickerDecoItem.RootItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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

	private MotorcycleDiyStickerDecoItemData? Data;

	private LevelSequencePlayer? SeqPlayer;

	private EOutLookState? CurrentState;

	public Action<int, UUIExtendToggle, UUIItem>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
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

	public override void Refresh(MotorcycleDiyStickerDecoItemData data, bool isSelected, int gridIndex)
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		bool flag = Data == null || Data.ItemId != data.ItemId;
		Data = data;
		UUISprite sprite = GetSprite(1);
		UUIItem item = GetItem(2);
		UUITexture texture = GetTexture(3);
		UUIItem item2 = GetItem(4);
		UUIItem item3 = GetItem(5);
		UUIItem item4 = GetItem(6);
		UUIItem item5 = GetItem(7);
		UUIItem item6 = GetItem(8);
		((UUIItem)sprite).SetUIActive(false);
		item.SetUIActive(false);
		((UUIItem)texture).SetUIActive(false);
		item2.SetUIActive(false);
		item4.SetUIActive(false);
		item5.SetUIActive(false);
		item6.SetUIActive(false);
		bool flag2 = (data.IsSticker ? MotorcycleDiyModel.Instance.GetSelectedStickerId(data.Part) : MotorcycleDiyModel.Instance.GetSelectedDecorationId(data.Part)) == data.ItemId;
		if (data.ItemId <= 0)
		{
			string path = (data.IsSticker ? ConfigCommonParamById.GetStringConfig("MotorEmptyStickerIcon") : ConfigCommonParamById.GetStringConfig("MotorEmptyDecorationIcon"));
			bool uIActive = (data.IsSticker ? MotorcycleDiyModel.Instance.IsEquipDefaultSticker(data.Part) : MotorcycleDiyModel.Instance.IsEquipDefaultDecoration(data.Part));
			item.SetUIActive(true);
			SetTextureByPath(path, texture);
			item4.SetUIActive(uIActive);
			item3.SetUIActive(false);
			CurrentState = null;
		}
		else
		{
			string text = null;
			int num = 0;
			if (data.IsSticker)
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(data.ItemId);
				if (!motorStickerConfig.HasValue)
				{
					return;
				}
				MotorSticker value = motorStickerConfig.Value;
				text = value.Icon;
				value = motorStickerConfig.Value;
				num = value.QualityId;
			}
			else
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(data.ItemId);
				if (!motorDecorationConfig.HasValue)
				{
					return;
				}
				MotorDecorations value2 = motorDecorationConfig.Value;
				text = value2.Icon;
				value2 = motorDecorationConfig.Value;
				num = value2.QualityId;
			}
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(text, texture);
			Nullable motorQualityConfig = MotorDiyConfig.Instance.GetMotorQualityConfig(num);
			if (!motorQualityConfig.HasValue)
			{
				return;
			}
			MotorQuality value3 = motorQualityConfig.Value;
			SetSpriteByPath(value3.Path, sprite, setSize: false);
			EOutLookState eOutLookState = (data.IsSticker ? MotorcycleDiyModel.Instance.GetStickerState(data.ItemId) : MotorcycleDiyModel.Instance.GetDecorationState(data.ItemId));
			bool flag3 = !CurrentState.HasValue || CurrentState.Value != eOutLookState;
			CurrentState = eOutLookState;
			switch (eOutLookState)
			{
			case EOutLookState.IsLock:
				item6.SetUIActive(flag2);
				break;
			case EOutLookState.IsBan:
				item2.SetUIActive(true);
				break;
			case EOutLookState.IsEquipped:
				item4.SetUIActive(true);
				break;
			}
			if (flag | flag3)
			{
				item3.SetUIActive(eOutLookState == EOutLookState.IsLock);
				SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
				SeqPlayer?.PlayOrReplaySequenceByName("Lock");
				if (eOutLookState != EOutLookState.IsEquipped && MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(data.ItemId))
				{
					MotorcycleDiyModel.Instance.RemoveRedDotInViewOpenCache(data.ItemId);
					item3.SetUIActive(true);
					SeqPlayer.PlayOrReplaySequenceByName("Unlock");
				}
			}
		}
		EToggleState val = (EToggleState)(flag2 ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(Data.ItemId, GetExtendToggle(0), GetItem(7));
		}
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(Data.ItemId, GetExtendToggle(0), GetItem(7));
		}
	}
}
