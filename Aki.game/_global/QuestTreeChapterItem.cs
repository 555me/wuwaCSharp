using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeChapterItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextureRegion = 0;

		public const int TextRegionName = 1;

		public const int TextProgress = 2;

		public const int ToggleChapter = 3;

		public const int TextureImage = 4;

		public const int ItemAvailable = 5;

		public const int SpriteTopLine = 6;

		public const int TextName = 7;

		public const int TextureRomanNumber = 8;

		public const int ItemLock = 9;

		public const int ItemFinish = 10;

		public const int ItemInProgress = 11;

		public const int ItemTracking = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadOrRefresh_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterItem _003C_003E4__this;

		public QuestTreeChapterData data;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterItem questTreeChapterItem = _003C_003E4__this;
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
						goto IL_00f7;
					}
					questTreeChapterItem.Data = data;
					if (questTreeChapterItem.IsLoaded)
					{
						goto IL_009d;
					}
					val2 = questTreeChapterItem.CreateThenShowByResourceIdAsync("UiItem_TaskTreeMain", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadOrRefresh_003Ed__7>(ref val, ref this);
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
				questTreeChapterItem.IsLoaded = true;
				goto IL_009d;
				IL_00f7:
				val.GetResult();
				goto end_IL_000e;
				IL_009d:
				questTreeChapterItem.RefreshInfo();
				val2 = questTreeChapterItem.RefreshImages();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadOrRefresh_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00f7;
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
	private struct _003CRefreshImages_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterItem questTreeChapterItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				}
				if (questTreeChapterItem.Data != null)
				{
					UUITexture texture = questTreeChapterItem.GetTexture(0);
					UUITexture texture2 = questTreeChapterItem.GetTexture(4);
					UUITexture texture3 = questTreeChapterItem.GetTexture(8);
					List<UniTask> list = new List<UniTask> { questTreeChapterItem.SetTextureAsync(questTreeChapterItem.Data.Image, texture2) };
					QuestTreeChapter value = questTreeChapterItem.Data.Config.Value;
					list.Add(questTreeChapterItem.SetTextureAsync(value.RomanNumberImage, texture3));
					List<UniTask> list2 = list;
					value = questTreeChapterItem.Data.Config.Value;
					if (!string.IsNullOrEmpty(value.RegionImage))
					{
						value = questTreeChapterItem.Data.Config.Value;
						list2.Add(questTreeChapterItem.SetTextureAsync(value.RegionImage, texture));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshImages_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0120;
				}
				goto end_IL_000e;
				IL_0120:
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

	private QuestTreeChapterData? Data;

	private bool IsLoaded;

	private LevelSequencePlayer SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnClickToggleChapter));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		QuestTreeModel.Instance.ViewModelMain.AddOnLocatingNode(OnLocatingNode);
	}

	protected override void OnBeforeDestroy()
	{
		QuestTreeModel.Instance.ViewModelMain.RemoveOnLocatingNode(OnLocatingNode);
	}

	[AsyncStateMachine(typeof(_003CLoadOrRefresh_003Ed__7))]
	public UniTask LoadOrRefresh(QuestTreeChapterData data, UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadOrRefresh_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadOrRefresh_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshImages_003Ed__8))]
	private UniTask RefreshImages()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshImages_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshImages_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshInfo()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		QuestTreeChapter value;
		if (Data.IsUnlock)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = Data.Config.Value;
			instance.SetLocalTextNew(text, value.RegionName);
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText("???", true);
			}
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text3 = GetText(7);
		string textStringId;
		if (!Data.IsUnlock)
		{
			textStringId = "QuestTree_Hide";
		}
		else
		{
			value = Data.Config.Value;
			textStringId = value.Name;
		}
		instance2.SetLocalTextNew(text3, textStringId);
		var (value2, value3) = Data.Progress;
		GetText(2).SetText($"<color=#ffffff>{value2}</color>/{value3}", true);
		if (!Data.IsUnlock)
		{
			GetText(2).SetText("<color=#ffffff>0</color>/??", true);
		}
		GetItem(10).SetUIActive(false);
		GetItem(12).SetUIActive(Data.IsTracking);
		GetItem(11).SetUIActive(Data.IsUnlock && !Data.IsTracking);
		GetItem(9).SetUIActive(!Data.IsUnlock);
		((UUIItem)GetSprite(6)).SetUIActive(Data.IsUnlock);
		GetItem(5).SetUIActive(Data.HasAvailableQuest);
	}

	private void OnClickToggleChapter(EToggleState _)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState((EToggleState)0, false, false, false);
		if (!Data.IsUnlock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("QuestTree_ChapterIsLocked");
			return;
		}
		QuestTreeController.Instance.OpenChapterView(Data.Id, null);
		QuestTreeModel.Instance.ViewModelMain.SetShouldLocateToDefaultNode(should: false);
	}

	public int GetChapterId()
	{
		return Data?.Id ?? 0;
	}

	public UUIItem? GetToggleUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	private void OnLocatingNode(QuestTreeChapterData? data, bool tween)
	{
		if (data == Data)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)GetExtendToggle(3)).GetRootComponent();
			QuestTreeModel.Instance.ViewModelMain.LocatingHelper?.LocateToNode(rootComponent, tween);
			if (data != null && data.IsTracking)
			{
				SeqPlayer.PlayLevelSequenceByName("Jumpy");
			}
			if (Info.Instance.IsInGamepad())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(rootComponent, checkDirty: true);
			}
		}
	}
}
