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

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSettleCurrencyItem : UiPanelBase
{
	public static class ERoguelikeSettleCurrencyItemDefine
	{
		public const int TexIcon = 0;

		public const int TxtTitle = 1;

		public const int TxtNum = 2;

		public const int RateItem = 3;

		public const int RateSpriteBg = 4;

		public const int RateText = 5;

		public const int TxtAddNum = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSettleCurrencyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSettleCurrencyItem roguelikeSettleCurrencyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeSettleCurrencyItem.ScrollingNumberTool = new ScrollingNumberTool();
					UniTask val = roguelikeSettleCurrencyItem.ScrollingNumberTool.InitCurve();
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
				roguelikeSettleCurrencyItem.LevelSequencePlayer = new LevelSequencePlayer((UUIItem?)(object)roguelikeSettleCurrencyItem.GetText(6));
				roguelikeSettleCurrencyItem.GetItem(3).SetUIActive(false);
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
	private struct _003CStartAnim_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSettleCurrencyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSettleCurrencyItem CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				UniTask val2;
				if (CS_0024_003C_003E8__locals13.Count != 0)
				{
					UUIText? text = CS_0024_003C_003E8__locals13.GetText(6);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(true);
					}
					if (CS_0024_003C_003E8__locals13.LevelSequencePlayer != null)
					{
						val2 = CS_0024_003C_003E8__locals13.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAnim_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_00b9;
					}
					goto IL_013a;
				}
				goto end_IL_000e;
				IL_013a:
				UUIText? text2 = CS_0024_003C_003E8__locals13.GetText(6);
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(false);
				}
				CS_0024_003C_003E8__locals13.ScrollingNumberTool?.Init(CS_0024_003C_003E8__locals13.InitCount, CS_0024_003C_003E8__locals13.Count, (float value) =>
				{
					CS_0024_003C_003E8__locals13.GetText(2).SetText(((int)Math.Floor((double)value + 0.5)).ToString(), true);
					if (value == (float)CS_0024_003C_003E8__locals13.Count)
					{
						((UUIItem)CS_0024_003C_003E8__locals13.GetText(6)).SetUIActive(false);
					}
				});
				CS_0024_003C_003E8__locals13.ScrollingNumberTool?.StartScrolling();
				goto end_IL_000e;
				IL_0133:
				val.GetResult();
				goto IL_013a;
				IL_00b9:
				val.GetResult();
				val2 = CS_0024_003C_003E8__locals13.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAnim_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0133;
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

	public int CurrencyId;

	public int InitCount;

	public int Count;

	private ScrollingNumberTool? ScrollingNumberTool;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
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

	protected override void OnBeforeDestroy()
	{
		if (ScrollingNumberTool != null)
		{
			ScrollingNumberTool.Clear();
			ScrollingNumberTool = null;
		}
	}

	public void Refresh(int currencyId, int count, int rate)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		CurrencyId = currencyId;
		Count = count;
		Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(CurrencyId);
		RogueCurrency value = rogueCurrencyConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = rogueCurrencyConfig.Value;
		instance.SetLocalTextNew(text, value.Title);
		InitCount = (int)Math.Floor((float)count / ((float)rate / 10000f) + 0.5f);
		GetText(2).SetText(InitCount.ToString(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Rogue_Result_Bonus", new _003C_003Ez__ReadOnlySingleElementList<object>((float)rate / 100f));
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(count > 0);
		}
	}

	[AsyncStateMachine(typeof(_003CStartAnim_003Ed__10))]
	public UniTask StartAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAnim_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAnim_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
