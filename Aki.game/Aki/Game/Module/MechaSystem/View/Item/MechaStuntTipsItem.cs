using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaStuntTipsItem : UiPanelBase
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int TxtType = 1;

		public const int TexVideo = 2;

		public const int ScrollViewInfo = 3;

		public const int PnCondition = 4;

		public const int TxtCondition = 5;

		public const int TxtDescription = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaStuntTipsItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaStuntTipsItem mechaStuntTipsItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaStuntTipsItem.MediaPlayer = new MediaPlayer(mechaStuntTipsItem.TexVideo);
					UniTask val = mechaStuntTipsItem.MediaPlayer.ApplyRectClipVideoMaterialAsync();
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

	private const string VIDEO_NAME = "MechaStuntTipsPreviewVideo";

	private MediaPlayer MediaPlayer;

	private UUIText TxtName => GetText(0);

	private UUIText TxtType => GetText(1);

	private UUITexture TexVideo => GetTexture(2);

	private UUIScrollViewWithScrollbarComponent ScrollViewInfo => GetScrollViewWithScrollbar(3);

	private UUIItem PnCondition => GetItem(4);

	private UUIText TxtCondition => GetText(5);

	private UUIText TxtDescription => GetText(6);

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeDestroy()
	{
		if (MediaPlayer != null)
		{
			MediaPlayer.Clear();
			MediaPlayer = null;
		}
	}

	public void Refresh(MechaStuntItemGridData? data)
	{
		LguiUtil instance = LguiUtil.Instance;
		var (text, text2, text3, text4, text5) = data?.GetMechaStuntTipsItemInfo() ?? (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		if (!string.IsNullOrWhiteSpace(text))
		{
			instance.SetLocalTextNew(TxtName, text);
		}
		else
		{
			TxtName.SetText(string.Empty, true);
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			instance.SetLocalTextNew(TxtType, text2);
		}
		else
		{
			TxtType.SetText(string.Empty, true);
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			MediaPlayer.PlayVideo("MechaStuntTipsPreviewVideo", text3, isLooping: true);
		}
		else
		{
			MediaPlayer.StopVideo("MechaStuntTipsPreviewVideo");
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			PnCondition.SetUIActive(true);
			instance.SetLocalTextNew(TxtCondition, text5);
		}
		else
		{
			PnCondition.SetUIActive(false);
		}
		if (!string.IsNullOrWhiteSpace(text4))
		{
			instance.SetLocalTextNew(TxtDescription, text4);
		}
		else
		{
			TxtDescription.SetText(string.Empty, true);
		}
	}
}
