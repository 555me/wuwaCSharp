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

public class VisionRefineAttributeSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ClearButton,
		ConfirmButton,
		BaseLayout,
		AttributeLayout,
		TitleText,
		DownLeftRoot,
		TipsText,
		IconItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineAttributeSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineAttributeSelectView visionRefineAttributeSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineAttributeSelectView.GetItem(3).SetUIActive(false);
					((ULGUIBehaviour)visionRefineAttributeSelectView.GetButton(0)).RootUIComp.Get().SetUIActive(false);
					LguiUtil.Instance.SetLocalTextNew(visionRefineAttributeSelectView.GetText(4), "VisionRefineAttributeSelectTitle");
					visionRefineAttributeSelectView.AttributeLayout = new AttributeSelectPanel();
					visionRefineAttributeSelectView.AttributeLayout.CallBackClick = visionRefineAttributeSelectView.OnClickAttribute;
					UniTask val = visionRefineAttributeSelectView.AttributeLayout.CreateThenShowByActorAsync(((UActorComponent)visionRefineAttributeSelectView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private int IncId = -1;

	private IRefineAttrItemData? Selection;

	private IRefineAttrItemData[] Attributes = new IRefineAttrItemData[0];

	private AttributeSelectPanel? AttributeLayout;

	private Action<IRefineAttrItemData?>? CallbackConfirm;

	private Func<int[]>? GetSelectedPropItemIdList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickConfirm)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		IRefineAttrSelectViewOpenParam refineAttrSelectViewOpenParam = OpenParam as IRefineAttrSelectViewOpenParam;
		IncId = refineAttrSelectViewOpenParam.IncId;
		CallbackConfirm = refineAttrSelectViewOpenParam.Callback;
		GetSelectedPropItemIdList = refineAttrSelectViewOpenParam.GetSelectedPropItemIdList;
		Selection = refineAttrSelectViewOpenParam.SelectAttribute;
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(IncId);
		AttrListScrollData attrListScrollData = phantomDataBase.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType)[0];
		int[] visionRefineRecommendAttributes = CalabashModel.Instance.GetVisionRefineRecommendAttributes(phantomDataBase.GetCost(), phantomDataBase.GetFetterGroupId());
		int[] phantomMainPropItemRefineAvailableIdList = PhantomBattleModel.Instance.GetPhantomMainPropItemRefineAvailableIdList(phantomDataBase.GetConfigId());
		List<IRefineAttrItemData> list = new List<IRefineAttrItemData>();
		int? chosenIndex = null;
		for (int i = 0; i < phantomMainPropItemRefineAvailableIdList.Length; i++)
		{
			int num = phantomMainPropItemRefineAvailableIdList[i];
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(num);
			RefineAttrItemData item = new RefineAttrItemData
			{
				PropItemId = num,
				PropIndexId = phantomMainPropertyItemId.PropId,
				IsRecommend = (refineAttrSelectViewOpenParam.DataConfirmed && Array.IndexOf(visionRefineRecommendAttributes, phantomMainPropertyItemId.PropId) >= 0),
				IsDisable = (refineAttrSelectViewOpenParam.DataConfirmed && attrListScrollData.Id == phantomMainPropertyItemId.PropId)
			};
			list.Add(item);
			if (refineAttrSelectViewOpenParam.SelectAttribute != null && refineAttrSelectViewOpenParam.SelectAttribute.PropItemId == num)
			{
				chosenIndex = i;
			}
		}
		Attributes = list.ToArray();
		AttributeLayout.RefreshByData(Attributes, chosenIndex);
		RefreshTips();
	}

	protected override void OnBeforeShow()
	{
		RefreshConfirm();
	}

	private void RefreshConfirm()
	{
		if (Selection == null)
		{
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(true);
		}
	}

	private void RefreshTips()
	{
		if (GetSelectedPropItemIdList != null)
		{
			int[] array = GetSelectedPropItemIdList();
			int? num = Selection?.PropItemId;
			if (num.HasValue && array.Length != 0)
			{
				int num2 = 0;
				int[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == num)
					{
						num2++;
					}
				}
				if (num2 > 0)
				{
					UUIItem? item = GetItem(5);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					LguiUtil.Instance.SetLocalTextNew(GetText(6), "Text_VisionRefine_CanRefineWithNumber_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num2.ToString()));
					return;
				}
			}
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void OnClickConfirm()
	{
		if (CallbackConfirm != null)
		{
			CallbackConfirm(Selection);
		}
		CloseMe();
	}

	private void OnClickAttribute(IRefineAttrItemData data)
	{
		Selection = data;
		RefreshConfirm();
		RefreshTips();
	}
}
