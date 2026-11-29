using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTokenItem : GridProxyAbstract<RogueResGainData>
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

		public RogueBattleTokenItem _003C_003E4__this;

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
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action<EToggleState>(ToggleCallBackInternal)) };
	}

	protected override void OnStart()
	{
		ElementLayout = new GenericLayout<RogueBattleTokenElement, int>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new RogueBattleTokenElement());
		GetItem(10).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	private void ToggleCallBackInternal(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(5).GetToggleState() == 1)
		{
			OnSelected(fireEvent: true);
			OnClickHandle?.Invoke(GridIndex);
		}
		else
		{
			OnDeselected(fireEvent: true);
			OnClickHandle?.Invoke(null);
		}
	}

	public override void Refresh(RogueResGainData data, bool isSelected, int gridIndex)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals6.data = data;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals6.data.RogueResToken == null)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "RogueBattleTokenItem.Refresh data.RogueResToken is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GainData = CS_0024_003C_003E8__locals6.data;
		RogueResToken rogueResToken = CS_0024_003C_003E8__locals6.data.RogueResToken;
		GetItem(6).SetUIActive(rogueResToken.IsNew);
		Nullable rogueResBuffPoolById = RogueBattleConfig.Instance.GetRogueResBuffPoolById(rogueResToken.ConfigId);
		if (!rogueResBuffPoolById.HasValue)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "RogueBattleTokenItem.Refresh tokenConfig is null", new ReadOnlySpan<(string, object)>(("ConfigId", (object)rogueResToken.ConfigId)));
			return;
		}
		UUIText? text = GetText(2);
		RogueResBuffPool value = rogueResBuffPoolById.Value;
		text.ShowTextNew(value.BuffName);
		value = rogueResBuffPoolById.Value;
		SetTextureByPath(value.BuffIcon, GetTexture(1));
		WeeklyRogueConfig instance = WeeklyRogueConfig.Instance;
		value = rogueResBuffPoolById.Value;
		Nullable rogueWeeklyQualityConfig = instance.GetRogueWeeklyQualityConfig(value.Quality);
		if (rogueWeeklyQualityConfig.HasValue)
		{
			RogueWeekQualityConfig value2 = rogueWeeklyQualityConfig.Value;
			SetTextureByPath(value2.TokenBg, GetTexture(0));
			UUISprite? sprite = GetSprite(7);
			value2 = rogueWeeklyQualityConfig.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value2.TokenColor));
		}
		UUIItem? item = GetItem(8);
		value = rogueResBuffPoolById.Value;
		item.SetUIActive(value.Quality == 6);
		UUIItem? item2 = GetItem(9);
		value = rogueResBuffPoolById.Value;
		item2.SetUIActive(value.Quality == 5);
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

	public void RefreshDescText()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (GainData != null)
		{
			RogueResToken rogueResToken = GainData.RogueResToken;
			Nullable rogueResBuffPoolById = RogueBattleConfig.Instance.GetRogueResBuffPoolById(rogueResToken.ConfigId);
			RogueResBuffPool value;
			if (!rogueResBuffPoolById.HasValue)
			{
				Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "RogueBattleTokenItem.RefreshDescText tokenConfig is null", new ReadOnlySpan<(string, object)>(("ConfigId", (object)rogueResToken.ConfigId)));
			}
			else if (RogueBattleModel.Instance.DescMode == EDescModel.SIMPLE)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(4);
				value = rogueResBuffPoolById.Value;
				instance.SetLocalTextNew(text, value.BuffDescSimple);
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(4);
				value = rogueResBuffPoolById.Value;
				string buffDesc = value.BuffDesc;
				value = rogueResBuffPoolById.Value;
				instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RogueBattleModel.Instance.SelectGainData = GainData;
		GetExtendToggle(5).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		RogueBattleModel.Instance.SelectGainData = null;
		GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
	}
}
