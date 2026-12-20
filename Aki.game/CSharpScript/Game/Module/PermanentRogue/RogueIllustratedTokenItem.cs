using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedTokenItem : GridProxyAbstract<RogueResGainData>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass8_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass8_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						int[] tokenSortElementInfoByCount = RogueBattleUtils.GetTokenSortElementInfoByCount(obj.data);
						UniTask val = obj._003C_003E4__this.ElementLayout.RefreshByDataAsync(tokenSortElementInfoByCount);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val2, ref this);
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

		public RogueResGainData data;

		public RogueIllustratedTokenItem _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	public RogueResGainData? GainData;

	public Action<int?>? OnClickHandle;

	private GenericLayout<RogueBattleTokenElement, int>? ElementLayout;

	private bool IsUnlock;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	protected override void OnStart()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ElementLayout = new GenericLayout<RogueBattleTokenElement, int>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new RogueBattleTokenElement());
		((ULGUIBehaviour)GetExtendToggle(5)).SetEnable(false);
		GetExtendToggle(5).SetToggleState((EToggleState)2, false, false, false);
		GetItem(6).SetUIActive(false);
	}

	public override void Refresh(RogueResGainData data, bool isSelected, int gridIndex)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals6.data = data;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals6.data.RogueResToken == null)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "RogueBattleTokenItem.Refresh data.RogueResToken is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RogueResToken rogueResToken = CS_0024_003C_003E8__locals6.data.RogueResToken;
		Nullable val = RogueBattleConfig.Instance?.GetRogueResBuffPoolById(rogueResToken.ConfigId);
		if (val.HasValue)
		{
			GainData = CS_0024_003C_003E8__locals6.data;
			Nullable config = ConfigRogueResCollectionById.GetConfig(rogueResToken.ConfigId, true);
			ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
			RogueResCollection value = config.Value;
			SignState collectItemState = instance.GetCollectItemState(value.IdKey);
			IsUnlock = (int)collectItemState > 0;
			UUIText? text = GetText(2);
			string text2;
			RogueResBuffPool value2;
			if (!IsUnlock)
			{
				text2 = "RogueRes_CollectionEventLock";
			}
			else
			{
				value2 = val.Value;
				text2 = value2.BuffName;
			}
			text.ShowTextNew(text2);
			value2 = val.Value;
			SetTextureByPath(value2.BuffIcon, GetTexture(1));
			WeeklyRogueConfig instance2 = WeeklyRogueConfig.Instance;
			Nullable val2;
			if (instance2 == null)
			{
				val2 = null;
			}
			else
			{
				value2 = val.Value;
				val2 = instance2.GetRogueWeeklyQualityConfig(value2.Quality);
			}
			Nullable val3 = val2;
			RogueWeekQualityConfig value3;
			if (val3.HasValue)
			{
				value3 = val3.Value;
				SetTextureByPath(value3.TokenBg, GetTexture(0));
			}
			UUISprite? sprite = GetSprite(7);
			value3 = val3.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value3.TokenColor));
			UUIItem? item = GetItem(8);
			value2 = val.Value;
			item.SetUIActive(value2.Quality == 6);
			UUIItem? item2 = GetItem(9);
			value2 = val.Value;
			item2.SetUIActive(value2.Quality == 5);
			RefreshDescText();
			UiAsyncTask task = new UiAsyncTask("RogueBattleTokenItem.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass8_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	public void RefreshDescText()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (GainData == null)
		{
			return;
		}
		if (!IsUnlock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RogueRes_CollectionEventLock");
			return;
		}
		RogueResToken rogueResToken = GainData.RogueResToken;
		Nullable val = RogueBattleConfig.Instance?.GetRogueResBuffPoolById(rogueResToken.ConfigId);
		if (val.HasValue)
		{
			RogueResBuffPool value;
			if (RogueBattleModel.Instance.DescMode == EDescModel.SIMPLE)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(4);
				value = val.Value;
				instance.SetLocalTextNew(text, value.BuffDescSimple);
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(4);
				value = val.Value;
				string buffDesc = value.BuffDesc;
				value = val.Value;
				instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
			}
		}
	}
}
