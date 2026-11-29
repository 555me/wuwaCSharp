using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.NewWorld.Player.Define;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.View;

public sealed class DefaultSceneInteractPointViewProvider : ISceneInteractPointViewProvider, IStaticVariableResetter
{
	private sealed class SceneInteractPointViewCreateInfo
	{
		public required string ResourceId;

		public required Func<SceneInteractPointViewBase> CreateView;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateViewAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESceneInteractType interactType;

		public DefaultSceneInteractPointViewProvider _003C_003E4__this;

		private SceneInteractPointViewCreateInfo _003CcreateInfo_003E5__2;

		private int _003Cversion_003E5__3;

		private SceneInteractPointViewBase _003Cview_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DefaultSceneInteractPointViewProvider defaultSceneInteractPointViewProvider = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00d1;
				}
				UUIItem battleViewUnit = default;
				if (ViewCreateInfos != null)
				{
					_003CcreateInfo_003E5__2 = ViewCreateInfos.GetValueOrDefault(interactType) ?? ViewCreateInfos[ESceneInteractType.None];
					Vector val = defaultSceneInteractPointViewProvider.CurrentPoint?.GetLocation();
					if (val != null)
					{
						defaultSceneInteractPointViewProvider.IsViewLoading = true;
						_003Cversion_003E5__3 = ++defaultSceneInteractPointViewProvider.ViewVersion;
						_003Cview_003E5__4 = _003CcreateInfo_003E5__2.CreateView();
						_003Cview_003E5__4.UpdateTargetLocation(val);
						PlayerSceneInteractDefine.TryGetSceneInteractActionName(interactType, defaultSceneInteractPointViewProvider.PlayerInteractType, out string actionName);
						_003Cview_003E5__4.RefreshKeyAction(actionName);
						battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
						goto IL_00d1;
					}
				}
				goto end_IL_000e;
				IL_00d1:
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = _003Cview_003E5__4.CreateThenShowByResourceIdAsync(_003CcreateInfo_003E5__2.ResourceId, battleViewUnit, usePool: true);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateViewAsync_003Ed__11>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				catch (Exception ex)
				{
					_003Cview_003E5__4.Destroy();
					if (_003Cversion_003E5__3 == defaultSceneInteractPointViewProvider.ViewVersion)
					{
						defaultSceneInteractPointViewProvider.IsViewLoading = false;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("InteractType", interactType);
					buffer[1] = ("ResourceId", _003CcreateInfo_003E5__2.ResourceId);
					buffer[2] = ("Error", ex.Message);
					instance.Error((ELogModule)17, (ELogAuthor)27, "场景交互点View创建失败", (ReadOnlySpan<(string, object)>)buffer);
					goto end_IL_000e;
				}
				if (_003Cversion_003E5__3 != defaultSceneInteractPointViewProvider.ViewVersion || defaultSceneInteractPointViewProvider.CurrentType != interactType)
				{
					_003Cview_003E5__4.Destroy();
				}
				else
				{
					defaultSceneInteractPointViewProvider.IsViewLoading = false;
					defaultSceneInteractPointViewProvider.View = _003Cview_003E5__4;
					defaultSceneInteractPointViewProvider.RefreshView();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcreateInfo_003E5__2 = null;
				_003Cview_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcreateInfo_003E5__2 = null;
			_003Cview_003E5__4 = null;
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

	private static Dictionary<ESceneInteractType, SceneInteractPointViewCreateInfo>? ViewCreateInfos;

	private SceneInteractPointViewBase? View;

	private ISceneInteractPoint? CurrentPoint;

	private ESceneInteractType? CurrentType;

	private EPlayerInteractType PlayerInteractType;

	private int ViewVersion;

	private bool IsViewLoading;

	static DefaultSceneInteractPointViewProvider()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void UpdateBestPoint(ISceneInteractPoint point, EPlayerInteractType playerInteractType)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ESceneInteractType interactType = point.GetInteractType();
		bool flag = CurrentType != interactType;
		CurrentPoint = point;
		PlayerInteractType = playerInteractType;
		if (flag)
		{
			ResetView();
			CurrentType = interactType;
		}
		if (View == null && !IsViewLoading)
		{
			UniTaskExtensions.Forget(CreateViewAsync(interactType));
		}
		else
		{
			RefreshView();
		}
	}

	public void ClearBestPoint()
	{
		CurrentPoint = null;
		CurrentType = null;
		PlayerInteractType = EPlayerInteractType.None;
		ResetView();
	}

	[AsyncStateMachine(typeof(_003CCreateViewAsync_003Ed__11))]
	private UniTask CreateViewAsync(ESceneInteractType interactType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateViewAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.interactType = interactType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateViewAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		Vector val = CurrentPoint?.GetLocation();
		if (View != null && val != null && CurrentType.HasValue)
		{
			View.UpdateTargetLocation(val);
			View.RefreshPosition();
			PlayerSceneInteractDefine.TryGetSceneInteractActionName(CurrentType.Value, PlayerInteractType, out string actionName);
			View.RefreshKeyAction(actionName);
		}
	}

	private void ResetView()
	{
		ViewVersion++;
		IsViewLoading = false;
		View?.Destroy();
		View = null;
	}

	public static void CreateStaticDefaultValue()
	{
		ViewCreateInfos = new Dictionary<ESceneInteractType, SceneInteractPointViewCreateInfo>
		{
			[ESceneInteractType.None] = new SceneInteractPointViewCreateInfo
			{
				ResourceId = "UiItem_Gousuo",
				CreateView = () => new SceneInteractPointView()
			},
			[ESceneInteractType.FoxJumping] = new SceneInteractPointViewCreateInfo
			{
				ResourceId = "UiItem_TrackedMarkJump",
				CreateView = () => new SceneInteractTrackedMarkJumpView()
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		ViewCreateInfos = null;
	}
}
