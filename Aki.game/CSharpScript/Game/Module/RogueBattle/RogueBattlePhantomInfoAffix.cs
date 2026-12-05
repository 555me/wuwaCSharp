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

public class RogueBattlePhantomInfoAffix : GridProxyAbstract<PhantomAffixInfo>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass9_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass9_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_008d;
					}
					if (obj._003C_003E4__this.ElementLayout != null)
					{
						UniTask val2 = obj._003C_003E4__this.ElementLayout.RefreshByDataAsync(obj.elementInfo);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto end_IL_000e;
					IL_008d:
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

		public RogueBattlePhantomInfoAffix _003C_003E4__this;

		public List<IRogueBattleElementInfo> elementInfo;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattlePhantomInfoAffix _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattlePhantomInfoAffix rogueBattlePhantomInfoAffix = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					rogueBattlePhantomInfoAffix.ElementLayout = new GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>((UUILayoutBase)(object)rogueBattlePhantomInfoAffix.GetHorizontalLayout(0), rogueBattlePhantomInfoAffix.CreateElementItem);
					rogueBattlePhantomInfoAffix.LevelSequencePlayer = new LevelSequencePlayer(rogueBattlePhantomInfoAffix.GetRootItem());
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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

	public PhantomAffixInfo? Data;

	public GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>? ElementLayout;

	public LevelSequencePlayer? LevelSequencePlayer;

	public bool UnlockState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		EventSystem.Instance.Add(EEventName.RogueBattleSelectOptionPreview, (Action)RefreshSelectGainData);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		EventSystem.Instance.Remove(EEventName.RogueBattleSelectOptionPreview, (Action)RefreshSelectGainData);
	}

	private RogueBattleTokenElementWithCount CreateElementItem()
	{
		return new RogueBattleTokenElementWithCount();
	}

	public override void Refresh(PhantomAffixInfo data, bool isSelected, int gridIndex)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		Data = data;
		Nullable rogueResAffix = RogueBattleConfig.Instance.GetRogueResAffix(data.ConfigId);
		if (rogueResAffix.HasValue)
		{
			RogueResAffix value;
			if (RogueBattleModel.Instance.DescMode == EDescModel.SIMPLE)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(3);
				value = rogueResAffix.Value;
				instance.SetLocalTextNew(text, value.AffixDescSimple);
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = rogueResAffix.Value;
				string affixDesc = value.AffixDesc;
				value = rogueResAffix.Value;
				instance2.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
			}
			CS_0024_003C_003E8__locals3.elementInfo = RogueBattleUtils.ConvertElementUnitsToElementInfo((IReadOnlyList<ElementUnit>)data.ElementUnits);
			UiAsyncTask task = new UiAsyncTask("RogueBattlePhantomInfoAffix.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	public void RefreshSelectGainData()
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		RogueResGainData selectGainData = RogueBattleModel.Instance.SelectGainData;
		if (selectGainData == null)
		{
			if (UnlockState)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Disappear");
				UnlockState = false;
			}
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (Data != null)
		{
			foreach (ElementUnit elementUnit in Data.ElementUnits)
			{
				dictionary[elementUnit.ElementId] = elementUnit.Count;
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (ElementUnit elementUnit2 in selectGainData.RogueResToken.ElementUnits)
		{
			int num = RogueBattleModel.Instance.GetElementInfoById(elementUnit2.ElementId)?.Count ?? 0;
			dictionary2[elementUnit2.ElementId] = elementUnit2.Count + num;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			int value = item.Value;
			if (!dictionary2.ContainsKey(key) || dictionary2[key] < value)
			{
				flag = false;
			}
		}
		bool flag2 = flag && Data != null && !Data.Isunlock;
		GetItem(2).SetUIActive(flag2);
		UUIText text = GetText(3);
		if (text != null)
		{
			bool flag3 = flag2;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
		}
		if (flag2)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Complete");
			UnlockState = true;
		}
		else if (UnlockState)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Disappear");
			UnlockState = false;
		}
	}
}
