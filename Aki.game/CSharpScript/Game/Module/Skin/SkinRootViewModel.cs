using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Skin.Skip;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin;

public class SkinRootViewModel : ViewModelBase<ESkinRootViewData>
{
	private ISkinViewData ViewDataInternal;

	private int WeaponIncIdInternal;

	private int RoleIdInternal;

	private Func<UUIDraggableComponent> GetDragItemFunc;

	private bool NeedLoadRoleInternal;

	private readonly Dictionary<EUiTabViewName, int> HelpIdMapInternal = new Dictionary<EUiTabViewName, int>
	{
		{
			EUiTabViewName.RoleSkinTabView,
			146
		},
		{
			EUiTabViewName.CalabashSkinTabView,
			387
		},
		{
			EUiTabViewName.RoleOrnamentTabView,
			571
		}
	};

	public TsUiSceneRoleActor TsUiSceneRoleActor;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private SkinTabViewParam? TabViewParam;

	public ISkinViewData ViewData => ViewDataInternal;

	public int RoleId => RoleIdInternal;

	public int WeaponIncId => WeaponIncIdInternal;

	public bool NeedLoadRole => NeedLoadRoleInternal;

	public bool IsMainRole => RoleModel.Instance.IsMainRole(RoleIdInternal);

	public SkinRootViewModel()
	{
		DataMap.Add(ESkinRootViewData.CurSelectTabViewName, null);
		DataMap.Add(ESkinRootViewData.RootUiVisible, true);
		DataMap.Add(ESkinRootViewData.MoveGamepadKeyTipActive, true);
		DataMap.Add(ESkinRootViewData.GamePadKeyTipRefresh, true);
		DataMap.Add(ESkinRootViewData.ModelState, null);
		DataMap.Add(ESkinRootViewData.SelectTabViewName, null);
	}

	public void SetCurSelectTabViewName(EUiTabViewName curSelectTabViewName, bool notNotify = false)
	{
		SetData(ESkinRootViewData.CurSelectTabViewName, curSelectTabViewName, notNotify);
	}

	public EUiTabViewName GetCurSelectTabViewName()
	{
		return (EUiTabViewName)GetData(ESkinRootViewData.CurSelectTabViewName);
	}

	public void SetRootUiVisible(bool visible, bool notNotify = false)
	{
		SetData(ESkinRootViewData.RootUiVisible, visible, notNotify);
	}

	public bool GetRootUiVisible()
	{
		return (bool)GetData(ESkinRootViewData.RootUiVisible);
	}

	public void SetMoveGamepadKeyTipActive(bool isMoveGamepadKeyTipActive, bool notNotify = false)
	{
		SetData(ESkinRootViewData.MoveGamepadKeyTipActive, isMoveGamepadKeyTipActive, notNotify);
	}

	public bool GetMoveGamepadKeyTipActive()
	{
		return (bool)GetData(ESkinRootViewData.MoveGamepadKeyTipActive);
	}

	public void SetSelectTabViewName(EUiTabViewName curSelectTabViewName, bool notNotify = false)
	{
		SetData(ESkinRootViewData.SelectTabViewName, curSelectTabViewName, notNotify);
	}

	public EUiTabViewName? GetSelectTabViewName()
	{
		return (EUiTabViewName?)GetData(ESkinRootViewData.SelectTabViewName);
	}

	public void SetModelState(EModelStateInSkinView modelState, bool notNotify = false)
	{
		if (GetModelState() != modelState)
		{
			SetData(ESkinRootViewData.ModelState, modelState, notNotify);
		}
	}

	public EModelStateInSkinView? GetModelState()
	{
		return (EModelStateInSkinView?)GetData(ESkinRootViewData.ModelState);
	}

	public void NotifyGamePadKeyTipRefresh()
	{
		SetData(ESkinRootViewData.GamePadKeyTipRefresh, true);
	}

	public void Init(ISkinViewData viewData)
	{
		ViewDataInternal = viewData;
		RoleIdInternal = viewData.RoleId;
		WeaponIncIdInternal = viewData.WeaponId;
		NeedLoadRoleInternal = viewData.NeedLoadRole;
		SetCurSelectTabViewName(viewData.TabViewName, notNotify: true);
		if (viewData.OrnamentSkinId.HasValue || viewData.OrnamentId.HasValue)
		{
			SetTabViewParam(new SkinTabViewParam
			{
				SkinId = viewData.OrnamentSkinId,
				OrnamentId = viewData.OrnamentId
			});
		}
	}

	public void SetGetDragItemFunc(Func<UUIDraggableComponent> getDragItemFunc)
	{
		GetDragItemFunc = getDragItemFunc;
	}

	public UUIDraggableComponent GetDragItem()
	{
		return GetDragItemFunc?.Invoke();
	}

	public bool IsShowHelpBtn(EUiTabViewName viewName)
	{
		return HelpIdMapInternal.ContainsKey(viewName);
	}

	public int? GetHelpId(EUiTabViewName viewName)
	{
		if (HelpIdMapInternal.TryGetValue(viewName, out var value))
		{
			return value;
		}
		return null;
	}

	public List<ISkinSkipData> GetSkinSkipDataList(int skinId, IReadOnlyList<int> itemAccess)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		List<ISkinSkipData> list = new List<ISkinSkipData>();
		foreach (int item2 in itemAccess)
		{
			Nullable configById = GetWayConfig.Instance.GetConfigById(item2);
			if (configById.HasValue)
			{
				SkinSkipData skinSkipData = new SkinSkipData
				{
					Id = item2,
					ConfigId = skinId
				};
				AccessPath value = configById.Value;
				skinSkipData.Type = (ESkinSkipType)value.Type;
				value = configById.Value;
				skinSkipData.Text = value.Description;
				value = configById.Value;
				skinSkipData.SortIndex = value.SortIndex;
				SkinSkipData item = skinSkipData;
				list.Add(item);
			}
		}
		list.Sort((ISkinSkipData aSkipData, ISkinSkipData bSkipData) =>
		{
			int sortIndex = aSkipData.SortIndex;
			int sortIndex2 = bSkipData.SortIndex;
			return (sortIndex == sortIndex2) ? (bSkipData.Id - aSkipData.Id) : (sortIndex2 - sortIndex);
		});
		return list;
	}

	public void SetCaptionItemActive(bool state)
	{
		if (state)
		{
			SetRootUiVisible(visible: true);
		}
		else
		{
			SetRootUiVisible(visible: false);
		}
	}

	public ERedDotName? GetTabRedDotName(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.FlySkinTabView)
		{
			return ERedDotName.FlySkinTab;
		}
		if (tabViewName == EUiTabViewName.CalabashSkinTabView)
		{
			return ERedDotName.HuluSkinTab;
		}
		if (tabViewName == EUiTabViewName.RoleOrnamentTabView)
		{
			return ERedDotName.RoleOrnamentTab;
		}
		return null;
	}

	public int? GetTabRedDotUid(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.RoleOrnamentTabView)
		{
			return RoleIdInternal;
		}
		return null;
	}

	public void SetTabViewParam(SkinTabViewParam value)
	{
		TabViewParam = value;
	}

	public SkinTabViewParam? GetTabViewParam()
	{
		SkinTabViewParam? tabViewParam = TabViewParam;
		TabViewParam = null;
		return tabViewParam;
	}

	public void TryShowRoleSystemRoleActor()
	{
		if (TsUiSceneRoleActor != null)
		{
			UiModelBase model = TsUiSceneRoleActor.Model;
			if (model != null)
			{
				UiModelUtil.Instance.SetVisible(model, visible: true);
			}
		}
	}

	public void ConfigureCameraInput(UiCameraInputBindingData data)
	{
		CameraInputBinding.Configure(data);
	}

	public void BindCameraInput()
	{
		CameraInputBinding.Bind();
	}

	public void UnbindCameraInput()
	{
		CameraInputBinding.Unbind();
	}
}
