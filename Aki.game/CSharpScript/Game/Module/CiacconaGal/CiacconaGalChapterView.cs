using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterView : UiViewBase
{
	private class EComponentDefine
	{
		public const int BtnMask = 0;

		public const int ItemCaption = 1;

		public const int TextureChapterBg = 2;

		public const int ItemResultOrInitPanel = 3;

		public const int ItemRestartPanel = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalChapterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalChapterView CS_0024_003C_003E8__locals27 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d1;
					}
					CS_0024_003C_003E8__locals27.ChapterData = CS_0024_003C_003E8__locals27.OpenParam as CiacconaGalChapterData;
					CS_0024_003C_003E8__locals27.SetTextureByPath(CS_0024_003C_003E8__locals27.ChapterData.ImageLargePath, CS_0024_003C_003E8__locals27.GetTexture(2));
					CS_0024_003C_003E8__locals27.ResultOrInitPanel = new CiacconaGalChapterResultOrInitPanel(CS_0024_003C_003E8__locals27.ChapterData, CS_0024_003C_003E8__locals27.OnResultOrInitPanelBtnClick);
					CS_0024_003C_003E8__locals27.RestartPanel = new CiacconaGalChapterRestartPanel(CS_0024_003C_003E8__locals27.ChapterData);
					CS_0024_003C_003E8__locals27.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals27.CiacconaTitleItem = new CiacconaTitleInspirationItem(CiacconaGalModel.Instance.ActivityData);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals27.ResultOrInitPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals27.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals27.RestartPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals27.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals27.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals27.GetItem(1)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = CS_0024_003C_003E8__locals27.CiacconaTitleItem.CreateThenShowByResourceIdAsync("PnlTimeInfo", CS_0024_003C_003E8__locals27.Caption.GetToggleRootItem());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_01d1;
				IL_01d1:
				val.GetResult();
				CS_0024_003C_003E8__locals27.ResultOrInitPanel.SetActive(visibility: true);
				CS_0024_003C_003E8__locals27.RestartPanel.SetActive(visibility: false);
				CS_0024_003C_003E8__locals27.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals27.CloseMe();
				});
				string textId = CiacconaGalTextConfig.GetTextId(1001);
				CS_0024_003C_003E8__locals27.Caption.SetTitleByTextIdAndArgNew(textId);
				CS_0024_003C_003E8__locals27.SeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals27.RootItem);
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

	private CiacconaGalChapterData? ChapterData;

	private CiacconaGalChapterResultOrInitPanel? ResultOrInitPanel;

	private CiacconaGalChapterRestartPanel? RestartPanel;

	private PopupCaptionItem? Caption;

	private CiacconaTitleInspirationItem? CiacconaTitleItem;

	private LevelSequencePlayer? SeqPlayer;

	public CiacconaGalChapterView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnResultOrInitPanelBtnClick()
	{
		if (ChapterData.IsFinished)
		{
			SeqPlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			CiacconaGalController.Instance.OpenGalViewByChapterId(ChapterData.Id, EUiViewName.CiacconaGalChapterView);
		}
	}
}
