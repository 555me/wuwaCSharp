using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Field;

public class PhantomArenaFieldItem : UiPanelBase, IAreaCanvas, ISkillInteractMainInterface
{
	private class EComponentDefine
	{
		public const int InteractButton = 0;

		public const int NormalItem = 1;

		public const int NormalRing = 2;

		public const int NormalIcon = 3;

		public const int ActiveItem = 4;

		public const int ActiveRing = 5;

		public const int ActiveIcon = 6;

		public const int CdIcon = 7;

		public const int CountItem = 8;

		public const int CountText = 9;

		public const int SealItem = 10;

		public const int NormalTex = 11;

		public const int ActivateTex = 12;

		public const int NormalNiagara = 13;

		public const int ElementNiagara = 14;

		public const int ActivateNiagara = 15;

		public const int ContentItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaFieldItem.SealItem = new PhantomArenaSealItem();
					UniTask val = phantomArenaFieldItem.SealItem.CreateByActorAsync(((UActorComponent)phantomArenaFieldItem.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefresh_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

		public PhantomArenaFieldData filedData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaFieldItem.FieldData = filedData;
					UniTask val = phantomArenaFieldItem.RefreshSelf();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__28>(ref val2, ref this);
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
	private struct _003CRefreshIcon_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				if (phantomArenaFieldItem.FieldData.CardData != null)
				{
					UUITexture texture = phantomArenaFieldItem.GetTexture(3);
					UUITexture texture2 = phantomArenaFieldItem.GetTexture(6);
					UUITexture texture3 = phantomArenaFieldItem.GetTexture(2);
					UUITexture texture4 = phantomArenaFieldItem.GetTexture(5);
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						phantomArenaFieldItem.SetTextureAsync(phantomArenaFieldItem.FieldData.FieldIcon, texture),
						phantomArenaFieldItem.SetTextureAsync(phantomArenaFieldItem.FieldData.FieldActivateIcon, texture2),
						phantomArenaFieldItem.SetTextureAsync(phantomArenaFieldItem.FieldData.FieldRing, texture3),
						phantomArenaFieldItem.SetTextureAsync(phantomArenaFieldItem.FieldData.FieldActivateRing, texture4)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshIcon_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshLockState_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (num != 1)
				{
					UniTask val2;
					if (phantomArenaFieldItem.FieldData.IsInSeal)
					{
						val2 = phantomArenaFieldItem.SealItem.ShowSeal(phantomArenaFieldItem.FieldData.SealRemainRound);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLockState_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_008c;
					}
					val2 = phantomArenaFieldItem.SealItem.HideSeal();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLockState_003Ed__26>(ref val, ref this);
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
				goto end_IL_000e;
				IL_008c:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshNiagaraSystemState_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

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
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (phantomArenaFieldItem.FieldData.CardData != null)
				{
					UUINiagara uiNiagara = phantomArenaFieldItem.GetUiNiagara(14);
					UniTask val2 = phantomArenaFieldItem.SetNiagaraSystemByPathAsync(phantomArenaFieldItem.FieldData.FieldActivateElementNiagara, uiNiagara);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNiagaraSystemState_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSelf_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFieldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFieldItem phantomArenaFieldItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaFieldItem.RefreshCount();
					phantomArenaFieldItem.RefreshCdState();
					phantomArenaFieldItem.RefreshInteractState();
					phantomArenaFieldItem.RefreshTexState();
					phantomArenaFieldItem.RefreshNiagaraState();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						phantomArenaFieldItem.RefreshNiagaraSystemState(),
						phantomArenaFieldItem.RefreshLockState(),
						phantomArenaFieldItem.RefreshIcon()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSelf_003Ed__29>(ref val2, ref this);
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

	public PhantomArenaFieldData FieldData;

	protected PhantomArenaSealItem SealItem;

	protected Action<PhantomArenaFieldData, PhantomArenaFieldItem> InteractClickCallback;

	protected Action<PhantomArenaFieldData> FinishSkillInteractClickCallback;

	protected Action<PhantomArenaFieldData, UUIItem> PointerEnterCallback;

	protected Action PointerExitCallback;

	protected UiSequencePlayer Sequence;

	protected bool IsLastInSkillCd;

	protected bool IsLastCanInteract;

	protected int LastEffectCount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUITexture)),
			(13, typeof(UUINiagara)),
			(14, typeof(UUINiagara)),
			(15, typeof(UUINiagara)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnInteractClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(OnSequenceEndEvent);
		SwitchActiveState(isActive: false);
		UUIButtonComponent? button = GetButton(0);
		button.OnPointEnterCallBack.Bind((Action)OnPointerEnter);
		button.OnPointExitCallBack.Bind((Action)OnPointerExit);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	private void OnInteractClick()
	{
		InteractClickCallback?.Invoke(FieldData, this);
	}

	private void OnPointerEnter()
	{
		PointerEnterCallback?.Invoke(FieldData, GetItem(16));
	}

	private void OnPointerExit()
	{
		PointerExitCallback?.Invoke();
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "CdClose")
		{
			UUISprite? sprite = GetSprite(7);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else if (sequenceName == "CdStart")
		{
			((UUIItem)GetTexture(3)).SetUIActive(false);
		}
	}

	private void RefreshCount()
	{
		if (FieldData.HasCountSkill)
		{
			GetItem(8).SetUIActive(true);
			GetText(9).SetText(FieldData.CurEffectCount + "/" + FieldData.MaxEffectCount, true);
			if (FieldData.CurEffectCount == FieldData.MaxEffectCount)
			{
				Sequence.PlaySequencePurely("BuffNumFull");
			}
			else if (LastEffectCount < FieldData.CurEffectCount)
			{
				Sequence.PlaySequencePurely("BuffNumAdd");
			}
			LastEffectCount = FieldData.CurEffectCount;
		}
		else
		{
			GetItem(8).SetUIActive(false);
		}
	}

	private void RefreshCdState()
	{
		if (IsLastInSkillCd && !FieldData.IsInSkillCd)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			Sequence.PlaySequence("CdClose");
		}
		else if (!IsLastInSkillCd && FieldData.IsInSkillCd)
		{
			UUISprite? sprite2 = GetSprite(7);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(true);
			}
			Sequence.PlaySequence("CdStart");
		}
		IsLastInSkillCd = FieldData.IsInSkillCd;
	}

	private void RefreshInteractState()
	{
		if (!IsLastCanInteract && FieldData.IsCanInteractive)
		{
			Sequence.PlaySequence("Activate");
			SwitchActiveState(isActive: true);
		}
		else if (IsLastCanInteract && !FieldData.IsCanInteractive)
		{
			SwitchActiveState(isActive: false);
		}
		IsLastCanInteract = FieldData.IsCanInteractive;
	}

	private void RefreshTexState()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (FieldData.CardData != null && !StringUtils.IsBlank(FieldData.FieldButtonColor))
		{
			FColor color = FColor.FromHex(FieldData.FieldButtonColor);
			((UUIItem)GetTexture(11)).SetColor(color);
			((UUIItem)GetTexture(12)).SetColor(color);
		}
	}

	private void RefreshNiagaraState()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (FieldData.CardData != null)
		{
			if (!StringUtils.IsBlank(FieldData.FieldNorColor))
			{
				UUINiagara? uiNiagara = GetUiNiagara(13);
				FColor val = FColor.FromHex(FieldData.FieldNorColor);
				FLinearColor val2 = new FLinearColor(ref val);
				uiNiagara.SetNiagaraVarLinearColor("Base_Color", val2);
			}
			if (!StringUtils.IsBlank(FieldData.FieldActivateColor))
			{
				UUINiagara? uiNiagara2 = GetUiNiagara(15);
				FColor color = FColor.FromHex(FieldData.FieldActivateColor);
				((UUIItem)uiNiagara2).SetColor(color);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshIcon_003Ed__24))]
	private UniTask RefreshIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshIcon_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshIcon_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNiagaraSystemState_003Ed__25))]
	private UniTask RefreshNiagaraSystemState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNiagaraSystemState_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNiagaraSystemState_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshLockState_003Ed__26))]
	private UniTask RefreshLockState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLockState_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLockState_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SwitchActiveState(bool isActive)
	{
		GetItem(4).SetUIActive(isActive);
		GetItem(1).SetUIActive(!isActive);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__28))]
	public UniTask Refresh(PhantomArenaFieldData filedData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.filedData = filedData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSelf_003Ed__29))]
	public UniTask RefreshSelf()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSelf_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSelf_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UseSkill()
	{
		Sequence.PlaySequence("Use");
	}

	public void ResetSkill()
	{
		Sequence.PlaySequencePurely("UnUse");
	}

	public void SetInteractClickCallback(Action<PhantomArenaFieldData, PhantomArenaFieldItem> callback)
	{
		InteractClickCallback = callback;
	}

	public void SetFinishSkillInteractCallback(Action<PhantomArenaFieldData> callback)
	{
		FinishSkillInteractClickCallback = callback;
	}

	public void SetPointerEnterCallback(Action<PhantomArenaFieldData, UUIItem> callback)
	{
		PointerEnterCallback = callback;
	}

	public void SetPointerExitCallback(Action callback)
	{
		PointerExitCallback = callback;
	}

	public string GetFieldDesc()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(FieldData.CardConfigId);
		return phantomBattleCardConfig.FieldTriggerDesc;
	}

	public void SetFieldItemActive(bool active)
	{
		if ((FieldData.CardData != null) & active)
		{
			SetActive(visibility: true);
		}
		else
		{
			SetActive(visibility: false);
		}
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		if (!tagList.Contains(EPhantomArenaInteractTag.OwnFiled))
		{
			return false;
		}
		if (skillTriggerInfo.DataId != FieldData.CardConfigId)
		{
			return false;
		}
		return true;
	}

	public void HandleSortOrder()
	{
		RootItem.GetRenderCanvas().SetSortOrderNew(2, true);
	}

	public void CancelSortOrder()
	{
		RootItem.GetRenderCanvas().SetSortOrderNew(0, true);
	}

	public UniTask StartSkillInteract()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public ISkillTriggerInfo GetData()
	{
		return PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
	}

	public void FinishSkillInteract()
	{
		FinishSkillInteractClickCallback?.Invoke(FieldData);
	}

	public void CancelSkillInteract()
	{
		Sequence.PlaySequencePurely("UnUse");
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
	}
}
