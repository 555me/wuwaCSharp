using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeBuffDetailView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ItemDebuffList = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeBossChallengeBuffDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeBossChallengeBuffDetailView roguelikeBossChallengeBuffDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeBossChallengeBuffDetailView.CaptionItem = new PopupCaptionItem(roguelikeBossChallengeBuffDetailView.GetItem(0));
					roguelikeBossChallengeBuffDetailView.CaptionItem.SetCloseCallBack(roguelikeBossChallengeBuffDetailView.OnCloseClick);
					roguelikeBossChallengeBuffDetailView.DebuffListPanel = new RoguelikeBossChallengeBuffListItem();
					UniTask val = roguelikeBossChallengeBuffDetailView.DebuffListPanel.CreateByActorAsync(((UActorComponent)roguelikeBossChallengeBuffDetailView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				roguelikeBossChallengeBuffDetailView.AddChild(roguelikeBossChallengeBuffDetailView.DebuffListPanel);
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

	private RoguelikeBossChallengeBuffListItem? DebuffListPanel;

	public RoguelikeBossChallengeBuffDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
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

	protected override void OnStart()
	{
		InitBuffData();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		DebuffListPanel = null;
	}

	private void InitBuffData()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int[] array = (int[])OpenParam;
		int num = array[0];
		int num2 = array[1];
		if (num == 0)
		{
			return;
		}
		Nullable val = RoguelikeConfig.Instance?.GetRogueTowerConfig(num);
		if (!val.HasValue)
		{
			return;
		}
		RogueTower value = val.Value;
		int[] obj = value.Buffs() ?? Array.Empty<int>();
		HashSet<int> hashSet = new HashSet<int>();
		List<RoguelikeBossChallengeBuffData> list = new List<RoguelikeBossChallengeBuffData>();
		int[] array2 = obj;
		foreach (int num3 in array2)
		{
			if (num3 != 0 && !hashSet.Contains(num3))
			{
				hashSet.Add(num3);
				RoguelikeBossChallengeBuffData roguelikeBossChallengeBuffData = new RoguelikeBossChallengeBuffData();
				roguelikeBossChallengeBuffData.Id = num3;
				roguelikeBossChallengeBuffData.IsActive = num3 == num2;
				roguelikeBossChallengeBuffData.DescMode = EDescModel.DETAIL;
				list.Add(roguelikeBossChallengeBuffData);
			}
		}
		DebuffListPanel?.RefreshBuffList(list);
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
