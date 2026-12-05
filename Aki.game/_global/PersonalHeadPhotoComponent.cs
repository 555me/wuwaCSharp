using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalHeadPhotoComponent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalHeadPhotoComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalHeadPhotoComponent personalHeadPhotoComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				personalHeadPhotoComponent.PlayerHeadDataList = personalHeadPhotoComponent.GetSortedList();
				if (personalHeadPhotoComponent.PlayerHeadDataList.Count > 0)
				{
					UniTask val2 = personalHeadPhotoComponent.ScrollView.RefreshByDataAsync(personalHeadPhotoComponent.PlayerHeadDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_008f:
				val.GetResult();
				int index = 0;
				personalHeadPhotoComponent.ScrollView.ScrollTo(personalHeadPhotoComponent.ScrollView.GetItemByIndex(index));
				personalHeadPhotoComponent.SelectByRoleId(personalHeadPhotoComponent.PlayerHeadDataList[index]);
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

	private GenericScrollViewNew<PersonalRoleSmallItemGrid, PlayerHeadData>? ScrollView;

	protected List<PlayerHeadData> PlayerHeadDataList = new List<PlayerHeadData>();

	private Action<bool, bool>? RefreshConfirmBtn;

	private PlayerHeadData? CurSelectPlayerHead
	{
		get
		{
			int selectedGridIndex = ScrollView.GetGenericLayout().GetSelectedGridIndex();
			if (selectedGridIndex < 0 || selectedGridIndex >= PlayerHeadDataList.Count)
			{
				return null;
			}
			return PlayerHeadDataList[selectedGridIndex];
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		PlayerHeadDataList = PersonalModel.Instance.GetPlayerShowHeadDataList();
		ScrollView = new GenericScrollViewNew<PersonalRoleSmallItemGrid, PlayerHeadData>(GetScrollViewWithScrollbar(0), CreateCardItem);
		AddEventListener();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__7))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnHeadIconChange, RefreshView);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHeadIconChange, (Delegate)new Action<int>(RefreshView));
	}

	public void OnClickConfirm(int _)
	{
		PersonalController.Instance.SendChangeHeadPhotoRequest(CurSelectPlayerHead.Id);
	}

	public void SetRefreshConfirmBtn(Action<bool, bool> refreshConfirmBtn)
	{
		RefreshConfirmBtn = refreshConfirmBtn;
	}

	private void RefreshView(int roleId)
	{
		PlayerHeadDataList = GetSortedList();
		ScrollView.RefreshByData(PlayerHeadDataList);
		for (int i = 0; i < PlayerHeadDataList.Count; i++)
		{
			ScrollView.GetScrollItemByIndex(i).RefreshEquipHeadIconItem();
		}
		int index = 0;
		ScrollView.ScrollTo(ScrollView.GetItemByIndex(index));
		SelectByRoleId(PlayerHeadDataList[index]);
	}

	private PersonalRoleSmallItemGrid CreateCardItem()
	{
		PersonalRoleSmallItemGrid personalRoleSmallItemGrid = new PersonalRoleSmallItemGrid();
		personalRoleSmallItemGrid.BindToggleClickCallBack(RoleItemToggleClick);
		return personalRoleSmallItemGrid;
	}

	private void RoleItemToggleClick(PlayerHeadData playerHeadData)
	{
		SelectByRoleId(playerHeadData);
	}

	private void SelectByRoleId(PlayerHeadData playerHeadData)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		int num = PlayerHeadDataList.FindIndex((PlayerHeadData data) => data == playerHeadData);
		ScrollView?.GetGenericLayout()?.SelectGridProxy(num);
		UiNavigationNewController.Instance.SetNavigationFocusForView(ScrollView.GetItemByIndex(num), checkDirty: true);
		int headPhotoId = PersonalModel.Instance.GetHeadPhotoId();
		bool arg = !playerHeadData.Lock && headPhotoId != playerHeadData.Id;
		if (RefreshConfirmBtn != null)
		{
			RefreshConfirmBtn(arg, headPhotoId == playerHeadData.Id);
		}
		UUITexture roleTexture = GetTexture(1);
		((UUIItem)roleTexture).SetUIActive(false);
		SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), roleTexture, (bool _) =>
		{
			((UUIItem)roleTexture).SetUIActive(true);
		});
		GetText(2).ShowTextNew(playerHeadData.GetName());
		UUIText text = GetText(3);
		((UUIItem)text).SetUIActive(playerHeadData.Lock);
		LguiUtil instance = LguiUtil.Instance;
		PlayerHeadRe config = playerHeadData.Config;
		instance.SetLocalTextNew(text, config.Tips);
	}

	private List<PlayerHeadData> GetSortedList()
	{
		List<PlayerHeadData> list = new List<PlayerHeadData>(PersonalModel.Instance.GetPlayerShowHeadDataList());
		int num = list.FindIndex((PlayerHeadData data) => data.Id == PersonalModel.Instance.GetHeadPhotoId());
		if (num <= 0 || num >= list.Count)
		{
			return list;
		}
		PlayerHeadData value = list[num];
		for (int num2 = num; num2 > 0; num2--)
		{
			list[num2] = list[num2 - 1];
		}
		list[0] = value;
		return list;
	}
}
