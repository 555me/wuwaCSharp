using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueSettleBaseView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueSettleBaseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueSettleBaseView survivorsRogueSettleBaseView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					survivorsRogueSettleBaseView.WeaponList = new GenericLayout<SurvivorsRogueWeaponSettleItem, ISurvivorsWeaponGridData>((UUILayoutBase)(object)survivorsRogueSettleBaseView.GetVerticalLayout(15), survivorsRogueSettleBaseView.CreateWeaponInfo);
					survivorsRogueSettleBaseView.RoleInfo = new SurvivorsRogueRoleInfoItem();
					val2 = survivorsRogueSettleBaseView.RoleInfo.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueSettleBaseView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011f:
					val.GetResult();
					val2 = survivorsRogueSettleBaseView.RefreshAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00b7:
					val.GetResult();
					val2 = survivorsRogueSettleBaseView.ScrollingNumberTool.InitCurve();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_011f;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueSettleBaseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueSettleBaseView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_032c;
				}
				ResultView viewInfo = CS_0024_003C_003E8__locals22.GetViewInfo();
				if (viewInfo != null)
				{
					IEnumerator<SurvivorsGainData> enumerator = viewInfo.SurvivorsGainDatas.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SurvivorsGainData current = enumerator.Current;
							if (((object)current.DataCase/*cast due to constrained. prefix*/).ToString() == "Proto_SurvivorsRole")
							{
								CS_0024_003C_003E8__locals22.RoleInfo.Refresh(current.ConfigId, current.SurvivorsRole.Level);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					bool infiniteMode = viewInfo.InfiniteMode;
					Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(viewInfo.LevelId);
					if (survivorsLevel.HasValue)
					{
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = CS_0024_003C_003E8__locals22.GetText(2);
						SurvivorsLevel value = survivorsLevel.Value;
						instance.SetLocalTextNew(text, value.Name);
						value = survivorsLevel.Value;
						CS_0024_003C_003E8__locals22.SetTextureShowUntilLoaded(value.Icon, CS_0024_003C_003E8__locals22.GetTexture(1));
						value = survivorsLevel.Value;
						bool uIActive = value.Diff == 0;
						value = survivorsLevel.Value;
						bool uIActive2 = value.Diff == 1;
						value = survivorsLevel.Value;
						bool uIActive3 = value.Diff == 2;
						CS_0024_003C_003E8__locals22.GetItem(3).SetUIActive(uIActive);
						CS_0024_003C_003E8__locals22.GetItem(4).SetUIActive(uIActive2);
						CS_0024_003C_003E8__locals22.GetItem(5).SetUIActive(uIActive3);
						CS_0024_003C_003E8__locals22.GetItem(6).SetUIActive(infiniteMode);
						((UUIItem)CS_0024_003C_003E8__locals22.GetSprite(7)).SetUIActive(infiniteMode);
						if (infiniteMode)
						{
							string path = (viewInfo.IsFinishCond ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Settlement/SP_SurvivorSettlementIconWuJin02.SP_SurvivorSettlementIconWuJin02" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Settlement/SP_SurvivorSettlementIconWuJin01.SP_SurvivorSettlementIconWuJin01");
							CS_0024_003C_003E8__locals22.SetSpriteByPath(path, CS_0024_003C_003E8__locals22.GetSprite(7), setSize: false);
						}
						else
						{
							CS_0024_003C_003E8__locals22.GetText(10).SetText(viewInfo.WaveId.ToString(), true);
						}
						CS_0024_003C_003E8__locals22.GetItem(8).SetUIActive(!infiniteMode);
						CS_0024_003C_003E8__locals22.GetText(11).SetText(viewInfo.PointSkill.ToString(), true);
						string textStringId = (infiniteMode ? "SurvivorsSettlement_EndlessWaveTitle" : "SurvivorsSettlement_WaveTitle");
						LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals22.GetText(9), textStringId);
						string textStringId2 = (infiniteMode ? "SurvivorsSettlement_EndlessTimeText" : "SurvivorsSettlement_TimeText");
						LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals22.GetText(12), textStringId2);
						string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat6(MathUtils.Instance.LongToNumber(viewInfo.CostTime));
						CS_0024_003C_003E8__locals22.GetText(13).SetText(remainTimeDataFormat, true);
						CS_0024_003C_003E8__locals22.ScrollingNumberTool.Init(0f, viewInfo.KillMonsterCount, (float x) =>
						{
							CS_0024_003C_003E8__locals22.GetText(14).SetText(MathF.Round(x).ToString(), true);
						});
						List<ISurvivorsWeaponGridData> allWeaponGridData = CS_0024_003C_003E8__locals22.GetAllWeaponGridData((IReadOnlyList<SurvivorsGainData>)viewInfo.SurvivorsGainDatas, viewInfo.WeaponMaxCount);
						UniTask val2 = CS_0024_003C_003E8__locals22.WeaponList.RefreshByDataAsync(allWeaponGridData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_032c;
					}
				}
				goto end_IL_000e;
				IL_032c:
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

	private const string ENDLESS_NO_ACHIEVED_ICON = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Settlement/SP_SurvivorSettlementIconWuJin01.SP_SurvivorSettlementIconWuJin01";

	private const string ENDLESS_ACHIEVED_ICON = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Settlement/SP_SurvivorSettlementIconWuJin02.SP_SurvivorSettlementIconWuJin02";

	private GenericLayout<SurvivorsRogueWeaponSettleItem, ISurvivorsWeaponGridData>? WeaponList;

	private SurvivorsRogueRoleInfoItem? RoleInfo;

	private readonly ScrollingNumberTool ScrollingNumberTool = new ScrollingNumberTool();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText)),
			(15, typeof(UUIVerticalLayout)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(17, new Action(OnClickBtnReturn)),
			(18, new Action(OnClickBtnReturnMain))
		};
	}

	protected void SetBtnReturnMainVisible(bool bVisible)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(bVisible);
	}

	protected virtual void OnClickBtnReturn()
	{
	}

	protected virtual void OnClickBtnReturnMain()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnAfterShow()
	{
		foreach (SurvivorsRogueWeaponSettleItem layoutItem in WeaponList.GetLayoutItemList())
		{
			layoutItem.PlayAnim();
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		ScrollingNumberTool.Clear();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "InturnAni")
		{
			UUIInturnAnimController? uiAnimController = WeaponList.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
			ScrollingNumberTool.StartScrolling();
		}
	}

	private SurvivorsRogueWeaponSettleItem CreateWeaponInfo()
	{
		return new SurvivorsRogueWeaponSettleItem();
	}

	protected virtual ResultView? GetViewInfo()
	{
		return null;
	}

	private List<ISurvivorsWeaponGridData> GetAllWeaponGridData(IReadOnlyList<SurvivorsGainData> dataList, int weaponMaxCount)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		List<SurvivorsWeaponGainData> list = new List<SurvivorsWeaponGainData>();
		foreach (SurvivorsGainData data in dataList)
		{
			SurvivorsGainData val = data;
			if (((object)val.DataCase/*cast due to constrained. prefix*/).ToString() == "Proto_SurvivorsWeapon")
			{
				SurvivorsWeaponGainData item = new SurvivorsWeaponGainData(data.IncId, data.ConfigId, val.SurvivorsWeapon);
				list.Add(item);
			}
		}
		List<ISurvivorsWeaponWithBondInfo> weaponGainListWithBondInfo = SurvivorsRogueModel.Instance.GainData.GetWeaponGainListWithBondInfo(list);
		return SurvivorsRogueModel.Instance.GainData.GetWeaponGridDataList(weaponGainListWithBondInfo, weaponMaxCount);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__19))]
	protected UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
