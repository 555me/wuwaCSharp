using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashUnlockItemView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class ECompDefine
	{
		public const int ItemGrid = 0;

		public const int Name = 1;

		public const int Desc = 2;

		public const int BgTexture = 3;

		public const int Button = 4;

		public const int JumpDesc = 5;

		public const int NewTagText = 6;

		public const int StarLayout = 7;

		public const int BgFlowTexture = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemGrid_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashUnlockItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashUnlockItemView calabashUnlockItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					calabashUnlockItemView.ItemGrid = new VisionGridItem();
					UniTask val = calabashUnlockItemView.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)calabashUnlockItemView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemGrid_003Ed__16>(ref val2, ref this);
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
	private struct _003CDelay_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashUnlockItemView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashUnlockItemView CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals2.DelayPromise.SetResult(true);
					}), (float)CalabashConfig.Instance.DelayTime, (Stat)null, (string)null, true, 1f);
					val = CS_0024_003C_003E8__locals2.DelayPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDelay_003Ed__17>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashUnlockItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashUnlockItemView calabashUnlockItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						calabashUnlockItemView.CreateItemGrid(),
						calabashUnlockItemView.Delay()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private float TipCountDown;

	private VisionUnlockQualityData? UnLockData;

	private Nullable ConfigData;

	private readonly CustomPromise<bool> DelayPromise = new CustomPromise<bool>();

	private VisionGridItem? ItemGrid;

	private SimpleGenericLayout? StarLayout;

	protected IList<VisionUnlockQualityData> UnlockTipsList
	{
		get
		{
			if (UnLockData.IsUnlockMonster)
			{
				return CalabashModel.Instance.CalabashUnlockTipsList;
			}
			return PhantomBattleModel.Instance.QualityUnlockTipsList;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUILayoutBase)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(JumpToCalabashCollectTab)) };
	}

	protected override void OnBeforeCreate()
	{
		UnLockData = (VisionUnlockQualityData)OpenParam;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		StarLayout = new SimpleGenericLayout(GetLayoutBase(7));
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetRaycastTarget(!GameModeController.Instance.IsInInstance());
		((UUIItem)GetText(5)).SetUIActive(!GameModeController.Instance.IsInInstance());
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected void Refresh()
	{
		IList<VisionUnlockQualityData> unlockTipsList = UnlockTipsList;
		if (unlockTipsList.Count > 0)
		{
			UnLockData = unlockTipsList[0];
			unlockTipsList.RemoveAt(0);
		}
		else
		{
			UnLockData = null;
		}
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003CCreateItemGrid_003Ed__16))]
	private UniTask CreateItemGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemGrid_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemGrid_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDelay_003Ed__17))]
	private UniTask Delay()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDelay_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDelay_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(UnLockData.MonsterItemId);
		CalabashConfig instance = CalabashConfig.Instance;
		PhantomItem value = phantomItemById.Value;
		ConfigData = instance.GetCalabashDevelopRewardByMonsterId(value.MonsterId);
		MonsterInfoConfig instance2 = MonsterInfoConfig.Instance;
		CalabashDevelopReward value2 = ConfigData.Value;
		Nullable monsterInfoConfig = instance2.GetMonsterInfoConfig(value2.MonsterInfoId);
		TipCountDown = CalabashConfig.Instance.MaxTipCd;
		UUIText? text = GetText(1);
		MonsterInfo value3 = monsterInfoConfig.Value;
		text.ShowTextNew(value3.Name);
		RefreshGridItem();
		RefreshStar();
		RefreshNewTagText();
		RefreshBgTexture();
		RefreshDesc();
	}

	private void RefreshGridItem()
	{
		ItemGrid.RefreshByData(UnLockData.MonsterItemId);
	}

	private void RefreshStar()
	{
		bool flag = UnLockData.UnlockQuality == 0;
		StarLayout?.SetActive(flag);
		if (flag)
		{
			StarLayout?.RebuildLayout(UnLockData.UnlockQuality);
		}
	}

	private void RefreshBgTexture()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemQualityConfig = InventoryConfig.Instance.GetItemQualityConfig(UnLockData.UnlockQuality);
		QualityInfo value = itemQualityConfig.Value;
		SetTextureByPath(value.TextureVisionQuailtyBg, GetTexture(3));
		value = itemQualityConfig.Value;
		SetTextureByPath(value.TextureVisionQuailtyFlow, GetTexture(8));
	}

	private void RefreshNewTagText()
	{
		if (UnLockData.IsUnlockMonster)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "New_Echo_Unlocked");
			return;
		}
		string textStringId = ((UnLockData.SkinId == 0) ? "UnLockNewVisionQuality" : "UnLockNewVisionSkin");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId);
	}

	private void RefreshDesc()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleInstance phantomInstanceByItemId = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(UnLockData.MonsterItemId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		PhantomSkill value = phantomInstanceByItemId.GetPhantomSkillInfoByLevel().Value;
		instance.SetLocalTextNew(text, value.SimplyDescription);
	}

	private void JumpToCalabashCollectTab()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		CalabashDevelopReward value = ConfigData.Value;
		(string, object) reference = ("目标幻象Id", value.MonsterId);
		instance.Info((ELogModule)161, (ELogAuthor)10, "跳转到鸣域终端收集页签", new ReadOnlySpan<(string, object)>(in reference));
		CloseViewOrShowNextData();
		CalabashController instance2 = CalabashController.Instance;
		value = ConfigData.Value;
		instance2.JumpToCalabashCollectTabView(value.MonsterId);
	}

	protected void CloseViewOrShowNextData()
	{
		if (UnlockTipsList.Count > 0)
		{
			Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "刷新下个声骸数据", default(ReadOnlySpan<(string, object)>));
			Refresh();
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnTick(float delta)
	{
		if (!(TipCountDown <= 0f))
		{
			TipCountDown -= delta;
			if (TipCountDown <= 0f)
			{
				CloseViewOrShowNextData();
			}
		}
	}
}
