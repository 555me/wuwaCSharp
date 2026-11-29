using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.PathLine.FogLine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterMapPanel : WorldMapExtraUiPanel
{
	private enum EComponents
	{
		ItemCaption,
		ItemBtnEntrance,
		PnlMapControl,
		BtnMapAdd,
		BtnMapDec,
		SliderMap,
		ArtTxtLeft,
		ArtTxtRight,
		TogNpcArea,
		PnlNpcArea,
		ContentNpcArea,
		ItemNpcArea,
		PnlHallEntrance,
		SprLevelColor01,
		SprLevelColor02
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMapViewAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		public Action onClosed;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				if (!redNameMonsterMapPanel.IsMapViewClosing)
				{
					redNameMonsterMapPanel.IsMapViewClosing = true;
					UniTask val2 = redNameMonsterMapPanel.PlayMapViewSeqAsync("Close");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseMapViewAsync_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_000e;
				IL_007e:
				val.GetResult();
				if (!redNameMonsterMapPanel.IsDestroyOrDestroying)
				{
					redNameMonsterMapPanel.CloseMe();
				}
				onClosed?.Invoke();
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
	private struct _003CCreateCaptionItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				UUIItem? item = redNameMonsterMapPanel.GetItem(0);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					redNameMonsterMapPanel.CaptionItem = new PopupCaptionItem();
					UniTask val3 = redNameMonsterMapPanel.CaptionItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionItem_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
				val.GetResult();
				redNameMonsterMapPanel.CaptionItem.SetCloseCallBack(redNameMonsterMapPanel.OnClickClose);
				redNameMonsterMapPanel.CaptionItem.CreateHomeBtn(EUiViewName.WorldMapView);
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
	private struct _003CCreateDetailPanel_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					redNameMonsterMapPanel.DetailPanel = new RedNameMonsterMapDetailPanel();
					UniTask val = redNameMonsterMapPanel.DetailPanel.CreateThenShowByResourceIdAsync("UiItem_MapTips", redNameMonsterMapPanel.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDetailPanel_003Ed__27>(ref val2, ref this);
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
				redNameMonsterMapPanel.DetailPanel.DataInit(redNameMonsterMapPanel.OnDetailPanelHide, redNameMonsterMapPanel.OnClickDetailPanelGo);
				redNameMonsterMapPanel.DetailPanel.SetUiActive(visibility: false);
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
	private struct _003CCreateHallEntrance_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				UUIItem? item = redNameMonsterMapPanel.GetItem(1);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					redNameMonsterMapPanel.HallEntrance = new RedNameMonsterHallEntrance();
					UniTask val3 = redNameMonsterMapPanel.HallEntrance.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHallEntrance_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				val.GetResult();
				redNameMonsterMapPanel.HallEntrance.DataInit();
				redNameMonsterMapPanel.RefreshHallEntranceLevelColor();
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					redNameMonsterMapPanel.ApplyFogLight();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						redNameMonsterMapPanel.CreateDetailPanel(),
						redNameMonsterMapPanel.CreateCaptionItem(),
						redNameMonsterMapPanel.CreateHallEntrance()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CPlayMapViewSeqAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		public string seqKey;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (redNameMonsterMapPanel.MapViewSeqPlayer != null)
				{
					UniTask val2 = redNameMonsterMapPanel.MapViewSeqPlayer.PlaySequenceAsync(seqKey, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMapViewSeqAsync_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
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
	private struct _003CTeleportToRedNamePointAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int teleporterId;

		public int monsterId;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0337;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0399;
				}
				Nullable teleportConfigById = MapConfig.Instance.GetTeleportConfigById(teleporterId);
				if (!teleportConfigById.HasValue)
				{
					goto IL_0048;
				}
				Teleporter value = teleportConfigById.Value;
				if (value.TeleportEntityConfigId <= 0)
				{
					goto IL_0048;
				}
				if (!MapModel.Instance.CurrentInWorld)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("monsterId", monsterId);
					buffer[1] = ("teleporterId", teleporterId);
					buffer[2] = ("currentInstanceId", CreatureModel.Instance.GetInstanceId());
					ref(string, object) reference = ref buffer[3];
					value = teleportConfigById.Value;
					reference = ("targetMapId", value.MapId);
					instance.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 点位传送失败：当前不在大世界", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					WorldMapModel instance2 = WorldMapModel.Instance;
					value = teleportConfigById.Value;
					int teleportEntityConfigId = value.TeleportEntityConfigId;
					value = teleportConfigById.Value;
					Vector entityPosition = instance2.GetEntityPosition(teleportEntityConfigId, value.MapId);
					if (!entityPosition.IsNearlyZero(9.999999747378752E-05))
					{
						entityPosition.Division(100.0, entityPosition);
						ITeleportContextParam param = new ITeleportContextParam
						{
							ClientReason = "RedNameMonsterMap",
							TargetPosition = entityPosition.ToUeVector(false),
							TeleportMode = ETeleportMode.Auto,
							NeedRestoreCamera = true
						};
						val = TeleportController.Instance.TeleportPlayer(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportToRedNamePointAsync_003Ed__70>(ref val, ref this);
							return;
						}
						goto IL_0337;
					}
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("monsterId", monsterId);
					buffer2[1] = ("teleporterId", teleporterId);
					ref(string, object) reference2 = ref buffer2[2];
					value = teleportConfigById.Value;
					reference2 = ("entityConfigId", value.TeleportEntityConfigId);
					ref(string, object) reference3 = ref buffer2[3];
					value = teleportConfigById.Value;
					reference3 = ("mapId", value.MapId);
					instance3.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 点位传送失败：无法取得目标坐标", (ReadOnlySpan<(string, object)>)buffer2);
				}
				goto end_IL_000e;
				IL_0048:
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("monsterId", monsterId);
				buffer3[1] = ("teleporterId", teleporterId);
				instance4.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 点位传送失败：传送配置或传送实体无效", (ReadOnlySpan<(string, object)>)buffer3);
				goto end_IL_000e;
				IL_0337:
				if (val.GetResult())
				{
					UniTask val3 = redNameMonsterMapPanel.CloseMapViewAsync();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportToRedNamePointAsync_003Ed__70>(ref val2, ref this);
						return;
					}
					goto IL_0399;
				}
				goto end_IL_000e;
				IL_0399:
				val2.GetResult();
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

	private int CurrentSelectedMonsterId;

	private int CurrentExpandedNpcAreaId;

	private PopupCaptionItem? CaptionItem;

	private RedNameMonsterMapDetailPanel? DetailPanel;

	private RedNameMonsterHallEntrance? HallEntrance;

	private GenericLayoutNew<RedNameMonsterNpcAreaItem>? NpcAreaLayout;

	private LongPressButton? ZoomInButton;

	private LongPressButton? ZoomOutButton;

	private UiSequencePlayer? NpcListSeqPlayer;

	private UiSequencePlayer? MapViewSeqPlayer;

	private bool IsMapViewFirstShow = true;

	private bool IsMapViewClosing;

	private UDataTable? DtFogToArea;

	public override EMarkType[] GetExtraMarkTypes()
	{
		return new EMarkType[1] { EMarkType.RedNameMonster };
	}

	public override int[] GetExtraMarkIds()
	{
		return NoLinq.ToArray<int>((IEnumerable<int>)RedNameMonsterConfig.Instance.GetAllMapMarkId());
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(5);
	}

	public RedNameMonsterMapPanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
		: base(panelName, extraUiPanelComponent)
	{
	}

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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnToggleNpcArea));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitZoomButtons();
		InitNpcAreaLayout();
		InitNpcAreaView();
		InitNpcListSequencePlayer();
		InitMapViewSequencePlayer();
		BindEvents();
	}

	protected override void OnBeforeShow()
	{
		RefreshProgress();
		RefreshHallEntrance();
	}

	protected override void OnAfterShow()
	{
		PlayMapViewSeq(IsMapViewFirstShow ? "Start" : "ShowView");
		IsMapViewFirstShow = false;
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMapViewClosing)
		{
			PlayMapViewSeq("HideView");
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindEvents();
		ClearSequencePlayer();
		ZoomInButton?.OnDestroy();
		ZoomOutButton?.OnDestroy();
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.RedNameMonsterLocateMonster, (Delegate)new Action<int>(LocateAndSelectMonster));
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.RedNameMonsterLocateMonster, (Delegate)new Action<int>(LocateAndSelectMonster));
	}

	public override IEnumerable<string>? GetTileRange()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		int myActivityId = ActivityRedNameMonsterController.Instance.MyActivityId;
		Nullable redNameMonsterActivity = RedNameMonsterConfig.Instance.GetRedNameMonsterActivity(myActivityId);
		if (redNameMonsterActivity.HasValue)
		{
			RedNameMonsterActivity value = redNameMonsterActivity.Value;
			if (value.TileRangeLength >= 4)
			{
				string[] array = new string[2];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(0));
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(1));
				array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(2));
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(3));
				array[1] = defaultInterpolatedStringHandler.ToStringAndClear();
				return new _003C_003Ez__ReadOnlyArray<string>(array);
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CCreateDetailPanel_003Ed__27))]
	private UniTask CreateDetailPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDetailPanel_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDetailPanel_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionItem_003Ed__28))]
	private UniTask CreateCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateHallEntrance_003Ed__29))]
	private UniTask CreateHallEntrance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHallEntrance_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHallEntrance_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitNpcAreaView()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		ExpandNpcAreaByMonsterId(RedNameMonsterUtil.GetInitialMapMonsterId());
	}

	private void InitNpcAreaLayout()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout verticalLayout = GetVerticalLayout(10);
		UUIItem item = GetItem(11);
		NpcAreaLayout = new GenericLayoutNew<RedNameMonsterNpcAreaItem>((UUILayoutBase)(object)verticalLayout, OnCreateAreaItem, item);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		IReadOnlyList<RedNameArea> allAreaConfig = RedNameMonsterConfig.Instance.GetAllAreaConfig();
		List<int> list = new List<int>(allAreaConfig.Count);
		foreach (RedNameArea item2 in allAreaConfig)
		{
			RedNameArea current = item2;
			list.Add(current.Id);
		}
		NpcAreaLayout.RebuildLayoutByDataNew(list);
	}

	private void InitZoomButtons()
	{
		UUIButtonComponent button = GetButton(3);
		if (button != null)
		{
			ZoomInButton = new LongPressButton(button, (float _) =>
			{
				OnZoomIn();
			});
		}
		UUIButtonComponent button2 = GetButton(4);
		if (button2 != null)
		{
			ZoomOutButton = new LongPressButton(button2, (float _) =>
			{
				OnZoomOut();
			});
		}
	}

	private void InitNpcListSequencePlayer()
	{
		if (NpcListSeqPlayer == null)
		{
			UUIItem item = GetItem(9);
			if (item != null)
			{
				NpcListSeqPlayer = new UiSequencePlayer(item);
			}
		}
	}

	private void InitMapViewSequencePlayer()
	{
		if (MapViewSeqPlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				MapViewSeqPlayer = new UiSequencePlayer(rootItem);
			}
		}
	}

	private void ClearSequencePlayer()
	{
		NpcListSeqPlayer?.Clear();
		NpcListSeqPlayer = null;
		MapViewSeqPlayer?.Clear();
		MapViewSeqPlayer = null;
	}

	private void RefreshProgress()
	{
		int clearedPointCount = RedNameMonsterUtil.GetClearedPointCount();
		int count = RedNameMonsterConfig.Instance.GetAllMonsterConfig().Count;
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			artText.SetText(clearedPointCount.ToString());
		}
		UUIArtText? artText2 = GetArtText(7);
		if (artText2 != null)
		{
			artText2.SetText("/" + count);
		}
	}

	private void RefreshHallEntrance()
	{
		HallEntrance?.RefreshView();
		RefreshHallEntranceLevelColor();
	}

	private void RefreshHallEntranceLevelColor()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RedNameMonsterUtil.GetBossLevelAndNeedCount(RedNameMonsterUtil.GetLowestUncheckedBossId()).Level > 1;
		int[] array = new int[2] { 13, 14 };
		foreach (int name in array)
		{
			UUISprite sprite = GetSprite(name);
			if (sprite != null)
			{
				bool flag2 = flag;
				Nullable val = ((UUIItem)sprite).changeColor;
				((UUIItem)sprite).SetChangeColor(flag2, ref val);
			}
		}
	}

	private void SetHallEntranceVisible(bool visible)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void SetItemCaptionVisible(bool visible)
	{
		CaptionItem?.SetUiActive(visible);
	}

	private MarkItem? GetRedNameMarkItem(int markId)
	{
		return ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetMarkItem(EMarkType.RedNameMonster, markId);
	}

	private bool SetSelectedMonster(int monsterId, MarkItem? markItem, bool syncMapSelection = true)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			return false;
		}
		CurrentSelectedMonsterId = monsterId;
		RedNameMonster value = redNameMonsterConfig.Value;
		ExpandNpcArea(value.AreaId);
		SyncNpcSelection(monsterId);
		ShowSelectedMonsterDetail(monsterId);
		if (syncMapSelection)
		{
			if (markItem == null)
			{
				value = redNameMonsterConfig.Value;
				markItem = GetRedNameMarkItem(value.MarkId);
			}
			SelectCommonMarkItem(markItem);
		}
		return true;
	}

	public void CancelSelectedMonster()
	{
		CurrentSelectedMonsterId = 0;
		ExtraUiPanelComponent.ClearClickItem();
		DetailPanel?.HidePanel();
		SyncNpcSelection(0);
		SetHallEntranceVisible(visible: true);
		SetItemCaptionVisible(visible: true);
	}

	public void LocateAndSelectMonster(int monsterId)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 定位失败：找不到红名配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		RedNameMonster value;
		if (!SetSelectedMonster(monsterId, null))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("monsterId", monsterId);
			ref(string, object) reference = ref buffer[1];
			value = redNameMonsterConfig.Value;
			reference = ("markId", value.MarkId);
			instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 定位失败：设置选中态失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		value = redNameMonsterConfig.Value;
		int markId = value.MarkId;
		if (WorldMapModel.Instance.GetIsMarkFocal(markId, EMarkType.RedNameMonster))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("monsterId", monsterId);
			buffer2[1] = ("markId", markId);
			instance2.Info((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 红名标记已经处于聚焦状态", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		NavigateMark p = new NavigateMark
		{
			MarkId = markId,
			MarkType = EMarkType.RedNameMonster,
			Focal = true
		};
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("monsterId", monsterId);
		buffer3[1] = ("markId", markId);
		instance3.Info((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 导航到红名标记", (ReadOnlySpan<(string, object)>)buffer3);
		EventSystem.Instance.Emit(EEventName.WorldMapNavigate, p);
	}

	private void SyncNpcSelection(int selectedMonsterId)
	{
		if (NpcAreaLayout == null)
		{
			return;
		}
		foreach (RedNameMonsterNpcAreaItem layoutItem in NpcAreaLayout.GetLayoutItemList())
		{
			layoutItem.SyncSelection(selectedMonsterId);
		}
	}

	private void SelectCommonMarkItem(MarkItem? markItem)
	{
		ExtraUiPanelComponent.ClearClickItem();
		if (markItem != null)
		{
			ExtraUiPanelComponent.SetClickItem(markItem);
		}
	}

	private void ShowSelectedMonsterDetail(int monsterId)
	{
		SetHallEntranceVisible(visible: false);
		SetItemCaptionVisible(visible: false);
		DetailPanel?.ShowPanel(monsterId);
	}

	private void PlayMapViewSeq(string seqKey)
	{
		MapViewSeqPlayer?.PlaySequencePurely(seqKey);
	}

	[AsyncStateMachine(typeof(_003CPlayMapViewSeqAsync_003Ed__49))]
	private UniTask PlayMapViewSeqAsync(string seqKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMapViewSeqAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seqKey = seqKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMapViewSeqAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseMapViewAsync_003Ed__50))]
	private UniTask CloseMapViewAsync(Action? onClosed = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMapViewAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.onClosed = onClosed;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMapViewAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExpandDefaultNpcAreaIfNeeded()
	{
		if (NpcAreaLayout != null && CurrentExpandedNpcAreaId == 0)
		{
			int monsterId = ((CurrentSelectedMonsterId != 0) ? CurrentSelectedMonsterId : RedNameMonsterUtil.GetRecommendedMonsterId());
			ExpandNpcAreaByMonsterId(monsterId);
		}
	}

	private void ExpandNpcAreaByMonsterId(int monsterId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (monsterId != 0)
		{
			Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
			if (redNameMonsterConfig.HasValue)
			{
				RedNameMonster value = redNameMonsterConfig.Value;
				ExpandNpcArea(value.AreaId);
			}
		}
	}

	private void ExpandNpcArea(int areaId)
	{
		if (NpcAreaLayout == null)
		{
			return;
		}
		CurrentExpandedNpcAreaId = areaId;
		foreach (RedNameMonsterNpcAreaItem layoutItem in NpcAreaLayout.GetLayoutItemList())
		{
			layoutItem.SetExpanded(layoutItem.GetAreaId() == areaId);
		}
	}

	private UDataTable? GetDtFogToArea()
	{
		return DtFogToArea ?? (DtFogToArea = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_FogToArea.DT_FogToArea", "Ui.MapUi"));
	}

	private void ApplyFogLight()
	{
		MapTileMgr mapTileMgr = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.MapTileMgr;
		if (mapTileMgr != null)
		{
			HashSet<int> playerUnlockedFogIds = GetPlayerUnlockedFogIds();
			HashSet<int> activityAreaFogIds = GetActivityAreaFogIds();
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.UnionWith(playerUnlockedFogIds);
			hashSet.UnionWith(activityAreaFogIds);
			if (hashSet.Count == 0)
			{
				Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 活动地图迷雾点亮失败：目标迷雾集合为空，保持原迷雾状态", default(ReadOnlySpan<(string, object)>));
				return;
			}
			mapTileMgr.OpenFogSet = hashSet;
			mapTileMgr.UpdateOpenArea();
		}
	}

	private HashSet<int> GetPlayerUnlockedFogIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, bool> allUnlockedFogs = MapModel.Instance.GetAllUnlockedFogs();
		if (allUnlockedFogs == null)
		{
			return hashSet;
		}
		foreach (var (item, _) in allUnlockedFogs)
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	private HashSet<int> GetActivityAreaFogIds()
	{
		HashSet<int> result = new HashSet<int>();
		BaseMap baseMap = ExtraUiPanelComponent.WorldMapUiComponent?.Map;
		if (baseMap == null || GetDtFogToArea() == null)
		{
			return result;
		}
		int num = 0;
		int num2 = 0;
		int[] extraMarkIds = GetExtraMarkIds();
		foreach (int markId in extraMarkIds)
		{
			num++;
			if (TryGetMarkTilePosition(markId, out var tileX, out var tileY) && CollectBlockFogIds(baseMap.MapId, tileX, tileY, result))
			{
				num2++;
			}
		}
		if (num2 == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mapId", baseMap.MapId);
			buffer[1] = ("markCount", num);
			instance.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 红名区域迷雾解析失败：没有标记匹配到迷雾地块", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	private bool TryGetMarkTilePosition(int markId, out int tileX, out int tileY)
	{
		tileX = 0;
		tileY = 0;
		MarkItem markItem = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetMarkItem(EMarkType.RedNameMonster, markId);
		if (markItem == null)
		{
			return false;
		}
		ITilePosition tilePositionByUiPosition = MapUtil.GetTilePositionByUiPosition(markItem.UiPosition);
		tileX = tilePositionByUiPosition.X;
		tileY = tilePositionByUiPosition.Y;
		return true;
	}

	private bool CollectBlockFogIds(int mapId, int tileX, int tileY, HashSet<int> result)
	{
		UDataTable dtFogToArea = GetDtFogToArea();
		if (dtFogToArea == null)
		{
			return false;
		}
		S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(dtFogToArea, $"{mapId}_{tileX}_{tileY}");
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TArray<int> areaFogIDs = dataTableRow.AreaFogIDs;
		for (int i = 0; i < areaFogIDs.Num(); i++)
		{
			result.Add(areaFogIDs.Get(i));
		}
		return true;
	}

	private void OnZoomIn()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, 0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnZoomOut()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, -0.1f, EMapScaleSetType.ZoomButton);
	}

	private ILayoutItem<RedNameMonsterNpcAreaItem> OnCreateAreaItem(object rawData, UUIItem uiItem, int index)
	{
		int areaId = (int)rawData;
		RedNameMonsterNpcAreaItem redNameMonsterNpcAreaItem = new RedNameMonsterNpcAreaItem(uiItem);
		redNameMonsterNpcAreaItem.DataInit(areaId, OnSelectNpcItem, OnExpandNpcArea);
		return new LayoutItem<RedNameMonsterNpcAreaItem>
		{
			Key = index,
			Value = redNameMonsterNpcAreaItem
		};
	}

	private void OnClickClose()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Action onClosed = () =>
		{
			WorldMapController.Instance.CloseWorldMap();
		};
		UniTaskExtensions.Forget(CloseMapViewAsync(onClosed));
	}

	private void OnExpandNpcArea(int areaId, bool expand)
	{
		if (!expand)
		{
			if (CurrentExpandedNpcAreaId == areaId)
			{
				CurrentExpandedNpcAreaId = 0;
			}
		}
		else
		{
			ExpandNpcArea(areaId);
		}
	}

	private void OnSelectNpcItem(int monsterId, bool selected)
	{
		if (!selected)
		{
			if (CurrentSelectedMonsterId == monsterId)
			{
				CancelSelectedMonster();
			}
		}
		else if (CurrentSelectedMonsterId != monsterId)
		{
			LocateAndSelectMonster(monsterId);
		}
	}

	private void OnToggleNpcArea(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (flag)
		{
			ExpandDefaultNpcAreaIfNeeded();
		}
		string sequenceName = (flag ? "Show" : "Hide");
		NpcListSeqPlayer?.PlaySequencePurely(sequenceName);
	}

	private void OnDetailPanelHide()
	{
		CancelSelectedMonster();
	}

	private void OnClickDetailPanelGo(int monsterId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			Log.Instance.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 前往失败：找不到红名配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		RedNameMonster value = redNameMonsterConfig.Value;
		RedNameMonsterUtil.ReportBtnClick(ERedNameMonsterBtnType.FastTravel, value.MarkId);
		value = redNameMonsterConfig.Value;
		int teleporterId = value.TeleporterId;
		if (teleporterId <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("monsterId", monsterId);
			ref(string, object) reference = ref buffer[1];
			value = redNameMonsterConfig.Value;
			reference = ("markId", value.MarkId);
			instance.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 前往失败：红名表未配置 TeleporterId", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			UniTaskExtensions.Forget(TeleportToRedNamePointAsync(monsterId, teleporterId));
		}
	}

	[AsyncStateMachine(typeof(_003CTeleportToRedNamePointAsync_003Ed__70))]
	private UniTask TeleportToRedNamePointAsync(int monsterId, int teleporterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportToRedNamePointAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.monsterId = monsterId;
		obj.teleporterId = teleporterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportToRedNamePointAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		CancelSelectedMonster();
		return true;
	}

	public override bool OnPointerDrag(Vector2D delta)
	{
		CancelSelectedMonster();
		return true;
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem markItem)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		ClickMarkItemRetData.IsExtraUiLogic = true;
		ClickMarkItemRetData.IsNeedSelected = true;
		Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(markItem.MarkId);
		if (!monsterConfigByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 找不到 MarkId 对应的红名配置", new ReadOnlySpan<(string, object)>(("markId", (object)markItem.MarkId)));
			return ClickMarkItemRetData;
		}
		RedNameMonster value = monsterConfigByMarkId.Value;
		SetSelectedMonster(value.Id, markItem, syncMapSelection: false);
		return ClickMarkItemRetData;
	}
}
