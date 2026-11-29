using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiHoverTipsD : BattleChildView
{
	private enum EChildType
	{
		SpriteBg,
		ItemInfo,
		TxtDescTitle
	}

	public class BattleUiInfoItem : UiPanelBase
	{
		private enum EItemChildType
		{
			TxtSubTitle,
			ItemGrid,
			VLayoutContent,
			ItemDescInfo,
			TxtTitle
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public BattleUiInfoItem _003C_003E4__this;

			private SmallItemGrid _003Ctemp_003E5__2;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				BattleUiInfoItem battleUiInfoItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						_003Ctemp_003E5__2 = new SmallItemGrid();
						UniTask val = _003Ctemp_003E5__2.CreateThenShowByActorAsync(((UActorComponent)battleUiInfoItem.GetItem(1)).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
					battleUiInfoItem.IconItem = _003Ctemp_003E5__2;
					battleUiInfoItem.ContentLayout = new GenericLayout<BattleUiDescInfoItem, IBattleUiHoverTipsDescInfo>((UUILayoutBase)(object)battleUiInfoItem.GetVerticalLayout(2), CreateItem);
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ctemp_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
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

		private SmallItemGrid? IconItem;

		private GenericLayout<BattleUiDescInfoItem, IBattleUiHoverTipsDescInfo>? ContentLayout;

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIVerticalLayout));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
		protected override UniTask OnBeforeStartAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003COnBeforeStartAsync_003Ed__4 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		private static BattleUiDescInfoItem CreateItem()
		{
			return new BattleUiDescInfoItem();
		}

		public void Refresh(IBattleUiHoverTipsD info)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			IconItem?.Apply(info.ItemInfo);
			IconItem?.SetToggleInteractive(state: false);
			ContentLayout.RefreshByData(info.DescInfoList);
			UUIText text = GetText(0);
			if (!string.IsNullOrEmpty(info.SubTitleKey))
			{
				LguiUtil.Instance.SetLocalTextNew(text, info.SubTitleKey);
			}
			else if (text != null)
			{
				text.SetText(string.Empty, true);
			}
			UUIText text2 = GetText(4);
			LguiUtil.Instance.SetLocalTextNew(text2, info.TitleKey);
			if (info.TitleColor.HasValue && text2 != null)
			{
				((UUIItem)text2).SetColor(info.TitleColor.Value);
			}
		}
	}

	public class BattleUiDescInfoItem : GridProxyAbstract<IBattleUiHoverTipsDescInfo>
	{
		private enum EDescChildType
		{
			SpriteUnlock,
			TxtState,
			TxtDesc,
			SpriteLock,
			ItemStateRoot
		}

		private const string EGridCompleteHexColor_Done = "adfb5aff";

		private const string EGridCompleteHexColor_NotDone = "adadadff";

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUISprite));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		public override void Refresh(IBattleUiHoverTipsDescInfo data, bool isSelected, int gridIndex)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			UUIText text = GetText(2);
			UUIText text2 = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(text, data.DescKey);
			if (text != null)
			{
				bool valueOrDefault = data.DescUseChangeColor == true;
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(valueOrDefault, ref val);
			}
			GetItem(4).SetUIActive(data.IsShowState == true);
			if (data.IsShowState == true)
			{
				bool valueOrDefault2 = data.IsUnlock == true;
				FColor color = FColor.FromHex(valueOrDefault2 ? "adfb5aff" : "adadadff");
				if (text2 != null)
				{
					((UUIItem)text2).SetColor(color);
				}
				((UUIItem)GetSprite(0)).SetUIActive(valueOrDefault2);
				((UUIItem)GetSprite(3)).SetUIActive(!valueOrDefault2);
				if (!string.IsNullOrEmpty(data.StateTitleKey))
				{
					LguiUtil.Instance.SetLocalTextNew(text2, data.StateTitleKey);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleUiHoverTipsD _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiHoverTipsD battleUiHoverTipsD = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = battleUiHoverTipsD.GetItem(1);
					battleUiHoverTipsD.InfoItem = new BattleUiInfoItem();
					UniTask val = battleUiHoverTipsD.InfoItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__6>(ref val2, ref this);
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

	private bool Created;

	private TimerHandle? TimerHandle;

	private LevelSequencePlayer? LevelSequencePlayer;

	private IBattleUiHoverTipsD? Info;

	private BattleUiInfoItem? InfoItem;

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__6))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetAnchorVAlign((UIAnchorVerticalAlign)1);
		}
		UUIItem? rootItem3 = RootItem;
		if (rootItem3 != null)
		{
			rootItem3.SetAnchorOffsetX(0f);
		}
		UUIItem? rootItem4 = RootItem;
		if (rootItem4 != null)
		{
			rootItem4.SetAnchorOffsetY(0f);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetActive(visibility: false);
			}
		});
	}

	public void CreateAndShow(UUIItem parent, IBattleUiHoverTipsD info)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = "UiItem_HoverTipsD";
		if (Created)
		{
			UpdateInfo(info);
			SetActive(visibility: true);
			StartCountdown();
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(NewByResourceId(parent, resourceId), (Action)(() =>
		{
			Created = true;
			UpdateInfo(info);
			StartCountdown();
		})));
	}

	protected override void OnShowBattleChildView()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely("Start");
	}

	public void UpdateInfo(IBattleUiHoverTipsD info)
	{
		Info = info;
		if (!Created)
		{
			return;
		}
		InfoItem?.Refresh(Info);
		if (!string.IsNullOrEmpty(Info.DescTitleKey))
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.ShowTextNew(Info.DescTitleKey);
			}
		}
	}

	private void StartCountdown()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnTimerEnd, 8000f, (Stat)null, (string)null, true, 1f);
	}

	public void EndShow()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnTimerEnd(float _ = 0f)
	{
		if (TimerHandle != null)
		{
			EndShow();
			EventSystem.Instance.Emit(EEventName.BattleUiToggleShipTowerBuffInfo);
		}
	}

	protected override void OnBeforeDestroy()
	{
		OnTimerEnd();
	}
}
