using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public class MapMarkTogglePanel : WorldMapSecondaryUi
{
	public static class EChildType
	{
		public const int ItemCaption = 0;

		public const int VerticalLayoutNote = 1;

		public const int ItemMarkToggle = 2;

		public const int VerticalLayoutProgress = 3;

		public const int PanelProgress = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public object[] param;

		public MapMarkTogglePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapMarkTogglePanel mapMarkTogglePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IMapMarkToggleItemData[] array = ((param.Length != 0 && param[0] is List<IMapMarkToggleItemData> list) ? list.ToArray() : mapMarkTogglePanel.GetMarkToggleDataList());
					IMapMarkProgressItemData[] data = ((param.Length > 1 && param[1] is List<IMapMarkProgressItemData> list2) ? list2.ToArray() : mapMarkTogglePanel.GetMarkProgressDataList());
					UUIVerticalLayout? verticalLayout = mapMarkTogglePanel.GetVerticalLayout(1);
					if (verticalLayout != null)
					{
						((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(array.Length != 0);
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mapMarkTogglePanel.MarkToggleLayout.RefreshByDataAsync(array),
						mapMarkTogglePanel.MarkProgressLayout.RefreshByDataAsync(data)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapMarkTogglePanel _003C_003E4__this;

		private void MoveNext()
		{
			MapMarkTogglePanel mapMarkTogglePanel = _003C_003E4__this;
			try
			{
				mapMarkTogglePanel.PopupCaption = new PopupCaptionItem(mapMarkTogglePanel.GetItem(0));
				mapMarkTogglePanel.PopupCaption.SetCloseCallBack(mapMarkTogglePanel.Close);
				mapMarkTogglePanel.MarkToggleLayout = new GenericLayout<MapMarkToggleItem, IMapMarkToggleItemData>((UUILayoutBase)(object)mapMarkTogglePanel.GetVerticalLayout(1), () => new MapMarkToggleItem());
				mapMarkTogglePanel.MarkProgressLayout = new GenericLayout<MapMarkProgressItem, IMapMarkProgressItemData>((UUILayoutBase)(object)mapMarkTogglePanel.GetVerticalLayout(3), () => new MapMarkProgressItem());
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

	private PopupCaptionItem? PopupCaption;

	private GenericLayout<MapMarkToggleItem, IMapMarkToggleItemData>? MarkToggleLayout;

	private GenericLayout<MapMarkProgressItem, IMapMarkProgressItemData>? MarkProgressLayout;

	public override string GetResourceId()
	{
		return "UiView_MapPopupAssistant";
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	[AsyncStateMachine(typeof(_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__7))]
	protected override UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
	}

	protected override void OnBeforeDestroy()
	{
		PopupCaption = null;
		MarkToggleLayout = null;
	}

	protected override bool GetNeedBgItem()
	{
		return true;
	}

	private IMapMarkToggleItemData[] GetMarkToggleDataList()
	{
		List<IMapMarkToggleItemData> list = new List<IMapMarkToggleItemData>();
		list.Add(new MapMarkToggleItemData
		{
			NameId = "CustomMark_Text",
			GetToggleResultCallback = GetCustomMarkToggleState,
			SetToggleStateCallback = SetCustomMarkToggleState
		});
		list.Add(new MapMarkToggleItemData
		{
			NameId = "CompletedGamePlayPoints_Text",
			GetToggleResultCallback = GetFinishedPlayPointToggleState,
			SetToggleStateCallback = SetFinishedPlayPointToggleState
		});
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			return NoLinq.WhereToArray<IMapMarkToggleItemData>((IEnumerable<IMapMarkToggleItemData>)list, (Func<IMapMarkToggleItemData, bool>)((IMapMarkToggleItemData data) => data.ShowInRecallInstance == true));
		}
		return list.ToArray();
	}

	private EToggleState GetCustomMarkToggleState()
	{
		if (WorldMapModel.Instance.CustomMarksIsShow)
		{
			return (EToggleState)1;
		}
		return (EToggleState)0;
	}

	private bool SetCustomMarkToggleState(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return WorldMapModel.Instance.SetCustomMarksShow((int)state == 1);
	}

	private EToggleState GetFinishedPlayPointToggleState()
	{
		if (WorldMapModel.Instance.CompletedPlayPointMarkIsShow)
		{
			return (EToggleState)1;
		}
		return (EToggleState)0;
	}

	private bool SetFinishedPlayPointToggleState(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return WorldMapModel.Instance.SetCompletedPlayPointMarkShow((int)state == 1);
	}

	private IMapMarkProgressItemData[] GetMarkProgressDataList()
	{
		return new IMapMarkProgressItemData[1]
		{
			new MapMarkProgressItemData
			{
				NameId = "GamePadMark_Text",
				Progress = WorldMapModel.Instance.JoystickClickMultiplier,
				ProgressMax = ConfigCommonParamById.GetFloatConfig("MapJoystickClickMaxMultiplier").GetValueOrDefault(),
				ProgressMin = 0f,
				SetProgressCallback = SetJoystickClickMultiplier
			}
		};
	}

	private void SetJoystickClickMultiplier(float progress)
	{
		WorldMapModel.Instance.SetJoystickClickMultiplier(progress);
	}
}
