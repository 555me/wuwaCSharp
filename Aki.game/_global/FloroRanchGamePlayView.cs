using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchGamePlayView(UiViewInfo info) : UiViewBase(info)
{
	public class EComponentDefine
	{
		public const int CloseButton = 0;

		public const int ItemCost = 1;

		public const int SpeedText = 2;

		public const int SpeedChangeButton = 3;

		public const int SpeedSprite = 4;

		public const int HelpButton = 5;

		public const int ShowButton = 6;

		public const int RightInfoRoot = 7;

		public const int BasicInfoPanel = 8;

		public const int LevelNameText = 9;

		public const int StageText = 10;

		public const int DayText = 11;

		public const int TargetText = 12;

		public const int TargetIconTexture = 13;

		public const int TargetProgressTexture = 14;

		public const int TargetProgressItem = 15;

		public const int DayProgressItem = 16;

		public const int NewDayButton = 17;

		public const int FloroSpine = 18;

		public const int FloroPanel = 19;

		public const int UseSkillButton = 20;

		public const int ToyItemRoot = 21;

		public const int ToyItemTemplate = 22;

		public const int TerrainItemRoot = 23;

		public const int TerrainItem1 = 24;

		public const int TerrainItem2 = 25;

		public const int TerrainItem3 = 26;

		public const int TerrainItem4 = 27;

		public const int TerrainItem5 = 28;

		public const int TerrainItem6 = 29;

		public const int TerrainItem7 = 30;

		public const int TerrainItem8 = 31;

		public const int TerrainItem9 = 32;

		public const int TerrainItem10 = 33;

		public const int TerrainItem11 = 34;

		public const int TerrainItem12 = 35;

		public const int TerrainItem13 = 36;

		public const int TerrainItem14 = 37;

		public const int TerrainItem15 = 38;

		public const int TerrainItem16 = 39;

		public const int TerrainItem17 = 40;

		public const int TerrainItem18 = 41;

		public const int TerrainItem19 = 42;

		public const int TerrainItem20 = 43;

		public const int SpineRootItem = 44;

		public const int SpineItemTemplate = 45;

		public const int PopupRewardPanel = 46;

		public const int ChatPanel = 47;

		public const int ChatText = 48;

		public const int ClickMaskButton = 49;

		public const int MaskPanel = 50;

		public const int LastDayIncomeTexture = 51;

		public const int LastDayIncomeText = 52;

		public const int CardNumText = 53;

		public const int LastDayDetailButton = 54;

		public const int LevelDetailButton = 55;

		public const int DebugButton = 56;

		public const int RightDebugRoot = 57;

		public const int RightMaskTexture = 58;

		public const int CardCountButton = 59;

		public const int LeafItem = 60;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public FloroRanchGamePlayView _003C_003E4__this;

		public int point;

		internal void _003CCreateTerrainItem_003Eb__0()
		{
			_003C_003E4__this.OnClickTerrainItem(point);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public FloroRanchGamePlayView _003C_003E4__this;

		public int point;

		internal void _003CCreateToyItem_003Eb__0()
		{
			_003C_003E4__this.OnClickToyItem(point);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindRoleSkillItem_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloroRanchUiRoleSkillItem> _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		public FloroRanchEntityBase skillEntity;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			FloroRanchUiRoleSkillItem roleSkillItem;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (floroRanchGamePlayView.RoleSkillItem != null)
					{
						goto IL_0075;
					}
					UniTask val = floroRanchGamePlayView.CreateRoleSkillItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindRoleSkillItem_003Ed__35>(ref val2, ref this);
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
				goto IL_0075;
				IL_0075:
				floroRanchGamePlayView.RoleSkillItem.BindData(skillEntity);
				roleSkillItem = floroRanchGamePlayView.RoleSkillItem;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(roleSkillItem);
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
	private struct _003CBindSpineItem_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloroRanchUiCardItem> _003C_003Et__builder;

		public FloroRanchEntityBase cardEntity;

		public FloroRanchGamePlayView _003C_003E4__this;

		private int _003Cpoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			FloroRanchUiCardItem result;
			try
			{
				FloroRanchUiCardItem value;
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchEntityDataComponent floroRanchEntityDataComponent = cardEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
					_003Cpoint_003E5__2 = floroRanchEntityDataComponent.Point;
					if (floroRanchGamePlayView.CardItemMap.TryGetValue(_003Cpoint_003E5__2, out value))
					{
						goto IL_00b6;
					}
					UniTask val = floroRanchGamePlayView.CreateSpineItem(_003Cpoint_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindSpineItem_003Ed__33>(ref val2, ref this);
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
				value = floroRanchGamePlayView.CardItemMap[_003Cpoint_003E5__2];
				goto IL_00b6;
				IL_00b6:
				value.BindData(cardEntity);
				value.ResetLayer();
				result = value;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CBindTerrainItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloroRanchUiTerrainItem> _003C_003Et__builder;

		public FloroRanchEntityBase terrainEntity;

		public FloroRanchGamePlayView _003C_003E4__this;

		private int _003Cpoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			FloroRanchUiTerrainItem result;
			try
			{
				FloroRanchUiTerrainItem value;
				Awaiter val2;
				if (num != 0)
				{
					_003Cpoint_003E5__2 = terrainEntity.CheckGetComponent<FloroRanchEntityDataComponent>().Point;
					if (floroRanchGamePlayView.TerrainItemMap.TryGetValue(_003Cpoint_003E5__2, out value))
					{
						goto IL_00b3;
					}
					UniTask val = floroRanchGamePlayView.CreateTerrainItem(_003Cpoint_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindTerrainItem_003Ed__29>(ref val2, ref this);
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
				value = floroRanchGamePlayView.TerrainItemMap[_003Cpoint_003E5__2];
				goto IL_00b3;
				IL_00b3:
				value.BindData(terrainEntity);
				result = value;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CBindToyItem_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloroRanchUiToyItem> _003C_003Et__builder;

		public FloroRanchEntityBase toyEntity;

		public FloroRanchGamePlayView _003C_003E4__this;

		private int _003Cpoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			FloroRanchUiToyItem result;
			try
			{
				FloroRanchUiToyItem value;
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchEntityDataComponent floroRanchEntityDataComponent = toyEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
					_003Cpoint_003E5__2 = floroRanchEntityDataComponent.Point;
					if (floroRanchGamePlayView.ToyItemMap.TryGetValue(_003Cpoint_003E5__2, out value))
					{
						goto IL_00b6;
					}
					UniTask val = floroRanchGamePlayView.CreateToyItem(_003Cpoint_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindToyItem_003Ed__31>(ref val2, ref this);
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
				value = floroRanchGamePlayView.ToyItemMap[_003Cpoint_003E5__2];
				goto IL_00b6;
				IL_00b6:
				value.BindData(toyEntity);
				result = value;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CCreateRoleSkillItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (floroRanchGamePlayView.RoleSkillItem == null)
				{
					floroRanchGamePlayView.RoleSkillItem = new FloroRanchUiRoleSkillItem();
					floroRanchGamePlayView.RoleSkillItem.BindClickSkillCallback(floroRanchGamePlayView.OnClickSkillButton);
					UniTask val2 = floroRanchGamePlayView.RoleSkillItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchGamePlayView.GetItem(19)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRoleSkillItem_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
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
	private struct _003CCreateSpineItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		public int point;

		private FloroRanchUiCardItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem item = floroRanchGamePlayView.GetItem(45);
					UUIItem item2 = floroRanchGamePlayView.GetItem(44);
					_003Citem_003E5__2 = new FloroRanchUiCardItem();
					UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					UniTask val2 = _003Citem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSpineItem_003Ed__34>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003Citem_003E5__2.BindEntityChangedCallback(floroRanchGamePlayView.OnBindEntityChanged);
				_003Citem_003E5__2.BindMoveCurve(floroRanchGamePlayView.CardMoveCurve);
				FTransform transform = floroRanchGamePlayView.TerrainItemMap[point].GetRootActor().GetTransform();
				_003Citem_003E5__2.FollowPosition(transform);
				floroRanchGamePlayView.CardItemMap[point] = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CCreateTerrainItem_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		public int point;

		private _003C_003Ec__DisplayClass30_0 _003C_003E8__1;

		private FloroRanchUiTerrainItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass30_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.point = point;
				_003Citem_003E5__2 = new FloroRanchUiTerrainItem();
				if (_003C_003E8__1.point >= 0 && _003C_003E8__1.point <= 20)
				{
					UniTask val2 = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)floroRanchGamePlayView.GetItem(24 + _003C_003E8__1.point)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTerrainItem_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0131;
				}
				Log.Instance.Error((ELogModule)248, (ELogAuthor)79, $"TerrainItem index is out of range: {_003C_003E8__1.point}", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0131:
				val.GetResult();
				_003Citem_003E5__2.BindClickPosCallback(() =>
				{
					_003C_003E8__1._003C_003E4__this.OnClickTerrainItem(_003C_003E8__1.point);
				});
				_003Citem_003E5__2.BindEntityChangedCallback(floroRanchGamePlayView.OnBindEntityChanged);
				_003Citem_003E5__2.SetInteractive(isInteractive: false);
				floroRanchGamePlayView.TerrainItemMap[_003C_003E8__1.point] = _003Citem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Citem_003E5__2 = null;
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
	private struct _003CCreateToyItem_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		public int point;

		private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

		private FloroRanchUiToyItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0169;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass32_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.point = point;
				int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
				if (_003C_003E8__1.point >= 0 && _003C_003E8__1.point < enableToyCount)
				{
					_003Citem_003E5__2 = new FloroRanchUiToyItem();
					_003Citem_003E5__2.BindClickCallback(() =>
					{
						_003C_003E8__1._003C_003E4__this.OnClickToyItem(_003C_003E8__1.point);
					});
					UUIItem item = floroRanchGamePlayView.GetItem(22);
					UUIItem item2 = floroRanchGamePlayView.GetItem(21);
					UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					UniTask val3 = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToyItem_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0169;
				}
				Log.Instance.Error((ELogModule)248, (ELogAuthor)79, $"ToyItem index is out of range: {_003C_003E8__1.point}", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0169:
				val.GetResult();
				floroRanchGamePlayView.ToyItemMap[_003C_003E8__1.point] = _003Citem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Citem_003E5__2 = null;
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
	private struct _003CInitCurve_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					FloroRanchGamePlayView floroRanchGamePlayView2 = _003C_003E4__this;
					CustomPromise<object> promise = new CustomPromise<object>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>("/Game/Aki/UI/UIResources/UiActivity/Curve/Pasture/Curve_ItemMove.Curve_ItemMove", (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						floroRanchGamePlayView2.CardMoveCurve = curve;
						promise.SetResult((object)null);
					}), 100, floroRanchGamePlayView.MemoryTag);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CInitCurve_003Ed__42>(ref val, ref this);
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
	private struct _003CInitDayProgressItem_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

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
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchGamePlayView.DayProgressItem = new FloroRanchDayProgressItem();
					UUIItem item = floroRanchGamePlayView.GetItem(16);
					UniTask val = floroRanchGamePlayView.DayProgressItem.CreateByResourceIdAsync("PnlDayStateB", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDayProgressItem_003Ed__40>(ref val2, ref this);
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
	private struct _003CInitEndlessDayProgressItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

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
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchGamePlayView.EndlessDayProgressItem = new FloroRanchDayProgressItem();
					UUIItem item = floroRanchGamePlayView.GetItem(16);
					UniTask val = floroRanchGamePlayView.EndlessDayProgressItem.CreateByResourceIdAsync("PnlDayState", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEndlessDayProgressItem_003Ed__41>(ref val2, ref this);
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
	private struct _003CInitPopupRewardPanel_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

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
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchGamePlayView.PopupRewardPanel = new FloroRanchPopupRewardPanel();
					UniTask val = floroRanchGamePlayView.PopupRewardPanel.CreateThenShowByActorAsync(((UActorComponent)floroRanchGamePlayView.GetItem(46)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPopupRewardPanel_003Ed__38>(ref val2, ref this);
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
				floroRanchGamePlayView.PopupRewardPanel.BindCoinChangeCallBack(floroRanchGamePlayView.OnCoinChangeCallBack);
				floroRanchGamePlayView.PopupRewardPanel.BindDiamondChangeCallBack(floroRanchGamePlayView.OnDiamondChangeCallBack);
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
	private struct _003CInitRightInfoTipItem_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		private UUIItem _003CrightInfoRoot_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CrightInfoRoot_003E5__2 = floroRanchGamePlayView.GetItem(7);
					floroRanchGamePlayView.SubTipInfoItem = new FloroRanchTerrainTipItem();
					val2 = floroRanchGamePlayView.SubTipInfoItem.CreateByResourceIdAsync("PnlMapInfo", _003CrightInfoRoot_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRightInfoTipItem_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						val.GetResult();
						((ULGUIBehaviour)floroRanchGamePlayView.GetButton(56)).RootUIComp.Get().SetUIActive(true);
						break;
					}
					IL_011a:
					val.GetResult();
					((ULGUIBehaviour)floroRanchGamePlayView.GetButton(56)).RootUIComp.Get().SetUIActive(false);
					break;
					IL_00a0:
					val.GetResult();
					floroRanchGamePlayView.MainTipInfoItem = new FloroRanchCommonTipItem();
					val2 = floroRanchGamePlayView.MainTipInfoItem.CreateByResourceIdAsync("PnlCardItemInfo", _003CrightInfoRoot_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRightInfoTipItem_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_011a;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrightInfoRoot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrightInfoRoot_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int playerGender;
				FloroRanchActivity floroRanchParamConfig;
				string[] array;
				string[] array2;
				int num2;
				string atlasPath;
				string skeletonPath;
				List<UniTask> list;
				UUIItem item;
				switch (num)
				{
				default:
					floroRanchGamePlayView.ActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
					floroRanchGamePlayView.SelectTipData = new FloroRanchTipData();
					floroRanchGamePlayView.InitSpeedInfo();
					val2 = floroRanchGamePlayView.InitCurve();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_009c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c0;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c0:
					val.GetResult();
					floroRanchGamePlayView.MainTipLevelSequencePlayer = new LevelSequencePlayer(floroRanchGamePlayView.MainTipInfoItem.GetRootItem());
					floroRanchGamePlayView.MainTipLevelSequencePlayer.BindSequenceCloseEvent(floroRanchGamePlayView.MainTipSequenceFinishEvent);
					floroRanchGamePlayView.SubTipLevelSequencePlayer = new LevelSequencePlayer(floroRanchGamePlayView.SubTipInfoItem.GetRootItem());
					floroRanchGamePlayView.SubTipLevelSequencePlayer.BindSequenceCloseEvent(floroRanchGamePlayView.SubTipSequenceFinishEvent);
					floroRanchGamePlayView.ProgressLevelSequencePlayer = new LevelSequencePlayer(floroRanchGamePlayView.GetItem(15));
					playerGender = (int)PlayerInfoModel.Instance.GetPlayerGender();
					floroRanchParamConfig = floroRanchGamePlayView.ActivityData.GetFloroRanchParamConfig();
					array = floroRanchParamConfig.Spine();
					array2 = floroRanchParamConfig.SpineSkeletonData();
					num2 = ((playerGender >= 0 && playerGender < array.Length && playerGender < array2.Length) ? playerGender : 0);
					atlasPath = array[num2];
					skeletonPath = array2[num2];
					val2 = floroRanchGamePlayView.SetSpineAssetByPath(atlasPath, skeletonPath, floroRanchGamePlayView.GetSpine(18));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					break;
					IL_009c:
					val.GetResult();
					list = new List<UniTask>
					{
						floroRanchGamePlayView.InitRightInfoTipItem(),
						floroRanchGamePlayView.InitPopupRewardPanel(),
						floroRanchGamePlayView.CreateRoleSkillItem(),
						floroRanchGamePlayView.InitDayProgressItem(),
						floroRanchGamePlayView.InitEndlessDayProgressItem()
					};
					for (int i = 0; i < 20; i++)
					{
						list.Add(floroRanchGamePlayView.CreateTerrainItem(i));
						list.Add(floroRanchGamePlayView.CreateSpineItem(i));
					}
					for (int j = 0; j < FloroRanchGamePlayModel.Instance.EnableToyCount; j++)
					{
						list.Add(floroRanchGamePlayView.CreateToyItem(j));
					}
					floroRanchGamePlayView.ItemCost = new FloroRanchCurrencyItem();
					item = floroRanchGamePlayView.GetItem(1);
					list.Add(floroRanchGamePlayView.ItemCost.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01c0;
				}
				val.GetResult();
				bool flag = floroRanchGamePlayView.ActivityData.ActivityDataType == EFloroRanchActivityDataType.Weekly;
				float num3 = 0.53f * (flag ? 0.255f : 1f);
				UActorComponent componentByClass = ((UActorComponent)floroRanchGamePlayView.GetSpine(18)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num3, num3, num3));
				EFloroRanchActivityDataType activityDataType = floroRanchGamePlayView.ActivityData.ActivityDataType;
				floroRanchGamePlayView.GetItem(60).SetUIActive(activityDataType == EFloroRanchActivityDataType.Normal);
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
	private struct _003CPlayNewDayAnim_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		private int _003CtotalDay_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtotalDay_003E5__2 = FloroRanchGamePlayModel.Instance.TotalDayCount;
					if (_003CtotalDay_003E5__2 == 1)
					{
						goto IL_00a0;
					}
					UniTask val = floroRanchGamePlayView.UiViewSequence.PlaySequenceAsync("NewDay", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewDayAnim_003Ed__50>(ref val2, ref this);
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
				goto IL_00a0;
				IL_00a0:
				if (_003CtotalDay_003E5__2 == 1)
				{
					floroRanchGamePlayView.PlayFloroAudio(EFloroRanchAudioType.Start);
				}
				floroRanchGamePlayView.RefreshCurrencyInfo();
				floroRanchGamePlayView.RefreshStageInfo();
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
	private struct _003CShowPopupReward_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGamePlayView _003C_003E4__this;

		public FloroRanchUiItemBase item;

		public EFloroRanchPopupRewardType rewardType;

		public long count;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGamePlayView floroRanchGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUITexture texture = floroRanchGamePlayView.GetTexture(13);
					FVector uIWorldPosition = ((UUIItem)texture).GetUIWorldPosition();
					uIWorldPosition.X += ((UUIItem)texture).GetWidth() / 2f;
					floroRanchGamePlayView.PopupRewardPanel.BindCoinTargetPos(uIWorldPosition);
					UniTask val = floroRanchGamePlayView.PopupRewardPanel.ShowPopupReward(item, rewardType, count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPopupReward_003Ed__71>(ref val2, ref this);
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

	private const int TERRAIN_ITEM_START_INDEX = 24;

	private int CurSpeedIndex;

	private List<int> SpeedList = new List<int>();

	private UCurveFloat CardMoveCurve;

	private FloroRanchActivityData? ActivityData;

	private FloroRanchTipData SelectTipData;

	private FloroRanchCurrencyItem? ItemCost;

	private FloroRanchDayProgressItem? DayProgressItem;

	private FloroRanchDayProgressItem? EndlessDayProgressItem;

	private FloroRanchCommonTipItem? MainTipInfoItem;

	private FloroRanchTerrainTipItem? SubTipInfoItem;

	private LevelSequencePlayer? MainTipLevelSequencePlayer;

	private LevelSequencePlayer? SubTipLevelSequencePlayer;

	private LevelSequencePlayer? ProgressLevelSequencePlayer;

	private int EventHandle;

	private TimerHandle? ChatPanelHideTimer;

	private readonly Dictionary<int, FloroRanchUiTerrainItem> TerrainItemMap = new Dictionary<int, FloroRanchUiTerrainItem>();

	private readonly Dictionary<int, FloroRanchUiCardItem> CardItemMap = new Dictionary<int, FloroRanchUiCardItem>();

	private readonly Dictionary<int, FloroRanchUiToyItem> ToyItemMap = new Dictionary<int, FloroRanchUiToyItem>();

	private FloroRanchPopupRewardPanel? PopupRewardPanel;

	private FloroRanchUiRoleSkillItem? RoleSkillItem;

	private FloroRanchDebugInfoPanel? DebugInfoPanel;

	protected override void OnRegisterComponent()
	{
		int num = 61;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (52, typeof(UUIText));
		num2++;
		span[num2] = (51, typeof(UUITexture));
		num2++;
		span[num2] = (54, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUIItem));
		num2++;
		span[num2] = (46, typeof(UUIItem));
		num2++;
		span[num2] = (47, typeof(UUIItem));
		num2++;
		span[num2] = (48, typeof(UUIText));
		num2++;
		span[num2] = (49, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (50, typeof(UUIItem));
		num2++;
		span[num2] = (53, typeof(UUIText));
		num2++;
		span[num2] = (55, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (56, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (57, typeof(UUIItem));
		num2++;
		span[num2] = (58, typeof(UUITexture));
		num2++;
		span[num2] = (59, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (60, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 11;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackButton));
		num++;
		span2[num] = (3, new Action(OnClickSpeedChangeButton));
		num++;
		span2[num] = (5, new Action(OnClickHelpButton));
		num++;
		span2[num] = (20, new Action(OnClickUseSkillButton));
		num++;
		span2[num] = (17, new Action(OnClickNewDayButton));
		num++;
		span2[num] = (54, new Action(OnClickLastDayDetailButton));
		num++;
		span2[num] = (49, new Action(HideTips));
		num++;
		span2[num] = (55, new Action(OnClickLevelDetailButton));
		num++;
		span2[num] = (6, new Action(OnClickShowButton));
		num++;
		span2[num] = (56, new Action(OnClickDebugButton));
		num++;
		span2[num] = (59, new Action(OnClickCardCountButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		SetNewDayButtonActive(bActive: false);
		SetMaskPanelActive(bActive: false);
		SetShowButtonActive(bActive: false);
		RefreshCurrencyInfo();
		RefreshStageInfo();
		GetSpine(18).SetAnimation(0, "idle", true);
		GetItem(45).SetUIActive(false);
		GetItem(47).SetUIActive(false);
		foreach (FloroRanchEntityBase showTerrainEntity in FloroRanchGamePlayModel.Instance.GetShowTerrainEntityList())
		{
			showTerrainEntity.GetUiItemComponent().PlayShowAnim();
		}
		foreach (FloroRanchEntityBase showToyEntity in FloroRanchGamePlayModel.Instance.GetShowToyEntityList())
		{
			showToyEntity.GetUiItemComponent().PlayShowAnim();
		}
		FloroRanchGamePlayModel.Instance.RoleEntity.GetUiItemComponent().PlayShowAnim();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFloroRanchStageInfoRefresh, (Action)OnFloroRanchBasicInfoRefresh);
		EventSystem.Instance.Add(EEventName.OnFloroRanchCardEntityCountChange, (Action)OnFloroRanchCardEntityCountChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFloroRanchStageInfoRefresh, (Action)OnFloroRanchBasicInfoRefresh);
		EventSystem.Instance.Remove(EEventName.OnFloroRanchCardEntityCountChange, (Action)OnFloroRanchCardEntityCountChange);
	}

	[AsyncStateMachine(typeof(_003CBindTerrainItem_003Ed__29))]
	public UniTask<FloroRanchUiTerrainItem> BindTerrainItem(FloroRanchEntityBase terrainEntity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindTerrainItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloroRanchUiTerrainItem>.Create();
		obj._003C_003E4__this = this;
		obj.terrainEntity = terrainEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindTerrainItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTerrainItem_003Ed__30))]
	private UniTask CreateTerrainItem(int point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTerrainItem_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.point = point;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTerrainItem_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBindToyItem_003Ed__31))]
	public UniTask<FloroRanchUiToyItem> BindToyItem(FloroRanchEntityBase toyEntity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindToyItem_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloroRanchUiToyItem>.Create();
		obj._003C_003E4__this = this;
		obj.toyEntity = toyEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindToyItem_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateToyItem_003Ed__32))]
	private UniTask CreateToyItem(int point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToyItem_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.point = point;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToyItem_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBindSpineItem_003Ed__33))]
	public UniTask<FloroRanchUiCardItem> BindSpineItem(FloroRanchEntityBase cardEntity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindSpineItem_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloroRanchUiCardItem>.Create();
		obj._003C_003E4__this = this;
		obj.cardEntity = cardEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindSpineItem_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSpineItem_003Ed__34))]
	private UniTask CreateSpineItem(int point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSpineItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.point = point;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSpineItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBindRoleSkillItem_003Ed__35))]
	public UniTask<FloroRanchUiRoleSkillItem> BindRoleSkillItem(FloroRanchEntityBase skillEntity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindRoleSkillItem_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloroRanchUiRoleSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.skillEntity = skillEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindRoleSkillItem_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRoleSkillItem_003Ed__36))]
	private UniTask CreateRoleSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleSkillItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleSkillItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRightInfoTipItem_003Ed__37))]
	private UniTask InitRightInfoTipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRightInfoTipItem_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRightInfoTipItem_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPopupRewardPanel_003Ed__38))]
	private UniTask InitPopupRewardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPopupRewardPanel_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPopupRewardPanel_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitSpeedInfo()
	{
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		bool isEndlessMode = FloroRanchGamePlayModel.Instance.GetCurrentActivityData().GetFloroRanchSubDungeonData(subInstanceId).IsEndlessMode;
		SpeedList = (isEndlessMode ? FloroRanchDefine.FloroRanchEndlessSpeedList : FloroRanchDefine.FloroRanchSpeedList);
		int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.FloroRanchSpeed, 1);
		if (player != 0)
		{
			CurSpeedIndex = SpeedList.IndexOf(player);
			if (CurSpeedIndex == -1)
			{
				CurSpeedIndex = SpeedList.Count - 1;
			}
		}
		player = SpeedList[CurSpeedIndex];
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchSpeed, player);
		Log.Instance.Info((ELogModule)248, (ELogAuthor)79, $"speed: {player}, CurSpeedIndex: {CurSpeedIndex}", default(ReadOnlySpan<(string, object)>));
		FloroRanchGamePlayModel.Instance.SetTimeDilation(player);
		if (player == 50)
		{
			GetText(2).SetText("MAX", true);
		}
		else
		{
			GetText(2).SetText("×" + player.ToString("F1"), true);
		}
		((UUIItem)GetSprite(4)).SetUIActive(CurSpeedIndex != 0);
	}

	[AsyncStateMachine(typeof(_003CInitDayProgressItem_003Ed__40))]
	private UniTask InitDayProgressItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDayProgressItem_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDayProgressItem_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEndlessDayProgressItem_003Ed__41))]
	private UniTask InitEndlessDayProgressItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEndlessDayProgressItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEndlessDayProgressItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurve_003Ed__42))]
	private UniTask InitCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurve_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurve_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshCurrencyInfo()
	{
		FloroRanchCurrencyData coinData = FloroRanchGamePlayModel.Instance.CoinData;
		FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
		long amount = coinData.GetAmount();
		long stageTarget = FloroRanchGamePlayModel.Instance.StageTarget;
		GetText(12).SetText(FloroRanchModel.Instance.GetCoinText(amount) + "/" + FloroRanchModel.Instance.GetCoinText(stageTarget), true);
		GetTexture(14).SetFillAmount((float)amount * 1f / (float)stageTarget);
		ItemCost.SetCurrencyData(diamondData);
		long lastDayIncome = FloroRanchGamePlayModel.Instance.GetLastDayIncome();
		GetText(52).SetText(FloroRanchModel.Instance.GetCoinText(lastDayIncome), true);
		SetTextureByPath(coinData.ConfigData.GetSmallIcon(), GetTexture(51));
		SetTextureByPath(coinData.ConfigData.GetSmallIcon(), GetTexture(13));
	}

	private void RefreshStageInfo()
	{
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		FloroRanchSubDungeonData floroRanchSubDungeonData = ActivityData.GetFloroRanchSubDungeonData(subInstanceId);
		FloroRanchDungeonData floroRanchDungeonData = ActivityData.GetFloroRanchDungeonData(floroRanchSubDungeonData.InstanceId);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), floroRanchDungeonData.GetDungeonName());
		int curStage = FloroRanchGamePlayModel.Instance.CurStage;
		bool isEndlessMode = FloroRanchGamePlayModel.Instance.IsEndlessMode;
		if (isEndlessMode)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Farm_Stage1", new _003C_003Ez__ReadOnlySingleElementList<object>(curStage));
		}
		else
		{
			int maxStage = floroRanchSubDungeonData.GetMaxStage();
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Farm_Stage2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curStage, maxStage }));
		}
		EndlessDayProgressItem.SetUiActive(isEndlessMode);
		DayProgressItem.SetUiActive(!isEndlessMode);
		int remindDay = FloroRanchGamePlayModel.Instance.RemindDay;
		int stageDayCount = FloroRanchGamePlayModel.Instance.StageDayCount;
		if (isEndlessMode)
		{
			EndlessDayProgressItem.RefreshDay(remindDay, stageDayCount);
		}
		else
		{
			DayProgressItem.RefreshDay(remindDay, stageDayCount);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "Farm_DaySum", new _003C_003Ez__ReadOnlySingleElementList<object>(FloroRanchGamePlayModel.Instance.TotalDayCount));
		SetCardNumText();
	}

	private void OnBindEntityChanged(int point)
	{
		FloroRanchEntityBase? floroRanchEntityBase = TerrainItemMap[point]?.GetEntity();
		FloroRanchEntityBase floroRanchEntityBase2 = CardItemMap[point]?.GetEntity();
		bool flag = floroRanchEntityBase == null && floroRanchEntityBase2 == null;
		TerrainItemMap[point]?.SetInteractive(!flag);
	}

	public void SetNewDayButtonActive(bool bActive)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(17);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(bActive);
		}
	}

	public void SetShowButtonActive(bool bActive)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(bActive);
		}
	}

	public void SetMaskPanelActive(bool bActive)
	{
		UUIItem? item = GetItem(50);
		if (item != null)
		{
			item.SetUIActive(bActive);
		}
	}

	public void SetToyPanelActive(bool bActive)
	{
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(bActive);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayNewDayAnim_003Ed__50))]
	public UniTask PlayNewDayAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayNewDayAnim_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayNewDayAnim_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRemoveEntity(FloroRanchEntityBase entity)
	{
		EFloroRanchEntityType entityType = entity.EntityType;
		int point = entity.CheckGetComponent<FloroRanchEntityDataComponent>().Point;
		switch (entityType)
		{
		case EFloroRanchEntityType.Card:
		{
			FloroRanchEntityBase terrainEntityByPoint = FloroRanchGamePlayModel.Instance.GetTerrainEntityByPoint(point);
			ChangeTerrainSelectTipByEntity(null, terrainEntityByPoint);
			break;
		}
		case EFloroRanchEntityType.Toy:
			ChangeToySelectTipByEntity(null);
			break;
		}
		RefreshCurrencyInfo();
	}

	private void ChangeTerrainSelectTipByEntity(FloroRanchEntityBase? mainEntity, FloroRanchEntityBase? subEntity)
	{
		SelectTipData.ChangeTipInfo(EFloroRanchTipType.Terrain, mainEntity, subEntity);
		ShowTips();
	}

	private void ChangeTerrainSelectTip(int point)
	{
		FloroRanchEntityBase terrainEntityByPoint = FloroRanchGamePlayModel.Instance.GetTerrainEntityByPoint(point);
		FloroRanchEntityBase cardEntityByPoint = FloroRanchGamePlayModel.Instance.GetCardEntityByPoint(point);
		SelectTipData.ChangeTipInfo(EFloroRanchTipType.Terrain, cardEntityByPoint, terrainEntityByPoint);
		ShowTips();
	}

	private void ChangeToySelectTipByEntity(FloroRanchEntityBase? mainEntity)
	{
		SelectTipData.ChangeTipInfo(EFloroRanchTipType.Toy, mainEntity, null);
		ShowTips();
	}

	private void ChangeToySelectTip(int point)
	{
		FloroRanchEntityBase toyEntityByPoint = FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(point);
		SelectTipData.ChangeTipInfo(EFloroRanchTipType.Toy, toyEntityByPoint, null);
		ShowTips();
	}

	private void ChangeCardItemSelectState(int point)
	{
		FloroRanchEntityBase cardEntityByPoint = FloroRanchGamePlayModel.Instance.GetCardEntityByPoint(point);
		if (cardEntityByPoint == null)
		{
			SelectTipData.ChangeTipInfo(EFloroRanchTipType.None, null, null);
		}
		else
		{
			SelectTipData.ChangeTipInfo(EFloroRanchTipType.Terrain, cardEntityByPoint, null);
		}
		ChangeItemSelectState();
	}

	private void ShowTips()
	{
		FloroRanchEntityBase lastMainEntityData = SelectTipData.LastMainEntityData;
		FloroRanchEntityBase lastSubEntityData = SelectTipData.LastSubEntityData;
		FloroRanchEntityBase? mainEntityData = SelectTipData.MainEntityData;
		FloroRanchEntityBase subEntityData = SelectTipData.SubEntityData;
		EFloroRanchTipType lastTipType = SelectTipData.LastTipType;
		EFloroRanchTipType tipType = SelectTipData.TipType;
		bool playAnim = lastTipType == EFloroRanchTipType.None || tipType == EFloroRanchTipType.None;
		if (mainEntityData != null)
		{
			ShowMainTip(playAnim);
		}
		else if (lastMainEntityData != null)
		{
			HideMainTip(playAnim);
		}
		if (subEntityData != null)
		{
			ShowSubTip(playAnim);
		}
		else if (lastSubEntityData != null)
		{
			HideSubTip(playAnim);
		}
		ChangeItemSelectState();
	}

	private void HideTips()
	{
		SelectTipData.Clear();
		ShowTips();
		HideMaskButton();
	}

	private void StopSequenceIfPlaying(LevelSequencePlayer player, string sequenceName)
	{
		if (player.IsPlayingSequence(sequenceName))
		{
			player.StopSequenceByKey(sequenceName);
		}
	}

	private void HideSubTip(bool playAnim = true)
	{
		StopSequenceIfPlaying(SubTipLevelSequencePlayer, "Start");
		SubTipLevelSequencePlayer.PlayLevelSequenceByName("Close");
		if (!playAnim)
		{
			SubTipLevelSequencePlayer.EndSequenceLastFrame("Close");
			SubTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void HideMainTip(bool playAnim = true)
	{
		StopSequenceIfPlaying(MainTipLevelSequencePlayer, "Start");
		MainTipLevelSequencePlayer.PlayLevelSequenceByName("Close");
		if (!playAnim)
		{
			MainTipLevelSequencePlayer.EndSequenceLastFrame("Close");
			MainTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void ShowSubTip(bool playAnim = true)
	{
		FloroRanchEntityBase subEntityData = SelectTipData.SubEntityData;
		SubTipInfoItem.RefreshInfoTipByEntity(subEntityData);
		bool flag = SelectTipData.MainEntityData != null;
		SetSubTipHeight(flag ? 240 : 380);
		StopSequenceIfPlaying(SubTipLevelSequencePlayer, "Close");
		SubTipLevelSequencePlayer.PlayLevelSequenceByName("Start");
		if (!playAnim)
		{
			SubTipLevelSequencePlayer.EndSequenceLastFrame("Start");
		}
		ShowMaskButton();
	}

	private void ShowMainTip(bool playAnim = true)
	{
		FloroRanchEntityBase mainEntityData = SelectTipData.MainEntityData;
		MainTipInfoItem?.RefreshInfoTipByParam(new FloroRanchCommonTipParam
		{
			TipType = EFloroRanchCommonTipType.Entity,
			EntityData = mainEntityData,
			RemoveCallback = OnRemoveEntity,
			CurrencyData = null
		});
		StopSequenceIfPlaying(MainTipLevelSequencePlayer, "Close");
		MainTipLevelSequencePlayer.PlayLevelSequenceByName("Start");
		if (!playAnim)
		{
			MainTipLevelSequencePlayer.EndSequenceLastFrame("Start");
		}
		ShowMaskButton();
	}

	private void SetSubTipHeight(float height)
	{
		UUIItem val = SubTipInfoItem?.GetRootItem();
		if (val != null)
		{
			val.SetHeight(height);
		}
	}

	private void MainTipSequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			MainTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void SubTipSequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SubTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void ChangeItemSelectState()
	{
		SetItemSelectState(SelectTipData.LastTipType, SelectTipData.LastMainEntityData, SelectTipData.LastSubEntityData, isSelect: false);
		SetItemSelectState(SelectTipData.TipType, SelectTipData.MainEntityData, SelectTipData.SubEntityData, isSelect: true);
	}

	private void SetItemSelectState(EFloroRanchTipType tipType, FloroRanchEntityBase? mainEntityData, FloroRanchEntityBase? subEntityData, bool isSelect)
	{
		if (tipType == EFloroRanchTipType.Terrain)
		{
			int key = -1;
			if (mainEntityData != null)
			{
				key = mainEntityData.GetPoint();
			}
			else if (subEntityData != null)
			{
				key = subEntityData.GetPoint();
			}
			if (TerrainItemMap.TryGetValue(key, out FloroRanchUiTerrainItem value))
			{
				value.SetSelectState(isSelect);
			}
		}
		if (tipType == EFloroRanchTipType.Toy)
		{
			int key2 = mainEntityData?.GetPoint() ?? (-1);
			if (ToyItemMap.TryGetValue(key2, out FloroRanchUiToyItem value2))
			{
				value2.SetSelectState(isSelect);
			}
		}
	}

	private void ShowMaskButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(49)).RootUIComp.Get().SetUIActive(true);
	}

	private void HideMaskButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(49)).RootUIComp.Get().SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003CShowPopupReward_003Ed__71))]
	public UniTask ShowPopupReward(FloroRanchUiItemBase item, EFloroRanchPopupRewardType rewardType, long count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPopupReward_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.rewardType = rewardType;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPopupReward_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		FloroRanchGamePlayModel.Instance.SetTimeDilation(1);
		if (!FloroRanchGamePlayModel.Instance.IsExit)
		{
			FloroRanchGamePlayModel.Instance.ExitGame(needSettle: false);
		}
	}

	private void OnCoinChangeCallBack(long _)
	{
		RefreshCurrencyInfo();
		if (ProgressLevelSequencePlayer?.GetCurrentSequence() == "Hit")
		{
			ProgressLevelSequencePlayer?.ReplaySequenceByKey("Hit");
		}
		else
		{
			ProgressLevelSequencePlayer?.PlayLevelSequenceByName("Hit");
		}
	}

	private void OnDiamondChangeCallBack(long _)
	{
		RefreshCurrencyInfo();
	}

	public void PlayFloroAudio(EFloroRanchAudioType type)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
		}
		if (ChatPanelHideTimer != null && TimerSystem.GameplayTimeInstance.Has(ChatPanelHideTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(ChatPanelHideTimer);
			ChatPanelHideTimer = null;
		}
		FloroRanchAudioData? floroRanchRandomAudioDataByType = FloroRanchModel.Instance.GetFloroRanchRandomAudioDataByType(type, ActivityData.GetVoiceCharacterType());
		string audioText = floroRanchRandomAudioDataByType.GetAudioText();
		string audioEvent = floroRanchRandomAudioDataByType.GetAudioEvent();
		if (audioText == "")
		{
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(48), audioText);
		GetItem(47).SetUIActive(true);
		if (audioEvent != "")
		{
			EventHandle = AudioSystem.Instance.PostEvent(audioEvent, (Nullable)null, (Nullable)new PostEventArgs
			{
				CallbackMask = (ECallbackMask)1,
				CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					if ((int)callbackType == 0)
					{
						UUIItem? item = GetItem(47);
						if (item != null)
						{
							item.SetUIActive(false);
						}
					}
				}
			});
		}
		else
		{
			ChatPanelHideTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				UUIItem? item = GetItem(47);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				ChatPanelHideTimer = null;
			}), 3000f, (Stat)null, (string)null, true, 1f);
		}
		if (type == EFloroRanchAudioType.Skill)
		{
			FloroRanchGamePlayModel.Instance.RoleEntity?.GetUiItemComponent().PlaySkillAnim();
		}
	}

	private void SetCardNumText()
	{
		int ownCardEntityCount = FloroRanchGamePlayModel.Instance.OwnCardEntityCount;
		string value = "#ffffff";
		if (ownCardEntityCount >= ActivityData.CardLimitCount)
		{
			value = "#ff5d5d";
		}
		else if (ownCardEntityCount >= 20)
		{
			value = "#fec455";
		}
		GetText(53).SetText($"<color={value}>{ownCardEntityCount}</color>/{20}", true);
	}

	private void OnClickToyItem(int point)
	{
		ChangeToySelectTip(point);
	}

	private void OnClickTerrainItem(int point)
	{
		ChangeTerrainSelectTip(point);
	}

	private void OnClickUseSkillButton()
	{
		OnClickSkillButton(null);
	}

	private void OnClickSkillButton(FloroRanchEntityBase entity)
	{
		if (!FloroRanchGamePlayModel.Instance.CanFsmInsertSkillTask())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FloroRanchSkillCantUse");
			return;
		}
		HideTips();
		UiManager.Instance.OpenView(EUiViewName.FloroRanchSkillTipView, entity);
	}

	private void OnClickNewDayButton()
	{
		if (!FloroRanchGamePlayModel.Instance.CanFsmInsertSkillTask())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_NextDayLock");
			return;
		}
		HideTips();
		SetMaskPanelActive(bActive: true);
		SetNewDayButtonActive(bActive: false);
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		FloroRanchController.Instance.SendFloroRanchPlayNextDayRequest(ActivityData.Id, subInstanceId, (FloroRanchPlayNextDayResponse? response) =>
		{
			if (response != null)
			{
				RefreshCurrencyInfo();
				RefreshStageInfo();
			}
		});
	}

	private void OnClickLastDayDetailButton()
	{
		HideTips();
		UiManager.Instance.OpenView(EUiViewName.FloroRanchIncomeDetailView, new Action<int>(ChangeCardItemSelectState));
	}

	private void OnClickLevelDetailButton()
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchGamePlayExplainView);
	}

	private void OnClickShowButton()
	{
		HideTips();
		FloroRanchGamePlayModel.Instance.ShowRecordView();
	}

	private void OnClickDebugButton()
	{
		if (DebugInfoPanel.IsShowOrShowing)
		{
			DebugInfoPanel.Hide();
		}
		else
		{
			DebugInfoPanel.Show();
		}
	}

	private void OnClickCardCountButton()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("Farm_AnimalAllFull");
	}

	private void OnClickBackButton()
	{
		HideTips();
		FloroRanchGamePlayModel.Instance.PauseGame();
		FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchPauseView);
	}

	private void OnClickSpeedChangeButton()
	{
		HideTips();
		CurSpeedIndex = (CurSpeedIndex + 1) % SpeedList.Count;
		int num = SpeedList[CurSpeedIndex];
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchSpeed, num);
		FloroRanchGamePlayModel.Instance.SetTimeDilation(num);
		if (num >= 50)
		{
			GetText(2).SetText("MAX", true);
		}
		else
		{
			GetText(2).SetText("×" + num.ToString("F1"), true);
		}
		((UUIItem)GetSprite(4)).SetUIActive(CurSpeedIndex != 0);
	}

	private void OnClickHelpButton()
	{
		HideTips();
		FloroRanchActivityData? activityData = ActivityData;
		if (activityData != null && activityData.ActivityDataType == EFloroRanchActivityDataType.Weekly)
		{
			HelpController.Instance.OpenHelpById(629);
		}
		else
		{
			HelpController.Instance.OpenHelpById(354);
		}
	}

	private void OnFloroRanchBasicInfoRefresh()
	{
		RefreshCurrencyInfo();
		RefreshStageInfo();
	}

	private void OnFloroRanchCardEntityCountChange()
	{
		SetCardNumText();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "FirstTerrainWithCard")
		{
			for (int i = 0; i < 20; i++)
			{
				if (FloroRanchGamePlayModel.Instance.GetCardEntityByPoint(i) != null)
				{
					UUIItem val = TerrainItemMap.GetValueOrDefault(i)?.GetRootItem();
					if (val == null)
					{
						return null;
					}
					return new UUIItem[2] { val, val };
				}
			}
		}
		switch (text)
		{
		case "Tips":
		{
			UUIItem val3 = MainTipInfoItem?.GetRootItem();
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		case "RemoveBtn":
		{
			UUIItem val4 = MainTipInfoItem?.GetGuideUiItem("0");
			if (val4 == null)
			{
				return null;
			}
			return new UUIItem[2] { val4, val4 };
		}
		case "FirstTerrainWithRedCard":
		{
			for (int j = 0; j < 20; j++)
			{
				FloroRanchEntityBase cardEntityByPoint = FloroRanchGamePlayModel.Instance.GetCardEntityByPoint(j);
				if (cardEntityByPoint == null)
				{
					continue;
				}
				FloroRanchCardDataComponent floroRanchCardDataComponent = cardEntityByPoint.CheckGetComponent<FloroRanchCardDataComponent>();
				if (floroRanchCardDataComponent == null)
				{
					continue;
				}
				FloroRanchCardData? cardData = floroRanchCardDataComponent.CardData;
				if (cardData != null && cardData.GetCardSpecialEffect() == EFloroRanchSpecialEffectType.Red)
				{
					UUIItem val2 = TerrainItemMap.GetValueOrDefault(j)?.GetRootItem();
					if (val2 == null)
					{
						return null;
					}
					return new UUIItem[2] { val2, val2 };
				}
			}
			break;
		}
		}
		if (text == "ToyItem")
		{
			int key = int.Parse(configParams[1]);
			ToyItemMap.TryGetValue(key, out FloroRanchUiToyItem value);
			if (value == null)
			{
				return null;
			}
			return new UUIItem[2]
			{
				value.GetRootItem(),
				value.GetRootItem()
			};
		}
		return null;
	}
}
