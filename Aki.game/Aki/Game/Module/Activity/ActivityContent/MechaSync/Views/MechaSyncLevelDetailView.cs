using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncLevelDetailView : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		ItemTaskInfo,
		TextWarning,
		TextBuff01,
		TextBuff02,
		TextBuff03,
		TextBuff04,
		PnlDetailTxtLayout,
		ItemDetailText,
		ItemMainRole,
		ItemMainMecha,
		BtnMechaDetail,
		BtnStartFight,
		BtnSynDetail,
		BtnLevelDetail,
		TexIconMale,
		TexIconFemale,
		TxtLevelName,
		TexBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncLevelDetailView.CaptionItem = new PopupCaptionItem();
					UniTask val = mechaSyncLevelDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelDetailView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionAsync_003Ed__23>(ref val2, ref this);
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
				mechaSyncLevelDetailView.CaptionItem.SetCloseCallBack(mechaSyncLevelDetailView.OnClickClose);
				mechaSyncLevelDetailView.CaptionItem.SetHelpBtnActive(state: false);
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
	private struct _003CCreateMainMechaAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncLevelDetailView.MainMechaIcon = new MechaSyncHeadIcon();
					mechaSyncLevelDetailView.MainMechaIcon.SetData(mechaSyncLevelDetailView.MainMechaIconPath, mechaSyncLevelDetailView.OnClickMainMechaIcon);
					UniTask val = mechaSyncLevelDetailView.MainMechaIcon.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelDetailView.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMainMechaAsync_003Ed__26>(ref val2, ref this);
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
	private struct _003CCreateMainRoleAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncLevelDetailView.MainRoleIcon = new MechaSyncHeadIcon();
					mechaSyncLevelDetailView.MainRoleIcon.SetData(mechaSyncLevelDetailView.MainRoleIconPath, mechaSyncLevelDetailView.OnClickMainRoleIcon, mechaSyncLevelDetailView.MainRoleId);
					UniTask val = mechaSyncLevelDetailView.MainRoleIcon.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelDetailView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMainRoleAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CCreateTaskInfoAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (mechaSyncLevelDetailView.ActivityData != null)
				{
					mechaSyncLevelDetailView.TaskInfo = new MechaSyncTaskInfo();
					mechaSyncLevelDetailView.TaskInfo.SetData(mechaSyncLevelDetailView.ActivityData);
					UniTask val2 = mechaSyncLevelDetailView.TaskInfo.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelDetailView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTaskInfoAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				}
				UniTask val2;
				if (mechaSyncLevelDetailView.OpenParam is int levelId && ActivityMechaSyncController.Instance.MyActivityData != null)
				{
					mechaSyncLevelDetailView.LevelId = levelId;
					mechaSyncLevelDetailView.ActivityData = ActivityMechaSyncController.Instance.MyActivityData;
					mechaSyncLevelDetailView.LevelInfo = mechaSyncLevelDetailView.ActivityData.GetLevelInfo(mechaSyncLevelDetailView.LevelId);
					mechaSyncLevelDetailView.MainRoleId = MechaSyncUtil.GetDefaultMainRoleId(mechaSyncLevelDetailView.LevelInfo);
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						mechaSyncLevelDetailView.CreateCaptionAsync(),
						mechaSyncLevelDetailView.CreateTaskInfoAsync(),
						mechaSyncLevelDetailView.CreateMainRoleAsync(),
						mechaSyncLevelDetailView.CreateMainMechaAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_011f;
				}
				goto end_IL_000e;
				IL_011f:
				val.GetResult();
				mechaSyncLevelDetailView.CeateRootSequencePlayer();
				mechaSyncLevelDetailView.RefreshBg();
				mechaSyncLevelDetailView.RefreshGenderIcons();
				mechaSyncLevelDetailView.RefreshHeadIcons();
				val2 = mechaSyncLevelDetailView.RefreshContentTextAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_0199;
				IL_0199:
				val.GetResult();
				string sequenceName = (MechaSyncUtil.IsLastLevel(mechaSyncLevelDetailView.LevelId) ? "Endless" : "SwitchL");
				mechaSyncLevelDetailView.RootSeqPlayer?.PlaySequencePurely(sequenceName);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshContentTextAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				if (mechaSyncLevelDetailView.LevelInfo != null)
				{
					Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(mechaSyncLevelDetailView.LevelInfo.LevelId);
					if (mechaSyncLevels.HasValue)
					{
						mechaSyncLevelDetailView.RefreshLevelName(mechaSyncLevelDetailView.LevelInfo.LevelId);
						mechaSyncLevelDetailView.RefreshLevelWarning(mechaSyncLevels.Value);
						mechaSyncLevelDetailView.RefreshBuffDesc(mechaSyncLevels.Value);
						UniTask val2 = mechaSyncLevelDetailView.RefreshDetailDescAsync(mechaSyncLevels.Value);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshContentTextAsync_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_00cc;
					}
				}
				goto end_IL_000e;
				IL_00cc:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDetailDescAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelDetailView _003C_003E4__this;

		public MechaSyncLevels levelConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelDetailView mechaSyncLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				}
				UUIItem item = mechaSyncLevelDetailView.GetItem(8);
				UUIVerticalLayout? verticalLayout = mechaSyncLevelDetailView.GetVerticalLayout(7);
				UUIItem val2 = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				if (item != null && val2 != null)
				{
					item.SetUIActive(false);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < levelConfig.DetailDescInLevelDetailLength; i++)
					{
						string text = levelConfig.DetailDescInLevelDetail(i);
						if (!string.IsNullOrEmpty(text))
						{
							UUIItem val3 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)val2);
							val3.SetUIActive(true);
							MechaSyncLevelDetailDescItem mechaSyncLevelDetailDescItem = new MechaSyncLevelDetailDescItem();
							mechaSyncLevelDetailDescItem.SetTextKey(text);
							list.Add(mechaSyncLevelDetailDescItem.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner()));
							mechaSyncLevelDetailView.DetailDescItems.Add(mechaSyncLevelDetailDescItem);
						}
					}
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailDescAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_012c;
				}
				goto end_IL_000e;
				IL_012c:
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

	private int LevelId;

	private int MainRoleId;

	private MechaSyncLevelInfo? LevelInfo;

	private ActivityMechaSyncData? ActivityData;

	private PopupCaptionItem? CaptionItem;

	private MechaSyncTaskInfo? TaskInfo;

	private MechaSyncHeadIcon? MainRoleIcon;

	private MechaSyncHeadIcon? MainMechaIcon;

	private UiSequencePlayer? RootSeqPlayer;

	private readonly List<MechaSyncLevelDetailDescItem> DetailDescItems = new List<MechaSyncLevelDetailDescItem>();

	private int DefaultMechaId => MechaSyncUtil.GetDefaultMechaId(ActivityData.Id);

	private string MainRoleIconPath => MechaSyncUtil.GetMainRoleIconPath(MainRoleId);

	private string MainMechaIconPath => MechaSyncUtil.GetMainMechaIconPath(MechaSystemModel.Instance.GetMechaData(DefaultMechaId).GetModelId());

	public MechaSyncLevelDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action(OnClickMechaDetail));
		num++;
		span2[num] = (12, new Action(OnClickStartFight));
		num++;
		span2[num] = (13, new Action(OnClickSynDetail));
		num++;
		span2[num] = (14, new Action(OnClickLevelDetail));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaSyncLevelInfoUpdate, (Action)OnLevelInfoUpdate);
		EventSystem.Instance.Add(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaSyncLevelInfoUpdate, (Action)OnLevelInfoUpdate);
		EventSystem.Instance.Remove(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		ClearRootSequencePlayer();
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionAsync_003Ed__23))]
	private UniTask CreateCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTaskInfoAsync_003Ed__24))]
	private UniTask CreateTaskInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTaskInfoAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTaskInfoAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMainRoleAsync_003Ed__25))]
	private UniTask CreateMainRoleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMainRoleAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMainRoleAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMainMechaAsync_003Ed__26))]
	private UniTask CreateMainMechaAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMainMechaAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMainMechaAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CeateRootSequencePlayer()
	{
		if (RootSeqPlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				RootSeqPlayer = new UiSequencePlayer(rootItem);
			}
		}
	}

	private void ClearRootSequencePlayer()
	{
		RootSeqPlayer?.Clear();
		RootSeqPlayer = null;
	}

	private void RefreshBg()
	{
		string path = (MechaSyncUtil.IsLastLevel(LevelId) ? "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechaSync/Details/T_MechaSyncLevelDetailsIconRed.T_MechaSyncLevelDetailsIconRed" : "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechaSync/Details/T_MechaSyncLevelDetailsIcon.T_MechaSyncLevelDetailsIcon");
		SetTextureByPath(path, GetTexture(18));
	}

	private void RefreshGenderIcons()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUITexture? texture = GetTexture(15);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(16);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
	}

	private void RefreshHeadIcons()
	{
		if (MainRoleIcon != null)
		{
			MainRoleIcon.SetData(MainRoleIconPath, OnClickMainRoleIcon, MainRoleId);
			MainRoleIcon.RefreshView();
		}
		if (MainMechaIcon != null)
		{
			MainMechaIcon.SetData(MainMechaIconPath, OnClickMainMechaIcon);
			MainMechaIcon.RefreshView();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshContentTextAsync_003Ed__32))]
	private UniTask RefreshContentTextAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshContentTextAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshContentTextAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLevelName(int levelId)
	{
		string levelNameKey = MechaSyncUtil.GetLevelNameKey(levelId);
		if (!string.IsNullOrEmpty(levelNameKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(17), levelNameKey);
		}
	}

	private void RefreshLevelWarning(MechaSyncLevels levelConfig)
	{
		bool flag = !string.IsNullOrEmpty(levelConfig.WarningDesc);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), levelConfig.WarningDesc);
		}
	}

	private void RefreshBuffDesc(MechaSyncLevels levelConfig)
	{
		int[] array = new int[4] { 3, 4, 5, 6 };
		for (int i = 0; i < array.Length; i++)
		{
			UUIText text = GetText(array[i]);
			if (text != null)
			{
				string text2 = ((i < levelConfig.SyncBuffDescInLevelDetailLength) ? levelConfig.SyncBuffDescInLevelDetail(i) : null);
				if (!string.IsNullOrEmpty(text2))
				{
					LguiUtil.Instance.SetLocalTextNew(text, text2);
					((UUIItem)text).SetUIActive(true);
				}
				else
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDetailDescAsync_003Ed__36))]
	private UniTask RefreshDetailDescAsync(MechaSyncLevels levelConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailDescAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelConfig = levelConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailDescAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnLevelInfoUpdate()
	{
		if (ActivityData != null)
		{
			LevelInfo = ActivityData.GetLevelInfo(LevelId);
			MainRoleId = MechaSyncUtil.GetDefaultMainRoleId(LevelInfo);
			RefreshHeadIcons();
		}
	}

	private void OnTaskInfoUpdate()
	{
		TaskInfo?.RefreshView();
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickMainRoleIcon()
	{
		if (LevelInfo != null && !UiManager.Instance.IsViewShow(EUiViewName.MultiTeamRoleSelectView))
		{
			MultiTeamRoleSelectData multiTeamRoleSelectData = BuildRoleSelectViewData();
			if (multiTeamRoleSelectData != null)
			{
				UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, multiTeamRoleSelectData);
			}
		}
	}

	private MultiTeamRoleSelectData? BuildRoleSelectViewData()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		int levelId = LevelInfo.LevelId;
		Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(levelId);
		if (!mechaSyncLevels.HasValue)
		{
			return null;
		}
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		MechaSyncLevels value = mechaSyncLevels.Value;
		Nullable config = instance.GetConfig(value.InstId);
		Nullable val;
		if (!config.HasValue)
		{
			val = null;
		}
		else
		{
			FormationConfig instance2 = FormationConfig.Instance;
			InstanceDungeon value2 = config.Value;
			val = instance2.GetFightFormationConfig(value2.FightFormationId);
		}
		Nullable fightFormation = val;
		MultiTeamRoleData multiTeamRoleData = BuildTrialRoleZone(fightFormation);
		MultiTeamRoleData multiTeamRoleData2 = BuildOwnedRoleZone(fightFormation);
		List<MultiTeamRoleData> list = new List<MultiTeamRoleData>();
		if (multiTeamRoleData != null)
		{
			list.Add(multiTeamRoleData);
		}
		if (multiTeamRoleData2 != null)
		{
			list.Add(multiTeamRoleData2);
		}
		if (list.Count == 0)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[MechaSync] 主战角色候选列表为空，不打开选角界面", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
			return null;
		}
		int defaultSelectRoleId = GetDefaultSelectRoleId(multiTeamRoleData2, multiTeamRoleData);
		int[] initSelectRoleList = ((defaultSelectRoleId <= 0) ? Array.Empty<int>() : new int[1] { defaultSelectRoleId });
		MultiTeamRoleSelectData multiTeamRoleSelectData = MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 1, initSelectRoleList, null, (int[] roleIdList) => roleIdList.Length != 0 && roleIdList[0] > 0, OnEnsureMainRole, null, list);
		multiTeamRoleSelectData.IsSingleSelect = true;
		multiTeamRoleSelectData.ShowInitSelectRoleInfo = true;
		return multiTeamRoleSelectData;
	}

	private static int GetDefaultSelectRoleId(MultiTeamRoleData? ownedRoleZone, MultiTeamRoleData? trialRoleZone)
	{
		List<RoleDataBase> list = ownedRoleZone?.GetSourceRoleList();
		List<RoleDataBase> list2 = trialRoleZone?.GetSourceRoleList();
		int? id = PlayerInfoModel.Instance.GetId();
		int num = (id.HasValue ? (SceneTeamModel.Instance.GetTeamPlayerData(id.Value)?.GetCurrentGroup()?.GetCurrentRole()?.RoleId).GetValueOrDefault() : 0);
		if (num > 0)
		{
			foreach (RoleDataBase item in list ?? new List<RoleDataBase>())
			{
				if (item.GetDataId() == num || item.GetRoleId() == num)
				{
					return item.GetDataId();
				}
			}
			foreach (RoleDataBase item2 in list2 ?? new List<RoleDataBase>())
			{
				if (item2.GetDataId() == num || item2.GetRoleId() == num)
				{
					return item2.GetDataId();
				}
			}
		}
		if (list != null && list.Count > 0)
		{
			return list[0].GetDataId();
		}
		if (list2 == null || list2.Count <= 0)
		{
			return 0;
		}
		return list2[0].GetDataId();
	}

	private MultiTeamRoleData? BuildTrialRoleZone(Nullable fightFormation)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (!fightFormation.HasValue)
		{
			return null;
		}
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		FightFormation value = fightFormation.Value;
		int[] trialRoleArray = value.GetTrialRoleArray();
		foreach (int num in trialRoleArray)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(num);
			if (!trialRoleConfigByGroupId.HasValue)
			{
				Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[MechaSync] FightFormation.TrialRole 的组Id 在试用角色表中没有对应配置，已跳过", new ReadOnlySpan<(string, object)>(("groupId", (object)num)));
				continue;
			}
			RoleModel instance = RoleModel.Instance;
			TrialRoleInfo value2 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance.GetRoleDataById(value2.Id);
			if (roleDataById == null)
			{
				Log instance2 = Log.Instance;
				value2 = trialRoleConfigByGroupId.Value;
				(string, object) reference = ("trialRoleId", value2.Id);
				instance2.Error((ELogModule)359, (ELogAuthor)107, "[MechaSync] 试用角色数据缺失，已跳过", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				list.Add(MultiTeamRoleGridData.Phrase(roleDataById, isRecommend: false, isHighlight: false));
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return MultiTeamRoleData.Phrase("BossRushTrailRole", list);
	}

	private MultiTeamRoleData? BuildOwnedRoleZone(Nullable fightFormation)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!fightFormation.HasValue)
		{
			return null;
		}
		FightFormation value = fightFormation.Value;
		int[] limitRoleArray = value.GetLimitRoleArray();
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			int roleId = roleInstance.GetRoleId();
			if (roleId != 0 && (limitRoleArray.Length == 0 || Array.IndexOf(limitRoleArray, roleId) >= 0))
			{
				list.Add(MultiTeamRoleGridData.Phrase(roleInstance, isRecommend: false, isHighlight: false));
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return MultiTeamRoleData.Phrase("BossRushNormalRole", list);
	}

	private void OnEnsureMainRole(int[] roleIdList, int[] tagList)
	{
		int num = ((roleIdList.Length != 0) ? roleIdList[0] : 0);
		if (num > 0)
		{
			MainRoleId = num;
			RefreshHeadIcons();
		}
	}

	private void OnClickMainMechaIcon()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("MechaSync_CannotChangeMecha");
	}

	private void OnClickMechaDetail()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		MechaRootViewModel mechaRootViewModel = new MechaRootViewModel();
		int defaultMechaId = DefaultMechaId;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = DefaultMechaId;
		mechaRootViewModel.Init(defaultMechaId, null, list);
		UniTaskExtensions.Forget<bool>(MechaSystemController.Instance.OpenRootView(mechaRootViewModel));
	}

	private void OnClickSynDetail()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncRuleView, new MechaSyncRuleViewData
		{
			TipsFrom = EMechaSyncDetailTipsFrom.LevelDetail,
			LevelId = LevelId
		});
	}

	private void OnClickLevelDetail()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (LevelInfo != null)
		{
			Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(LevelInfo.LevelId);
			if (mechaSyncLevels.HasValue)
			{
				InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam instanceDungeonMonsterViewOpenParam = new InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam();
				MechaSyncLevels value = mechaSyncLevels.Value;
				instanceDungeonMonsterViewOpenParam.InstanceId = value.InstId;
				instanceDungeonMonsterViewOpenParam.InfoType = null;
				InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam param = instanceDungeonMonsterViewOpenParam;
				UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, param);
			}
		}
	}

	private void OnClickStartFight()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (LevelInfo != null)
		{
			if (MainRoleId <= 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaSync_NoChar");
			}
			else
			{
				UniTaskExtensions.Forget<bool>(ActivityMechaSyncController.Instance.EnterLevelAsync(LevelInfo.LevelId, MainRoleId));
			}
		}
	}
}
