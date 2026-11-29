using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemView : UiPanelBase
{
	private class EComponent
	{
		public const int ItemToggle = 0;

		public const int SpriteQualityBgOne = 1;

		public const int SpriteQualityBgTwo = 2;

		public const int SpriteQualityBgThree = 3;

		public const int SpriteQualityBgFour = 4;

		public const int SpriteRainbow = 5;

		public const int TexIcon = 6;

		public const int TextName = 7;

		public const int Content = 8;

		public const int TopContent = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApply_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public object data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = pinballItemView.ClearShopNewTagAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0078;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0182;
					}
					IL_0182:
					val.GetResult();
					break;
					IL_0078:
					val.GetResult();
					pinballItemView.ClearVisibleComponent();
					pinballItemView.Data = data;
					if (data is IPinballItemDataWeapon { Type: EPinballItemType.Weapon } pinballItemDataWeapon)
					{
						val2 = pinballItemView.ApplyTypeWeapon(pinballItemDataWeapon);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0101;
					}
					if (data is IPinballItemDataRole { Type: EPinballItemType.Role } pinballItemDataRole)
					{
						val2 = pinballItemView.ApplyTypeRole(pinballItemDataRole);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApply_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0182;
					}
					if (data is IPinballItemDataItem { Type: EPinballItemType.Item } pinballItemDataItem)
					{
						pinballItemView.ApplyTypeItem(pinballItemDataItem);
					}
					else if (data is IPinballItemDataMonster { Type: EPinballItemType.Monster } pinballItemDataMonster)
					{
						pinballItemView.ApplyTypeMonster(pinballItemDataMonster);
					}
					break;
					IL_0101:
					val.GetResult();
					break;
				}
				pinballItemView.RefreshComponentVisible();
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
	private struct _003CApplyTypeRole_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public IPinballItemDataRole data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03dc;
				}
				pinballItemView.ApplyBase();
				Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(data.Id);
				if (!pinballRoleConfigById.HasValue)
				{
					Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)data.Id)));
				}
				else
				{
					PinballRoleConfig value = pinballRoleConfigById.Value;
					pinballItemView.TrySetTextureByPath(value.Icon, pinballItemView.GetTexture(6));
					if (data.BottomPlainText != null)
					{
						pinballItemView.RefreshTxt(data.BottomPlainText);
						goto IL_0173;
					}
					if (data.BottomText != null)
					{
						pinballItemView.RefreshTxtByTableTextArgNew(data.BottomText);
						goto IL_0173;
					}
					RoleConfig instance = RoleConfig.Instance;
					Nullable val2;
					if (instance == null)
					{
						val2 = null;
					}
					else
					{
						value = pinballRoleConfigById.Value;
						val2 = instance.GetRoleConfig(value.RoleId);
					}
					Nullable val3 = val2;
					if (val3.HasValue)
					{
						RoleInfo value2 = val3.Value;
						pinballItemView.RefreshTxtByTextId(value2.Name);
						goto IL_0173;
					}
					Log instance2 = Log.Instance;
					value = pinballRoleConfigById.Value;
					instance2.Error((ELogModule)335, (ELogAuthor)88, "角色表角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)value.RoleId)));
				}
				goto end_IL_000e;
				IL_03dc:
				val.GetResult();
				goto end_IL_000e;
				IL_0173:
				pinballItemView.TrySetSpriteByPath("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/ComItem/SP_ComItemBg3Role.SP_ComItemBg3Role", pinballItemView.GetSprite(3), setSize: false);
				pinballItemView.RefreshColor(roleColorList);
				bool valueOrDefault = data.IsRecommend == true;
				bool bNewIfNull = data.BdId.HasValue && data.BdId > 0;
				bool bNewIfNull2 = data.ClassId.HasValue && data.ClassId > 0;
				bool valueOrDefault2 = data.IsLocked == true;
				bool valueOrDefault3 = data.IsUnavailable == true;
				EPinballItemComponentLayer layer = EPinballItemComponentLayer.Normal;
				EPinballItemComponentLayer layer2 = EPinballItemComponentLayer.Top;
				UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
				{
					pinballItemView.RefreshComponent(typeof(PinballItemGridRoleRecommendComponent), valueOrDefault, layer, valueOrDefault).AsUniTask(),
					pinballItemView.RefreshComponent(typeof(PinballItemGridRoleBdComponent), bNewIfNull, layer, data.BdId).AsUniTask(),
					pinballItemView.RefreshComponent(typeof(PinballItemGridRoleClassComponent), bNewIfNull2, layer, data.ClassId).AsUniTask(),
					pinballItemView.RefreshComponent(typeof(PinballItemGridLockComponent), valueOrDefault2, layer, data.IsLocked).AsUniTask(),
					pinballItemView.RefreshComponent(typeof(PinballItemGridUnavailableWeaponComponent), valueOrDefault3, layer2, valueOrDefault3).AsUniTask()
				});
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyTypeRole_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_03dc;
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
	private struct _003CApplyTypeWeapon_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public IPinballItemDataWeapon data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_034e;
				}
				pinballItemView.ApplyBase();
				Nullable val2 = PinballConfig.Instance?.GetPinballWeaponConfigById(data.Id);
				if (!val2.HasValue)
				{
					Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "没有对应武器配置", new ReadOnlySpan<(string, object)>(("id", (object)data.Id)));
				}
				else
				{
					PinballWeaponConfig value = val2.Value;
					pinballItemView.TrySetTextureByPath(value.Icon, pinballItemView.GetTexture(6));
					Dictionary<int, string[]> qualityColorListMap = PinballItemView.qualityColorListMap;
					value = val2.Value;
					if (qualityColorListMap.TryGetValue(value.QualityId, out string[] value2))
					{
						value = val2.Value;
						pinballItemView.TrySetTextureByPath(value.Icon, pinballItemView.GetTexture(6));
						pinballItemView.RefreshColor(value2);
						value = val2.Value;
						pinballItemView.RefreshRainbow(value.QualityId == 5);
						value = val2.Value;
						pinballItemView.RefreshTxtByTextId(value.Name);
						bool valueOrDefault = data.IsUnavailable == true;
						bool valueOrDefault2 = data.IsLocked == true;
						bool bNewIfNull = data.RoleId.HasValue && data.RoleId > 0;
						bool valueOrDefault3 = data.IsRecommendedWeapon == true;
						EPinballItemComponentLayer layer = EPinballItemComponentLayer.Normal;
						EPinballItemComponentLayer layer2 = EPinballItemComponentLayer.Top;
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
						{
							pinballItemView.RefreshComponent(typeof(PinballItemGridUnavailableWeaponComponent), valueOrDefault, layer2, valueOrDefault).AsUniTask(),
							pinballItemView.RefreshComponent(typeof(PinballItemGridLockComponent), valueOrDefault2, layer, valueOrDefault2).AsUniTask(),
							pinballItemView.RefreshComponent(typeof(PinballItemGridRoleHeadComponent), bNewIfNull, layer, data.RoleId).AsUniTask(),
							pinballItemView.RefreshReduceBtnComponent(data.NeedReduceBtn == true),
							pinballItemView.RefreshComponent(typeof(PinballItemGridWeaponReplaceComponent), valueOrDefault3, layer, valueOrDefault3).AsUniTask()
						});
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyTypeWeapon_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_034e;
					}
					Log instance = Log.Instance;
					value = val2.Value;
					instance.Error((ELogModule)335, (ELogAuthor)88, "没有对应品质颜色列表", new ReadOnlySpan<(string, object)>(("qualityId", (object)value.QualityId)));
				}
				goto end_IL_000e;
				IL_034e:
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
	private struct _003CClearShopNewTagAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (pinballItemView.ShopNewTagView != null)
				{
					val = pinballItemView.ShopNewTagView.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClearShopNewTagAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
				pinballItemView.ShopNewTagView = null;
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
	private struct _003CCreateComponent_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PinballItemGridComponentBase> _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public Type componentClass;

		public EPinballItemComponentLayer layer;

		private PinballItemGridComponentBase _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			PinballItemGridComponentBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				if (!pinballItemView.ComponentMap.TryGetValue(componentClass, out _003Ccomponent_003E5__2))
				{
					_003Ccomponent_003E5__2 = (PinballItemGridComponentBase)Activator.CreateInstance(componentClass);
					_003Ccomponent_003E5__2.OnComponentVisibleChanged = pinballItemView.OnComponentVisibleChanged;
					pinballItemView.ComponentMap[componentClass] = _003Ccomponent_003E5__2;
					UniTask val2 = _003Ccomponent_003E5__2.CreateByResourceIdAsync(_003Ccomponent_003E5__2.GetResourceId(), pinballItemView.GetParentItem(layer));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateComponent_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				result = _003Ccomponent_003E5__2;
				goto end_IL_000e;
				IL_00ef:
				val.GetResult();
				result = _003Ccomponent_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CRefreshComponent_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PinballItemGridComponentBase> _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public Type gridClass;

		public bool bNewIfNull;

		public EPinballItemComponentLayer layer;

		public object[] args;

		private Awaiter<PinballItemGridComponentBase> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			PinballItemGridComponentBase result;
			try
			{
				PinballItemGridComponentBase pinballItemGridComponentBase;
				Awaiter<PinballItemGridComponentBase> val;
				if (num != 0)
				{
					pinballItemGridComponentBase = pinballItemView.GetComponentByType(gridClass);
					if (!((pinballItemGridComponentBase == null) & bNewIfNull))
					{
						goto IL_0097;
					}
					val = pinballItemView.CreateComponent(gridClass, layer).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PinballItemGridComponentBase>, _003CRefreshComponent_003Ed__44>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				pinballItemGridComponentBase = val.GetResult();
				goto IL_0097;
				IL_0097:
				pinballItemGridComponentBase?.Refresh(args);
				result = pinballItemGridComponentBase;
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
	private struct _003CRefreshFormationNumberComponent_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public bool isVisible;

		public int formationId;

		private Awaiter<PinballItemGridComponentBase?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter<PinballItemGridComponentBase> val;
				if (num != 0)
				{
					val = pinballItemView.RefreshComponent(typeof(PinballItemGridRoleNumberComponent), isVisible, EPinballItemComponentLayer.Normal, formationId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PinballItemGridComponentBase>, _003CRefreshFormationNumberComponent_003Ed__52>(ref val, ref this);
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
	private struct _003CRefreshReduceBtnComponent_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public bool isVisible;

		private Awaiter<PinballItemGridComponentBase?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter<PinballItemGridComponentBase> val;
				if (num != 0)
				{
					val = pinballItemView.RefreshComponent(typeof(PinballItemGridReduceBtnComponent), isVisible, EPinballItemComponentLayer.Normal, isVisible).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PinballItemGridComponentBase>, _003CRefreshReduceBtnComponent_003Ed__51>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() is PinballItemGridReduceBtnComponent pinballItemGridReduceBtnComponent)
				{
					if (isVisible)
					{
						pinballItemGridReduceBtnComponent.BindReduceButtonCallback(pinballItemView.OnClickedReduceButton);
						pinballItemGridReduceBtnComponent.BindLongPressCallback(pinballItemView.OnReduceButtonLongPressActive);
					}
					else
					{
						pinballItemGridReduceBtnComponent.UnBindReduceButtonCallback();
						pinballItemGridReduceBtnComponent.UnBindLongPressCallback();
					}
				}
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
	private struct _003CSyncShopNewTagAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemView _003C_003E4__this;

		public CommonGameplayShopItemProxy proxy;

		private int _003Cgeneration_003E5__2;

		private PinballShopItemNewTagView _003CtagView_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemView pinballItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					_003Cgeneration_003E5__2 = ++pinballItemView.ShopNewTagSyncGeneration;
					UUIItem item = pinballItemView.GetItem(8);
					if (item != null)
					{
						int num2 = proxy.GoodsData?.GetGoodsId() ?? 0;
						bool flag = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, num2);
						UniTask val3;
						if (num2 <= 0 || flag)
						{
							val3 = pinballItemView.ClearShopNewTagAsync();
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSyncShopNewTagAsync_003Ed__31>(ref val2, ref this);
								return;
							}
							goto IL_00da;
						}
						if (pinballItemView.ShopNewTagView == null)
						{
							_003CtagView_003E5__3 = new PinballShopItemNewTagView();
							pinballItemView.ShopNewTagView = _003CtagView_003E5__3;
							val3 = _003CtagView_003E5__3.CreateThenShowByResourceIdAsync("UiItem_ItemBaseNew", item);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSyncShopNewTagAsync_003Ed__31>(ref val2, ref this);
								return;
							}
							goto IL_0171;
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0171:
					val2.GetResult();
					if (_003Cgeneration_003E5__2 != pinballItemView.ShopNewTagSyncGeneration && pinballItemView.ShopNewTagView == _003CtagView_003E5__3)
					{
						val = _003CtagView_003E5__3.DestroyAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSyncShopNewTagAsync_003Ed__31>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00da:
					val2.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
				pinballItemView.ShopNewTagView = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtagView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtagView_003E5__3 = null;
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
	private static readonly Dictionary<int, string[]> qualityColorListMap = new Dictionary<int, string[]>
	{
		{
			1,
			new string[4] { "5B9D94FF", "94C5B2FF", "FFFCE7FF", "5B9D94FF" }
		},
		{
			2,
			new string[4] { "6B8BBEFF", "8EB7DEFF", "FFFCE7FF", "6B8BBEFF" }
		},
		{
			3,
			new string[4] { "9232F5FF", "B695D8FF", "FFFCE7FF", "9232F5FF" }
		},
		{
			4,
			new string[4] { "E47C62FF", "F7C95AFF", "FFFCE7FF", "E47C62FF" }
		},
		{
			5,
			new string[4] { "D80C59FF", "FF5D65FF", "FFFCE7FF", "D80C59FF" }
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly string[] roleColorList = new string[4] { "D1AA78FF", "FEF6E1FF", "FFFFFFFF", "DCAF88FF" };

	private const string COMMON_SPRITE_QUALITY_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/ComItem/SP_ComItemBg3.SP_ComItemBg3";

	private const string ROLE_SPRITE_QUALITY_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/ComItem/SP_ComItemBg3Role.SP_ComItemBg3Role";

	private const int MAX_QUALITY_ID = 5;

	protected object? Data;

	private UUISprite[] SpriteQualityList = Array.Empty<UUISprite>();

	private PinballShopItemNewTagView? ShopNewTagView;

	private int ShopNewTagSyncGeneration;

	protected LongPressButtonItem? LongPressButton;

	private Action<IPinballItemButtonCallback>? OnClickedReduceButtonCallback;

	private Func<IPinballItemToggleCallback, bool>? OnCanExecuteChangeCallback;

	private Action<IPinballItemToggleCallback>? OnStateChangedCallback;

	private Action<IPinballItemToggleCallback>? OnFocusListenerDelegate;

	private readonly Action<IPinballItemToggleCallback>? OnExtendTogglePressCallback;

	private readonly Action<IPinballItemToggleCallback>? OnExtendToggleReleaseCallback;

	private Action<IPinballItemToggleCallback>? OnExtendToggleClickedCallback;

	private Action<bool, PinballItemView, object?>? OnLongPressActiveCallback;

	private Func<PinballItemView, object?, bool>? CanItemLongPressCallback;

	private Action<bool, PinballItemView, object?>? OnReduceButtonLongActiveCallback;

	private readonly HashSet<PinballItemGridComponentBase> VisibleComponents = new HashSet<PinballItemGridComponentBase>();

	private readonly Dictionary<Type, PinballItemGridComponentBase> ComponentMap = new Dictionary<Type, PinballItemGridComponentBase>();

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SpriteQualityList = new UUISprite[4]
		{
			GetSprite(1),
			GetSprite(2),
			GetSprite(3),
			GetSprite(4)
		};
		BindToggle();
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			LongPressButton = new LongPressButtonItem();
			LongPressButton.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(itemToggle), OnLongPressActivate, ExtendTogglePress, ExtendToggleRelease);
			LongPressButton.SetTickConditionDelegate(CanItemLongPressClick);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PinballShopItemNewTagView? shopNewTagView = ShopNewTagView;
		if (shopNewTagView != null)
		{
			UniTaskExtensions.Forget<bool>(shopNewTagView.DestroyAsync());
		}
		ShopNewTagView = null;
		UnBindToggle();
		LongPressButton?.Clear();
		LongPressButton = null;
	}

	[AsyncStateMachine(typeof(_003CApply_003Ed__24))]
	public UniTask Apply(object data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApply_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApply_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshByShopData(object data)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (data is CommonGameplayShopItemProxy commonGameplayShopItemProxy)
		{
			RefreshShopItemIcon(commonGameplayShopItemProxy);
			RefreshShopItemName(commonGameplayShopItemProxy);
			RefreshShopQualityColor(commonGameplayShopItemProxy);
			RefreshRainbow(commonGameplayShopItemProxy.GoodsData?.GetItemData()?.Quality == 5);
			RefreshShopContentText(commonGameplayShopItemProxy);
			UniTaskExtensions.Forget(SyncShopNewTagAsync(commonGameplayShopItemProxy));
		}
	}

	private void RefreshShopItemIcon(CommonGameplayShopItemProxy proxy)
	{
		UUITexture texture = GetTexture(6);
		if (texture == null)
		{
			return;
		}
		((UUIItem)texture).SetUIActive(proxy.ItemTextureVisible);
		if (proxy.ItemTextureVisible)
		{
			if (proxy.ItemId > 0)
			{
				SetItemIcon(texture, proxy.ItemId);
			}
			else if (proxy.ItemTexturePath != null)
			{
				SetTextureByPath(proxy.ItemTexturePath, texture);
			}
		}
	}

	private void RefreshShopItemName(CommonGameplayShopItemProxy proxy)
	{
		UUIText text = GetText(7);
		if (text != null)
		{
			GameplayShopUtil.SetText(text, proxy.ItemNameTextData);
		}
	}

	private void RefreshShopQualityColor(CommonGameplayShopItemProxy proxy)
	{
		int? num = proxy.GoodsData?.GetItemData()?.Quality;
		if (num.HasValue && qualityColorListMap.TryGetValue(num.Value, out string[] value))
		{
			RefreshColor(value);
		}
	}

	private void RefreshShopContentText(CommonGameplayShopItemProxy proxy)
	{
		UUIItem item = GetItem(8);
		if (item != null)
		{
			int num = proxy.GoodsData?.GetGoodsId() ?? 0;
			bool flag = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, num);
			bool flag2 = num > 0 && !flag;
			item.SetUIActive(proxy.BuyLimitCountTextVisible | flag2);
		}
	}

	[AsyncStateMachine(typeof(_003CClearShopNewTagAsync_003Ed__30))]
	private UniTask ClearShopNewTagAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearShopNewTagAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearShopNewTagAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSyncShopNewTagAsync_003Ed__31))]
	private UniTask SyncShopNewTagAsync(CommonGameplayShopItemProxy proxy)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSyncShopNewTagAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.proxy = proxy;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSyncShopNewTagAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void ApplyTypeItem(IPinballItemDataItem data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		ApplyBase();
		Nullable val = ItemConfig.Instance?.GetConfig(data.Item.ItemData.ItemId);
		if (val.HasValue)
		{
			ItemInfo value = val.Value;
			TrySetTextureByPath(value.Icon, GetTexture(6));
			RefreshTxt(data.Item.Count.ToString());
			Dictionary<int, string[]> dictionary = qualityColorListMap;
			value = val.Value;
			if (!dictionary.TryGetValue(value.QualityId, out string[] value2))
			{
				Log instance = Log.Instance;
				value = val.Value;
				(string, object) reference = ("qualityId", value.QualityId);
				instance.Error((ELogModule)335, (ELogAuthor)88, "没有对应品质颜色列表", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				RefreshColor(value2);
				value = val.Value;
				RefreshRainbow(value.QualityId == 5);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CApplyTypeRole_003Ed__33))]
	protected UniTask ApplyTypeRole(IPinballItemDataRole data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyTypeRole_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyTypeRole_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyTypeWeapon_003Ed__34))]
	protected UniTask ApplyTypeWeapon(IPinballItemDataWeapon data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyTypeWeapon_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyTypeWeapon_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void ApplyTypeMonster(IPinballItemDataMonster data)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ApplyBase();
		Nullable val = PinballConfig.Instance?.GetPinballMonsterTypeConfigById(data.Id);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "没有对应怪物配置", new ReadOnlySpan<(string, object)>(("id", (object)data.Id)));
			return;
		}
		int key = 1;
		PinballMonsterType value = val.Value;
		switch ((EPinballMonsterRiskType)value.RiskType)
		{
		case EPinballMonsterRiskType.Normal:
			key = 2;
			break;
		case EPinballMonsterRiskType.Elite:
			key = 3;
			break;
		case EPinballMonsterRiskType.Boss:
			key = 4;
			break;
		}
		qualityColorListMap.TryGetValue(key, out string[] value2);
		RefreshColor(value2);
		RefreshRainbow(bShow: false);
		value = val.Value;
		RefreshTxtByTextId(value.Name);
		value = val.Value;
		TrySetTextureByPath(value.Icon, GetTexture(6));
	}

	protected void ApplyBase()
	{
		TrySetSpriteByPath("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/ComItem/SP_ComItemBg3.SP_ComItemBg3", GetSprite(3), setSize: false);
		RefreshRainbow(bShow: false);
	}

	protected void RefreshColor(string[] colorList)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < colorList.Length; i++)
		{
			((UUIItem)SpriteQualityList[i]).SetColor(FColor.FromHex(colorList[i]));
		}
	}

	protected void RefreshRainbow(bool bShow)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bShow);
		}
	}

	protected void RefreshTxt(string txt)
	{
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}

	protected void RefreshTxtByTextId(string textId)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(7), textId);
	}

	protected void RefreshTxtByTableTextArgNew(TableTextArgNew bottomText)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(7), bottomText.TextKey, bottomText.Params);
	}

	[AsyncStateMachine(typeof(_003CRefreshComponent_003Ed__44))]
	protected UniTask<PinballItemGridComponentBase?> RefreshComponent(Type gridClass, bool bNewIfNull, EPinballItemComponentLayer layer, params object[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshComponent_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PinballItemGridComponentBase>.Create();
		obj._003C_003E4__this = this;
		obj.gridClass = gridClass;
		obj.bNewIfNull = bNewIfNull;
		obj.layer = layer;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshComponent_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PinballItemGridComponentBase? GetComponentByType(Type ctor)
	{
		if (!ComponentMap.TryGetValue(ctor, out PinballItemGridComponentBase value))
		{
			return null;
		}
		return value;
	}

	[AsyncStateMachine(typeof(_003CCreateComponent_003Ed__46))]
	private UniTask<PinballItemGridComponentBase> CreateComponent(Type componentClass, EPinballItemComponentLayer layer = EPinballItemComponentLayer.Normal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateComponent_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PinballItemGridComponentBase>.Create();
		obj._003C_003E4__this = this;
		obj.componentClass = componentClass;
		obj.layer = layer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateComponent_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem GetParentItem(EPinballItemComponentLayer layer)
	{
		return layer switch
		{
			EPinballItemComponentLayer.Normal => GetItem(8), 
			EPinballItemComponentLayer.Top => GetItem(9), 
			_ => GetItem(8), 
		};
	}

	private void OnComponentVisibleChanged(PinballItemGridComponentBase component, bool bVisible)
	{
		if (bVisible)
		{
			VisibleComponents.Add(component);
		}
		else
		{
			VisibleComponents.Remove(component);
		}
	}

	private void ClearVisibleComponent()
	{
		VisibleComponents.Clear();
	}

	protected void RefreshComponentVisible()
	{
		foreach (PinballItemGridComponentBase value in ComponentMap.Values)
		{
			if (!VisibleComponents.Contains(value))
			{
				value.SetActive(visibility: false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshReduceBtnComponent_003Ed__51))]
	public UniTask RefreshReduceBtnComponent(bool isVisible)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshReduceBtnComponent_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isVisible = isVisible;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshReduceBtnComponent_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshFormationNumberComponent_003Ed__52))]
	public UniTask RefreshFormationNumberComponent(bool isVisible, int formationId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshFormationNumberComponent_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isVisible = isVisible;
		obj.formationId = formationId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshFormationNumberComponent_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIExtendToggle? GetItemToggle()
	{
		return GetExtendToggle(0);
	}

	private void BindToggle()
	{
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.OnStateChange.Add((Action<EToggleState>)ExtendToggleStateChanged);
			itemToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
			((UUISelectableComponent)itemToggle).FocusListenerDelegate.Bind((Action)FocusListenerDelegateHandler);
		}
	}

	private void UnBindToggle()
	{
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.OnStateChange.Remove((Action<EToggleState>)ExtendToggleStateChanged);
			((FScriptDelegate)itemToggle.CanExecuteChange).Unbind();
			((FScriptDelegate)((UUISelectableComponent)itemToggle).FocusListenerDelegate).Unbind();
		}
	}

	private void ExtendToggleStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		OnExtendToggleStateChanged(state);
		if (OnStateChangedCallback != null)
		{
			OnStateChangedCallback(new PinballItemToggleCallbackData
			{
				View = this,
				State = state,
				Data = Data
			});
		}
	}

	protected virtual void OnExtendToggleStateChanged(EToggleState state)
	{
	}

	private bool CanExecuteChange()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanExecuteChangeCallback != null)
		{
			return OnCanExecuteChangeCallback(new PinballItemToggleCallbackData
			{
				View = this,
				State = GetItemToggle().GetToggleState(),
				Data = Data
			});
		}
		return true;
	}

	public void BindOnStateChangeCallback(Action<IPinballItemToggleCallback> onStateChangeCallback)
	{
		OnStateChangedCallback = onStateChangeCallback;
	}

	public void UnBindOnStateChangeCallback()
	{
		OnStateChangedCallback = null;
	}

	public void BindOnCanExecuteChangeCallback(Func<IPinballItemToggleCallback, bool> onCanExecuteChangeCallback)
	{
		OnCanExecuteChangeCallback = onCanExecuteChangeCallback;
	}

	public void BindReduceButtonCallback(Action<IPinballItemButtonCallback> onClickedReduceButton)
	{
		OnClickedReduceButtonCallback = onClickedReduceButton;
	}

	public void UnBindReduceButtonCallback()
	{
		OnClickedReduceButtonCallback = null;
	}

	protected void OnClickedReduceButton()
	{
		if (OnClickedReduceButtonCallback != null)
		{
			PinballItemButtonCallbackData obj = new PinballItemButtonCallbackData
			{
				View = this,
				Data = Data
			};
			OnClickedReduceButtonCallback(obj);
		}
	}

	public void BindLongPress(LongPressButtonItem.ELongPressConfigId longPressConfigId, Action<bool, PinballItemView, object?> callback, Func<PinballItemView, object?, bool>? canLongPressCallBack = null)
	{
		LongPressButton?.Deactivate();
		LongPressButton?.Activate(longPressConfigId);
		OnLongPressActiveCallback = callback;
		CanItemLongPressCallback = canLongPressCallBack;
	}

	public void UnBindLongPress()
	{
		OnLongPressActiveCallback = null;
		CanItemLongPressCallback = null;
	}

	protected void OnLongPressActivate(bool isShortPress)
	{
		if (OnLongPressActiveCallback != null)
		{
			OnLongPressActiveCallback(isShortPress, this, Data);
		}
	}

	protected bool CanItemLongPressClick()
	{
		if (CanItemLongPressCallback == null)
		{
			return true;
		}
		return CanItemLongPressCallback(this, Data);
	}

	private void ExtendTogglePress()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (OnExtendTogglePressCallback != null)
		{
			PinballItemToggleCallbackData obj = new PinballItemToggleCallbackData
			{
				View = this,
				State = GetItemToggle().GetToggleState(),
				Data = Data
			};
			OnExtendTogglePressCallback(obj);
		}
	}

	private void ExtendToggleRelease()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (OnExtendToggleReleaseCallback != null)
		{
			PinballItemToggleCallbackData obj = new PinballItemToggleCallbackData
			{
				View = this,
				State = GetItemToggle().GetToggleState(),
				Data = Data
			};
			OnExtendToggleReleaseCallback(obj);
		}
		if (OnExtendToggleClickedCallback != null)
		{
			PinballItemToggleCallbackData obj2 = new PinballItemToggleCallbackData
			{
				View = this,
				State = GetItemToggle().GetToggleState(),
				Data = Data
			};
			OnExtendToggleClickedCallback(obj2);
		}
	}

	public void BindReduceLongPress(Action<bool, PinballItemView, object?> callback)
	{
		OnReduceButtonLongActiveCallback = callback;
	}

	public void UnBindReduceLongPress()
	{
		OnReduceButtonLongActiveCallback = null;
	}

	private void OnReduceButtonLongPressActive(bool isShortPress)
	{
		if (OnReduceButtonLongActiveCallback != null)
		{
			OnReduceButtonLongActiveCallback(isShortPress, this, Data);
		}
	}

	public void BindOnExtendToggleClicked(Action<IPinballItemToggleCallback> onExtendToggleClickedCallback)
	{
		OnExtendToggleClickedCallback = onExtendToggleClickedCallback;
	}

	public void UnBindOnExtendToggleClicked()
	{
		OnExtendToggleClickedCallback = null;
	}

	public void BindFocusFocusListenerDelegate(Action<IPinballItemToggleCallback> onFocusListenerDelegate)
	{
		OnFocusListenerDelegate = onFocusListenerDelegate;
	}

	private void FocusListenerDelegateHandler()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		OnFocusListenerDelegate?.Invoke(new PinballItemToggleCallbackData
		{
			View = this,
			State = GetItemToggle().GetToggleState(),
			Data = Data
		});
	}
}
