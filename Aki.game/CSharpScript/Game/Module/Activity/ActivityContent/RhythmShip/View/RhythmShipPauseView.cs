using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipPauseView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipPauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipPauseView CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					UUIItem item = CS_0024_003C_003E8__locals11.GetItem(0);
					CS_0024_003C_003E8__locals11.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals11.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012d:
					val.GetResult();
					CS_0024_003C_003E8__locals11.RolePanel = new RoleDetailPanel();
					val2 = CS_0024_003C_003E8__locals11.RolePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_0099:
					val.GetResult();
					CS_0024_003C_003E8__locals11.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals11.CloseMe();
					});
					CS_0024_003C_003E8__locals11.SongPanel = new SongDetailPanel();
					val2 = CS_0024_003C_003E8__locals11.SongPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_012d;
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

	private PopupCaptionItem? CaptionItem;

	private SongDetailPanel? SongPanel;

	private RoleDetailPanel? RolePanel;

	private ERhythmShipPlanetType PlanetType = ERhythmShipPlanetType.Normal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickExitBtn)),
			(2, new Action(OnClickReStartBtn)),
			(5, new Action(OnClickSetBtn))
		};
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

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(RhythmShipModel.Instance.RhythmShipLevelId);
		if (rhythmShipLevelById.HasValue)
		{
			RhythmShipConfig instance = RhythmShipConfig.Instance;
			RhythmShipLevel value = rhythmShipLevelById.Value;
			RhythmShipPlanet value2 = instance.GetRhythmShipPlanetById(value.Planet).Value;
			PlanetType = (ERhythmShipPlanetType)value2.Type;
			SongPanel?.RefreshPanel();
			RolePanel?.RefreshPanel();
		}
	}

	private void OnClickExitBtn()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RhythmGameController.Instance.OnStopRhythmGame(isQuit: true);
		int rhythmShipLevelId = RhythmShipModel.Instance.RhythmShipLevelId;
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(rhythmShipLevelId);
		int? num;
		if (!rhythmShipLevelById.HasValue)
		{
			num = null;
		}
		else
		{
			RhythmShipLevel valueOrDefault = rhythmShipLevelById.GetValueOrDefault();
			num = valueOrDefault.Planet;
		}
		int? planetId = num;
		RhythmShipChoseLevelViewData param = new RhythmShipChoseLevelViewData
		{
			OpenShowType = PlanetType,
			PlanetId = planetId,
			LevelId = rhythmShipLevelId,
			SubLevelId = RhythmShipModel.Instance.RhythmShipSubLevelId
		};
		UiManager.Instance.OpenView(EUiViewName.RhythmShipChoseLevelView, param);
	}

	private void OnClickReStartBtn()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
	}

	private void OnClickSetBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipSetView);
	}
}
