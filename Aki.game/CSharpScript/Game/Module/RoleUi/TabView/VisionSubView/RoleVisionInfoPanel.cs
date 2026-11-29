using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Phantom.Vision.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class RoleVisionInfoPanel : UiPanelBase
{
	private enum EComponent
	{
		AttributeItem,
		MoreButton,
		DetailContent,
		ConfirmButton,
		OneKeyDownEquipmentButton,
		OneKeyUpEquipmentButton,
		OneKeyEquipRedItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionInfoPanel roleVisionInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleVisionInfoPanel.CreateByActorAsync(((UActorComponent)roleVisionInfoPanel.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionInfoPanel roleVisionInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleVisionInfoPanel.VisionDetailDescComponent = new VisionDetailDescComponent(roleVisionInfoPanel.GetItem(2));
					UniTask val = roleVisionInfoPanel.VisionDetailDescComponent.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private RoleViewAgent? RoleViewAgent;

	private RoleVisionAttribute? RoleVisionAttribute;

	private VisionDetailDescComponent? VisionDetailDescComponent;

	private Action? OnClickConfirmCall;

	private readonly UUIItem? SourceItem;

	private bool RedDotBindState;

	public RoleVisionInfoPanel(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickMoreButton)),
			(3, new Action(OnClickConfirmButton)),
			(4, new Action(OnOneKeyDownEquipmentButton)),
			(5, new Action(OnOneKeyUpEquipmentButton))
		};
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

	protected override void OnStart()
	{
		VisionDetailDescComponent.SetActive(visibility: true);
		RoleVisionAttribute = new RoleVisionAttribute(GetItem(0));
		RoleVisionAttribute.Init();
		AddEventListener();
	}

	private void BindRedDot()
	{
		if (!RedDotBindState)
		{
			RedDotBindState = true;
			int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
			RedDotController.Instance.BindRedDot(ERedDotName.VisionOneKeyEquip, GetItem(6), null, curSelectRoleId);
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotBindState)
		{
			RedDotBindState = false;
			RedDotController.Instance.UnBindGivenUi(ERedDotName.VisionOneKeyEquip, GetItem(6));
		}
	}

	public UUIItem? GetTxtItemByIndex(int index)
	{
		return VisionDetailDescComponent?.GetTxtItemByIndex(index);
	}

	private void OnOneKeyDownEquipmentButton()
	{
		RoleDataBase roleInstance = RoleViewAgent.GetCurSelectRoleData();
		int[] tempList = new int[5];
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionDownAllEquipmentTip);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			PhantomBattleController.Instance.SendPhantomAutoPutRequest(roleInstance.GetRoleId(), new List<int>(tempList));
			ConfirmBoxController.Instance.CloseConfirmBoxView();
			UiManager.Instance.CloseView(EUiViewName.VisionNewRecommendView);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnOneKeyUpEquipmentButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		VisionRecommendViewOpenParam param = new VisionRecommendViewOpenParam
		{
			RoleId = curSelectRoleId,
			IsFromRoleDev = false
		};
		UiManager.Instance.OpenView(EUiViewName.VisionNewRecommendView, param);
	}

	private void OnClickMoreButton()
	{
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData != null)
		{
			List<AttrListScrollData> extraAttrList = PhantomBattleModel.Instance.GetExtraAttrList(curSelectRoleData.GetDataId());
			UiManager.Instance.OpenView(EUiViewName.RoleAttributeDetailView, extraAttrList);
		}
	}

	private void OnClickConfirmButton()
	{
		OnClickConfirmCall?.Invoke();
	}

	public void SetConfirmButtonCall(Action call)
	{
		OnClickConfirmCall = call;
	}

	public void RefreshButtonShowState()
	{
		bool flag = RoleViewAgent.GetCurSelectRoleData().IsTrialRole();
		RefreshConfirmButtonState(!flag);
		RefreshOneKeyButtonState(!flag);
	}

	public void RefreshConfirmButtonState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(state);
	}

	public void RefreshOneKeyButtonState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(state);
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PhantomEquip, (Action)OnPhantomEquip);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PhantomEquip, (Action)OnPhantomEquip);
	}

	public void RefreshView(RoleViewAgent roleViewAgent)
	{
		RoleViewAgent = roleViewAgent;
		RefreshUi();
	}

	private void RefreshUi()
	{
		RefreshAttribute();
		RefreshDetailComponent();
		RefreshOneKeyDownButtonState();
		RefreshButtonShowState();
		UnBindRedDot();
		BindRedDot();
	}

	private void RefreshAttribute()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		List<AttrListScrollData> list = new List<AttrListScrollData>(PhantomBattleModel.Instance.GetShowAttrList(curSelectRoleData.GetDataId()));
		int count = list.Count;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainViewShowAttribute");
		List<AttrListScrollData> list2 = new List<AttrListScrollData>();
		bool flag = false;
		foreach (int item in intArrayConfig)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item);
			flag = false;
			for (int i = 0; i < count; i++)
			{
				if (list[i].Id == item)
				{
					list2.Add(list[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				PropertyIndex value = propertyIndexInfo.Value;
				list2.Add(new AttrListScrollData(item, 0.0, 0.0, value.Priority, isRatio: false, CommonComponentDefine.EAttributeType.PhantomType));
			}
		}
		RoleVisionAttribute.Refresh(list2, needCheckBg: true);
	}

	private void RefreshDetailComponent()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		PhantomDataBase dataByIndex = curSelectRoleData.GetPhantomData().GetDataByIndex(0);
		List<VisionDetailDesc> list = new List<VisionDetailDesc>();
		if (dataByIndex != null)
		{
			foreach (VisionDetailDesc item in VisionDetailDesc.ConvertVisionSkillDescToDescData(dataByIndex.GetNormalSkillConfig().Value, dataByIndex.GetPhantomLevel(), ifMainPosition: true, ifPreview: false, dataByIndex.GetQuality()))
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (VisionDetailDesc item2 in VisionDetailDesc.CreateEmptySkillDescData())
			{
				list.Add(item2);
			}
		}
		VisionFetterData[] phantomFettersData = curSelectRoleData.GetPhantomData().GetPhantomFettersData();
		if (phantomFettersData.Length == 0)
		{
			foreach (VisionDetailDesc item3 in VisionDetailDesc.CreateEmptyFetterDescData())
			{
				list.Add(item3);
			}
		}
		else
		{
			foreach (VisionDetailDesc item4 in VisionDetailDesc.ConvertVisionFetterDataToDetailDescData(new List<VisionFetterData>(phantomFettersData), ifEquipSameMonster: false))
			{
				list.Add(item4);
			}
		}
		foreach (VisionDetailDesc item5 in list)
		{
			item5.DoNotNeedCheckSimplyState = true;
		}
		VisionDetailDescComponent.Refresh(list);
	}

	private void RefreshOneKeyDownButtonState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData.IsTrialRole())
		{
			RefreshOneKeyButtonState(state: false);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		Dictionary<int, PhantomDataBase> dataMap = curSelectRoleData.GetPhantomData().GetDataMap();
		int num = 0;
		foreach (KeyValuePair<int, PhantomDataBase> item in dataMap)
		{
			if (item.Value != null)
			{
				num++;
			}
		}
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(num >= 1);
	}

	private void OnPhantomEquip()
	{
		RefreshUi();
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
		RemoveEventListener();
	}
}
