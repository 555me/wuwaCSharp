using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattlePhantomAffix : GridProxyAbstract<PhantomAffixInfo>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshElement_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTask.WhenAll(new UniTask[2]
						{
							obj._003C_003E4__this.ElementLayout.RefreshByDataAsync(obj.elementList),
							obj._003C_003E4__this.AdaptationElementLayout.RefreshByDataAsync(obj.elementList)
						});
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshElement_003Eb__0_003Ed>(ref val2, ref this);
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

		public RogueBattlePhantomAffix _003C_003E4__this;

		public List<IRogueBattleElementInfo> elementList;

		[AsyncStateMachine(typeof(_003C_003CRefreshElement_003Eb__0_003Ed))]
		internal UniTask _003CRefreshElement_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshElement_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshElement_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattlePhantomAffix _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattlePhantomAffix rogueBattlePhantomAffix = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					rogueBattlePhantomAffix.ElementLayout = new GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>((UUILayoutBase)(object)rogueBattlePhantomAffix.GetHorizontalLayout(1), rogueBattlePhantomAffix.CreateElementItem);
					rogueBattlePhantomAffix.AdaptationElementLayout = new GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>((UUILayoutBase)(object)rogueBattlePhantomAffix.GetHorizontalLayout(8), rogueBattlePhantomAffix.CreateElementItem);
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

	private const string COMPLETE = "Complete";

	public PhantomAffixInfo? Data;

	public GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>? ElementLayout;

	public GenericLayout<RogueBattleTokenElementWithCount, IRogueBattleElementInfo>? AdaptationElementLayout;

	public LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIHorizontalLayout))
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

	private RogueBattleTokenElementWithCount CreateElementItem()
	{
		return new RogueBattleTokenElementWithCount();
	}

	public override void Refresh(PhantomAffixInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshLayout();
		RefreshElement();
		RefreshUnlock();
		RefreshAttrText();
	}

	public void RefreshAttrText()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		Nullable rogueResAffix = RogueBattleConfig.Instance.GetRogueResAffix(Data.ConfigId);
		if (rogueResAffix.HasValue)
		{
			EDescModel descMode = RogueBattleModel.Instance.DescMode;
			UUIText text = GetText(0);
			UUIText text2 = GetText(7);
			FColor val = FColor.FromHex("BEFE58FF");
			FColor val2 = FColor.FromHex("ECE5D8FF");
			FColor color = (Data.Isunlock ? val : val2);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(color);
			}
			if (text != null)
			{
				((UUIItem)text).SetColor(color);
			}
			RogueResAffix value;
			if (descMode == EDescModel.SIMPLE)
			{
				LguiUtil instance = LguiUtil.Instance;
				value = rogueResAffix.Value;
				instance.SetLocalTextNew(text, value.AffixDescSimple);
				LguiUtil instance2 = LguiUtil.Instance;
				value = rogueResAffix.Value;
				instance2.SetLocalTextNew(text2, value.AffixDescSimple);
			}
			else
			{
				LguiUtil instance3 = LguiUtil.Instance;
				value = rogueResAffix.Value;
				string affixDesc = value.AffixDesc;
				value = rogueResAffix.Value;
				instance3.SetLocalTextNew(text, affixDesc, value.AffixDescParam());
				LguiUtil instance4 = LguiUtil.Instance;
				value = rogueResAffix.Value;
				string affixDesc2 = value.AffixDesc;
				value = rogueResAffix.Value;
				instance4.SetLocalTextNew(text2, affixDesc2, value.AffixDescParam());
			}
		}
	}

	public void RefreshUnlock()
	{
		if (Data != null)
		{
			((UUIItem)GetSprite(3)).SetUIActive(Data.Isunlock);
			((UUIItem)GetSprite(4)).SetUIActive(!Data.Isunlock);
		}
	}

	public void RefreshLayout()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		bool flag = text.GetTextRenderSize().X < ((UUIItem)text).Width;
		UUIItem parentAsUIItem = ((ULGUIBehaviour)GetHorizontalLayout(1)).GetRootComponent().GetParentAsUIItem();
		UUIItem item = GetItem(6);
		UActorComponent componentByClass = ((UActorComponent)GetItem(5)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		UActorComponent obj = ((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		AActor val = (flag ? ((UActorComponent)parentAsUIItem).GetOwner() : ((UActorComponent)item).GetOwner());
		AUIBaseActor targetActor = (AUIBaseActor)(object)((val is AUIBaseActor) ? val : null);
		if (obj != null)
		{
			((UUISizeControlByOther)obj).SetTargetActor(targetActor);
		}
		parentAsUIItem.SetUIActive(flag);
		item.SetUIActive(!flag);
	}

	public void RefreshElement()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (Data != null)
		{
			CS_0024_003C_003E8__locals5.elementList = RogueBattleUtils.ConvertElementUnitsToElementInfo((IReadOnlyList<ElementUnit>)Data.ElementUnits);
			ElementLayout.RefreshByData(CS_0024_003C_003E8__locals5.elementList);
			AdaptationElementLayout.RefreshByData(CS_0024_003C_003E8__locals5.elementList);
			UiAsyncTask task = new UiAsyncTask("RogueBattlePhantomAffix.RefreshElement", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CRefreshElement_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_0._003C_003CRefreshElement_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CRefreshElement_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	public void PlayComplete()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Complete");
	}
}
