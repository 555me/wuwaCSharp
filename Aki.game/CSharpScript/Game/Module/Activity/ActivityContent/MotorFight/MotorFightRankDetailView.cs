using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRankDetailView : UiViewBase
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int TextTitle = 1;

		public const int TextureRole = 2;

		public const int TextPlayerName = 3;

		public const int TextScore = 4;

		public const int TextWaveNum = 5;

		public const int TextKillNum = 6;

		public const int TextBuffGateNum = 7;

		public const int LoopScrollViewItem = 8;

		public const int ItemBase = 9;

		public const int ItemEmptyPanel = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightRankDetailView _003C_003E4__this;

		private MotorFightRankData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightRankDetailView motorFightRankDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightRankDetailView.CaptionItem = new PopupCaptionItem(motorFightRankDetailView.GetItem(0));
					motorFightRankDetailView.CaptionItem.SetCloseCallBack(motorFightRankDetailView.OnCloseBtnClick);
					_003Cdata_003E5__2 = motorFightRankDetailView.OpenParam as MotorFightRankData;
					List<UniTask> list = new List<UniTask> { motorFightRankDetailView.SetTextureAsync(_003Cdata_003E5__2.TexturePath, motorFightRankDetailView.GetTexture(2)) };
					UUIText? text = motorFightRankDetailView.GetText(3);
					if (text != null)
					{
						text.SetText(_003Cdata_003E5__2.Name, true);
					}
					UUIText? text2 = motorFightRankDetailView.GetText(4);
					if (text2 != null)
					{
						text2.SetText(_003Cdata_003E5__2.Score.ToString(), true);
					}
					UUIText? text3 = motorFightRankDetailView.GetText(5);
					if (text3 != null)
					{
						text3.SetText(_003Cdata_003E5__2.WaveNum.ToString(), true);
					}
					UUIText? text4 = motorFightRankDetailView.GetText(6);
					if (text4 != null)
					{
						text4.SetText(_003Cdata_003E5__2.KillNum.ToString(), true);
					}
					UUIText? text5 = motorFightRankDetailView.GetText(7);
					if (text5 != null)
					{
						text5.SetText(_003Cdata_003E5__2.BuffGateNum.ToString(), true);
					}
					UUILoopScrollViewComponent? loopScrollViewComponent = motorFightRankDetailView.GetLoopScrollViewComponent(8);
					AActor owner = ((UActorComponent)motorFightRankDetailView.GetItem(9)).GetOwner();
					motorFightRankDetailView.ItemLoopScrollView = new LoopScrollView<MotorFightItemSmallGrid, MotorFightItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorFightRankDetailView.CreateItem);
					list.Add(motorFightRankDetailView.ItemLoopScrollView.RefreshByDataAsync(_003Cdata_003E5__2.ItemList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				UUIItem? item = motorFightRankDetailView.GetItem(10);
				if (item != null)
				{
					item.SetUIActive(_003Cdata_003E5__2.ItemList.Count == 0);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	private LoopScrollView<MotorFightItemSmallGrid, MotorFightItemData>? ItemLoopScrollView;

	public MotorFightRankDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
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

	private MotorFightItemSmallGrid CreateItem()
	{
		return new MotorFightItemSmallGrid();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
