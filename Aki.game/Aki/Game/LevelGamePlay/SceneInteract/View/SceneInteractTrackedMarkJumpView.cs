using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.View;

public class SceneInteractTrackedMarkJumpView : SceneInteractPointViewBase
{
	private enum EChildType
	{
		PnlPoint,
		SprArrow
	}

	private enum EChildTypePc
	{
		PnlPoint,
		SprArrow,
		HotKeyCombine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneInteractTrackedMarkJumpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneInteractTrackedMarkJumpView sceneInteractTrackedMarkJumpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				sceneInteractTrackedMarkJumpView.RefreshPosition();
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = sceneInteractTrackedMarkJumpView.GetItem(2);
					sceneInteractTrackedMarkJumpView.KeyItem = new InputMultiKeyItem();
					UniTask val2 = sceneInteractTrackedMarkJumpView.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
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

	private InputMultiKeyItem? KeyItem;

	protected override void OnRegisterComponent()
	{
		if (Info.Instance.IsInTouch())
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 3;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		KeyItem = null;
	}

	public override void RefreshPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertWorldPositionToLguiPosition(TargetLocation.ToUeVector(false), TempVector);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(new FVector2D((float)TempVector.X, (float)TempVector.Z));
		}
	}

	public override void RefreshKeyAction(string? actionName)
	{
		ActionName = actionName;
		if (KeyItem != null)
		{
			if (string.IsNullOrEmpty(actionName))
			{
				KeyItem.SetActive(visibility: false);
				return;
			}
			KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = "跳跃"
			});
		}
	}
}
