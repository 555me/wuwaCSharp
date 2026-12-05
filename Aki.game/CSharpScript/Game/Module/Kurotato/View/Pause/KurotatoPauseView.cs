using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Pause;

public class KurotatoPauseView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComps
	{
		Caption,
		TextureRole,
		TextLevel,
		TextureCurrency,
		TextCurrency,
		TextWave,
		TextNextEliteWave,
		BtnSaveFixedWave,
		BtnFixedWaveSaved,
		BtnRestart,
		BtnSaveAndExit,
		BtnSettle,
		BtnInfo
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaption_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPauseView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals4.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__12>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals4.CloseMe();
				});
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPauseView kurotatoPauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						kurotatoPauseView.CreateCaption(),
						kurotatoPauseView.BtnSaveFixedWave.CreateThenShowByActorAsync(((UActorComponent)kurotatoPauseView.GetItem(7)).GetOwner()),
						kurotatoPauseView.BtnFixedWaveSaved.CreateThenShowByActorAsync(((UActorComponent)kurotatoPauseView.GetItem(8)).GetOwner()),
						kurotatoPauseView.BtnRestart.CreateThenShowByActorAsync(((UActorComponent)kurotatoPauseView.GetItem(9)).GetOwner()),
						kurotatoPauseView.BtnSaveAndExit.CreateThenShowByActorAsync(((UActorComponent)kurotatoPauseView.GetItem(10)).GetOwner()),
						kurotatoPauseView.BtnSettle.CreateThenShowByActorAsync(((UActorComponent)kurotatoPauseView.GetItem(11)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private readonly PopupCaptionItem Caption = new PopupCaptionItem();

	private readonly PauseButtonItem BtnSaveFixedWave = new PauseButtonItem();

	private readonly PauseButtonItem BtnFixedWaveSaved = new PauseButtonItem();

	private readonly PauseButtonItem BtnRestart = new PauseButtonItem();

	private readonly PauseButtonItem BtnSaveAndExit = new PauseButtonItem();

	private readonly PauseButtonItem BtnSettle = new PauseButtonItem();

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickBtnInfo));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.KurotatoOnRoleSaveStateUpdate, (Action)OnRoleSaveStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.KurotatoOnRoleSaveStateUpdate, (Action)OnRoleSaveStateUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__12))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshRoleInfo();
		RefreshCurrencyNum();
		RefreshWaveInfo();
		RefreshSaveStateButtons();
		SetupButtonCallbacks();
	}

	private void RefreshRoleInfo()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int roleId = KurotatoModel.Instance.GetRoleId();
		RoleDataBase roleDataByKurotatoRoleId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(roleId);
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId());
		RoleSkin value = roleSkinConfig.Value;
		SetTextureByPath(value.RoleHeadIconCircle, GetTexture(1));
		GetText(2).SetText(KurotatoModel.Instance.BattleData.GetRoleLevel().ToString(), true);
	}

	private void RefreshCurrencyNum()
	{
		GetText(4).SetText(KurotatoModel.Instance.BattleData.GetCurrencyCount().ToString(), true);
	}

	private void RefreshWaveInfo()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		KurotatoConfig instance2 = KurotatoConfig.Instance;
		int curLevelId = instance.GetCurLevelId();
		int batch = instance.BattleData.GetBatch();
		List<KurotatoWave> waveByLevelId = instance2.GetWaveByLevelId(curLevelId);
		bool flag = false;
		foreach (KurotatoWave item in waveByLevelId)
		{
			KurotatoWave current = item;
			if (current.Wave == batch)
			{
				flag = current.WaveType == 1;
				break;
			}
		}
		if (flag)
		{
			GetText(5).ShowTextNew("Kurotato_Special_Boss");
		}
		else
		{
			GetText(5).SetText($"{instance.BattleData.GetBatch()}/{instance.BattleData.GetMaxBatch()}", true);
		}
		int num = 0;
		foreach (KurotatoWave item2 in waveByLevelId)
		{
			KurotatoWave current2 = item2;
			if (current2.Wave > batch && current2.IsPowerWave)
			{
				num = current2.Wave;
				break;
			}
		}
		GetText(6).SetText((num > 0) ? num.ToString() : "-", true);
	}

	private void SetupButtonCallbacks()
	{
		BtnSaveFixedWave.SetClickCb(() =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (KurotatoModel.Instance.GetRoleSaveInstInfos().Count > 1 && KurotatoModel.Instance.GetRoleSaveInstInfos()[1] != null)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoSaveNotifyConfirm);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoRoleRecord());
			}
		});
		BtnRestart.SetClickCb(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoReChallenge(isFromCurWave: true));
		});
		BtnSaveAndExit.SetClickCb(() =>
		{
			if (KurotatoModel.Instance.BattleData.GetBatch() <= 1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("KurotatoSaveLockedTip");
			}
			else
			{
				KurotatoController.Instance.LeaveInstanceDungeon();
			}
		});
		BtnSettle.SetClickCb(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoSettlement());
		});
	}

	private void RefreshSaveStateButtons()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		int curLevelId = KurotatoModel.Instance.GetCurLevelId();
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(curLevelId);
		int? num;
		if (!levelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			KurotatoLevel valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.Difficulty;
		}
		bool flag = num == 3;
		KurotatoRoleSaveState roleSaveState = KurotatoModel.Instance.GetRoleSaveState();
		bool flag2 = (int)roleSaveState == 1;
		bool flag3 = (int)roleSaveState == 2 || (int)roleSaveState == 3;
		UUIItem? rootItem = BtnSaveFixedWave.GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(flag2 & flag);
		}
		UUIItem? rootItem2 = BtnFixedWaveSaved.GetRootItem();
		if (rootItem2 != null)
		{
			rootItem2.SetUIActive(flag3 & flag);
		}
	}

	private void OnRoleSaveStateUpdate()
	{
		RefreshSaveStateButtons();
	}

	private void OnClickBtnInfo()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoTabMainView);
	}
}
