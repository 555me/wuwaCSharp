using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubItems;

public class ExploreItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreItem _003C_003E4__this;

		public UUIItem uiItem;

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
			ExploreItem exploreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = exploreItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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
				UUIText? text = exploreItem.GetText(2);
				if (text != null)
				{
					text.SetRichText(true);
				}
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

	public ExploreAreaData? ExploreData;

	public int AreaId;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void Update(int areaId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		AreaId = areaId;
		ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(areaId);
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		Area value = areaInfo.Value;
		instance.SetLocalTextNew(text, value.Title);
		int num = exploreAreaData?.GetProgress() ?? 0;
		string item = num + "%";
		if (exploreAreaData != null && exploreAreaData.IsReachMaxProgress)
		{
			item = StringUtils.Format("<color=#ffd12f>{0}%</color>", new string[1] { num.ToString() });
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Text_ExploreRate", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		ExploreData = exploreAreaData;
		GetItem(3).SetUIActive(exploreAreaData == null || !exploreAreaData.IsReachMaxProgress);
		if (exploreAreaData != null && exploreAreaData.IsReachMaxProgress)
		{
			return;
		}
		int value2 = exploreAreaData?.GetNextStageNeedProgress() ?? 0;
		float fillAmount = exploreAreaData?.GetStageProgress() ?? 0f;
		GetText(4).SetText($"{value2}%", true);
		GetSprite(5).SetFillAmount(fillAmount);
		if (areaInfo.HasValue)
		{
			value = areaInfo.Value;
			if (value.IsDisableInExplore)
			{
				((UUIItem)GetText(2)).SetUIActive(false);
			}
		}
	}

	private void OnClick()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(AreaId);
		if (areaInfo.HasValue)
		{
			Area value = areaInfo.Value;
			if (value.IsDisableInExplore)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ExplorationForbid_Text");
				return;
			}
		}
		if (ExploreData == null)
		{
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.MapExploreDetailView, new MapExploreDetailViewParams
		{
			AreaId = AreaId
		}, (bool success, int viewId) =>
		{
			if (success)
			{
				UiModel.Instance.NormalStack.Peek().AddChildViewById(viewId);
			}
		});
	}

	protected override void OnBeforeShow()
	{
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	private void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.MapAreaExplore, GetItem(6));
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.MapAreaExplore);
	}
}
