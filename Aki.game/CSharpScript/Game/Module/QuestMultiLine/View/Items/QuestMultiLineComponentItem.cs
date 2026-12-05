using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineComponentItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineComponentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineComponentItem questMultiLineComponentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questMultiLineComponentItem.DialogLeftPanel = new QuestMultiLineDialogueItem();
					questMultiLineComponentItem.DialogRightPanel = new QuestMultiLineDialogueItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						questMultiLineComponentItem.DialogLeftPanel.CreateByActorAsync(((UActorComponent)questMultiLineComponentItem.GetItem(4)).GetOwner()),
						questMultiLineComponentItem.DialogRightPanel.CreateByActorAsync(((UActorComponent)questMultiLineComponentItem.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CPlayAppearAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineComponentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineComponentItem questMultiLineComponentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				UUIItem? rootItem = questMultiLineComponentItem.RootItem;
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
				if (questMultiLineComponentItem.SequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = questMultiLineComponentItem.SequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAppearAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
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
	private struct _003CRefreshComponent_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineComponentItem _003C_003E4__this;

		public QuestMultiLineComponentData componentData;

		private UUIExtendToggleSpriteTransition _003CroleBgTransition_003E5__2;

		private UUIItem _003CroleBgItem_003E5__3;

		private string _003ChoverPath_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineComponentItem questMultiLineComponentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02b9;
					}
					questMultiLineComponentItem.ComponentData = componentData;
					questMultiLineComponentItem.SetClickable(QuestMultiLineUtils.IsComponentClickable(componentData));
					IntVector2D value = questMultiLineComponentItem.ComponentData.Location.Value;
					float num2 = value.X;
					value = questMultiLineComponentItem.ComponentData.Location.Value;
					FVector2D anchorOffset = new FVector2D(num2, (float)value.Y);
					questMultiLineComponentItem.RootItem.SetAnchorOffset(anchorOffset);
					bool flag = QuestMultiLineUtils.IsMultiPersonAvatar(componentData);
					UUITexture roleTex = questMultiLineComponentItem.GetTexture(0);
					UUITexture texture = questMultiLineComponentItem.GetTexture(8);
					((UUIItem)roleTex).SetUIActive(!flag);
					((UUIItem)texture).SetUIActive(flag);
					if (flag)
					{
						questMultiLineComponentItem.SetTextureByPath(QuestMultiLineUtils.GetMultiPersonAvatarTexture(componentData), texture);
					}
					else
					{
						bool flag2 = !QuestMultiLineUtils.IsComponentClickable(componentData);
						Action<bool> callback = (bool _) =>
						{
							((UUITextureBase)roleTex).SetSizeFromTexture();
						};
						if (!flag2)
						{
							((UUIItem)roleTex).SetWidth(160f);
							((UUIItem)roleTex).SetHeight(160f);
							callback = null;
						}
						questMultiLineComponentItem.SetTextureByPath(QuestMultiLineUtils.GetComponentIconTexture(componentData), roleTex, null, callback);
					}
					_003CroleBgTransition_003E5__2 = questMultiLineComponentItem.GetUiExtendToggleSpriteTransition(6);
					AActor owner = ((UActorComponent)_003CroleBgTransition_003E5__2).GetOwner();
					USceneComponent obj = ((owner != null) ? owner.K2_GetRootComponent() : null);
					_003CroleBgItem_003E5__3 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
					if (string.IsNullOrEmpty(componentData.ComponentQualityFrame))
					{
						UUIItem val2 = _003CroleBgItem_003E5__3;
						if (val2 != null)
						{
							val2.SetUIActive(false);
						}
						goto IL_02ed;
					}
					string componentQualityFrame = componentData.ComponentQualityFrame;
					_003ChoverPath_003E5__4 = ((!string.IsNullOrEmpty(componentData.ComponentQualityFrameHold)) ? componentData.ComponentQualityFrameHold : componentQualityFrame);
					UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = _003CroleBgTransition_003E5__2;
					EToggleTransitionState[] array = new EToggleTransitionState[4];
					RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._8595E98F353E1B20573B1FF7EAE64659426898CDD26CC5F909611D59F86DDC07));
					val3 = questMultiLineComponentItem.SetExtendToggleSpriteTransitionByStateList(componentQualityFrame, uiExtendToggleSpriteTransition, array);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshComponent_003Ed__10>(ref val, ref this);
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
				val3 = questMultiLineComponentItem.SetExtendToggleSpriteTransitionByStateList(_003ChoverPath_003E5__4, _003CroleBgTransition_003E5__2, new EToggleTransitionState[2]
				{
					(EToggleTransitionState)1,
					(EToggleTransitionState)4
				});
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshComponent_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_02b9;
				IL_02b9:
				val.GetResult();
				UUIItem val4 = _003CroleBgItem_003E5__3;
				if (val4 != null)
				{
					val4.SetUIActive(true);
				}
				_003ChoverPath_003E5__4 = null;
				goto IL_02ed;
				IL_02ed:
				questMultiLineComponentItem.RefreshSelected(isSelected: false);
				questMultiLineComponentItem.RefreshRoleState(questMultiLineComponentItem.ComponentData.StatusType);
				questMultiLineComponentItem.RefreshDialogue(questMultiLineComponentItem.ComponentData);
				questMultiLineComponentItem.RefreshFightState(questMultiLineComponentItem.ComponentData);
				questMultiLineComponentItem.RefreshHeadLoopEffect(questMultiLineComponentItem.ComponentData);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleBgTransition_003E5__2 = null;
				_003CroleBgItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleBgTransition_003E5__2 = null;
			_003CroleBgItem_003E5__3 = null;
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
	private struct _003CRefreshFightState_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineComponentData componentData;

		public QuestMultiLineComponentItem _003C_003E4__this;

		private string _003Cpath_003E5__2;

		private QuestMultiLineFightStateItem _003Citem_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineComponentItem questMultiLineComponentItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				}
				Nullable componentStatusConfigById = QuestMultiLineConfig.GetComponentStatusConfigById(componentData.StatusType);
				object obj;
				if (!componentStatusConfigById.HasValue)
				{
					obj = null;
				}
				else
				{
					QuestComponentStatusType valueOrDefault = componentStatusConfigById.GetValueOrDefault();
					obj = valueOrDefault.StatusPrefab;
				}
				if (obj == null)
				{
					obj = string.Empty;
				}
				_003Cpath_003E5__2 = (string)obj;
				if (string.IsNullOrEmpty(_003Cpath_003E5__2))
				{
					questMultiLineComponentItem.FightStateItem?.SetUiActive(visibility: false);
				}
				else
				{
					((UUIItem)questMultiLineComponentItem.GetSprite(2)).SetUIActive(false);
					if (questMultiLineComponentItem.FightStateItem == null || !(_003Cpath_003E5__2 == questMultiLineComponentItem.FightStatePrefabPath))
					{
						if (questMultiLineComponentItem.FightStateItem != null)
						{
							val = questMultiLineComponentItem.FightStateItem.DestroyAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshFightState_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_0128;
						}
						goto IL_0137;
					}
					questMultiLineComponentItem.FightStateItem.SetUiActive(visibility: true);
					questMultiLineComponentItem.FightStateItem.PlayStartAsync();
				}
				goto end_IL_000e;
				IL_0128:
				val.GetResult();
				questMultiLineComponentItem.FightStateItem = null;
				goto IL_0137;
				IL_01ba:
				val2.GetResult();
				questMultiLineComponentItem.FightStateItem = _003Citem_003E5__3;
				questMultiLineComponentItem.FightStatePrefabPath = _003Cpath_003E5__2;
				_003Citem_003E5__3.SetUiActive(visibility: true);
				_003Citem_003E5__3.PlayStartAsync();
				goto end_IL_000e;
				IL_0137:
				UUIItem item = questMultiLineComponentItem.GetItem(7);
				if (item != null)
				{
					_003Citem_003E5__3 = new QuestMultiLineFightStateItem();
					UniTask val3 = _003Citem_003E5__3.CreateByPathAsync(_003Cpath_003E5__2, item);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshFightState_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_01ba;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__2 = null;
				_003Citem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__2 = null;
			_003Citem_003E5__3 = null;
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

	private const float ROLE_ICON_DESIGN_SIZE = 160f;

	private Action<QuestMultiLineComponentData>? ComponentFunction;

	private QuestMultiLineComponentData? ComponentData;

	private QuestMultiLineDialogueItem? DialogLeftPanel;

	private QuestMultiLineDialogueItem? DialogRightPanel;

	private LevelSequencePlayer? SequencePlayer;

	private QuestMultiLineFightStateItem? FightStateItem;

	private string FightStatePrefabPath = string.Empty;

	private string HeadLoopEffectKey = string.Empty;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIExtendToggleSpriteTransition)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action<EToggleState>(OnToggleClickComponent)) };
	}

	[AsyncStateMachine(typeof(_003CRefreshComponent_003Ed__10))]
	public UniTask RefreshComponent(QuestMultiLineComponentData componentData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshComponent_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshComponent_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer?.Clear();
		SequencePlayer = null;
		if (FightStateItem != null)
		{
			FightStateItem.DestroyAsync();
			FightStateItem = null;
		}
	}

	public void RefreshSelected(bool isSelected)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetUIActive(isSelected);
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			EToggleState val = (EToggleState)(isSelected ? 1 : 0);
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
		if (isSelected)
		{
			AudioSystem.Instance.PostEvent("play_ui_missionmap_roleitem_click");
		}
	}

	public void RefreshRoleState(int statusType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (statusType == 0)
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
			return;
		}
		((UUIItem)GetSprite(2)).SetUIActive(true);
		QuestComponentStatusType value = QuestMultiLineConfig.GetComponentStatusConfigById(statusType).Value;
		string statusIcon = value.StatusIcon;
		if (!string.IsNullOrEmpty(statusIcon))
		{
			((UUIItem)GetSprite(2)).SetUIActive(true);
			SetSpriteByPath(statusIcon, GetSprite(2), setSize: false);
		}
		else
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
		}
	}

	public void SetComponentFunction(Action<QuestMultiLineComponentData> componentFunction)
	{
		ComponentFunction = componentFunction;
	}

	public void SetClickable(bool clickable)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(clickable);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshFightState_003Ed__18))]
	private UniTask RefreshFightState(QuestMultiLineComponentData componentData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshFightState_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshFightState_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHeadLoopEffect(QuestMultiLineComponentData componentData)
	{
		if (SequencePlayer == null)
		{
			return;
		}
		string text = componentData.HeadLoopEffect ?? string.Empty;
		if (text == HeadLoopEffectKey)
		{
			if (!string.IsNullOrEmpty(text) && !SequencePlayer.IsPlayingSequence(text))
			{
				SequencePlayer.PlayLevelSequenceByName(text);
			}
			return;
		}
		if (!string.IsNullOrEmpty(HeadLoopEffectKey))
		{
			SequencePlayer.StopSequenceByKey(HeadLoopEffectKey);
		}
		HeadLoopEffectKey = text;
		if (!string.IsNullOrEmpty(text))
		{
			SequencePlayer.PlayLevelSequenceByName(text);
		}
	}

	public void RefreshDialogueSide()
	{
		if (ComponentData != null)
		{
			RefreshDialogue(ComponentData);
		}
	}

	private void RefreshDialogue(QuestMultiLineComponentData componentData)
	{
		if (QuestMultiLineUtils.IsComponentFinish(componentData))
		{
			DialogLeftPanel?.SetDialogueActive(active: false);
			DialogRightPanel?.SetDialogueActive(active: false);
			return;
		}
		bool flag = ShouldUseLeftDialogue();
		DialogLeftPanel?.SetDialogueActive(flag);
		DialogRightPanel?.SetDialogueActive(!flag);
		(flag ? DialogLeftPanel : DialogRightPanel)?.RefreshDialogue(componentData);
	}

	private bool ShouldUseLeftDialogue()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		if (item == null || item2 == null)
		{
			return false;
		}
		ULGUIBPLibrary.GetUIWorldPosForceUpdate(item);
		ULGUIBPLibrary.GetUIWorldPosForceUpdate(item2);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)((UActorComponent)item).GetOwner());
		FVector2D val = new FVector2D(1f, 0.5f);
		if (item.GetPositionInViewportWithPivot(true, ref val).X <= viewportSize.X)
		{
			return false;
		}
		val = new FVector2D(0f, 0.5f);
		if (item2.GetPositionInViewportWithPivot(true, ref val).X >= 0f)
		{
			return true;
		}
		return false;
	}

	private void OnClickComponent()
	{
		if (QuestMultiLineUtils.IsComponentClickable(ComponentData))
		{
			ComponentFunction?.Invoke(ComponentData);
		}
	}

	private void OnToggleClickComponent(EToggleState state)
	{
		OnClickComponent();
	}

	public void SetVisibleForAnim(bool visible)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visible);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAppearAsync_003Ed__26))]
	public UniTask PlayAppearAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAppearAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAppearAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
