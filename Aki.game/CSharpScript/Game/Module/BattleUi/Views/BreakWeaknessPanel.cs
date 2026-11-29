using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BreakWeaknessPanel : UiPanelBase
{
	private enum EChildType
	{
		SkillButton,
		TexIcon
	}

	private enum EDesktopType
	{
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem rootItem;

		public BreakWeaknessPanel _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BreakWeaknessPanel breakWeaknessPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (rootItem != null)
						{
							val = breakWeaknessPanel.CreateByActorAsync(((UActorComponent)rootItem).GetOwner());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__45>(ref val2, ref this);
								return;
							}
							goto IL_0084;
						}
						val = breakWeaknessPanel.CreateByResourceIdAsync("UiItem_FightSkillDeathBoss", parentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__45>(ref val2, ref this);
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
					goto IL_00f4;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0084;
				IL_0084:
				val2.GetResult();
				goto IL_00f4;
				IL_00f4:
				breakWeaknessPanel.RefreshVisible();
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
	private struct _003CNewKeyItem_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BreakWeaknessPanel _003C_003E4__this;

		private InputMultiKeyItem _003CkeyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BreakWeaknessPanel breakWeaknessPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyItem_003E5__2 = new InputMultiKeyItem();
					AActor owner = ((UActorComponent)breakWeaknessPanel.GetItem(0)).GetOwner();
					UniTask val = _003CkeyItem_003E5__2.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeyItem_003Ed__48>(ref val2, ref this);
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
				breakWeaknessPanel.KeyItem = _003CkeyItem_003E5__2;
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = "通用交互"
				};
				breakWeaknessPanel.KeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
				breakWeaknessPanel.KeyItem.SetActive(visibility: true);
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeHideAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BreakWeaknessPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BreakWeaknessPanel breakWeaknessPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					breakWeaknessPanel.LevelSequencePlayer?.StopPlayingSequence();
					if (breakWeaknessPanel.Promise != null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "重复调用隐藏", default(ReadOnlySpan<(string, object)>));
						breakWeaknessPanel.Promise.SetResult();
					}
					breakWeaknessPanel.Promise = new CustomPromise();
					breakWeaknessPanel.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)breakWeaknessPanel.OnCloseAnimTimerEnd, 300f, (Stat)null, (string)null, true, 1f);
					if (Info.Instance.IsInTouch())
					{
						if (breakWeaknessPanel.IsClicked)
						{
							breakWeaknessPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Success");
						}
						else
						{
							breakWeaknessPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
						}
					}
					else if (breakWeaknessPanel.IsClicked)
					{
						breakWeaknessPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Pre");
					}
					else
					{
						breakWeaknessPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Close");
					}
					UniTask promise = breakWeaknessPanel.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__54>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BreakWeaknessPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BreakWeaknessPanel breakWeaknessPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (Info.Instance.IsInTouch())
					{
						goto IL_0079;
					}
					val = breakWeaknessPanel.NewKeyItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__47>(ref val, ref this);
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
				goto IL_0079;
				IL_0079:
				breakWeaknessPanel.AddEvents();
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

	private const float CLOSE_ANIM_TIME = 300f;

	private const EBattleUiChild ChildType = EBattleUiChild.BattleHud;

	private static readonly int ultimateTag = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"];

	private static readonly int qteTag = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.QTE"];

	private readonly FName hitCaseSocket = new FName("HitCase");

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly Vector2D ScreenPos = new Vector2D();

	private EntityHandle? MonsterEntityHandle;

	private int LastMonsterEntityId;

	private MonsterWeaknessComponent? MonsterWeaknessComp;

	private BaseTagComponent? TagComponent;

	private BaseSkillComponent? SkillComponent;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private bool IsListeningCharAnimBreakPoint;

	private UUITexture? TexIcon;

	private InputMultiKeyItem? KeyItem;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private BattleUiChildViewData? ChildViewData;

	private bool ChildVisible = true;

	private bool TagVisible = true;

	private bool SkillAnimVisible = true;

	private bool FormVisible = true;

	private Nullable ButtonConfig;

	private bool IsClicked;

	private string? SkillIconPath;

	private int SetTextureHandleId;

	private bool IsLoadingSkillIcon;

	private bool IsInScreen;

	private EntityHandle? TempMonsterEntityHandle;

	private Nullable TempTargetSocket;

	private TimerHandle? InteractionShowTimer;

	private bool CurVisible;

	private bool TargetVisible;

	private TimerHandle? NextTick;

	private TimerHandle? Timer;

	private bool DistanceValid;

	private float InteractionShowDelay;

	private float HorizontalDistance;

	private float UpDistance;

	private float DownDistance;

	private bool LogicVisible;

	public void Init(UUIItem parentItem, UUIItem? rootItem)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		CurVisible = false;
		TargetVisible = false;
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		ButtonConfig = SkillButtonConfig.Instance.GetBehaviorCommonButtonConfig(2004);
		InteractionShowDelay = ConfigCommonParamById.GetFloatConfig("WeaknessInteractionShowDelay").Value;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("WeaknessDistanceLimit");
		HorizontalDistance = ((intArrayConfig != null && intArrayConfig.Count > 0) ? intArrayConfig[0] : 0);
		UpDistance = ((intArrayConfig != null && intArrayConfig.Count > 1) ? intArrayConfig[1] : 0);
		DownDistance = ((intArrayConfig != null && intArrayConfig.Count > 2) ? intArrayConfig[2] : 0);
		UniTaskExtensions.Forget(Initialize(parentItem, rootItem));
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__45))]
	public UniTask Initialize(UUIItem parentItem, UUIItem? rootItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.rootItem = rootItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		if (Info.Instance.IsInTouch())
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUITexture));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action(OnClickSkillButton));
			BtnBindInfo = list2;
		}
		else
		{
			int num = 1;
			List<(int, Type)> list3 = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list3);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			ComponentRegisterInfos = list3;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__47))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeyItem_003Ed__48))]
	private UniTask<bool> NewKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeyItem_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeyItem_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TexIcon = GetTexture(1);
		if (TagComponent != null)
		{
			OnDisableTagChanged(0, tagExist: false);
		}
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.StopPlayingSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		IsClicked = false;
		RefreshIcon();
	}

	protected override void OnAfterHide()
	{
		TempMonsterEntityHandle = null;
		TempTargetSocket = null;
	}

	private void RefreshIcon()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (TexIcon == null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			Nullable roleConfig = ((Entity)getCurrentEntity.Entity).GetComponent<CreatureDataComponent>().GetRoleConfig();
			int num;
			if (!roleConfig.HasValue)
			{
				num = 1;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				num = valueOrDefault.WeaponType;
			}
			int num2 = num;
			BehaviorCommonButton value = ButtonConfig.Value;
			string skillIcon = value.SkillIcons(num2 - 1);
			SetSkillIcon(skillIcon);
		}
	}

	private void SetSkillIcon(string skillIconPath)
	{
		if (string.IsNullOrEmpty(skillIconPath) || SkillIconPath == skillIconPath)
		{
			return;
		}
		if (SetTextureHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SetTextureHandleId);
		}
		IsLoadingSkillIcon = true;
		SkillIconPath = skillIconPath;
		SetTextureHandleId = ResourceSystem.Instance.LoadAsync<UTexture>(skillIconPath, (Action<UTexture, string>)((UTexture? textureData, string _) =>
		{
			IsLoadingSkillIcon = false;
			if (TexIcon != null && !(SkillIconPath != skillIconPath))
			{
				if (textureData == null)
				{
					((UUIItem)TexIcon).SetUIActive(false);
				}
				else
				{
					((UUITextureBase)TexIcon).SetTexture(textureData);
					((UUIItem)TexIcon).SetUIActive(true);
				}
			}
		}), 103, "js_undefined");
		SkillIconPath = skillIconPath;
		if (IsLoadingSkillIcon)
		{
			((UUIItem)TexIcon).SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__54))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseAnimTimerEnd(float _)
	{
		CloseTimer = null;
		Promise.SetResult();
		Promise = null;
	}

	protected override void OnBeforeDestroy()
	{
		if (MonsterEntityHandle != null)
		{
			OnRemove();
		}
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
			Promise = null;
		}
		TexIcon = null;
		TempMonsterEntityHandle = null;
		RemoveEvents();
		RemoveNextTick();
		RemoveInteractionShowTimer(resetVisible: true);
	}

	private void AddEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindAction("通用交互", OnInputAction);
		}
		ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void RemoveEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindAction("通用交互", OnInputAction);
		}
		ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnInteract();
		}
	}

	private void OnClickSkillButton()
	{
		OnInteract();
	}

	private void OnInteract()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱按钮按下", default(ReadOnlySpan<(string, object)>));
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || !monsterEntityHandle.Valid)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "怪物已销毁，不执行破弱", default(ReadOnlySpan<(string, object)>));
			OnRemove();
			return;
		}
		RefreshEntityDistanceValid();
		if (!DistanceValid)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱距离过远，不执行破弱", default(ReadOnlySpan<(string, object)>));
			RefreshVisible();
			return;
		}
		RefreshLogicVisible();
		if (!IsLogicVisible())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ChildVisible", ChildVisible);
			buffer[1] = ("TagVisible", TagVisible);
			buffer[2] = ("SkillAnimVisible", SkillAnimVisible);
			instance.Info((ELogModule)35, (ELogAuthor)17, "破弱按钮不可见，不执行破弱", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			PawnInteractBaseComponent component = ((Entity)MonsterEntityHandle.Entity).GetComponent<PawnInteractBaseComponent>();
			if (component == null || !component.IsPawnInteractive())
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "怪物不可交互，不执行破弱", default(ReadOnlySpan<(string, object)>));
				return;
			}
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "开始执行破弱交互", default(ReadOnlySpan<(string, object)>));
			component.InteractPawn();
			IsClicked = true;
		}
	}

	private void OnBattleChildVisibleChanged()
	{
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		RefreshVisible();
	}

	public void ShowByEntity(int entityId, ECustomOptionType? optionType)
	{
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || monsterEntityHandle.Id != entityId)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById == null)
			{
				OnRemove();
				return;
			}
			RemoveEntityEvents();
			MonsterEntityHandle = entityById;
			MonsterWeaknessComp = ((Entity)MonsterEntityHandle.Entity).GetComponent<MonsterWeaknessComponent>();
			OnAdd();
			RefreshIcon();
		}
	}

	public void SetFormVisible(bool value)
	{
		if (FormVisible != value)
		{
			FormVisible = value;
			RefreshVisible();
		}
	}

	public void HideByEntity(int entityId)
	{
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle != null && monsterEntityHandle.Id == entityId)
		{
			OnRemove();
		}
	}

	public void ChangeRole()
	{
		if (MonsterEntityHandle != null)
		{
			ClearAllTagCountChangedCallback();
			RemoveCharAnimBreakPointListener();
			RefreshPlayerEntity();
			RefreshIcon();
		}
	}

	private void RefreshPlayerEntity()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			TagComponent = null;
			SkillComponent = null;
			RefreshVisible();
			return;
		}
		TagComponent = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		SkillComponent = ((Entity)getCurrentEntity.Entity).GetComponent<BaseSkillComponent>();
		AddEntityEvents();
		OnDisableTagChanged(0, tagExist: false);
		OnHiddenTagChanged(0, tagExist: false);
		OnSkillAnimTagChanged(0, tagExist: false);
	}

	private void OnAdd()
	{
		RefreshEntityDistanceValid();
		RefreshPlayerEntity();
		AddTimer();
		RemoveInteractionShowTimer();
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: true);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: false);
	}

	private void OnRemove()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		RemoveEntityEvents();
		RemoveTimer();
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle != null && monsterEntityHandle.Valid)
		{
			TempMonsterEntityHandle = MonsterEntityHandle;
			string text = MonsterWeaknessComp?.TargetSocket;
			TempTargetSocket = (FName)((!string.IsNullOrEmpty(text)) ? new FName(text) : hitCaseSocket);
		}
		MonsterEntityHandle = null;
		MonsterWeaknessComp = null;
		TagComponent = null;
		SkillComponent = null;
		DistanceValid = false;
		RefreshVisible();
		AddInteractionShowTimer();
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: false);
	}

	private void AddEntityEvents()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (MonsterEntityHandle != null)
		{
			if (!EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(MonsterEntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
			{
				EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(MonsterEntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
			}
			BehaviorCommonButton value = ButtonConfig.Value;
			for (int i = 0; i < value.DisableTagsLength; i++)
			{
				ListenForTagAddOrRemoveChanged(value.DisableTags(i), OnDisableTagChanged);
			}
			for (int j = 0; j < value.HiddenTagsLength; j++)
			{
				ListenForTagAddOrRemoveChanged(value.HiddenTags(j), OnHiddenTagChanged);
			}
			ListenForTagAddOrRemoveChanged(ultimateTag, OnSkillAnimTagChanged);
			ListenForTagAddOrRemoveChanged(qteTag, OnSkillAnimTagChanged);
		}
	}

	private void RemoveEntityEvents()
	{
		ClearAllTagCountChangedCallback();
		RemoveCharAnimBreakPointListener();
		SkillAnimVisible = true;
		if (MonsterEntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)MonsterEntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void OnRemoveEntity(ERemoveEntityType eRemoveEntityType, EntityHandle entityHandle)
	{
		OnRemove();
	}

	private void OnDisableTagChanged(int tagId, bool tagExist)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (tagExist)
		{
			SetEnable(value: false);
			return;
		}
		BehaviorCommonButton value = ButtonConfig.Value;
		for (int i = 0; i < value.DisableTagsLength; i++)
		{
			if (TagComponent.HasTag(value.DisableTags(i)))
			{
				SetEnable(value: false);
				return;
			}
		}
		SetEnable(value: true);
	}

	private void OnHiddenTagChanged(int tagId, bool tagExist)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (tagExist)
		{
			TagVisible = false;
			RefreshVisible();
			return;
		}
		BehaviorCommonButton value = ButtonConfig.Value;
		for (int i = 0; i < value.HiddenTagsLength; i++)
		{
			if (TagComponent.HasTag(value.HiddenTags(i)))
			{
				TagVisible = false;
				RefreshVisible();
				return;
			}
		}
		TagVisible = true;
		RefreshVisible();
	}

	private void OnSkillAnimTagChanged(int tagId, bool tagExist)
	{
		RefreshSkillAnimVisible();
	}

	private void RefreshSkillAnimVisible()
	{
		if (TagComponent == null)
		{
			return;
		}
		if (TagComponent.HasTag(ultimateTag) || TagComponent.HasTag(qteTag))
		{
			SkillAnimVisible = SkillComponent?.IsMainSkillReadyEnd ?? true;
			RefreshVisible();
			if (!SkillAnimVisible)
			{
				AddCharAnimBreakPointListener();
			}
		}
		else
		{
			RemoveCharAnimBreakPointListener();
			SkillAnimVisible = true;
			RefreshVisible();
		}
	}

	private void AddCharAnimBreakPointListener()
	{
		if (!IsListeningCharAnimBreakPoint)
		{
			EventSystem.Instance.Add<int>(EEventName.CharAnimBreakPoint, OnCharAnimBreakPoint);
			IsListeningCharAnimBreakPoint = true;
		}
	}

	private void RemoveCharAnimBreakPointListener()
	{
		if (IsListeningCharAnimBreakPoint)
		{
			EventSystem.Instance.Remove<int>(EEventName.CharAnimBreakPoint, OnCharAnimBreakPoint);
			IsListeningCharAnimBreakPoint = false;
		}
	}

	private void OnCharAnimBreakPoint(int charId)
	{
		RefreshSkillAnimVisible();
	}

	private void SetEnable(bool value)
	{
		if (RootItem != null)
		{
			if (value)
			{
				RootItem.SetAlpha(1f);
			}
			else
			{
				RootItem.SetAlpha(0.5f);
			}
		}
	}

	private void ListenForTagAddOrRemoveChanged(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		BaseTagComponent tagComponent = TagComponent;
		if (tagComponent != null)
		{
			ITagTask item = tagComponent.ListenForTagAddOrRemove(tagId, onTagChange);
			TagTaskList.Add(item);
		}
	}

	private void ClearAllTagCountChangedCallback()
	{
		if (TagTaskList.Count <= 0)
		{
			return;
		}
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	public void Tick(float delta)
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		if (!IsShowOrShowing && !IsHiding)
		{
			if (IsLogicVisible() && ChildVisible && FormVisible)
			{
				RefreshActiveAndPosition();
				if (IsInScreen)
				{
					SetVisible(value: true);
				}
			}
		}
		else
		{
			RefreshActiveAndPosition();
			if (!IsInScreen && TargetVisible)
			{
				SetVisible(value: false);
			}
		}
	}

	private void RefreshActiveAndPosition()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null)
		{
			return;
		}
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || !monsterEntityHandle.Valid)
		{
			EntityHandle? tempMonsterEntityHandle = TempMonsterEntityHandle;
			if (tempMonsterEntityHandle == null || !tempMonsterEntityHandle.Valid)
			{
				return;
			}
		}
		Nullable worldLocation = GetWorldLocation();
		if (worldLocation.HasValue)
		{
			IsInScreen = HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.Value, ScreenPos);
			if (IsInScreen)
			{
				RootItem.SetAnchorOffset(ScreenPos.ToUeVector2D(false));
			}
		}
	}

	private Nullable GetWorldLocation()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = MonsterEntityHandle ?? TempMonsterEntityHandle;
		if (entityHandle == null)
		{
			return null;
		}
		if (!(((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().Owner is TsBaseCharacter tsBaseCharacter))
		{
			return null;
		}
		USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
		string text = MonsterWeaknessComp?.TargetSocket;
		FName val = (FName)((!string.IsNullOrEmpty(text)) ? new FName(text) : (TempTargetSocket ?? hitCaseSocket));
		return ((USceneComponent)mesh).D_GetSocketLocation(val);
	}

	private void RefreshVisible()
	{
		RefreshLogicVisible();
		if (IsLogicVisible() && ChildVisible && FormVisible)
		{
			if (!Info.Instance.IsInTouch())
			{
				RefreshActiveAndPosition();
			}
			else
			{
				IsInScreen = true;
			}
			if (IsInScreen)
			{
				SetVisible(value: true);
			}
			else
			{
				SetVisible(value: false);
			}
		}
		else
		{
			SetVisible(value: false);
		}
	}

	private void SetVisible(bool value)
	{
		TargetVisible = value;
		if (TargetVisible == CurVisible)
		{
			RemoveNextTick();
		}
		else
		{
			AddNextTick();
		}
	}

	private void AddNextTick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (NextTick == null)
		{
			NextTick = TimerSystem.Instance.Next((TTimerAction)OnNextTick, (Stat)null, (string)null);
		}
	}

	private void RemoveNextTick()
	{
		if (NextTick != null)
		{
			TimerSystem.Instance.Remove(NextTick);
			NextTick = null;
		}
	}

	private void OnNextTick(float _)
	{
		NextTick = null;
		if (CurVisible == TargetVisible)
		{
			return;
		}
		CurVisible = TargetVisible;
		if (CurVisible)
		{
			Show();
			if (CloseTimer != null)
			{
				TimerSystem.Instance.Remove(CloseTimer);
				CloseTimer = null;
				Promise.SetResult();
				Promise = null;
			}
		}
		else
		{
			Hide();
		}
	}

	private void AddTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (Timer == null)
		{
			Timer = TimerSystem.Instance.Forever((TTimerAction)OnTimer, 200f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RemoveTimer()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	private void OnTimer(float _)
	{
		bool distanceValid = DistanceValid;
		RefreshEntityDistanceValid();
		if (distanceValid != DistanceValid)
		{
			RefreshVisible();
		}
	}

	private void RefreshEntityDistanceValid()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || !monsterEntityHandle.Valid || MonsterWeaknessComp == null)
		{
			DistanceValid = false;
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			DistanceValid = false;
			return;
		}
		Vector actorLocationProxy = ((Entity)getCurrentEntity.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
		Nullable worldLocation = GetWorldLocation();
		if (!worldLocation.HasValue)
		{
			DistanceValid = false;
			return;
		}
		FVectorDouble value = worldLocation.Value;
		double num = actorLocationProxy.Z - value.Z;
		if (num < (double)(0f - UpDistance) || num > (double)DownDistance)
		{
			DistanceValid = false;
			return;
		}
		double num2 = actorLocationProxy.X - value.X;
		double num3 = actorLocationProxy.Y - value.Y;
		double num4 = num2 * num2 + num3 * num3;
		float horizontalDistance = HorizontalDistance;
		if (num4 > (double)(horizontalDistance * horizontalDistance))
		{
			DistanceValid = false;
		}
		else
		{
			DistanceValid = true;
		}
	}

	private bool IsLogicVisible()
	{
		return LogicVisible;
	}

	private bool CameraSeqVisible()
	{
		return ChildViewData.GetVisibleByReason(EBattleUiChild.BattleHud, EBattleUiVisibleReason.CameraSeq);
	}

	private void RefreshLogicVisible()
	{
		bool flag = DistanceValid && CameraSeqVisible() && TagVisible && SkillAnimVisible;
		int num = MonsterEntityHandle?.Id ?? 0;
		if (flag != LogicVisible || LastMonsterEntityId != num)
		{
			LogicVisible = flag;
			LastMonsterEntityId = num;
			EventSystem.Instance.Emit(EEventName.BreakWeaknessPanelLogicVisibleChange, flag, num);
		}
	}

	private void AddInteractionShowTimer()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		RemoveInteractionShowTimer();
		InteractionShowTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true);
			InteractionShowTimer = null;
		}), InteractionShowDelay, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveInteractionShowTimer(bool resetVisible = false)
	{
		if (InteractionShowTimer != null)
		{
			TimerSystem.Instance.Remove(InteractionShowTimer);
			InteractionShowTimer = null;
			if (resetVisible)
			{
				BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true);
			}
		}
	}

	public BreakWeaknessPanel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
	}
}
