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

public class SurvivorsRogueCardBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApply_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public SurvivorsRogueItemCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsRogueCardBase.ApplyInternal(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__12>(ref val2, ref this);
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
	private struct _003CApply_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public SurvivorsRogueCharacterCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsRogueCardBase.ApplyInternal(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__13>(ref val2, ref this);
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
	private struct _003CApply_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public SurvivorsRogueWeaponCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsRogueCardBase.ApplyInternal(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__14>(ref val2, ref this);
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
	private struct _003CApplyCardTypeCharacter_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public ISurvivorsRogueCharacterCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueCardBase.ApplyBase(data);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						survivorsRogueCardBase.RefreshCharacterType(data),
						survivorsRogueCardBase.RefreshLvDesc(data.LvUpCount, data.Type),
						survivorsRogueCardBase.RefreshCost(data.Cost, data.Cost.HasValue, data.CostEnoughCheck ?? true)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCardTypeCharacter_003Ed__17>(ref val2, ref this);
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
				survivorsRogueCardBase.SetDebugText($"Role: {data.Id} LvUp: {data.LvUpCount}");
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
	private struct _003CApplyCardTypeItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public ISurvivorsRogueItemCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				survivorsRogueCardBase.ApplyBase(data);
				Nullable survivorsItem = SurvivorsRogueConfig.Instance.GetSurvivorsItem(data.Id);
				if (survivorsItem.HasValue)
				{
					SurvivorsItem value = survivorsItem.Value;
					survivorsRogueCardBase.SetTextureByPath(value.Icon, survivorsRogueCardBase.GetTexture(2));
					((UUIItem)survivorsRogueCardBase.GetTexture(2)).SetUIActive(true);
					UniTask val2 = survivorsRogueCardBase.RefreshCost(data.Cost, data.Cost.HasValue, data.CostEnoughCheck ?? true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCardTypeItem_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				survivorsRogueCardBase.SetDebugText($"Item: {data.Id}");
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
	private struct _003CApplyCardTypeWeapon_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public ISurvivorsRogueWeaponCard data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueCardBase.ApplyBase(data);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						survivorsRogueCardBase.RefreshWeaponType(data),
						survivorsRogueCardBase.RefreshEvolveBind(data.Id, data.WeaponBondInfo == true),
						survivorsRogueCardBase.RefreshLvDesc(data.LvUpCount, data.Type),
						survivorsRogueCardBase.RefreshCost(data.Cost, data.Cost.HasValue, data.CostEnoughCheck ?? true)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCardTypeWeapon_003Ed__18>(ref val2, ref this);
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
				survivorsRogueCardBase.SetDebugText($"Weapon: {data.Id} LvUp: {data.LvUpCount}");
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
	private struct _003CApplyInternal_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public SurvivorsRogueCardBaseData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					survivorsRogueCardBase.Data = data;
					survivorsRogueCardBase.ClearVisibleComponent();
					survivorsRogueCardBase.ClearComponentList();
					switch (data.Type)
					{
					case ESurvivorsRogueItemType.Normal:
						break;
					case ESurvivorsRogueItemType.Weapon:
						goto IL_00ca;
					case ESurvivorsRogueItemType.Character:
						goto IL_0136;
					default:
						goto end_IL_000f;
					}
					val2 = survivorsRogueCardBase.ApplyCardTypeItem((ISurvivorsRogueItemCard)data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyInternal_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00be;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0196;
					}
					IL_0136:
					val2 = survivorsRogueCardBase.ApplyCardTypeCharacter((ISurvivorsRogueCharacterCard)data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyInternal_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0196;
					IL_012d:
					val.GetResult();
					break;
					IL_0196:
					val.GetResult();
					break;
					IL_00ca:
					val2 = survivorsRogueCardBase.ApplyCardTypeWeapon((ISurvivorsRogueWeaponCard)data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyInternal_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_012d;
					IL_00be:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				survivorsRogueCardBase.RefreshComponentVisible();
				survivorsRogueCardBase.RefreshComponentHierarchyIndex();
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
	private struct _003CCreateCardComponent_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SurvivorsRogueCardComponent> _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public Type componentClass;

		private SurvivorsRogueCardComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			SurvivorsRogueCardComponent result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016e;
				}
				if (!survivorsRogueCardBase.ComponentMap.TryGetValue(componentClass, out SurvivorsRogueCardComponent value))
				{
					_003Ccomponent_003E5__2 = (SurvivorsRogueCardComponent)Activator.CreateInstance(componentClass);
					survivorsRogueCardBase.AddToComponentList(_003Ccomponent_003E5__2);
					ECardMountPos layoutLevel = _003Ccomponent_003E5__2.GetLayoutLevel();
					UniTask val2;
					if (layoutLevel != ECardMountPos.Center)
					{
						if (layoutLevel != ECardMountPos.Bottom)
						{
							goto IL_0175;
						}
						val2 = _003Ccomponent_003E5__2.CreateByResourceIdAsync(_003Ccomponent_003E5__2.GetResourceId(), survivorsRogueCardBase.GetItem(9));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCardComponent_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_016e;
					}
					val2 = _003Ccomponent_003E5__2.CreateByResourceIdAsync(_003Ccomponent_003E5__2.GetResourceId(), survivorsRogueCardBase.GetItem(3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCardComponent_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00f1;
				}
				survivorsRogueCardBase.AddToComponentList(value);
				result = value;
				goto end_IL_000e;
				IL_0175:
				_003Ccomponent_003E5__2.OnComponentVisibleChanged = survivorsRogueCardBase.OnComponentVisibleChanged;
				survivorsRogueCardBase.ComponentMap[componentClass] = _003Ccomponent_003E5__2;
				result = _003Ccomponent_003E5__2;
				goto end_IL_000e;
				IL_016e:
				val.GetResult();
				goto IL_0175;
				IL_00f1:
				val.GetResult();
				goto IL_0175;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRefreshComponent_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SurvivorsRogueCardComponent> _003C_003Et__builder;

		public SurvivorsRogueCardBase _003C_003E4__this;

		public Type gridClass;

		public object?[] args;

		public bool bNewIfNull;

		private Awaiter<SurvivorsRogueCardComponent> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardBase survivorsRogueCardBase = _003C_003E4__this;
			SurvivorsRogueCardComponent result;
			try
			{
				Awaiter<SurvivorsRogueCardComponent> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				SurvivorsRogueCardComponent survivorsRogueCardComponent = survivorsRogueCardBase.GetCardComponent(gridClass);
				if (args != null && args.Length != 0)
				{
					if ((survivorsRogueCardComponent == null) & bNewIfNull)
					{
						val = survivorsRogueCardBase.CreateCardComponent(gridClass).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRogueCardComponent>, _003CRefreshComponent_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00ab;
					}
					if (survivorsRogueCardComponent != null)
					{
						survivorsRogueCardBase.AddToComponentList(survivorsRogueCardComponent);
					}
					goto IL_00bf;
				}
				survivorsRogueCardComponent?.SetActive(visibility: false);
				result = survivorsRogueCardComponent;
				goto end_IL_000e;
				IL_00ab:
				survivorsRogueCardComponent = val.GetResult();
				goto IL_00bf;
				IL_00bf:
				survivorsRogueCardComponent?.Refresh(args);
				result = survivorsRogueCardComponent;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	protected ISurvivorsRogueCardBase? Data;

	private Func<ISurvivorsRogueCardBase, EToggleState, bool>? OnCanExecuteChangeCallback;

	private Action<ISurvivorsRogueCardBase, EToggleState>? OnStateChangedCallback;

	private Action<ISurvivorsRogueCardBase, EToggleState>? OnHoverCallback;

	private Action<ISurvivorsRogueCardBase, EToggleState>? OnUnHoverCallback;

	private readonly HashSet<SurvivorsRogueCardComponent> VisibleComponents = new HashSet<SurvivorsRogueCardComponent>();

	private readonly Dictionary<Type, SurvivorsRogueCardComponent> ComponentMap = new Dictionary<Type, SurvivorsRogueCardComponent>();

	private readonly List<SurvivorsRogueCardComponent> CenterComponentList = new List<SurvivorsRogueCardComponent>();

	private readonly List<SurvivorsRogueCardComponent> BottomComponentList = new List<SurvivorsRogueCardComponent>();

	protected Action<ISurvivorsRogueCardBase, bool>? LockFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnClickLock)) };
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(10)).SetUIActive(false);
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(8),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.SurvivorsRogue
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
	}

	[AsyncStateMachine(typeof(_003CApply_003Ed__12))]
	public UniTask Apply(SurvivorsRogueItemCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApply_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApply_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApply_003Ed__13))]
	public UniTask Apply(SurvivorsRogueCharacterCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApply_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApply_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApply_003Ed__14))]
	public UniTask Apply(SurvivorsRogueWeaponCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApply_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApply_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyInternal_003Ed__15))]
	private UniTask ApplyInternal(SurvivorsRogueCardBaseData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyInternal_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyInternal_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyCardTypeItem_003Ed__16))]
	protected virtual UniTask ApplyCardTypeItem(ISurvivorsRogueItemCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyCardTypeItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyCardTypeItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyCardTypeCharacter_003Ed__17))]
	protected virtual UniTask ApplyCardTypeCharacter(ISurvivorsRogueCharacterCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyCardTypeCharacter_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyCardTypeCharacter_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyCardTypeWeapon_003Ed__18))]
	protected virtual UniTask ApplyCardTypeWeapon(ISurvivorsRogueWeaponCard data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyCardTypeWeapon_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyCardTypeWeapon_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshComponent_003Ed__19))]
	protected UniTask<SurvivorsRogueCardComponent?> RefreshComponent(Type gridClass, bool bNewIfNull, params object?[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshComponent_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SurvivorsRogueCardComponent>.Create();
		obj._003C_003E4__this = this;
		obj.gridClass = gridClass;
		obj.bNewIfNull = bNewIfNull;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshComponent_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SurvivorsRogueCardComponent? GetCardComponent(Type ctor)
	{
		if (!ComponentMap.TryGetValue(ctor, out SurvivorsRogueCardComponent value))
		{
			return null;
		}
		return value;
	}

	[AsyncStateMachine(typeof(_003CCreateCardComponent_003Ed__21))]
	private UniTask<SurvivorsRogueCardComponent> CreateCardComponent(Type componentClass)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCardComponent_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SurvivorsRogueCardComponent>.Create();
		obj._003C_003E4__this = this;
		obj.componentClass = componentClass;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCardComponent_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearComponentList()
	{
		CenterComponentList.Clear();
		BottomComponentList.Clear();
	}

	private void AddToComponentList(SurvivorsRogueCardComponent component)
	{
		switch (component.GetLayoutLevel())
		{
		case ECardMountPos.Center:
			CenterComponentList.Add(component);
			break;
		case ECardMountPos.Bottom:
			BottomComponentList.Add(component);
			break;
		}
	}

	protected void RefreshComponentHierarchyIndex()
	{
		for (int i = 0; i < BottomComponentList.Count; i++)
		{
			SurvivorsRogueCardComponent survivorsRogueCardComponent = BottomComponentList[i];
			if (survivorsRogueCardComponent != null)
			{
				UUIItem? originalItem = survivorsRogueCardComponent.GetOriginalItem();
				if (originalItem != null)
				{
					originalItem.SetHierarchyIndex(i);
				}
			}
		}
		for (int j = 0; j < CenterComponentList.Count; j++)
		{
			SurvivorsRogueCardComponent survivorsRogueCardComponent2 = CenterComponentList[j];
			if (survivorsRogueCardComponent2 != null)
			{
				UUIItem? originalItem2 = survivorsRogueCardComponent2.GetOriginalItem();
				if (originalItem2 != null)
				{
					originalItem2.SetHierarchyIndex(j);
				}
			}
		}
	}

	private void OnComponentVisibleChanged(SurvivorsRogueCardComponent component, bool bVisible)
	{
		if (bVisible)
		{
			VisibleComponents.Add(component);
		}
		else
		{
			VisibleComponents.Remove(component);
		}
	}

	private void ClearVisibleComponent()
	{
		VisibleComponents.Clear();
	}

	protected void RefreshComponentVisible()
	{
		foreach (SurvivorsRogueCardComponent value in ComponentMap.Values)
		{
			if (!VisibleComponents.Contains(value))
			{
				value.SetActive(visibility: false);
			}
		}
	}

	protected void ApplyBase(ISurvivorsRogueCardBase data)
	{
		RefreshBaseDesc(data);
		RefreshBaseQuality(data);
		RefreshBaseFunc(data);
		RefreshLock(data);
		RefreshBaseIcon(data);
	}

	private void RefreshBaseDesc(ISurvivorsRogueCardBase data)
	{
		UUIText text = GetText(7);
		if (data.TitleId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TitleId);
		}
		else if (data.TitleText != null)
		{
			text.SetText(data.TitleText, true);
		}
		UUIText text2 = GetText(8);
		string[] args = data.DescParams ?? Array.Empty<string>();
		LguiUtil.Instance.SetLocalTextNew(text2, data.DescId, args);
		UUIText text3 = GetText(5);
		string text4 = data.TagId;
		if (text4 == null)
		{
			text4 = data.Type switch
			{
				ESurvivorsRogueItemType.Normal => "SurvivorsCard_Prop", 
				ESurvivorsRogueItemType.Weapon => "SurvivorsCard_WeaponUpgrade", 
				ESurvivorsRogueItemType.Character => "SurvivorsCard_RoleUpgrade", 
				_ => "SurvivorsCard_Prop", 
			};
		}
		string textStringId = text4;
		string[] args2 = data.TagParams ?? Array.Empty<string>();
		LguiUtil.Instance.SetLocalTextNew(text3, textStringId, args2);
		GetItem(4).SetUIActive(data.TagVisible ?? true);
	}

	private void RefreshBaseQuality(ISurvivorsRogueCardBase data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable qualityConfig = SurvivorsRogueConfig.Instance.GetQualityConfig(data.QualityId);
		object path;
		SurvivorsQuality val;
		if (!qualityConfig.HasValue)
		{
			path = null;
		}
		else
		{
			val = qualityConfig.GetValueOrDefault();
			path = val.CardBasePath;
		}
		SetTextureByPath((string)path, texture);
		if (data.IsLevelUp == true)
		{
			val = qualityConfig.Value;
			SetSpriteByPath(val.LvUpTagPath, GetSprite(13), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "SurvivorsCardLvUp");
		}
		GetItem(12).SetUIActive(data.IsLevelUp == true);
	}

	private void RefreshBaseFunc(ISurvivorsRogueCardBase data)
	{
		GetItem(11).SetUIActive(data.IsLevelUp == true);
		SetToggleInteractive(data.UseToggle == true);
		((UUIItem)GetText(8)).SetBubbleUpToParent(data.UseToggle == true);
	}

	private void RefreshBaseIcon(ISurvivorsRogueCardBase data)
	{
		((UUIItem)GetTexture(2)).SetUIActive(false);
	}

	private void RefreshLock(ISurvivorsRogueCardBase data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		bool valueOrDefault = data.NeedLock == true;
		bool valueOrDefault2 = data.LockState == true;
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(valueOrDefault);
		extendToggle.SetToggleStateForce((EToggleState)(!valueOrDefault2), false, false, false);
	}

	public void SetDebugText(string debugTxt)
	{
		((UUIItem)GetText(10)).SetUIActive(false);
	}

	private void OnClickLock(EToggleState toggleState)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (Data != null && LockFunction != null)
		{
			LockFunction(Data, (int)toggleState == 0);
		}
	}

	public void SetLock(bool bLock)
	{
		GetExtendToggle(6).SetToggleStateForce((EToggleState)(!bLock), false, false, false);
	}

	public void BindLockFunction(Action<ISurvivorsRogueCardBase, bool> lockFunction)
	{
		LockFunction = lockFunction;
	}

	private UniTask RefreshCharacterType(ISurvivorsRogueCharacterCard data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		return RefreshComponent(typeof(SurvivorsRogueCardComponentRoleItem), data.Id > 0, data.Id, data.PropertyId).AsUniTask();
	}

	private UniTask RefreshWeaponType(ISurvivorsRogueWeaponCard data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		return RefreshComponent(typeof(SurvivorsRogueCardComponentWeaponItem), data.Id > 0, data.Id, data.QualityId, data.PropertyId).AsUniTask();
	}

	private UniTask RefreshLvDesc(int? lv, ESurvivorsRogueItemType type)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		return RefreshComponent(typeof(SurvivorsRogueCardComponentLvDesc), lv.HasValue && lv.Value > 0, lv, type).AsUniTask();
	}

	private UniTask RefreshEvolveBind(int weaponId, bool bShow)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return RefreshComponent(typeof(SurvivorsRogueCardComponentEvolveBond), bShow, bShow ? ((object)weaponId) : null).AsUniTask();
	}

	public UniTask RefreshCost(int? cost, bool bCreate, bool costCheckEnough)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return RefreshComponent(typeof(SurvivorsRogueCardCostItem), bCreate, cost, costCheckEnough).AsUniTask();
	}

	public UUIItem? GetTextureIconItem()
	{
		return (UUIItem?)(object)GetTexture(2);
	}

	protected UUIExtendToggle? GetCardToggle()
	{
		return GetExtendToggle(0);
	}

	protected void AddEvents()
	{
		UUIExtendToggle? cardToggle = GetCardToggle();
		cardToggle.OnStateChange.Add((Action<EToggleState>)ExtendToggleStateChanged);
		cardToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		cardToggle.OnHover.Add((Action)ExtendToggleOnHover);
		cardToggle.OnUnHover.Add((Action)ExtendToggleOnUnHover);
	}

	protected void RemoveEvents()
	{
		UUIExtendToggle? cardToggle = GetCardToggle();
		cardToggle.OnStateChange.Remove((Action<EToggleState>)ExtendToggleStateChanged);
		((FScriptDelegate)cardToggle.CanExecuteChange).Unbind();
		((FMulticastScriptDelegate)cardToggle.OnHover).Clear();
		((FMulticastScriptDelegate)cardToggle.OnUnHover).Clear();
	}

	private void ExtendToggleStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		OnExtendToggleStateChanged(state);
		if (OnStateChangedCallback != null && Data != null)
		{
			OnStateChangedCallback(Data, state);
		}
	}

	protected virtual void OnExtendToggleStateChanged(EToggleState state)
	{
	}

	private bool CanExecuteChange()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanExecuteChangeCallback != null && Data != null)
		{
			return OnCanExecuteChangeCallback(Data, GetCardToggle().GetToggleState());
		}
		return OnCanExecuteChange();
	}

	protected virtual bool OnCanExecuteChange()
	{
		return true;
	}

	private void ExtendToggleOnHover()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (OnHoverCallback != null && Data != null)
		{
			OnHoverCallback(Data, GetCardToggle().GetToggleState());
		}
	}

	private void ExtendToggleOnUnHover()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (OnUnHoverCallback != null && Data != null)
		{
			OnUnHoverCallback(Data, GetCardToggle().GetToggleState());
		}
	}

	public void BindOnStateChangeCallback(Action<ISurvivorsRogueCardBase, EToggleState> onStateChangeCallback)
	{
		OnStateChangedCallback = onStateChangeCallback;
	}

	public void UnBindOnStateChangeCallback()
	{
		OnStateChangedCallback = null;
	}

	public void BindOnCanExecuteChangeCallback(Func<ISurvivorsRogueCardBase, EToggleState, bool> onCanExecuteChangeCallback)
	{
		OnCanExecuteChangeCallback = onCanExecuteChangeCallback;
	}

	public void BindOnHoverCallback(Action<ISurvivorsRogueCardBase, EToggleState> onHoverCallback)
	{
		OnHoverCallback = onHoverCallback;
	}

	public void BindOnUnHoverCallback(Action<ISurvivorsRogueCardBase, EToggleState> onUnHoverCallback)
	{
		OnUnHoverCallback = onUnHoverCallback;
	}

	public void SetSelected(bool bSelected, bool bFireEvent = false, bool bForce = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle cardToggle = GetCardToggle();
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		if (bForce)
		{
			cardToggle.SetToggleStateForce(val, bFireEvent, false, false);
		}
		else
		{
			cardToggle.SetToggleState(val, bFireEvent, false, false);
		}
	}

	public void SetToggleInteractive(bool bInteractive)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(bInteractive);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "WeaponEvolve" && ComponentMap.TryGetValue(typeof(SurvivorsRogueCardComponentEvolveBond), out SurvivorsRogueCardComponent value))
		{
			UUIItem guideUiItem = value.GetGuideUiItem("0");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		return null;
	}

	public bool HasBondInfo()
	{
		return (Data as ISurvivorsRogueWeaponCard)?.WeaponBondInfo == true;
	}
}
