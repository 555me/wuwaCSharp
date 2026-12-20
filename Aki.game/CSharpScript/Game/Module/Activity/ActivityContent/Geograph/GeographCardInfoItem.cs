using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographCardInfoItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem cardRoot;

		public GeographCardInfoItem _003C_003E4__this;

		private bool _003CwasActive_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographCardInfoItem geographCardInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CwasActive_003E5__2 = cardRoot.IsUIActiveSelf();
					UniTask val = geographCardInfoItem.CreateThenShowByActorAsync(((UActorComponent)cardRoot).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindAsync_003Ed__2>(ref val2, ref this);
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
				if (!geographCardInfoItem.IsDestroyOrDestroying && ((UnrealObject)cardRoot).IsValid())
				{
					cardRoot.SetUIActive(_003CwasActive_003E5__2);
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

	public GeographCardInfoItem()
	{
		SkipDestroyActor = true;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CBindAsync_003Ed__2))]
	public UniTask BindAsync(UUIItem cardRoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardRoot = cardRoot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Refresh(0);
	}

	public void Refresh(int levelId)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		UUIText text3 = GetText(2);
		if (levelId == 0)
		{
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
			if (text2 != null)
			{
				text2.SetText(string.Empty, true);
			}
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
			return;
		}
		ActivityGeographConfig instance = ActivityGeographConfig.Instance;
		ActivityGeographModel instance2 = ActivityGeographModel.Instance;
		LguiUtil.Instance.TrySetLocalTextNew(text, instance.GetTitleTextId(levelId));
		if (instance2.IsPhotoCompleted(levelId))
		{
			LguiUtil.Instance.TrySetLocalTextNew(text2, instance.GetDialogueTextId(levelId));
		}
		else if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
		if (text3 != null)
		{
			text3.SetText(GeographCardInfo.FormatPhotoDate(instance2.GetLevel(levelId)?.PhotoTime ?? 0), true);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(instance2.IsPhotoCompleted(levelId));
		}
	}
}
