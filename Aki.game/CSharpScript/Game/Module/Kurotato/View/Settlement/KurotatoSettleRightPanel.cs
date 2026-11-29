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

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoSettleRightPanel : UiPanelBase
{
	private class EComps
	{
		public const int PanelSuccess = 0;

		public const int PanelFailure = 1;

		public const int TextureEndless = 2;

		public const int TextureScore = 3;

		public const int TextureBg = 4;

		public const int TextMode = 5;

		public const int PanelNormal = 6;

		public const int PanelCompletionTime = 7;

		public const int PanelTotalKills = 8;

		public const int PanelUnlockInfo = 9;

		public const int PanelEndless = 10;

		public const int PanelEndlessCompletionTime = 11;

		public const int PanelEndlessTotalKills = 12;

		public const int ArtTextNum = 13;

		public const int ScrollItem = 14;

		public const int PanelTitle = 15;

		public const int PanelItem = 16;

		public const int PanelRole = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCompletionTimeItemAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleRightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleRightPanel kurotatoSettleRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleRightPanel.CompletionTimeItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleRightPanel.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCompletionTimeItemAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003CCreateEndlessCompletionTimeItemAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleRightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleRightPanel kurotatoSettleRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleRightPanel.EndlessCompletionTimeItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleRightPanel.GetItem(11)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEndlessCompletionTimeItemAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CCreateEndlessTotalKillsItemAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleRightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleRightPanel kurotatoSettleRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleRightPanel.EndlessTotalKillsItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleRightPanel.GetItem(12)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEndlessTotalKillsItemAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CCreateTotalKillsItemAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleRightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleRightPanel kurotatoSettleRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleRightPanel.TotalKillsItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleRightPanel.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTotalKillsItemAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleRightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleRightPanel kurotatoSettleRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoSettleRightPanel.SetupOpenParam();
					kurotatoSettleRightPanel.CreateItemMultiTemplateScrollView();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						kurotatoSettleRightPanel.CreateCompletionTimeItemAsync(),
						kurotatoSettleRightPanel.CreateTotalKillsItemAsync(),
						kurotatoSettleRightPanel.CreateEndlessCompletionTimeItemAsync(),
						kurotatoSettleRightPanel.CreateEndlessTotalKillsItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EKurotatoLevelDifficulty, string> DifficultyColorMap = new Dictionary<EKurotatoLevelDifficulty, string>
	{
		{
			EKurotatoLevelDifficulty.TeachEasy,
			"#6a6a6a"
		},
		{
			EKurotatoLevelDifficulty.TeachDifficulty,
			"#6639d1"
		},
		{
			EKurotatoLevelDifficulty.Interest,
			"#4153db"
		},
		{
			EKurotatoLevelDifficulty.Endless,
			"#b12846"
		}
	};

	private bool IsSuccess;

	private bool IsEndless;

	private EKurotatoSettlePageState PageState = EKurotatoSettlePageState.Info;

	private readonly KurotatoSettleTipInfoItem CompletionTimeItem = new KurotatoSettleTipInfoItem();

	private readonly KurotatoSettleTipInfoItem TotalKillsItem = new KurotatoSettleTipInfoItem();

	private readonly KurotatoSettleTipInfoItem EndlessCompletionTimeItem = new KurotatoSettleTipInfoItem();

	private readonly KurotatoSettleTipInfoItem EndlessTotalKillsItem = new KurotatoSettleTipInfoItem();

	private MultiTemplateScrollView? ItemMultiTemplateScrollView;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	public EKurotatoSettlePageState GetCurrentPageState()
	{
		return PageState;
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIArtText));
		num2++;
		span[num2] = (14, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetupOpenParam()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		PageState = (EKurotatoSettlePageState)OpenParam;
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		if (settlementData != null)
		{
			IsSuccess = settlementData.IsPass;
			int curLevelId = KurotatoModel.Instance.GetCurLevelId();
			Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(curLevelId);
			int? num;
			if (!levelConfig.HasValue)
			{
				num = null;
			}
			else
			{
				KurotatoLevel valueOrDefault = levelConfig.GetValueOrDefault();
				num = valueOrDefault.Difficulty;
			}
			IsEndless = num == 3;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCompletionTimeItemAsync_003Ed__15))]
	private UniTask CreateCompletionTimeItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCompletionTimeItemAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCompletionTimeItemAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTotalKillsItemAsync_003Ed__16))]
	private UniTask CreateTotalKillsItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTotalKillsItemAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTotalKillsItemAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEndlessCompletionTimeItemAsync_003Ed__17))]
	private UniTask CreateEndlessCompletionTimeItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEndlessCompletionTimeItemAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEndlessCompletionTimeItemAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEndlessTotalKillsItemAsync_003Ed__18))]
	private UniTask CreateEndlessTotalKillsItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEndlessTotalKillsItemAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEndlessTotalKillsItemAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateItemMultiTemplateScrollView()
	{
		ItemMultiTemplateScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(14));
		RefreshScroll();
	}

	private void InitScrollViewData()
	{
		ScrollDataList.Clear();
		if (PageState == EKurotatoSettlePageState.Info)
		{
			ScrollDataList.AddRange(GetCurrentWeaponScrollData());
			ScrollDataList.AddRange(GetCurrentItemScrollData());
		}
		else
		{
			ScrollDataList.AddRange(GetRoleScrollData());
			ScrollDataList.AddRange(GetUnlockWeaponScrollData());
			ScrollDataList.AddRange(GetUnlockItemScrollData());
		}
	}

	private List<IMultiTemplateGridData> GetRoleScrollData()
	{
		List<int> unlockRoles = KurotatoModel.Instance.GetSettlementData()?.UnlockRoles ?? new List<int>();
		if (unlockRoles.Count == 0)
		{
			return new List<IMultiTemplateGridData>();
		}
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_FinishprefabTilte_Unlock",
			Num = ""
		};
		list.Add(gridTitleItemData);
		foreach (int item in unlockRoles)
		{
			RoleItemData roleItemData = new RoleItemData();
			roleItemData.Data = item;
			roleItemData.OnClickCb = (RoleItem item, bool selected) =>
			{
				OnClickRoleItem(item.Data, unlockRoles);
			};
			list.Add(roleItemData);
		}
		return list;
	}

	private void OnClickRoleItem(int roleId, List<int> unlockRoles)
	{
		int index = unlockRoles.IndexOf(roleId);
		KurotatoPopupUnlockRoleOpenParam param = new KurotatoPopupUnlockRoleOpenParam
		{
			RoleIds = unlockRoles,
			Index = index
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupUnlockRoleView, param);
	}

	private List<IMultiTemplateGridData> GetUnlockWeaponScrollData()
	{
		List<int> unlockWeapons = KurotatoModel.Instance.GetSettlementData()?.UnlockWeapons ?? new List<int>();
		if (unlockWeapons.Count == 0)
		{
			return new List<IMultiTemplateGridData>();
		}
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_FinishprefabTilte_Getweapon",
			Num = unlockWeapons.Count.ToString()
		};
		list.Add(gridTitleItemData);
		for (int i = 0; i < unlockWeapons.Count; i++)
		{
			int id = unlockWeapons[i];
			int index = i;
			GridItemData gridItemData = new GridItemData();
			gridItemData.Data = new GridItemCellData
			{
				Item = new KurotatoSmallItemGridData
				{
					Type = EKurotatoCardType.Weapon,
					Id = id,
					IncId = 0,
					Count = 1
				},
				OnClick = () =>
				{
					List<KurotatoCardTip> list2 = new List<KurotatoCardTip>();
					foreach (int item in unlockWeapons)
					{
						list2.Add(new KurotatoCardTip
						{
							CardType = EKurotatoCardType.Weapon,
							SelectId = item,
							IsConfigId = true
						});
					}
					OnClickWeaponItem(list2, index);
				}
			};
			list.Add(gridItemData);
		}
		return list;
	}

	private List<IMultiTemplateGridData> GetUnlockItemScrollData()
	{
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		KurotatoConfig kurotatoConfig = KurotatoConfig.Instance;
		List<int> unlockItems = new List<int>(settlementData?.UnlockItems ?? new List<int>());
		unlockItems.Sort((int a, int b) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			Nullable itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(a);
			int num2;
			KurotatoItem valueOrDefault;
			if (!itemConfigByItemId.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = itemConfigByItemId.GetValueOrDefault();
				num2 = valueOrDefault.Quality;
			}
			int num3 = num2;
			itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(b);
			int num4;
			if (!itemConfigByItemId.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault = itemConfigByItemId.GetValueOrDefault();
				num4 = valueOrDefault.Quality;
			}
			int num5 = num4;
			return (num3 != num5) ? (num5 - num3) : (a - b);
		});
		if (unlockItems.Count == 0)
		{
			return new List<IMultiTemplateGridData>();
		}
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_FinishprefabTilte_Getitem",
			Num = unlockItems.Count.ToString()
		};
		list.Add(gridTitleItemData);
		for (int num = 0; num < unlockItems.Count; num++)
		{
			int id = unlockItems[num];
			int index = num;
			GridItemData gridItemData = new GridItemData();
			gridItemData.Data = new GridItemCellData
			{
				Item = new KurotatoSmallItemGridData
				{
					Type = EKurotatoCardType.Item,
					Id = id,
					IncId = 0,
					Count = 1
				},
				OnClick = () =>
				{
					List<KurotatoCardTip> list2 = new List<KurotatoCardTip>();
					foreach (int item in unlockItems)
					{
						list2.Add(new KurotatoCardTip
						{
							CardType = EKurotatoCardType.Item,
							SelectId = item,
							IsConfigId = true
						});
					}
					OnClickItemItem(list2, index);
				}
			};
			list.Add(gridItemData);
		}
		return list;
	}

	private List<IMultiTemplateGridData> GetCurrentWeaponScrollData()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		List<KurotatoWeaponData> weaponData = settlementData?.WeaponPanelData ?? new List<KurotatoWeaponData>();
		Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
		int num;
		if (!activityConfig.HasValue)
		{
			num = weaponData.Count;
		}
		else
		{
			KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
			num = valueOrDefault.WeaponCount;
		}
		int num2 = num;
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_FinishprefabTilte_weapon",
			Num = $"{weaponData.Count}/{num2}"
		};
		list.Add(gridTitleItemData);
		for (int i = 0; i < weaponData.Count; i++)
		{
			KurotatoWeaponData kurotatoWeaponData = weaponData[i];
			int index = i;
			GridItemData gridItemData = new GridItemData();
			gridItemData.Data = new GridItemCellData
			{
				Item = new KurotatoSmallItemGridData
				{
					Type = EKurotatoCardType.Weapon,
					Id = kurotatoWeaponData.WeaponId,
					IncId = kurotatoWeaponData.IncId,
					Count = 1
				},
				OnClick = () =>
				{
					List<KurotatoCardTip> list2 = new List<KurotatoCardTip>();
					foreach (KurotatoWeaponData item in weaponData)
					{
						list2.Add(new KurotatoCardTip
						{
							CardType = EKurotatoCardType.Weapon,
							SelectId = item.IncId
						});
					}
					OnClickWeaponItem(list2, index);
				}
			};
			list.Add(gridItemData);
		}
		for (int num3 = weaponData.Count; num3 < num2; num3++)
		{
			GridItemData gridItemData2 = new GridItemData();
			gridItemData2.Data = new GridItemCellData
			{
				Item = new KurotatoSmallItemGridData
				{
					Type = EKurotatoCardType.None,
					Id = 0,
					IncId = 0,
					Count = 0
				}
			};
			list.Add(gridItemData2);
		}
		return list;
	}

	private void OnClickWeaponItem(List<KurotatoCardTip> cardData, int clickIndex)
	{
		KurotatoPopupItemDetailOpenParam param = new KurotatoPopupItemDetailOpenParam
		{
			Index = clickIndex,
			CardData = cardData
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupWeaponDetailView, param);
	}

	private List<IMultiTemplateGridData> GetCurrentItemScrollData()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig kurotatoConfig = KurotatoConfig.Instance;
		IKurotatoSettlementData? settlementData = KurotatoModel.Instance.GetSettlementData();
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		List<KurotatoItemData> itemData = new List<KurotatoItemData>();
		foreach (KurotatoItemData item in settlementData?.ItemPanelData ?? new List<KurotatoItemData>())
		{
			Nullable itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(item.ItemId);
			if (itemConfigByItemId.HasValue)
			{
				KurotatoItem valueOrDefault = itemConfigByItemId.GetValueOrDefault();
				if (valueOrDefault.Type == 2)
				{
					itemData.Add(item);
				}
			}
		}
		itemData.Sort((KurotatoItemData a, KurotatoItemData b) =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			Nullable itemConfigByItemId2 = kurotatoConfig.GetItemConfigByItemId(a.ItemId);
			int num3;
			KurotatoItem valueOrDefault2;
			if (!itemConfigByItemId2.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault2 = itemConfigByItemId2.GetValueOrDefault();
				num3 = valueOrDefault2.Quality;
			}
			int num4 = num3;
			itemConfigByItemId2 = kurotatoConfig.GetItemConfigByItemId(b.ItemId);
			int num5;
			if (!itemConfigByItemId2.HasValue)
			{
				num5 = 0;
			}
			else
			{
				valueOrDefault2 = itemConfigByItemId2.GetValueOrDefault();
				num5 = valueOrDefault2.Quality;
			}
			int num6 = num5;
			return (num4 != num6) ? (num6 - num4) : (a.ItemId - b.ItemId);
		});
		if (itemData.Count == 0)
		{
			return new List<IMultiTemplateGridData>();
		}
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		int num = 0;
		foreach (KurotatoItemData item2 in itemData)
		{
			num += item2.Count;
		}
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_FinishprefabTilte_item",
			Num = num.ToString()
		};
		list.Add(gridTitleItemData);
		for (int num2 = 0; num2 < itemData.Count; num2++)
		{
			KurotatoItemData kurotatoItemData = itemData[num2];
			int index = num2;
			GridItemData gridItemData = new GridItemData();
			gridItemData.Data = new GridItemCellData
			{
				Item = new KurotatoSmallItemGridData
				{
					Type = EKurotatoCardType.Item,
					Id = kurotatoItemData.ItemId,
					IncId = 0,
					Count = kurotatoItemData.Count,
					IsShowCount = true
				},
				OnClick = () =>
				{
					List<KurotatoCardTip> list2 = new List<KurotatoCardTip>();
					foreach (KurotatoItemData item3 in itemData)
					{
						list2.Add(new KurotatoCardTip
						{
							CardType = EKurotatoCardType.Item,
							SelectId = item3.ItemId,
							IsConfigId = true
						});
					}
					OnClickItemItem(list2, index);
				}
			};
			list.Add(gridItemData);
		}
		return list;
	}

	private void OnClickItemItem(List<KurotatoCardTip> cardData, int clickIndex)
	{
		KurotatoPopupItemDetailOpenParam param = new KurotatoPopupItemDetailOpenParam
		{
			Index = clickIndex,
			CardData = cardData
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupWeaponDetailView, param);
	}

	protected override void OnStart()
	{
		if (IsEndless)
		{
			RefreshEndlessMode();
		}
		else
		{
			RefreshNormalMode();
		}
	}

	public void SetPageState(EKurotatoSettlePageState state)
	{
		PageState = state;
		RefreshScroll();
	}

	public void RefreshNormalMode()
	{
		RefreshModeInfo();
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		CompletionTimeItem.Refresh("Survivor_Wave", (settlementData?.PassWaveCount ?? 0).ToString());
		TotalKillsItem.Refresh("Kurotato_Settle_TotalKills", (settlementData?.CumulativeKills ?? 0).ToString());
		RefreshScroll();
	}

	public void RefreshEndlessMode()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		RefreshModeInfo();
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		EndlessCompletionTimeItem.Refresh("Survivor_Wave", (settlementData?.PassWaveCount ?? 0).ToString());
		EndlessTotalKillsItem.Refresh("Kurotato_Settle_TotalKills", (settlementData?.CumulativeKills ?? 0).ToString());
		GetArtText(13).SetText((settlementData?.PassWaveCount ?? 0).ToString());
		int num = settlementData?.PassWaveCount ?? 0;
		foreach (KurotatoWaveLevel waveLevelConfig in KurotatoConfig.Instance.GetWaveLevelConfigList())
		{
			KurotatoWaveLevel current = waveLevelConfig;
			if (current.WaveRange(0) <= num && num <= current.WaveRange(1))
			{
				SetTextureByPath(current.Icon, GetTexture(3));
				break;
			}
		}
		RefreshScroll();
	}

	private void RefreshModeInfo()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		int curLevelId = KurotatoModel.Instance.GetCurLevelId();
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(curLevelId);
		int num;
		KurotatoLevel valueOrDefault;
		if (!levelConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.Difficulty;
		}
		EKurotatoLevelDifficulty key = (EKurotatoLevelDifficulty)num;
		UUIText? text = GetText(5);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		string text2 = DifficultyColorMap.GetValueOrDefault(key) ?? "#6a6a6a";
		((UUIItem)GetTexture(4)).SetColor(FColor.FromHex(text2));
		GetItem(0).SetUIActive(IsSuccess || IsEndless);
		GetItem(1).SetUIActive(!IsSuccess && !IsEndless);
		((UUIItem)GetTexture(2)).SetUIActive(!IsEndless);
		((UUIItem)GetTexture(3)).SetUIActive(IsEndless);
		GetItem(6).SetUIActive(!IsEndless);
		GetItem(10).SetUIActive(IsEndless);
	}

	private void RefreshScroll()
	{
		InitScrollViewData();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		ItemMultiTemplateScrollView.RefreshByData(multiTemplateScrollViewRefreshContext);
	}
}
