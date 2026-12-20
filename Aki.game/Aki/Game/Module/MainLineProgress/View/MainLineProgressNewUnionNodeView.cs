using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressNewUnionNodeView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		Caption,
		Content,
		PnlPlot,
		TxtContent,
		PnlLock,
		TxtTitle,
		TxtPercent,
		BtnArrowLF,
		BtnArrowRT,
		PhotoItem,
		PnlNor,
		PnlSv
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionNodeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionNodeView mainLineProgressNewUnionNodeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainLineProgressNewUnionNodeView.CaptionItem = new PopupCaptionItem(mainLineProgressNewUnionNodeView.GetItem(0));
					mainLineProgressNewUnionNodeView.CaptionItem.SetCloseCallBack(mainLineProgressNewUnionNodeView.OnClose);
					mainLineProgressNewUnionNodeView.CaptionItem.SetHelpBtnActive(state: false);
					UUIItem? item = mainLineProgressNewUnionNodeView.GetItem(9);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					mainLineProgressNewUnionNodeView.ChapterId = ((mainLineProgressNewUnionNodeView.OpenParam is int num2) ? num2 : 0);
					UniTask val = mainLineProgressNewUnionNodeView.RefreshViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
	private struct _003CPlayUnlockAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionNodeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionNodeView mainLineProgressNewUnionNodeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				}
				UniTask val2;
				if (mainLineProgressNewUnionNodeView.UnlockPhotoItems.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<MainLineProgressListPhotoItem>.Enumerator enumerator = mainLineProgressNewUnionNodeView.UnlockPhotoItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MainLineProgressListPhotoItem current = enumerator.Current;
							list.Add(current.PlayUnlockSequenceAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					mainLineProgressNewUnionNodeView.UnlockPhotoItems.Clear();
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00da;
				}
				goto end_IL_000e;
				IL_00da:
				val.GetResult();
				if (mainLineProgressNewUnionNodeView.WaitChapterUnlock)
				{
					mainLineProgressNewUnionNodeView.WaitChapterUnlock = false;
					UUIItem? item = mainLineProgressNewUnionNodeView.GetItem(10);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					val2 = mainLineProgressNewUnionNodeView.PlaySequenceAsync("UnlockB");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0172;
				}
				goto end_IL_000e;
				IL_0172:
				val.GetResult();
				UUIItem? item2 = mainLineProgressNewUnionNodeView.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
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
	private struct _003CRefreshPhotosAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionNodeView _003C_003E4__this;

		public IReadOnlyList<int> nodeIds;

		private UUIItem _003Ctemplate_003E5__2;

		private UUIItem _003Ccontent_003E5__3;

		private float _003CcontentWidth_003E5__4;

		private int _003CitemCount_003E5__5;

		private int _003Cindex_003E5__6;

		private MainLineProgressListPhotoItem _003CnewItem_003E5__7;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionNodeView mainLineProgressNewUnionNodeView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ctemplate_003E5__2 = mainLineProgressNewUnionNodeView.GetItem(9);
					_003Ccontent_003E5__3 = mainLineProgressNewUnionNodeView.GetItem(1);
					_003CcontentWidth_003E5__4 = 0f;
					mainLineProgressNewUnionNodeView.UnlockPhotoItems.Clear();
					_003CitemCount_003E5__5 = Math.Max(nodeIds.Count, mainLineProgressNewUnionNodeView.PhotoItems.Count);
					_003Cindex_003E5__6 = 0;
					goto IL_0207;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0125;
				IL_0144:
				MainLineProgressListPhotoItem mainLineProgressListPhotoItem = mainLineProgressNewUnionNodeView.PhotoItems[_003Cindex_003E5__6];
				if (_003Cindex_003E5__6 < nodeIds.Count)
				{
					mainLineProgressListPhotoItem.SetPosition(_003Cindex_003E5__6);
					bool flag = MainLineProgressModel.Instance.HasPhotoRedDot(nodeIds[_003Cindex_003E5__6]);
					mainLineProgressListPhotoItem.Refresh(mainLineProgressNewUnionNodeView.CreatePhotoData(nodeIds[_003Cindex_003E5__6]), flag);
					if (flag)
					{
						mainLineProgressNewUnionNodeView.UnlockPhotoItems.Add(mainLineProgressListPhotoItem);
					}
					UUIItem rootItem = mainLineProgressListPhotoItem.GetRootItem();
					_003CcontentWidth_003E5__4 = Math.Max(_003CcontentWidth_003E5__4, rootItem.GetAnchorOffsetX() + rootItem.GetWidth());
				}
				mainLineProgressListPhotoItem.SetUiActive(visibility: false);
				_003Cindex_003E5__6++;
				goto IL_0207;
				IL_0125:
				val.GetResult();
				mainLineProgressNewUnionNodeView.PhotoItems.Add(_003CnewItem_003E5__7);
				_003CnewItem_003E5__7 = null;
				goto IL_0144;
				IL_0207:
				if (_003Cindex_003E5__6 < _003CitemCount_003E5__5)
				{
					if (_003Cindex_003E5__6 >= mainLineProgressNewUnionNodeView.PhotoItems.Count)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(_003Ctemplate_003E5__2, (USceneComponent?)(object)_003Ccontent_003E5__3);
						_003CnewItem_003E5__7 = new MainLineProgressListPhotoItem
						{
							OnClickPhoto = mainLineProgressNewUnionNodeView.OnClickPhoto
						};
						UniTask val3 = _003CnewItem_003E5__7.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPhotosAsync_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_0125;
					}
					goto IL_0144;
				}
				mainLineProgressNewUnionNodeView.PhotoCount = nodeIds.Count;
				_003Ccontent_003E5__3.SetWidth(_003CcontentWidth_003E5__4 + 50f);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemplate_003E5__2 = null;
				_003Ccontent_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemplate_003E5__2 = null;
			_003Ccontent_003E5__3 = null;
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
	private struct _003CRefreshViewAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionNodeView _003C_003E4__this;

		private Nullable _003CchapterConfig_003E5__2;

		private bool _003Ccompleted_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionNodeView mainLineProgressNewUnionNodeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				_003CchapterConfig_003E5__2 = MainLineProgressConfig.Instance.GetChapterById(mainLineProgressNewUnionNodeView.ChapterId);
				MainLineQuest val2;
				if (_003CchapterConfig_003E5__2.HasValue)
				{
					MainLineProgressConfig instance = MainLineProgressConfig.Instance;
					val2 = _003CchapterConfig_003E5__2.Value;
					Nullable regionById = instance.GetRegionById(val2.RegionId);
					if (regionById.HasValue)
					{
						PopupCaptionItem? captionItem = mainLineProgressNewUnionNodeView.CaptionItem;
						if (captionItem != null)
						{
							MainLineRegion value = regionById.Value;
							captionItem.SetTitleLocalText(value.RegionName);
						}
						int[] nodeIds = (mainLineProgressNewUnionNodeView.NodeIds = MainLineProgressConfig.Instance.GetChapterNodeIds(mainLineProgressNewUnionNodeView.ChapterId));
						mainLineProgressNewUnionNodeView.AutoScrollPhotoIndex = MainLineProgressModel.Instance.GetAutoScrollPhotoIndex(nodeIds);
						(int, int) chapterProgress = MainLineProgressModel.Instance.GetChapterProgress(mainLineProgressNewUnionNodeView.ChapterId);
						_003Ccompleted_003E5__3 = MainLineProgressModel.Instance.IsMainChapterFinished(mainLineProgressNewUnionNodeView.ChapterId);
						UUIText text = mainLineProgressNewUnionNodeView.GetText(6);
						if (text != null)
						{
							((UUIItem)text).SetColor(FColor.FromHex("#c6c1b6"));
						}
						LguiUtil.Instance.SetLocalTextNew(text, "TraveLogue_10004_text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
						{
							$"<color={"#fff6c2"}>{chapterProgress.Item1}</color>",
							chapterProgress.Item2
						}));
						UUIText text2 = mainLineProgressNewUnionNodeView.GetText(5);
						LguiUtil instance2 = LguiUtil.Instance;
						val2 = _003CchapterConfig_003E5__2.Value;
						instance2.SetLocalTextNew(text2, val2.Title);
						if (_003Ccompleted_003E5__3)
						{
							LguiUtil instance3 = LguiUtil.Instance;
							UUIText? text3 = mainLineProgressNewUnionNodeView.GetText(3);
							val2 = _003CchapterConfig_003E5__2.Value;
							instance3.SetLocalTextNew(text3, val2.SummaryText);
						}
						UniTask val3 = mainLineProgressNewUnionNodeView.RefreshPhotosAsync(nodeIds);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_0232;
					}
				}
				goto end_IL_000e;
				IL_0232:
				val.GetResult();
				mainLineProgressNewUnionNodeView.WaitChapterUnlock = _003Ccompleted_003E5__3 && mainLineProgressNewUnionNodeView.UnlockPhotoItems.Count > 0;
				bool flag = _003Ccompleted_003E5__3 && !mainLineProgressNewUnionNodeView.WaitChapterUnlock;
				UUIItem? item = mainLineProgressNewUnionNodeView.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(!flag);
				}
				UUIItem? item2 = mainLineProgressNewUnionNodeView.GetItem(10);
				if (item2 != null)
				{
					item2.SetUIActive(flag);
				}
				MainLineProgressConfig instance4 = MainLineProgressConfig.Instance;
				val2 = _003CchapterConfig_003E5__2.Value;
				IReadOnlyList<MainLineQuest> chaptersByRegionId = instance4.GetChaptersByRegionId(val2.RegionId);
				int num2 = -1;
				for (int i = 0; i < chaptersByRegionId.Count; i++)
				{
					val2 = chaptersByRegionId[i];
					if (val2.Id == mainLineProgressNewUnionNodeView.ChapterId)
					{
						num2 = i;
						break;
					}
				}
				mainLineProgressNewUnionNodeView.SetArrows(num2 > 0, num2 >= 0 && num2 + 1 < chaptersByRegionId.Count);
				MainLineProgressController.Instance.MarkChapterRedDotRead(mainLineProgressNewUnionNodeView.ChapterId);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchapterConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchapterConfig_003E5__2 = null;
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
	private struct _003CSwitchChapterAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionNodeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionNodeView mainLineProgressNewUnionNodeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mainLineProgressNewUnionNodeView.RefreshViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchChapterAsync_003Ed__26>(ref val2, ref this);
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
				mainLineProgressNewUnionNodeView.PlayPhotoEntrance();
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

	private const string ProgressTotalColor = "#c6c1b6";

	private const string ProgressFinishedColor = "#fff6c2";

	private PopupCaptionItem? CaptionItem;

	private UUIInturnAnimController? InturnAnimController;

	private readonly List<MainLineProgressListPhotoItem> PhotoItems = new List<MainLineProgressListPhotoItem>();

	private readonly List<MainLineProgressListPhotoItem> UnlockPhotoItems = new List<MainLineProgressListPhotoItem>();

	private int ChapterId;

	private int[] NodeIds = Array.Empty<int>();

	private int PhotoCount;

	private int AutoScrollPhotoIndex = -1;

	private bool WaitChapterUnlock;

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnPreviousChapter));
		num++;
		span2[num] = (8, new Action(OnNextChapter));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		AudioSystem.Instance.SetState("music_zhuxian_jindu", "xlb_incomplete", true);
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		InturnAnimController = (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
		UUIInturnAnimController? inturnAnimController = InturnAnimController;
		if (inturnAnimController != null)
		{
			inturnAnimController.OnFinish.Bind((Action)(() =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(PlayUnlockAsync());
			}));
		}
		PlayPhotoEntrance();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
	}

	protected override void OnBeforeDestroy()
	{
		UUIInturnAnimController? inturnAnimController = InturnAnimController;
		if (inturnAnimController != null)
		{
			((FScriptDelegate)inturnAnimController.OnFinish).Unbind();
		}
		ClearPhotos();
	}

	private void OnNavigationFocusChanged()
	{
		if (PhotoCount <= 0 || PhotoItems.Count < PhotoCount)
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(11);
		if (scrollViewWithScrollbar == null || ((UUIScrollViewComponent)scrollViewWithScrollbar).CheckContentUnderSize())
		{
			return;
		}
		TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		AActor owner = ((currentNavigationFocusListener != null) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
		for (int i = 0; i < PhotoCount; i++)
		{
			if (PhotoItems[i].IsFocusOwner(owner))
			{
				MainLineProgressController.Instance.ScrollPhotoIntoSafeArea(scrollViewWithScrollbar, PhotoItems[i].GetRootItem());
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshViewAsync_003Ed__21))]
	private UniTask RefreshViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshViewAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshViewAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshPhotosAsync_003Ed__22))]
	private UniTask RefreshPhotosAsync(IReadOnlyList<int> nodeIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPhotosAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nodeIds = nodeIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPhotosAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayPhotoEntrance()
	{
		for (int i = 0; i < PhotoCount; i++)
		{
			PhotoItems[i].SetUiActive(visibility: true);
		}
		TryAutoScrollPhoto();
		UUIInturnAnimController? inturnAnimController = InturnAnimController;
		if (inturnAnimController != null)
		{
			inturnAnimController.Play("", -1, false);
		}
	}

	private void TryAutoScrollPhoto()
	{
		if (AutoScrollPhotoIndex < 0 || AutoScrollPhotoIndex >= PhotoCount)
		{
			return;
		}
		if (Info.Instance.IsInGamepad())
		{
			int index = ((UnlockPhotoItems.Count > 0) ? AutoScrollPhotoIndex : 0);
			UUIItem focusItem = PhotoItems[index].GetFocusItem();
			if (focusItem != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(focusItem, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(11);
		float? num;
		if (scrollViewWithScrollbar == null)
		{
			num = null;
		}
		else
		{
			AUIBaseActor viewport = scrollViewWithScrollbar.GetViewport();
			if (viewport == null)
			{
				num = null;
			}
			else
			{
				UUIItem uIItem = viewport.GetUIItem();
				num = ((uIItem != null) ? new float?(uIItem.GetWidth()) : ((float?)null));
			}
		}
		float? num2 = num;
		float valueOrDefault = num2.GetValueOrDefault();
		UUIItem rootItem = PhotoItems[AutoScrollPhotoIndex].GetRootItem();
		if (!(rootItem.GetAnchorOffsetX() + rootItem.GetWidth() <= valueOrDefault))
		{
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).StopMovement();
			}
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollToLeftLater(rootItem, false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__25))]
	private UniTask PlayUnlockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchChapterAsync_003Ed__26))]
	private UniTask SwitchChapterAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchChapterAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchChapterAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearPhotos()
	{
		foreach (MainLineProgressListPhotoItem photoItem in PhotoItems)
		{
			photoItem.Destroy();
		}
		PhotoItems.Clear();
	}

	private MainLineProgressListPhotoItemData CreatePhotoData(int nodeId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable nodeConfig = MainLineProgressConfig.Instance.GetNodeConfig(nodeId);
		if (!nodeConfig.HasValue)
		{
			return new MainLineProgressListPhotoItemData();
		}
		if (!MainLineProgressModel.Instance.IsNodeFinished(nodeId))
		{
			return new MainLineProgressListPhotoItemData
			{
				State = EMainLineProgressPhotoState.Locked
			};
		}
		string nodeTexturePath = MainLineProgressConfig.Instance.GetNodeTexturePath(nodeId, PlayerInfoModel.Instance.GetPlayerGender());
		MainLineProgressListPhotoItemData mainLineProgressListPhotoItemData = new MainLineProgressListPhotoItemData
		{
			State = EMainLineProgressPhotoState.Unlocked
		};
		PhotographHandBook value = nodeConfig.Value;
		mainLineProgressListPhotoItemData.Name = value.Name;
		mainLineProgressListPhotoItemData.TexturePath = nodeTexturePath;
		return mainLineProgressListPhotoItemData;
	}

	private void SetArrows(bool previous, bool next)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(previous);
			}
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(next);
			}
		}
	}

	private void OnClose()
	{
		CloseMe();
	}

	private void OnClickPhoto(int index)
	{
		MainLineProgressController.Instance.OpenPhotoView(NodeIds, index);
	}

	private void OnPreviousChapter()
	{
		SwitchChapter(-1);
	}

	private void OnNextChapter()
	{
		SwitchChapter(1);
	}

	private void SwitchChapter(int offset)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = MainLineProgressConfig.Instance.GetChapterById(ChapterId);
		if (!chapterById.HasValue)
		{
			return;
		}
		MainLineProgressConfig instance = MainLineProgressConfig.Instance;
		MainLineQuest val = chapterById.Value;
		IReadOnlyList<MainLineQuest> chaptersByRegionId = instance.GetChaptersByRegionId(val.RegionId);
		for (int i = 0; i < chaptersByRegionId.Count; i++)
		{
			val = chaptersByRegionId[i];
			if (val.Id == ChapterId)
			{
				int num = i + offset;
				if (num >= 0 && num < chaptersByRegionId.Count)
				{
					val = chaptersByRegionId[num];
					ChapterId = val.Id;
					MainLineProgressController.Instance.LogReportChapterEnter(ChapterId);
					UniTaskExtensions.Forget(SwitchChapterAsync());
				}
				break;
			}
		}
	}
}
