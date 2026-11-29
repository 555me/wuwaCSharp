using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleIntroductionView : UiViewBase
{
	private static class EIntroductionShowMode
	{
		public const int Feature = 0;

		public const int Trick = 1;
	}

	private class EComponents
	{
		public const int BtnBack = 0;

		public const int TexRole = 1;

		public const int StarLayout = 2;

		public const int RoleName = 3;

		public const int ElementIcon = 4;

		public const int ElementText = 5;

		public const int TextTips = 6;

		public const int PanelTips = 7;

		public const int RoleSkillInputPanel = 8;

		public const int BtnSwitchPage = 9;

		public const int BtnTrial = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleIntroductionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleIntroductionView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					if (CS_0024_003C_003E8__locals26.OpenParam is RoleIntroductionViewData roleIntroductionViewData)
					{
						CS_0024_003C_003E8__locals26.RoleId = roleIntroductionViewData.RoleId;
						CS_0024_003C_003E8__locals26.FromTeaching = roleIntroductionViewData.FromTeaching;
					}
					else
					{
						CS_0024_003C_003E8__locals26.RoleId = (int)CS_0024_003C_003E8__locals26.OpenParam;
						CS_0024_003C_003E8__locals26.FromTeaching = false;
					}
					CS_0024_003C_003E8__locals26.CurShowMode = (CS_0024_003C_003E8__locals26.FromTeaching ? 1 : 0);
					CS_0024_003C_003E8__locals26.StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)CS_0024_003C_003E8__locals26.GetHorizontalLayout(2));
					CS_0024_003C_003E8__locals26.RoleSkillInputPanel = new RoleSkillInputPanel();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(8)).GetOwner();
					val2 = CS_0024_003C_003E8__locals26.RoleSkillInputPanel.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00fd;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01be;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fd:
					val.GetResult();
					CS_0024_003C_003E8__locals26.SwitchBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals26.TrialBtnItem = new ButtonItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals26.SwitchBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals26.TrialBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(10)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01be;
					IL_01be:
					val.GetResult();
					CS_0024_003C_003E8__locals26.SwitchBtnItem.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnSwitchClick();
					});
					CS_0024_003C_003E8__locals26.TrialBtnItem.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnTrialClick();
					});
					CS_0024_003C_003E8__locals26.TrialBtnItem.SetLocalTextNew(CS_0024_003C_003E8__locals26.FromTeaching ? "ConfirmBox_1_ButtonText_1" : "RoleTrialButton3");
					val2 = CS_0024_003C_003E8__locals26.RefreshAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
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
	private struct _003CRefreshAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleIntroductionView _003C_003E4__this;

		private bool _003ChasFeature_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleIntroductionView roleIntroductionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e7;
				}
				Nullable roleSkillInputConfigById = RoleSkillConfig.Instance.GetRoleSkillInputConfigById(roleIntroductionView.RoleId);
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleIntroductionView.RoleId);
				if (roleSkillInputConfigById.HasValue && roleConfig.HasValue)
				{
					RoleSkillInput value = roleSkillInputConfigById.Value;
					_003ChasFeature_003E5__2 = value.SkillDescListLength > 0;
					if (!_003ChasFeature_003E5__2)
					{
						roleIntroductionView.CurShowMode = 1;
					}
					UUITexture roleTexture = roleIntroductionView.GetTexture(1);
					((UUIItem)roleTexture).SetUIActive(false);
					RoleInfo value2 = roleConfig.Value;
					roleIntroductionView.SetRoleIcon(value2.FormationRoleCard, roleTexture, roleIntroductionView.RoleId, null, (bool success) =>
					{
						((UUIItem)roleTexture).SetUIActive(true);
					});
					UUIText? text = roleIntroductionView.GetText(3);
					value2 = roleConfig.Value;
					text.ShowTextNew(value2.Name);
					ElementInfoConfig instance = ElementInfoConfig.Instance;
					value2 = roleConfig.Value;
					Nullable elementInfo = instance.GetElementInfo(value2.ElementId);
					ElementInfoConfig instance2 = ElementInfoConfig.Instance;
					ElementInfo value3 = elementInfo.Value;
					string elementInfoLocalName = instance2.GetElementInfoLocalName(value3.Name);
					roleIntroductionView.GetText(5).SetText(elementInfoLocalName, true);
					value3 = elementInfo.Value;
					string icon = value3.Icon;
					UUITexture? texture = roleIntroductionView.GetTexture(4);
					value2 = roleConfig.Value;
					roleIntroductionView.SetElementIcon(icon, texture, value2.ElementId);
					SimpleGenericLayout? starLayout = roleIntroductionView.StarLayout;
					value2 = roleConfig.Value;
					starLayout.RebuildLayout(value2.QualityId);
					UniTask val2 = roleIntroductionView.RoleSkillInputPanel.RefreshUiAsync(roleIntroductionView.RoleId, isTrial: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01e7;
				}
				goto end_IL_000e;
				IL_01e7:
				val.GetResult();
				roleIntroductionView.SwitchBtnItem.SetActive(_003ChasFeature_003E5__2 && !roleIntroductionView.FromTeaching);
				roleIntroductionView.RefreshBtn();
				roleIntroductionView.RefreshTips();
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

	private int RoleId;

	private bool FromTeaching;

	private RoleSkillInputPanel? RoleSkillInputPanel;

	private SimpleGenericLayout? StarLayout;

	private ButtonItem? SwitchBtnItem;

	private ButtonItem? TrialBtnItem;

	private int CurShowMode;

	public RoleIntroductionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__12))]
	public UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBtn()
	{
		string textId = ((CurShowMode == 0) ? "RoleTrialButton2" : "RoleTrialButton1");
		TrialBtnItem.SetActive(CurShowMode == 1);
		SwitchBtnItem.SetLocalTextNew(textId);
		RoleSkillInputPanel.SetFeatureActive(CurShowMode == 0);
		RoleSkillInputPanel.SetEmptyActive(CurShowMode == 0);
		RoleSkillInputPanel.SetTrickActive(CurShowMode == 1);
	}

	private void RefreshTips()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (!RoleSkinTrialController.CheckIfInRoleSkinTrialInstance() && !FromTeaching)
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			foreach (ActivityRoleTrialData currentActivityData in ActivityRoleTrialController.Instance.GetCurrentActivityDataList())
			{
				Nullable configByRoleAndInstance = currentActivityData.GetConfigByRoleAndInstance(RoleId, instanceId);
				if (configByRoleAndInstance.HasValue)
				{
					RoleTrialInfo value = configByRoleAndInstance.Value;
					text = value.InstanceText ?? "";
					break;
				}
			}
		}
		if (!StringUtils.IsEmpty(text))
		{
			GetText(6).ShowTextNew(text);
			GetItem(7).SetUIActive(true);
		}
		else
		{
			GetItem(7).SetUIActive(false);
		}
	}

	protected override void OnBeforeHide()
	{
		if (!FromTeaching)
		{
			EventSystem.Instance.Emit(EEventName.RoleIntroductionViewHide);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (!FromTeaching)
		{
			PushCloseViewDone();
		}
	}

	private void PushCloseViewDone()
	{
		if (RoleSkinTrialController.CheckIfInRoleSkinTrialInstance())
		{
			RoleSkinTrialController.RequestRoleSkinTrialUiEndPush();
		}
		else
		{
			ActivityRoleTrialController.Instance.PushRoleIntroductionViewDone();
		}
	}

	private void OnBtnCloseClick()
	{
		CloseMe();
	}

	private void OnSwitchClick()
	{
		if (CurShowMode == 0)
		{
			CurShowMode = 1;
		}
		else
		{
			CurShowMode = 0;
		}
		RefreshBtn();
	}

	private void OnTrialClick()
	{
		CloseMe();
	}
}
