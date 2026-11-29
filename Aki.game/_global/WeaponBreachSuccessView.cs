using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponBreachSuccessView : UiViewBase
{
	private enum EComponent
	{
		StarHorizontalLayout,
		ConfirmButton,
		LastLevelText,
		CurLevelText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponBreachSuccessView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponBreachSuccessView weaponBreachSuccessView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weaponBreachSuccessView.WeaponIncId = (int)weaponBreachSuccessView.OpenParam;
					WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(weaponBreachSuccessView.WeaponIncId);
					weaponBreachSuccessView.StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)weaponBreachSuccessView.GetHorizontalLayout(0), weaponBreachSuccessView.InitStarItem);
					WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
					int breachId = value.BreachId;
					int breachLevel = weaponDataByIncId.GetBreachLevel();
					int breachLevel2 = breachLevel - 1;
					Nullable weaponBreach = WeaponConfig.Instance.GetWeaponBreach(breachId, breachLevel);
					Nullable weaponBreach2 = WeaponConfig.Instance.GetWeaponBreach(breachId, breachLevel2);
					UUIText? text = weaponBreachSuccessView.GetText(2);
					WeaponBreach value2 = weaponBreach2.Value;
					text.SetText(value2.LevelLimit.ToString(), true);
					UUIText? text2 = weaponBreachSuccessView.GetText(3);
					value2 = weaponBreach.Value;
					text2.SetText(value2.LevelLimit.ToString(), true);
					int weaponBreachMaxLevel = WeaponModel.Instance.GetWeaponBreachMaxLevel(breachId);
					UniTask val = weaponBreachSuccessView.UpdateStar(weaponDataByIncId.GetBreachLevel(), weaponBreachMaxLevel);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
	private struct _003CUpdateStar_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int breachLevel;

		public int maxLevel;

		public WeaponBreachSuccessView _003C_003E4__this;

		private int _003CsuccessStarIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponBreachSuccessView weaponBreachSuccessView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				_003CsuccessStarIndex_003E5__2 = breachLevel - 1;
				if (_003CsuccessStarIndex_003E5__2 >= 0)
				{
					IStarItemData[] array = new IStarItemData[maxLevel];
					for (int i = 0; i < maxLevel; i++)
					{
						StarItemData starItemData = new StarItemData
						{
							StarOnActive = (i < _003CsuccessStarIndex_003E5__2),
							StarOffActive = (i >= _003CsuccessStarIndex_003E5__2),
							StarNextActive = false,
							StarLoopActive = false,
							PlayLoopSequence = false,
							PlayActivateSequence = false
						};
						array[i] = starItemData;
					}
					UniTask val2 = weaponBreachSuccessView.StarLayout.RefreshByDataAsync(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateStar_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
				weaponBreachSuccessView.SuccessStarItem = weaponBreachSuccessView.StarLayout.GetLayoutItemByIndex(_003CsuccessStarIndex_003E5__2);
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

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	protected CSharpScript.Game.Module.RoleUi.StarItem? SuccessStarItem;

	private int WeaponIncId;

	public WeaponBreachSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ConfirmClick));
		BtnBindInfo = list2;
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

	private CSharpScript.Game.Module.RoleUi.StarItem InitStarItem()
	{
		return new CSharpScript.Game.Module.RoleUi.StarItem();
	}

	protected override void OnAfterPlayStartSequence()
	{
		SuccessStarItem?.PlayActiveSequence();
		UiViewSequence.PlaySequencePurely("Loop");
	}

	private void ConfirmClick()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.WeaponBreach);
		if (UiManager.Instance.IsViewShow(ViewInfo.Name))
		{
			CloseMe();
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateStar_003Ed__10))]
	protected UniTask UpdateStar(int breachLevel, int maxLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateStar_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.breachLevel = breachLevel;
		obj.maxLevel = maxLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateStar_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
