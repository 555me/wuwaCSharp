using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class AttributePanel : UiPanelBase
{
	private class EAttributePanelComponent
	{
		public const int AttributeLayout = 0;

		public const int AttributeItem = 1;

		public const int BtnMore = 2;

		public const int TagLayout = 3;

		public const int TagItem = 4;
	}

	internal class DangoRolePluginPanel : UiPanelBase
	{
		private class EPluginTabComponent
		{
			public const int Slot0 = 0;

			public const int Slot1 = 1;

			public const int Slot2 = 2;

			public const int Slot3 = 3;

			public const int Slot4 = 4;

			public const int Slot5 = 5;

			public const int Slot6 = 6;

			public const int Slot7 = 7;

			public const int Slot8 = 8;

			public const int PluginTypeText = 9;

			public const int PluginTypeIcon = 10;

			public const int DescText = 11;

			public const int TagHorizontalLayout = 12;

			public const int TagItem = 13;

			public const int ContentScroll = 14;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DangoRolePluginPanel _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				DangoRolePluginPanel dangoRolePluginPanel = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						for (int i = 0; i < 9; i++)
						{
							DangoAbyssPluginItem dangoAbyssPluginItem = new DangoAbyssPluginItem(i, isEquipView: false)
							{
								ViewModel = dangoRolePluginPanel.ViewModel
							};
							list.Add(dangoAbyssPluginItem.CreateThenShowByActorAsync(((UActorComponent)dangoRolePluginPanel.GetItem(i)).GetOwner()));
							dangoRolePluginPanel.PluginMap[i] = dangoAbyssPluginItem;
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
					UUIMultiTemplateLayout multiTemplateLayout = dangoRolePluginPanel.GetMultiTemplateLayout(12);
					AActor owner = ((UActorComponent)dangoRolePluginPanel.GetItem(13)).GetOwner();
					AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
					dangoRolePluginPanel.TagLayout = new GenericLayout<TagItem, DangoAbyssDefine.DangoAbyssTagData>((UUILayoutBase)(object)multiTemplateLayout, dangoRolePluginPanel.CreateTagItem, gridActor);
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

		private readonly Dictionary<int, DangoAbyssPluginItem> PluginMap = new Dictionary<int, DangoAbyssPluginItem>();

		private GenericLayout<TagItem, DangoAbyssDefine.DangoAbyssTagData>? TagLayout;

		public PluginEquipViewModel? ViewModel;

		protected override void OnRegisterComponent()
		{
			int num = 15;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			num2++;
			span[num2] = (6, typeof(UUIItem));
			num2++;
			span[num2] = (7, typeof(UUIItem));
			num2++;
			span[num2] = (8, typeof(UUIItem));
			num2++;
			span[num2] = (9, typeof(UUIText));
			num2++;
			span[num2] = (10, typeof(UUITexture));
			num2++;
			span[num2] = (11, typeof(UUIText));
			num2++;
			span[num2] = (12, typeof(UUIMultiTemplateLayout));
			num2++;
			span[num2] = (13, typeof(UUIItem));
			num2++;
			span[num2] = (14, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
		protected override UniTask OnBeforeStartAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003COnBeforeStartAsync_003Ed__5 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		private TagItem CreateTagItem()
		{
			return new TagItem();
		}

		public void Refresh()
		{
			int dangoId = ViewModel.GetDangoId();
			if (dangoId > 0)
			{
				AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
				RefreshPlugin(dangoAbyssRoleData);
				RefreshTags();
				RefreshCastDesc(dangoAbyssRoleData);
				GetItem(14).SetAnchorOffsetY(0f);
			}
		}

		private void RefreshPlugin(AbyssDangoRoleData data)
		{
			foreach (KeyValuePair<int, DangoAbyssPluginItem> item in PluginMap)
			{
				AbyssDangoRoleSlotData pluginSlotData = data.GetPluginSlotData(item.Key);
				item.Value.Refresh(pluginSlotData);
			}
		}

		private void RefreshTags()
		{
			int dangoId = ViewModel.GetDangoId();
			DangoAbyssDefine.DangoAbyssTagData[] dangoTagData = DangoAbyssModel.Instance.GetDangoTagData(dangoId, DangoAbyssDefine.ETagDataGetType.Valid);
			TagLayout.RefreshByData(dangoTagData);
		}

		private void RefreshCastDesc(AbyssDangoRoleData data)
		{
			string skillCastTypeName = data.GetSkillCastTypeName();
			LguiUtil.Instance.SetLocalTextNew(GetText(9), skillCastTypeName);
			string skillCastTypeIconPath = data.GetSkillCastTypeIconPath();
			SetTextureByPath(skillCastTypeIconPath, GetTexture(10));
			string skillDescByDangoId = DangoAbyssModel.Instance.GetSkillDescByDangoId(data.GetId());
			GetText(11).SetText(skillDescByDangoId, true);
		}
	}

	private class TagItem : GridProxyAbstract<DangoAbyssDefine.DangoAbyssTagData>
	{
		private class ETagItemComponent
		{
			public const int BgSprite = 0;

			public const int Text = 1;
		}

		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		public override void Refresh(DangoAbyssDefine.DangoAbyssTagData data, bool isSelected, int gridIndex)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			AbyssPluginPropDesc value = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(data.TagId).Value;
			string name = value.Name;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
			FColor color = FColor.FromHex(value.BgColor);
			((UUIItem)GetSprite(0)).SetColor(color);
		}
	}

	protected AbyssDangoRoleData? CurrentData;

	private GenericLayout<DangoAbyssRoleAttributeItem, AttrListScrollData>? AttributeScroller;

	private GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>? TagScroller;

	public PluginEquipViewModel? ViewModel;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnMoreBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		ViewModel.Bind(OnDataUpdate);
	}

	private void OnDataUpdate(EPluginEquipViewData key)
	{
		switch (key)
		{
		case EPluginEquipViewData.DangoId:
			OnDangoIdUpdate();
			break;
		case EPluginEquipViewData.SlotIndex:
		case EPluginEquipViewData.PluginItem:
			break;
		}
	}

	protected override void OnAfterDestroy()
	{
		ViewModel.UnBind(OnDataUpdate);
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<DangoAbyssRoleAttributeItem> gridProxyCreateFunction = CreateItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AttributeScroller = new GenericLayout<DangoAbyssRoleAttributeItem, AttrListScrollData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(3);
		Func<DangoAbyssTagItem> gridProxyCreateFunction2 = CreateTagItem;
		AActor owner2 = ((UActorComponent)GetItem(4)).GetOwner();
		TagScroller = new GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	private DangoAbyssTagItem CreateTagItem()
	{
		return new DangoAbyssTagItem();
	}

	private DangoAbyssRoleAttributeItem CreateItem()
	{
		return new DangoAbyssRoleAttributeItem();
	}

	private void OnMoreBtnClick()
	{
		int dangoId = ViewModel.GetDangoId();
		AttrListScrollData[] dangoShowAttributeList = DangoAbyssModel.Instance.GetDangoShowAttributeList(dangoId);
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssAttributeDetailView, new List<AttrListScrollData>(dangoShowAttributeList));
	}

	public void Refresh()
	{
		int dangoId = ViewModel.GetDangoId();
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
		if (dangoAbyssRoleData != null)
		{
			CurrentData = dangoAbyssRoleData;
			DangoAbyssDefine.DangoAbyssTagData[] dangoTagData = DangoAbyssModel.Instance.GetDangoTagData(dangoId, DangoAbyssDefine.ETagDataGetType.Valid);
			TagScroller.RefreshByData(dangoTagData);
			AttrListScrollData[] dangoShowAttributeList = DangoAbyssModel.Instance.GetDangoShowAttributeList(dangoId);
			AttrListScrollData[] array = new AttrListScrollData[Math.Min(dangoShowAttributeList.Length, 6)];
			Array.Copy(dangoShowAttributeList, 0, array, 0, array.Length);
			AttributeScroller.RefreshByData(array);
		}
	}

	private void OnDangoIdUpdate()
	{
		Refresh();
	}
}
