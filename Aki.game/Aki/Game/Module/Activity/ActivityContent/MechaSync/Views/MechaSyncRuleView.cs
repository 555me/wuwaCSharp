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

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncRuleView : UiViewBase
{
	private sealed class MechaSyncRuleLinkBarItem : UiPanelBase
	{
		private enum EChildType
		{
			SprRoleNone = 5,
			SprRoleBar = 6,
			SprRoleFemaleNone = 19,
			SprRoleFemaleBar = 20
		}

		protected override void OnRegisterComponent()
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (5, typeof(UUISprite));
			num2++;
			span[num2] = (6, typeof(UUISprite));
			num2++;
			span[num2] = (19, typeof(UUISprite));
			num2++;
			span[num2] = (20, typeof(UUISprite));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(flag);
			}
			UUISprite? sprite2 = GetSprite(6);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(flag);
			}
			UUISprite? sprite3 = GetSprite(19);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(!flag);
			}
			UUISprite? sprite4 = GetSprite(20);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetUIActive(!flag);
			}
		}
	}

	private readonly record struct TipsFromProfile
	{
		public bool ShowTabLayout { get; init; }

		public bool ShowSimpleDesc { get; init; }

		public bool HasLevelSyncEffect { get; init; }

		public ETabPage DefaultTab { get; init; }
	}

	private readonly record struct DescRow
	{
		public UUIItem Ui { get; init; }

		public MechaSyncLevelDetailDescItem Item { get; init; }

		public string? FullKey { get; init; }

		public string? SimpleKey { get; init; }

		public float Alpha { get; init; }
	}

	private enum EComponents
	{
		ItemCaption,
		PnlSimpleDesc,
		TogSimpleDesc,
		TogLevelDetail,
		TogSyncDetail,
		ScrollLevelDetail,
		ScrollSyncDetail,
		PnlWarning,
		TextWarning,
		TextCurLevel,
		LayoutSyncLevel,
		ItemSyncLevel,
		LayoutLevelDetail,
		ItemSyncDetail,
		TextSyncDetail1,
		TextSyncDetail2,
		TextSyncDetail3,
		TextSyncDetail4,
		PnlTogLayout,
		ItemLinkBar01,
		ItemLinkBar02,
		PnlMale,
		PnlFemale
	}

	private enum ETabPage
	{
		LevelSyncEffect,
		SyncMechanism
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRuleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRuleView mechaSyncRuleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncRuleView.CaptionItem = new PopupCaptionItem();
					UniTask val = mechaSyncRuleView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaSyncRuleView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionItem_003Ed__24>(ref val2, ref this);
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
				mechaSyncRuleView.CaptionItem.SetCloseCallBack(mechaSyncRuleView.OnClickClose);
				mechaSyncRuleView.CaptionItem.SetHelpBtnActive(state: false);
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
	private struct _003CCreateLevelDetailListAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRuleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRuleView mechaSyncRuleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ef;
				}
				Nullable levelConfig = mechaSyncRuleView.GetLevelConfig();
				if (levelConfig.HasValue)
				{
					UUIItem item = mechaSyncRuleView.GetItem(13);
					UUIItem item2 = mechaSyncRuleView.GetItem(12);
					if (item != null && item2 != null)
					{
						item.SetUIActive(false);
						List<UniTask> list = new List<UniTask>();
						MechaSyncLevels value = levelConfig.Value;
						int detailDescLength = value.DetailDescLength;
						value = levelConfig.Value;
						int num2 = Math.Max(detailDescLength, value.DetailSimpleDescLength);
						for (int i = 0; i < num2; i++)
						{
							int num3 = i;
							value = levelConfig.Value;
							object obj;
							if (num3 >= value.DetailDescLength)
							{
								obj = null;
							}
							else
							{
								value = levelConfig.Value;
								obj = value.DetailDesc(i);
							}
							string text = (string)obj;
							int num4 = i;
							value = levelConfig.Value;
							object obj2;
							if (num4 >= value.DetailSimpleDescLength)
							{
								obj2 = null;
							}
							else
							{
								value = levelConfig.Value;
								obj2 = value.DetailSimpleDesc(i);
							}
							string text2 = (string)obj2;
							if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
							{
								UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
								val2.SetUIActive(true);
								MechaSyncLevelDetailDescItem mechaSyncLevelDetailDescItem = new MechaSyncLevelDetailDescItem();
								mechaSyncLevelDetailDescItem.SetTextKey(mechaSyncRuleView.IsSimpleDesc ? text2 : text);
								mechaSyncRuleView.LevelDetailRows.Add(new DescRow
								{
									Ui = val2,
									Item = mechaSyncLevelDetailDescItem,
									FullKey = text,
									SimpleKey = text2,
									Alpha = -1f
								});
								list.Add(mechaSyncLevelDetailDescItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
							}
						}
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLevelDetailListAsync_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_01ef;
					}
				}
				goto end_IL_000e;
				IL_01ef:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLinkBarItemsAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRuleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRuleView mechaSyncRuleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncRuleView.LinkBarItem01 = new MechaSyncRuleLinkBarItem();
					mechaSyncRuleView.LinkBarItem02 = new MechaSyncRuleLinkBarItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mechaSyncRuleView.LinkBarItem01.CreateThenShowByActorAsync(((UActorComponent)mechaSyncRuleView.GetItem(19)).GetOwner()),
						mechaSyncRuleView.LinkBarItem02.CreateThenShowByActorAsync(((UActorComponent)mechaSyncRuleView.GetItem(20)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLinkBarItemsAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CCreateSyncLevelListAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRuleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRuleView mechaSyncRuleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f5;
				}
				Nullable levelConfig = mechaSyncRuleView.GetLevelConfig();
				if (levelConfig.HasValue)
				{
					UUIItem item = mechaSyncRuleView.GetItem(11);
					UUIItem item2 = mechaSyncRuleView.GetItem(10);
					if (item != null && item2 != null)
					{
						item.SetUIActive(false);
						List<UniTask> list = new List<UniTask>();
						MechaSyncLevels value = levelConfig.Value;
						int syncBuffDescLength = value.SyncBuffDescLength;
						value = levelConfig.Value;
						int num2 = Math.Max(syncBuffDescLength, value.SyncBuffSimpleDescLength);
						for (int i = 0; i < num2; i++)
						{
							int num3 = i;
							value = levelConfig.Value;
							object obj;
							if (num3 >= value.SyncBuffDescLength)
							{
								obj = null;
							}
							else
							{
								value = levelConfig.Value;
								obj = value.SyncBuffDesc(i);
							}
							string text = (string)obj;
							int num4 = i;
							value = levelConfig.Value;
							object obj2;
							if (num4 >= value.SyncBuffSimpleDescLength)
							{
								obj2 = null;
							}
							else
							{
								value = levelConfig.Value;
								obj2 = value.SyncBuffSimpleDesc(i);
							}
							string text2 = (string)obj2;
							if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
							{
								UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
								val2.SetUIActive(true);
								float syncLevelAlpha = mechaSyncRuleView.GetSyncLevelAlpha(i + 1);
								MechaSyncLevelDetailDescItem mechaSyncLevelDetailDescItem = new MechaSyncLevelDetailDescItem();
								mechaSyncLevelDetailDescItem.SetTextKey(mechaSyncRuleView.IsSimpleDesc ? text2 : text, syncLevelAlpha);
								mechaSyncRuleView.SyncLevelRows.Add(new DescRow
								{
									Ui = val2,
									Item = mechaSyncLevelDetailDescItem,
									FullKey = text,
									SimpleKey = text2,
									Alpha = syncLevelAlpha
								});
								list.Add(mechaSyncLevelDetailDescItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
							}
						}
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSyncLevelListAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_01f5;
					}
				}
				goto end_IL_000e;
				IL_01f5:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRuleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRuleView mechaSyncRuleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncRuleView.ViewData = mechaSyncRuleView.OpenParam as MechaSyncRuleViewData;
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						mechaSyncRuleView.CreateCaptionItem(),
						mechaSyncRuleView.CreateLinkBarItemsAsync(),
						mechaSyncRuleView.CreateSyncLevelListAsync(),
						mechaSyncRuleView.CreateLevelDetailListAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				mechaSyncRuleView.CeateRootSequencePlayer();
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

	private MechaSyncRuleViewData? ViewData;

	private ETabPage CurrentTab;

	private bool IsSimpleDesc;

	private readonly List<DescRow> SyncLevelRows = new List<DescRow>();

	private readonly List<DescRow> LevelDetailRows = new List<DescRow>();

	private PopupCaptionItem? CaptionItem;

	private MechaSyncRuleLinkBarItem? LinkBarItem01;

	private MechaSyncRuleLinkBarItem? LinkBarItem02;

	private UiSequencePlayer? RootSeqPlayer;

	private int LevelId => ViewData?.LevelId ?? 0;

	private TipsFromProfile Profile => GetProfile(ViewData.TipsFrom);

	public MechaSyncRuleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnToggleSimpleDesc));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnToggleLevelDetail));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnToggleSyncDetail));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Nullable levelConfig = GetLevelConfig();
		RefreshEntryVisibility();
		RefreshGenderPanels();
		RefreshCurLevelText();
		RefreshLevelWarning(levelConfig);
		RefreshDescMode();
		SwitchTab(Profile.DefaultTab);
	}

	protected override void OnBeforeDestroy()
	{
		ClearRootSequencePlayer();
	}

	private static TipsFromProfile GetProfile(EMechaSyncDetailTipsFrom tipsFrom)
	{
		return tipsFrom switch
		{
			EMechaSyncDetailTipsFrom.LevelChoose => new TipsFromProfile
			{
				ShowTabLayout = false,
				ShowSimpleDesc = false,
				HasLevelSyncEffect = false,
				DefaultTab = ETabPage.SyncMechanism
			}, 
			EMechaSyncDetailTipsFrom.LevelDetail => new TipsFromProfile
			{
				ShowTabLayout = true,
				ShowSimpleDesc = true,
				HasLevelSyncEffect = true,
				DefaultTab = ETabPage.LevelSyncEffect
			}, 
			EMechaSyncDetailTipsFrom.LevelInside => new TipsFromProfile
			{
				ShowTabLayout = true,
				ShowSimpleDesc = true,
				HasLevelSyncEffect = true,
				DefaultTab = ETabPage.LevelSyncEffect
			}, 
			_ => GetProfile(EMechaSyncDetailTipsFrom.LevelChoose), 
		};
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionItem_003Ed__24))]
	private UniTask CreateCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLinkBarItemsAsync_003Ed__25))]
	private UniTask CreateLinkBarItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLinkBarItemsAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLinkBarItemsAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CeateRootSequencePlayer()
	{
		if (RootSeqPlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				RootSeqPlayer = new UiSequencePlayer(rootItem);
			}
		}
	}

	private void ClearRootSequencePlayer()
	{
		RootSeqPlayer?.Clear();
		RootSeqPlayer = null;
	}

	private float GetSyncLevelAlpha(int level)
	{
		MechaSyncRuleViewData? viewData = ViewData;
		if (viewData == null || viewData.TipsFrom != EMechaSyncDetailTipsFrom.LevelInside)
		{
			return -1f;
		}
		if (level > (ViewData?.SyncLevel ?? 0))
		{
			return 0.2f;
		}
		return 1f;
	}

	private Nullable GetLevelConfig()
	{
		if (!Profile.HasLevelSyncEffect || LevelId <= 0)
		{
			return null;
		}
		return MechaSyncConfig.Instance.GetMechaSyncLevels(LevelId);
	}

	private void RefreshEntryVisibility()
	{
		TipsFromProfile profile = Profile;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(profile.ShowTabLayout);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(profile.HasLevelSyncEffect);
		}
	}

	private void RefreshSimpleDescVisibility()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(Profile.ShowSimpleDesc && CurrentTab == ETabPage.LevelSyncEffect);
		}
	}

	private void RefreshGenderPanels()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshTabToggleState(bool isLevelSyncEffect)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isLevelSyncEffect ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(4);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(!isLevelSyncEffect), false, false, false);
		}
	}

	private void RefreshDescMode()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		int isSimpleDesc;
		if (Profile.ShowSimpleDesc)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(2);
			isSimpleDesc = ((extendToggle != null && (int)extendToggle.GetToggleState() == 1) ? 1 : 0);
		}
		else
		{
			isSimpleDesc = 0;
		}
		IsSimpleDesc = (byte)isSimpleDesc != 0;
		ApplyDescMode();
	}

	private void ApplyDescMode()
	{
		ApplyDescMode(SyncLevelRows);
		ApplyDescMode(LevelDetailRows);
	}

	private void ApplyDescMode(List<DescRow> rows)
	{
		foreach (DescRow row in rows)
		{
			string text = (IsSimpleDesc ? row.SimpleKey : row.FullKey);
			bool flag = !string.IsNullOrEmpty(text);
			row.Ui.SetUIActive(flag);
			if (flag)
			{
				row.Item.SetTextKey(text, row.Alpha);
			}
		}
	}

	private void SwitchTab(ETabPage page)
	{
		bool flag = Profile.HasLevelSyncEffect && page == ETabPage.LevelSyncEffect;
		CurrentTab = ((!flag) ? ETabPage.SyncMechanism : ETabPage.LevelSyncEffect);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RefreshSimpleDescVisibility();
		RefreshTabToggleState(flag);
	}

	private void RefreshLevelWarning(Nullable levelConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (levelConfig.HasValue)
		{
			MechaSyncLevels value = levelConfig.Value;
			bool flag = !string.IsNullOrEmpty(value.WarningDesc);
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(8);
				value = levelConfig.Value;
				instance.SetLocalTextNew(text, value.WarningDesc);
			}
		}
	}

	private void RefreshCurLevelText()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(9);
		if (text == null)
		{
			return;
		}
		Nullable levelConfig = GetLevelConfig();
		int num = ViewData?.SyncLevel ?? 0;
		if (num <= 0 || !levelConfig.HasValue)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		string text2 = null;
		MechaSyncConfig instance = MechaSyncConfig.Instance;
		MechaSyncLevels value = levelConfig.Value;
		Nullable mechaSyncActivity = instance.GetMechaSyncActivity(value.ActivityId);
		if (mechaSyncActivity.HasValue)
		{
			MechaSynActivity value2 = mechaSyncActivity.Value;
			if (num <= value2.DetailCurLevelTipsLength)
			{
				value2 = mechaSyncActivity.Value;
				text2 = value2.DetailCurLevelTips(num - 1);
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(text, text2);
	}

	[AsyncStateMachine(typeof(_003CCreateSyncLevelListAsync_003Ed__40))]
	private UniTask CreateSyncLevelListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSyncLevelListAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSyncLevelListAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLevelDetailListAsync_003Ed__41))]
	private UniTask CreateLevelDetailListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLevelDetailListAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLevelDetailListAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnToggleSimpleDesc(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		IsSimpleDesc = (int)state == 1;
		ApplyDescMode();
	}

	private void OnToggleLevelDetail(EToggleState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OnToggleTab(ETabPage.LevelSyncEffect, state);
	}

	private void OnToggleSyncDetail(EToggleState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OnToggleTab(ETabPage.SyncMechanism, state);
	}

	private void OnToggleTab(ETabPage page, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SwitchTab(page);
			RootSeqPlayer?.PlaySequencePurely("Switch");
		}
		else if (page == CurrentTab)
		{
			RefreshTabToggleState(CurrentTab == ETabPage.LevelSyncEffect);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
