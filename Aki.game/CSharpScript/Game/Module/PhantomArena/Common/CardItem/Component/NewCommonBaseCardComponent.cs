using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class NewCommonBaseCardComponent : CardComponentBase<ICommonBaseCardComponentData>, ICommonBaseCardComponent
{
	private static class EComponents
	{
		public const int CardItemToggle = 0;

		public const int AttackText = 1;

		public const int ContentItem = 2;

		public const int LifeText = 3;

		public const int CostText = 4;

		public const int MiddleHighLightItem = 5;

		public const int LeftHighLightItem = 6;

		public const int RightHighLightItem = 7;

		public const int ElementItem = 8;

		public const int ElementIconItem = 9;

		public const int CostItem = 10;

		public const int CardFaceTexture = 11;

		public const int NormalCardItem = 12;

		public const int SpineRootItem = 13;

		public const int FieldCardItem = 14;

		public const int ToolCardItem = 15;

		public const int ToolCount = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshCardFace_003Eb__14_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewCommonBaseCardComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewCommonBaseCardComponent newCommonBaseCardComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = newCommonBaseCardComponent.RefreshCardFaceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshCardFace_003Eb__14_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshAsync(obj.data);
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

		public NewCommonBaseCardComponent _003C_003E4__this;

		public ICommonBaseCardComponentData data;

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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewCommonBaseCardComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewCommonBaseCardComponent newCommonBaseCardComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					newCommonBaseCardComponent.ElementItem = new CardElementItem();
					UniTask val = newCommonBaseCardComponent.ElementItem.CreateThenShowByActorAsync(((UActorComponent)newCommonBaseCardComponent.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewCommonBaseCardComponent _003C_003E4__this;

		public ICommonBaseCardComponentData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewCommonBaseCardComponent newCommonBaseCardComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					newCommonBaseCardComponent.Data = data;
					newCommonBaseCardComponent.RefreshCardType();
					newCommonBaseCardComponent.RefreshElementIcon();
					newCommonBaseCardComponent.RefreshElementFrame();
					newCommonBaseCardComponent.RefreshToggleState();
					newCommonBaseCardComponent.RefreshLightItem();
					newCommonBaseCardComponent.RefreshCardItem();
					newCommonBaseCardComponent.RefreshFieldItem();
					newCommonBaseCardComponent.RefreshToolItem();
					UniTask val = newCommonBaseCardComponent.RefreshCardFaceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCardFaceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewCommonBaseCardComponent _003C_003E4__this;

		private UUITexture _003CcardFaceTexture2_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewCommonBaseCardComponent newCommonBaseCardComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				UUITexture texture = newCommonBaseCardComponent.GetTexture(11);
				if (newCommonBaseCardComponent.Data.ShowCardFaceTexture && !string.IsNullOrEmpty(newCommonBaseCardComponent.Data.CardFaceTexturePath))
				{
					_003CcardFaceTexture2_003E5__2 = newCommonBaseCardComponent.GetTexture(11);
					((UUIItem)_003CcardFaceTexture2_003E5__2).SetUIActive(false);
					UniTask val2 = newCommonBaseCardComponent.SetTextureAsync(newCommonBaseCardComponent.Data.CardFaceTexturePath, _003CcardFaceTexture2_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCardFaceAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				((UUIItem)texture).SetUIActive(false);
				goto end_IL_000e;
				IL_00c2:
				val.GetResult();
				((UUIItem)_003CcardFaceTexture2_003E5__2).SetUIActive(true);
				_003CcardFaceTexture2_003E5__2 = null;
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

	protected ICommonBaseCardComponentData Data;

	private CardElementItem ElementItem;

	private EPhantomArenaCardType CardType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointerUp);
		((UUIItem)GetTexture(11)).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	public override void Refresh(ICommonBaseCardComponentData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		new UiAsyncTask("Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public UniTask RefreshAsync(ICommonBaseCardComponentData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCardType()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(Data.CardId);
		CardType = (EPhantomArenaCardType)phantomBattleCardConfig.Type;
	}

	private void RefreshAttack()
	{
		GetText(1).SetText(Data.Attack.ToString(), true);
	}

	private void RefreshLife()
	{
		GetText(3).SetText(Data.Life.ToString(), true);
	}

	private void RefreshCost()
	{
		GetText(4).SetText(Data.Cost.ToString(), true);
	}

	public void RefreshElementIcon()
	{
		ElementItem.Refresh((ECardElement)Data.Element, isSelected: false, 0);
	}

	public void RefreshElementFrame()
	{
		GetItem(8).SetUIActive(Data.Element != 0);
	}

	public void RefreshCardFace()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		new UiAsyncTask("Refresh", [AsyncStateMachine(typeof(_003C_003CRefreshCardFace_003Eb__14_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshCardFace_003Eb__14_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshCardFace_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	[AsyncStateMachine(typeof(_003CRefreshCardFaceAsync_003Ed__15))]
	public UniTask RefreshCardFaceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCardFaceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCardFaceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCardItem()
	{
		bool flag = CardType == EPhantomArenaCardType.Normal;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RefreshAttack();
			RefreshLife();
			RefreshCost();
		}
	}

	private void RefreshFieldItem()
	{
		bool uIActive = CardType == EPhantomArenaCardType.Field;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshToolItem()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CardType == EPhantomArenaCardType.Tool;
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(Data.CardId);
			int value = (phantomBattleCardConfig.InitAttack().ContainsKey(12) ? phantomBattleCardConfig.InitAttack()[12] : 0);
			UUIText? text = GetText(16);
			if (text != null)
			{
				text.SetText($"{value}", true);
			}
		}
	}

	public void RefreshToggleState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(Data.ToggleState.GetValueOrDefault(), false, false, false);
	}

	public void RefreshLightItem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int phantomArenaCardCoreCost = PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost();
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(Data.CardId);
		bool flag = phantomBattleCardConfig.Cost == phantomArenaCardCoreCost;
		bool flag2 = phantomBattleCardConfig.Type == 3;
		int num = ((!(flag | flag2)) ? phantomBattleCardConfig.Cost : 0);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(num != 0);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(num >= 1);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(num >= 3);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(num >= 3);
		}
	}

	private void OnPointerUp(EToggleState _)
	{
		Data?.OnPointerUp?.Invoke();
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Data?.OnToggleStateChanged?.Invoke(state);
	}

	private bool CanToggleExecuteChange()
	{
		if (Data?.CanToggleExecuteChange != null)
		{
			return Data.CanToggleExecuteChange();
		}
		return true;
	}

	public void RefreshOutlook()
	{
		RefreshElementFrame();
		RefreshCardFace();
	}
}
