using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionLongPressButtonCoreFix : InteractionLongPressButton
{
	private enum EChildType
	{
		Button,
		ProgressRing,
		TipsPop,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InteractionLongPressButtonCoreFix _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InteractionLongPressButtonCoreFix interactionLongPressButtonCoreFix = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				if (!interactionLongPressButtonCoreFix.IsMobile)
				{
					UUIItem item = interactionLongPressButtonCoreFix.GetItem(3);
					if (item != null)
					{
						interactionLongPressButtonCoreFix.KeyItem = new InputMultiKeyItem();
						UniTask val2 = interactionLongPressButtonCoreFix.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_009e;
					}
				}
				goto end_IL_000e;
				IL_009e:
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

	private UUITexture? ProgressRing;

	private InputMultiKeyItem? KeyItem;

	private bool IsMobile;

	protected override void OnRegisterComponent()
	{
		IsMobile = Info.Instance.IsInTouch();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem))
		};
		if (!IsMobile)
		{
			ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		}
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

	protected override void ResolveComponents()
	{
		ProgressRing = GetTexture(1);
		SetupPressButton(GetButton(0));
	}

	protected override void SetProgress(float progress)
	{
		UUITexture? progressRing = ProgressRing;
		if (progressRing != null)
		{
			progressRing.SetFillAmount(progress);
		}
	}

	protected override void RefreshKeyItem(string? actionName)
	{
		if (KeyItem != null)
		{
			KeyItem.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = (actionName ?? "通用交互")
			});
			KeyItem.SetActive(visibility: true);
		}
	}

	protected override void HideKeyItem()
	{
		KeyItem?.SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		ProgressRing = null;
		KeyItem = null;
	}
}
