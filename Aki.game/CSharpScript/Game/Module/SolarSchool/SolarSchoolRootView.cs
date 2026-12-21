using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRootView(UiViewInfo info) : CommonRootViewBase<SolarSchoolRootViewModel>(info)
{
	private static class EComponents
	{
		public const int Caption = 0;

		public const int Date = 1;

		public const int Location = 2;

		public const int ContentItem = 3;

		public const int RoleRootItem = 4;

		public const int BackgroundTex = 5;

		public const int PanelFestival = 6;

		public const int ShopItem = 7;

		public const int DateBg = 8;

		public const int TextureCharacterItem = 9;

		public const int PreviousTex = 10;

		public const int SeasonNiagara = 11;

		public const int InvitationTag = 13;

		public const int BackgroundSpine = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CHideLocationRoleForVisualNovelAsync_003Eb__152_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				solarSchoolRootView.LocationRoleShown = false;
				SolarSchoolCharacterSpineItem locationCharacterSpineItem = solarSchoolRootView.LocationCharacterSpineItem;
				if (locationCharacterSpineItem != null)
				{
					UniTask val2 = locationCharacterSpineItem.HideAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHideLocationRoleForVisualNovelAsync_003Eb__152_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				goto end_IL_000e;
				IL_007c:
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass150_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CApplyLocationRole_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass150_0 _003C_003E4__this;

			private bool _003CwasShown_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0104: Unknown result type (might be due to invalid IL or missing references)
				//IL_0109: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				//IL_018c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0194: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_014c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0151: Unknown result type (might be due to invalid IL or missing references)
				//IL_0155: Unknown result type (might be due to invalid IL or missing references)
				//IL_015a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_016f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0171: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass150_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val2;
					Awaiter val;
					UniTask val3;
					switch (num)
					{
					default:
						_003CwasShown_003E5__2 = obj._003C_003E4__this.LocationRoleShown;
						val2 = obj._003C_003E4__this.ShowLocationRoleAsync(obj.roleSpineId, obj.playVoice).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CApplyLocationRole_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0099;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0099;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0120;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0120:
						val.GetResult();
						if (obj.version == obj._003C_003E4__this.LocationRoleRequestVersion)
						{
							val3 = obj._003C_003E4__this.PlayLocationRoleSequenceAsync("Role_Start");
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CApplyLocationRole_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							break;
						}
						goto end_IL_000e;
						IL_0099:
						if (val2.GetResult())
						{
							obj._003C_003E4__this.LocationRoleShown = true;
							if (!_003CwasShown_003E5__2)
							{
								val3 = obj._003C_003E4__this.WaitBackgroundSwitchStartedAsync();
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CApplyLocationRole_003Eb__0_003Ed>(ref val, ref this);
									return;
								}
								goto IL_0120;
							}
						}
						goto end_IL_000e;
					}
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

		public SolarSchoolRootView _003C_003E4__this;

		public int roleSpineId;

		public bool playVoice;

		public int version;

		[AsyncStateMachine(typeof(_003C_003CApplyLocationRole_003Eb__0_003Ed))]
		internal UniTask _003CApplyLocationRole_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CApplyLocationRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CApplyLocationRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass151_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CHideLocationRole_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass151_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_00af: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass151_0 obj = _003C_003E4__this;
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
							goto IL_00e0;
						}
						val2 = obj._003C_003E4__this.PlayLocationRoleSequenceAsync("Role_Close");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHideLocationRole_003Eb__0_003Ed>(ref val, ref this);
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
					val2 = obj.spineItem.HideAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHideLocationRole_003Eb__0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00e0;
					IL_00e0:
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

		public SolarSchoolRootView _003C_003E4__this;

		public SolarSchoolCharacterSpineItem spineItem;

		[AsyncStateMachine(typeof(_003C_003CHideLocationRole_003Eb__0_003Ed))]
		internal UniTask _003CHideLocationRole_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHideLocationRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHideLocationRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseVisualNovelViewAsync_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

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
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (!solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying && solarSchoolRootView.GetCurChildView() is SolarSchoolVisualNovelView)
				{
					val = solarSchoolRootView.CloseCurChildViewAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseVisualNovelViewAsync_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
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
	private struct _003CCreateIdleCharacterItemAsync_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private SolarSchoolCharacterSpineItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011e;
					}
					_003Citem_003E5__2 = new SolarSchoolCharacterSpineItem();
					_003Citem_003E5__2.EnablePortraitTransform();
					UUIItem item = solarSchoolRootView.GetItem(4);
					UniTask val2 = _003Citem_003E5__2.CreateThenShowByResourceIdAsync("PnlSpineParentItem", item);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateIdleCharacterItemAsync_003Ed__113>(ref val3, ref this);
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
				if (solarSchoolRootView.WaitToDestroy || solarSchoolRootView.IsDestroyOrDestroying || _003Citem_003E5__2.Character == null)
				{
					val = _003Citem_003E5__2.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateIdleCharacterItemAsync_003Ed__113>(ref val, ref this);
						return;
					}
					goto IL_011e;
				}
				_003Citem_003E5__2.Character.ApplyInitialVisibility(visible: false);
				solarSchoolRootView.IdleCharacterItems.Add(_003Citem_003E5__2);
				goto end_IL_000e;
				IL_011e:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CCreateIdleTextureCharacterItemAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private SolarSchoolCharacterTextureItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val4;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0122;
					}
					UUIItem item = solarSchoolRootView.GetItem(4);
					UUIItem item2 = solarSchoolRootView.GetItem(9);
					UUIItem val2 = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item);
					_003Citem_003E5__2 = new SolarSchoolCharacterTextureItem();
					UniTask val3 = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateIdleTextureCharacterItemAsync_003Ed__114>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				if (solarSchoolRootView.WaitToDestroy || solarSchoolRootView.IsDestroyOrDestroying)
				{
					val = _003Citem_003E5__2.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateIdleTextureCharacterItemAsync_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				_003Citem_003E5__2.Character.Reset();
				solarSchoolRootView.IdleTextureCharacterItems.Add(_003Citem_003E5__2);
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CEnterVisualNovelAsync_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public VisualNovelContext context;

		private string _003CbackgroundPath_003E5__2;

		private bool _003CbackgroundChanged_003E5__3;

		private bool _003Centering_003E5__4;

		private UniTask<UTexture?> _003CbackgroundTask_003E5__5;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0453: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_054e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0615: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Invalid comparison between Unknown and I4
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0508: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0526: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<UTexture> val2;
				UTexture result;
				VisualNovelItem? firstItem;
				Nullable val4;
				bool skipSequence;
				UniTask val5;
				UniTaskCompletionSource? backgroundReady;
				UniTask val6;
				UniTaskCompletionSource? backgroundReady2;
				switch (num)
				{
				default:
					solarSchoolRootView.HideBackgroundSpine();
					solarSchoolRootView.VisualNovelContext = context;
					solarSchoolRootView.SetVisualNovelPlayback(context.PlaybackRate, context.IsPaused);
					(context.ActionCenter as SolarSchoolVisualNovelActionCenter)?.BindRootView(solarSchoolRootView);
					solarSchoolRootView.VisualNovelDateVisible = true;
					val3 = solarSchoolRootView.WaitChildViewSwitchIdleAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterVisualNovelAsync_003Ed__91>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028b;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e9;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0462;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_055d;
					}
					IL_02e9:
					result = val2.GetResult();
					solarSchoolRootView.VisualNovelRoleShown = true;
					firstItem = context.GetFirstItem();
					val4 = firstItem?.GetInitialBlackScreenType();
					skipSequence = (firstItem != null && (int)firstItem.Type == 17) || val4.HasValue;
					val5 = solarSchoolRootView.PlayLocationRoleSequenceAsync("Role_Start", blockClick: true, skipSequence);
					if (_003CbackgroundChanged_003E5__3 && result != null)
					{
						UUITexture texture = solarSchoolRootView.GetTexture(5);
						if (!_003Centering_003E5__4)
						{
							UUITexture? texture2 = solarSchoolRootView.GetTexture(10);
							((UUITextureBase)texture2).SetTexture(((UUITextureBase)texture).GetTexture());
							((UUIItem)texture2).SetUIActive(true);
						}
						((UUITextureBase)texture).SetTexture(result);
						((UUIItem)texture).SetUIActive(true);
						solarSchoolRootView.BackgroundId = context.BackgroundId;
						solarSchoolRootView.BackgroundPath = _003CbackgroundPath_003E5__2;
						solarSchoolRootView.BackgroundEnterPending = false;
						val3 = UniTask.WhenAll(new UniTask[3]
						{
							solarSchoolRootView.OpenChildViewAsync(ECommonChildViewName.SolarSchoolVisualNovel, context),
							solarSchoolRootView.PlayBackgroundSequenceAsync(_003Centering_003E5__4 ? "Bg_In" : "Bg_Switch", 1f, skipSequence),
							val5
						});
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterVisualNovelAsync_003Ed__91>(ref val, ref this);
							return;
						}
						goto IL_0462;
					}
					backgroundReady = solarSchoolRootView.BackgroundReady;
					if (backgroundReady != null)
					{
						backgroundReady.TrySetResult();
					}
					solarSchoolRootView.BackgroundEnterPending = false;
					val6 = solarSchoolRootView.OpenChildViewAsync(ECommonChildViewName.SolarSchoolVisualNovel, context);
					val3 = (_003Centering_003E5__4 ? UniTask.WhenAll(new UniTask[3]
					{
						val6,
						solarSchoolRootView.PlayBackgroundSequenceAsync("Bg_In", 1f, skipSequence),
						val5
					}) : UniTask.WhenAll(new UniTask[2] { val6, val5 }));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterVisualNovelAsync_003Ed__91>(ref val, ref this);
						return;
					}
					goto IL_055d;
					IL_0462:
					val.GetResult();
					backgroundReady2 = solarSchoolRootView.BackgroundReady;
					if (backgroundReady2 != null)
					{
						backgroundReady2.TrySetResult();
					}
					break;
					IL_028b:
					val.GetResult();
					val2 = _003CbackgroundTask_003E5__5.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CEnterVisualNovelAsync_003Ed__91>(ref val2, ref this);
						return;
					}
					goto IL_02e9;
					IL_00d9:
					val.GetResult();
					if (!context.IsStopped && solarSchoolRootView.VisualNovelContext == context && !solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying)
					{
						solarSchoolRootView.ClearRootUi();
						UniTask val7 = solarSchoolRootView.HideLocationRoleForVisualNovelAsync();
						solarSchoolRootView.DateVisible = context.DateVisible;
						solarSchoolRootView.ApplyDateVisible();
						if (context.DateVisible)
						{
							solarSchoolRootView.Date?.SetDate(context.Date.Month, context.Date.Day, context.Date.PeriodId);
						}
						bool useNightPic = SolarSchoolTimeData.UseNightPic((ESolarSchoolTimeSlot)context.Date.PeriodId);
						_003CbackgroundPath_003E5__2 = solarSchoolRootView.GetAvgBackgroundPath(context.BackgroundId, useNightPic);
						_003CbackgroundChanged_003E5__3 = !string.IsNullOrEmpty(_003CbackgroundPath_003E5__2) && _003CbackgroundPath_003E5__2 != solarSchoolRootView.BackgroundPath;
						_003Centering_003E5__4 = solarSchoolRootView.BackgroundId == 0 || (solarSchoolRootView.GetCurChildView() is SolarSchoolChildViewBase solarSchoolChildViewBase && !solarSchoolChildViewBase.BackgroundVisible);
						_003CbackgroundTask_003E5__5 = (UniTask<UTexture?>)(_003CbackgroundChanged_003E5__3 ? solarSchoolRootView.LoadVisualNovelBackgroundAsync(_003CbackgroundPath_003E5__2) : UniTask.FromResult<UTexture>((UTexture)null));
						val = val7.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterVisualNovelAsync_003Ed__91>(ref val, ref this);
							return;
						}
						goto IL_028b;
					}
					goto end_IL_000e;
					IL_055d:
					val.GetResult();
					break;
				}
				VisualNovelScene scene = solarSchoolRootView.Scene;
				if (!context.IsStopped && solarSchoolRootView.VisualNovelContext == context && !solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying)
				{
					if (scene == null)
					{
						Log.Instance.Error((ELogModule)355, (ELogAuthor)44, "SolarSchoolRootView 缺少 VisualNovelScene", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						context.SetSceneAndView(scene, solarSchoolRootView.GetVisualNovelView());
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbackgroundPath_003E5__2 = null;
				_003CbackgroundTask_003E5__5 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbackgroundPath_003E5__2 = null;
			_003CbackgroundTask_003E5__5 = default;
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
	private struct _003CExitVisualNovelAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public bool skipCloseSequence;

		private VisualNovelContext _003Ccontext_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_006e;
				}
				Awaiter val;
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0198;
				}
				_003Ccontext_003E5__2 = solarSchoolRootView.VisualNovelContext;
				_003Ccontext_003E5__2?.Player.Stop();
				if (!solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying)
				{
					solarSchoolRootView.SetVisualNovelPlayback(null, paused: false);
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = 0;
					goto IL_006e;
				}
				goto end_IL_000e;
				IL_006e:
				UniTask val2;
				try
				{
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ec;
					}
					if (solarSchoolRootView.VisualNovelRoleShown)
					{
						solarSchoolRootView.VisualNovelRoleShown = false;
						val2 = solarSchoolRootView.PlayLocationRoleSequenceAsync("Role_Close", !skipCloseSequence, skipCloseSequence);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitVisualNovelAsync_003Ed__92>(ref val, ref this);
							return;
						}
						goto IL_00ec;
					}
					goto end_IL_006e;
					IL_00ec:
					val.GetResult();
					end_IL_006e:;
				}
				catch (object obj)
				{
					_003C_003E7__wrap2 = obj;
				}
				_003Ccontext_003E5__2?.Effects.Destroy();
				solarSchoolRootView.Scene?.GetBackground()?.Reset();
				if (solarSchoolRootView.Scene != null)
				{
					val2 = solarSchoolRootView.Scene.ClearAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitVisualNovelAsync_003Ed__92>(ref val, ref this);
						return;
					}
					goto IL_0198;
				}
				goto IL_019f;
				IL_019f:
				_003Ccontext_003E5__2?.ClearSceneAndView();
				(_003Ccontext_003E5__2?.ActionCenter as SolarSchoolVisualNovelActionCenter)?.ClearRootView();
				(solarSchoolRootView.GetCurChildView() as SolarSchoolVisualNovelView)?.MarkPresentFinished();
				solarSchoolRootView.DateVisible = true;
				solarSchoolRootView.VisualNovelDateVisible = true;
				solarSchoolRootView.ApplyDateVisible();
				VisualNovelDate? endingVisualNovelTime = SolarSchoolGamePlayModel.Instance.EndingVisualNovelTime;
				if (endingVisualNovelTime.HasValue)
				{
					solarSchoolRootView.Date?.SetDate(endingVisualNovelTime.Value.Month, endingVisualNovelTime.Value.Day, endingVisualNovelTime.Value.PeriodId);
				}
				else
				{
					solarSchoolRootView.Date?.Refresh();
				}
				solarSchoolRootView.VisualNovelContext = null;
				object obj2 = _003C_003E7__wrap2;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap2 = null;
				goto end_IL_000e;
				IL_0198:
				val.GetResult();
				goto IL_019f;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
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
	private struct _003CHideLocationRoleForVisualNovelAsync_003Ed__152 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.ViewModel.LocationRoleSpineId = 0;
					CS_0024_003C_003E8__locals8.LocationRoleShown = false;
					CS_0024_003C_003E8__locals8.LocationRoleRequestVersion++;
					CS_0024_003C_003E8__locals8.TaskManager?.CancelPendingByName("SolarSchoolLocationRole");
					CS_0024_003C_003E8__locals8.UiViewSequence?.StopSequenceByKey("Role_Close");
					CS_0024_003C_003E8__locals8.UiViewSequence?.StopSequenceByKey("Role_Start");
					UniTask val = CS_0024_003C_003E8__locals8.RunAsyncTask(new UiAsyncTask("SolarSchoolLocationRole", [AsyncStateMachine(typeof(_003C_003CHideLocationRoleForVisualNovelAsync_003Eb__152_0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CHideLocationRoleForVisualNovelAsync_003Eb__152_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CHideLocationRoleForVisualNovelAsync_003Eb__152_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideLocationRoleForVisualNovelAsync_003Ed__152>(ref val2, ref this);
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
	private struct _003CLoadBackgroundSpineAsync_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string atlasPath;

		public string skeletonDataPath;

		public SolarSchoolRootView _003C_003E4__this;

		public int requestVersion;

		public USpineSkeletonAnimationComponent spine;

		public UniTaskCompletionSource ready;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
					if (num != 0)
					{
						LoadAsyncPromise<USpineAtlasAsset> loadAsyncPromise = new LoadAsyncPromise<USpineAtlasAsset>(atlasPath, (EResourceLoadPriority)102);
						LoadAsyncPromise<USpineSkeletonDataAsset> loadAsyncPromise2 = new LoadAsyncPromise<USpineSkeletonDataAsset>(skeletonDataPath, (EResourceLoadPriority)102);
						solarSchoolRootView.BackgroundSpineAtlasLoad = loadAsyncPromise;
						solarSchoolRootView.BackgroundSpineSkeletonLoad = loadAsyncPromise2;
						val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadBackgroundSpineAsync_003Ed__140>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					var (val2, val3) = val.GetResult();
					if (requestVersion == solarSchoolRootView.BackgroundSpineRequestVersion && !solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying && ((UnrealObject)spine).IsValid())
					{
						if (val2 == null || !((UnrealObject)val2).IsValid() || val3 == null || !((UnrealObject)val3).IsValid())
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray4<(string, object)> buffer = default;
							buffer[0] = ("atlasPath", atlasPath);
							buffer[1] = ("skeletonDataPath", skeletonDataPath);
							buffer[2] = ("atlasLoaded", val2 != null && ((UnrealObject)val2).IsValid());
							buffer[3] = ("skeletonDataLoaded", val3 != null && ((UnrealObject)val3).IsValid());
							instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院主界面背景 Spine 资源加载失败", (ReadOnlySpan<(string, object)>)buffer);
						}
						else
						{
							solarSchoolRootView.BackgroundSpineAtlasPath = string.Empty;
							solarSchoolRootView.BackgroundSpineSkeletonDataPath = string.Empty;
							((USpineSkeletonComponent)spine).Atlas = val2;
							((USpineSkeletonComponent)spine).SkeletonData = val3;
							if (!((USpineSkeletonComponent)spine).HasAnimation("idle"))
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
								buffer2[0] = ("skeletonDataPath", skeletonDataPath);
								buffer2[1] = ("animation", "idle");
								instance2.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院主界面背景 Spine 缺少动画", (ReadOnlySpan<(string, object)>)buffer2);
							}
							else
							{
								solarSchoolRootView.BackgroundSpineAtlasPath = atlasPath;
								solarSchoolRootView.BackgroundSpineSkeletonDataPath = skeletonDataPath;
								solarSchoolRootView.ShowBackgroundSpine(spine);
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						if (requestVersion == solarSchoolRootView.BackgroundSpineRequestVersion)
						{
							solarSchoolRootView.BackgroundSpineAtlasLoad = null;
							solarSchoolRootView.BackgroundSpineSkeletonLoad = null;
							solarSchoolRootView.PendingBackgroundSpineAtlasPath = string.Empty;
							solarSchoolRootView.PendingBackgroundSpineSkeletonDataPath = string.Empty;
						}
						ready.TrySetResult();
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
	private struct _003CLoadVisualNovelBackgroundAsync_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture> _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string backgroundPath;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			UTexture result2;
			try
			{
				Awaiter<UTexture> val;
				if (num != 0)
				{
					UniTaskCompletionSource? backgroundReady = solarSchoolRootView.BackgroundReady;
					if (backgroundReady != null)
					{
						backgroundReady.TrySetResult();
					}
					solarSchoolRootView.BackgroundReady = new UniTaskCompletionSource();
					UniTaskCompletionSource<UTexture?> loadCompletion = new UniTaskCompletionSource<UTexture>();
					ResourceSystem.Instance.LoadAsync<UTexture>(backgroundPath, (Action<UTexture, string>)((UTexture? texture, string _) =>
					{
						loadCompletion.TrySetResult(texture);
					}), (EResourceLoadPriority)102, "js_undefined");
					val = loadCompletion.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CLoadVisualNovelBackgroundAsync_003Ed__145>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UTexture result = val.GetResult();
				if (result == null || !((UnrealObject)result).IsValid())
				{
					Log.Instance.Error((ELogModule)356, (ELogAuthor)79, "第二索拉学院视觉小说 AVG 背景资源加载失败", new ReadOnlySpan<(string, object)>(("path", (object)backgroundPath)));
					solarSchoolRootView.BackgroundReady.TrySetResult();
					result2 = null;
				}
				else
				{
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003COnBeforeStartAsync_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView CS_0024_003C_003E8__locals48 = _003C_003E4__this;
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
						goto IL_01f4;
					}
					val2 = ((CommonRootViewBase<SolarSchoolRootViewModel>)CS_0024_003C_003E8__locals48).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__88>(ref val, ref this);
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
				CS_0024_003C_003E8__locals48.HideBackgroundSpine();
				CS_0024_003C_003E8__locals48.GetItem(9).SetUIActive(false);
				CS_0024_003C_003E8__locals48.Caption = new SolarSchoolCaptionItem();
				CS_0024_003C_003E8__locals48.Caption.SetNavCallbacks(CS_0024_003C_003E8__locals48.OnCaptionBack, null);
				CS_0024_003C_003E8__locals48.Date = new SolarSchoolDateItem();
				CS_0024_003C_003E8__locals48.LocationName = new SolarSchoolLocationNameItem();
				CS_0024_003C_003E8__locals48.FestivalTips = new SolarSchoolFestivalTips();
				CS_0024_003C_003E8__locals48.ShopButton = new SolarSchoolShopButtonItem();
				CS_0024_003C_003E8__locals48.ShopButton.SetClickCallback(CS_0024_003C_003E8__locals48.OnShopButtonClick);
				val2 = UniTask.WhenAll(new UniTask[5]
				{
					CS_0024_003C_003E8__locals48.Date.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(1)).GetOwner()),
					CS_0024_003C_003E8__locals48.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(0)).GetOwner()),
					CS_0024_003C_003E8__locals48.LocationName.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(2)).GetOwner()),
					CS_0024_003C_003E8__locals48.FestivalTips.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(6)).GetOwner()),
					CS_0024_003C_003E8__locals48.ShopButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(7)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__88>(ref val, ref this);
					return;
				}
				goto IL_01f4;
				IL_01f4:
				val.GetResult();
				UUITexture texture = CS_0024_003C_003E8__locals48.GetTexture(5);
				SolarSchoolVisualNovelBackground background = ((texture != null) ? new SolarSchoolVisualNovelBackground((UUIItem)(object)texture, CS_0024_003C_003E8__locals48) : null);
				CS_0024_003C_003E8__locals48.Scene = new VisualNovelScene(CS_0024_003C_003E8__locals48.AcquireCharacter, CS_0024_003C_003E8__locals48.ReleaseCharacterAsync, background, CS_0024_003C_003E8__locals48.ApplyVisualNovelCharacterOrder, CS_0024_003C_003E8__locals48.PrepareCharactersAsync);
				CS_0024_003C_003E8__locals48.ApplyDateVisible();
				CS_0024_003C_003E8__locals48.ApplyRootUiParams(new SolarSchoolRootUiParams());
				SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
				Nullable activityHomeLocation = SolarSchoolConfig.Instance.GetActivityHomeLocation(instance.ActivityId);
				if (activityHomeLocation.HasValue)
				{
					SolarSchoolRootViewModel viewModel = CS_0024_003C_003E8__locals48.ViewModel;
					SolarSchoolLocation value = activityHomeLocation.Value;
					viewModel.ChangeLocationId(value.Id);
				}
				CS_0024_003C_003E8__locals48.UiViewSequence.AddSequenceFinishEvent("Dusk_To_Day", CS_0024_003C_003E8__locals48.OnDayTransitionSequenceFinish);
				CS_0024_003C_003E8__locals48.UiViewSequence.AddSequenceFinishEvent("Day_To_Day", CS_0024_003C_003E8__locals48.OnDayTransitionSequenceFinish);
				CS_0024_003C_003E8__locals48.UiViewSequence.AddSequenceFinishEvent("Fx_Switch", (string _) =>
				{
					CS_0024_003C_003E8__locals48.ApplyPendingSeasonFxSystem();
				});
				Enumerator<string, FSequenceInfo> enumerator = CS_0024_003C_003E8__locals48.GetRootItem().LevelSequences.Keys.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						CS_0024_003C_003E8__locals48.UiViewSequence.AddSequenceStartEvent(current, CS_0024_003C_003E8__locals48.OnVisualNovelSequenceStarted);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				AUIBaseActor? rootActor = CS_0024_003C_003E8__locals48.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals48.OnSequencePlayEvent);
				}
				UUINiagara? uiNiagara = CS_0024_003C_003E8__locals48.GetUiNiagara(11);
				AActor obj = ((uiNiagara != null) ? ((UActorComponent)uiNiagara).GetOwner() : null);
				CS_0024_003C_003E8__locals48.SeasonFxActor = (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
				AUIBaseActor? seasonFxActor = CS_0024_003C_003E8__locals48.SeasonFxActor;
				if (seasonFxActor != null)
				{
					seasonFxActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals48.OnSequencePlayEvent);
				}
				CS_0024_003C_003E8__locals48.ApplySeasonFx(playEnter: true);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__111 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private VisualNovelContext _003Ccontext_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private List<SolarSchoolCharacterSpineItem>.Enumerator _003C_003E7__wrap2;

		private List<SolarSchoolCharacterTextureItem>.Enumerator _003C_003E7__wrap3;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					_003Ccontext_003E5__2 = solarSchoolRootView.VisualNovelContext;
					_003Ccontext_003E5__2?.Effects.Destroy();
					if (solarSchoolRootView.Scene != null)
					{
						val3 = solarSchoolRootView.Scene.DestroyAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__111>(ref val, ref this);
							return;
						}
						goto IL_00ae;
					}
					goto IL_00b5;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				case 2:
					try
					{
						if (num != 2)
						{
							goto IL_01f2;
						}
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ea;
						IL_01ea:
						val2.GetResult();
						goto IL_01f2;
						IL_01f2:
						if (_003C_003E7__wrap2.MoveNext())
						{
							val2 = _003C_003E7__wrap2.Current.DestroyAsync().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDestroyAsyncImplementImplement_003Ed__111>(ref val2, ref this);
								return;
							}
							goto IL_01ea;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap2 = default;
					solarSchoolRootView.IdleCharacterItems.Clear();
					_003C_003E7__wrap3 = solarSchoolRootView.IdleTextureCharacterItems.GetEnumerator();
					goto case 3;
				case 3:
					try
					{
						if (num != 3)
						{
							goto IL_02b3;
						}
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02ab;
						IL_02ab:
						val2.GetResult();
						goto IL_02b3;
						IL_02b3:
						if (_003C_003E7__wrap3.MoveNext())
						{
							val2 = _003C_003E7__wrap3.Current.DestroyAsync().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDestroyAsyncImplementImplement_003Ed__111>(ref val2, ref this);
								return;
							}
							goto IL_02ab;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap3 = default;
					solarSchoolRootView.IdleTextureCharacterItems.Clear();
					val3 = ((CommonRootViewBase<SolarSchoolRootViewModel>)solarSchoolRootView).OnDestroyAsyncImplementImplement();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__111>(ref val, ref this);
						return;
					}
					break;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_015e:
					val2.GetResult();
					solarSchoolRootView.LocationCharacterSpineItem = null;
					goto IL_016d;
					IL_016d:
					_003C_003E7__wrap2 = solarSchoolRootView.IdleCharacterItems.GetEnumerator();
					goto case 2;
					IL_00ae:
					val.GetResult();
					goto IL_00b5;
					IL_00b5:
					_003Ccontext_003E5__2?.ClearSceneAndView();
					(_003Ccontext_003E5__2?.ActionCenter as SolarSchoolVisualNovelActionCenter)?.ClearRootView();
					solarSchoolRootView.Scene = null;
					solarSchoolRootView.VisualNovelContext = null;
					if (solarSchoolRootView.LocationCharacterSpineItem != null)
					{
						val2 = solarSchoolRootView.LocationCharacterSpineItem.DestroyAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDestroyAsyncImplementImplement_003Ed__111>(ref val2, ref this);
							return;
						}
						goto IL_015e;
					}
					goto IL_016d;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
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
	private struct _003CPlayBackgroundSequenceAsync_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string sequenceName;

		public float playbackRate;

		public bool skipSequence;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (solarSchoolRootView.UiViewSequence != null)
				{
					string text = ((sequenceName == "Bg_In") ? "Bg_Out" : "Bg_In");
					solarSchoolRootView.UiViewSequence.StopSequenceByKey(text);
					UniTask val2 = solarSchoolRootView.UiViewSequence.PlaySequenceAsyncNoStopRunning(sequenceName, new CustomPromise<bool>(), blockClick: false, playReverse: false, playbackRate);
					if (skipSequence)
					{
						solarSchoolRootView.UiViewSequence.StopSequenceByKey(sequenceName, needEvent: true, toLastFrame: true);
					}
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBackgroundSequenceAsync_003Ed__132>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				goto end_IL_000e;
				IL_00dd:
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
	private struct _003CPlayBackgroundSwitchAsync_003Ed__144 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public UniTaskCompletionSource startedPromise;

		public UniTaskCompletionSource promise;

		public bool entering;

		public UTexture previousTexture;

		public string switchSequence;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0193;
				}
				if (solarSchoolRootView.UiViewSequence == null)
				{
					startedPromise.TrySetResult();
					promise.TrySetResult();
				}
				else
				{
					UniTask val2;
					if (entering)
					{
						startedPromise.TrySetResult();
						val2 = solarSchoolRootView.PlayBackgroundSequenceAsync("Bg_In");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBackgroundSwitchAsync_003Ed__144>(ref val, ref this);
							return;
						}
						goto IL_00ba;
					}
					UUITexture texture = solarSchoolRootView.GetTexture(10);
					if (previousTexture != null && texture != null)
					{
						((UUITextureBase)texture).SetTexture(previousTexture);
						((UUIItem)texture).SetUIActive(true);
						startedPromise.TrySetResult();
						val2 = solarSchoolRootView.UiViewSequence.PlaySequenceAsyncNoStopRunning(switchSequence, new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBackgroundSwitchAsync_003Ed__144>(ref val, ref this);
							return;
						}
						goto IL_0193;
					}
					startedPromise.TrySetResult();
					promise.TrySetResult();
				}
				goto end_IL_000e;
				IL_0193:
				val.GetResult();
				promise.TrySetResult();
				goto end_IL_000e;
				IL_00ba:
				val.GetResult();
				promise.TrySetResult();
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
	private struct _003CPlayLocationRoleSequenceAsync_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool skipSequence;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (solarSchoolRootView.UiViewSequence != null)
				{
					string text = ((sequenceName == "Role_Start") ? "Role_Close" : "Role_Start");
					solarSchoolRootView.UiViewSequence.StopSequenceByKey(text);
					UniTask val2 = solarSchoolRootView.UiViewSequence.PlaySequenceAsyncNoStopRunning(sequenceName, new CustomPromise<bool>(), blockClick);
					if (skipSequence)
					{
						solarSchoolRootView.UiViewSequence.StopSequenceByKey(sequenceName, needEvent: true, toLastFrame: true);
					}
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLocationRoleSequenceAsync_003Ed__153>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				goto end_IL_000e;
				IL_00e1:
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
	private struct _003CPlaySeasonFxEnterAsync_003Ed__137 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string resId;

		public UUINiagara niagara;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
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
						goto IL_00f0;
					}
					val2 = solarSchoolRootView.SetNiagaraSystemByPathAsync(resId, niagara);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySeasonFxEnterAsync_003Ed__137>(ref val, ref this);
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
				if (!(solarSchoolRootView.SeasonFxResId != resId))
				{
					val2 = solarSchoolRootView.PlaySeasonFxSequenceAsync("Fx_In");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySeasonFxEnterAsync_003Ed__137>(ref val, ref this);
						return;
					}
					goto IL_00f0;
				}
				goto end_IL_000e;
				IL_00f0:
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
	private struct _003CPlaySeasonFxSequenceAsync_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				if (solarSchoolRootView.UiViewSequence != null)
				{
					string text = ((sequenceName == "Fx_In") ? "Fx_Out" : "Fx_In");
					solarSchoolRootView.UiViewSequence.StopSequenceByKey(text);
					UniTask val2 = solarSchoolRootView.UiViewSequence.PlaySequenceAsyncNoStopRunning(sequenceName, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySeasonFxSequenceAsync_003Ed__138>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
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
	private struct _003CPlayVisualNovelBackgroundSequenceAsync_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					solarSchoolRootView.VisualNovelBackgroundSequence = sequenceName;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = solarSchoolRootView.PlayBackgroundSequenceAsync(sequenceName);
						if (solarSchoolRootView.VisualNovelBackgroundCompleted)
						{
							solarSchoolRootView.FinishVisualNovelBackground();
						}
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayVisualNovelBackgroundSequenceAsync_003Ed__123>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						solarSchoolRootView.VisualNovelBackgroundSequence = null;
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
	private struct _003CPlayVisualNovelShakeAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		private CustomPromise<bool> _003Cpromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0079;
				}
				int num2 = ++solarSchoolRootView.VisualNovelShakeVersion;
				solarSchoolRootView.StopVisualNovelShake();
				if (num2 == solarSchoolRootView.VisualNovelShakeVersion && solarSchoolRootView.UiViewSequence != null && !solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying)
				{
					VisualNovelContext? visualNovelContext = solarSchoolRootView.VisualNovelContext;
					if (visualNovelContext == null || !visualNovelContext.IsStopped)
					{
						_003Cpromise_003E5__2 = new CustomPromise<bool>();
						solarSchoolRootView.VisualNovelShakePromise = _003Cpromise_003E5__2;
						goto IL_0079;
					}
				}
				goto end_IL_000e;
				IL_0079:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = solarSchoolRootView.UiViewSequence.PlaySequenceAsyncNoStopRunning("Shake", _003Cpromise_003E5__2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayVisualNovelShakeAsync_003Ed__77>(ref val2, ref this);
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
				finally
				{
					if (num < 0 && solarSchoolRootView.VisualNovelShakePromise == _003Cpromise_003E5__2)
					{
						solarSchoolRootView.VisualNovelShakePromise = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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
	private struct _003CPrepareCharactersAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public IReadOnlyList<int> characterIds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				}
				VisualNovelContext visualNovelContext = solarSchoolRootView.VisualNovelContext;
				if (visualNovelContext != null && !visualNovelContext.IsStopped && !solarSchoolRootView.WaitToDestroy && !solarSchoolRootView.IsDestroyOrDestroying)
				{
					int num2 = 0;
					int num3 = 0;
					IEnumerator<int> enumerator = characterIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (visualNovelContext.Assets.GetCharacterTexture(current) != null)
							{
								num3++;
							}
							else if (visualNovelContext.Assets.GetSpineAssets(current) != null)
							{
								num2++;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = solarSchoolRootView.IdleCharacterItems.Count; i < num2; i++)
					{
						list.Add(solarSchoolRootView.CreateIdleCharacterItemAsync());
					}
					for (int j = solarSchoolRootView.IdleTextureCharacterItems.Count; j < num3; j++)
					{
						list.Add(solarSchoolRootView.CreateIdleTextureCharacterItemAsync());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareCharactersAsync_003Ed__112>(ref val, ref this);
						return;
					}
					goto IL_014c;
				}
				goto end_IL_000e;
				IL_014c:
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
	private struct _003CReleaseCharacterAsync_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public VisualNovelCharacter character;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				int num2 = 0;
				SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem;
				while (num2 < solarSchoolRootView.SceneCharacterItems.Count)
				{
					solarSchoolCharacterSpineItem = solarSchoolRootView.SceneCharacterItems[num2];
					if (solarSchoolCharacterSpineItem.Character != character)
					{
						num2++;
						continue;
					}
					goto IL_003a;
				}
				for (int num3 = 0; num3 < solarSchoolRootView.SceneTextureCharacterItems.Count; num3++)
				{
					SolarSchoolCharacterTextureItem solarSchoolCharacterTextureItem = solarSchoolRootView.SceneTextureCharacterItems[num3];
					if (solarSchoolCharacterTextureItem.Character == character)
					{
						solarSchoolRootView.SceneTextureCharacterItems.RemoveAt(num3);
						val = solarSchoolCharacterTextureItem.DestroyAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReleaseCharacterAsync_003Ed__119>(ref val, ref this);
							return;
						}
						goto IL_014f;
					}
				}
				goto end_IL_000e;
				IL_003a:
				solarSchoolRootView.SceneCharacterItems.RemoveAt(num2);
				val = solarSchoolCharacterSpineItem.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReleaseCharacterAsync_003Ed__119>(ref val, ref this);
					return;
				}
				goto IL_00a1;
				IL_014f:
				val.GetResult();
				goto end_IL_000e;
				IL_00a1:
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
	private struct _003CSetVisualNovelBackgroundAsync_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public int backgroundId;

		private VisualNovelContext _003Ccontext_003E5__2;

		private VisualNovelDate _003Cdate_003E5__3;

		private UTexture _003Ctexture_003E5__4;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val2;
				Awaiter val;
				UTexture result;
				UniTask val3;
				switch (num)
				{
				default:
					_003Ccontext_003E5__2 = solarSchoolRootView.VisualNovelContext;
					if (_003Ccontext_003E5__2 != null && !_003Ccontext_003E5__2.IsStopped)
					{
						solarSchoolRootView.VisualNovelBackgroundCompleted = _003Ccontext_003E5__2.PlaybackMode == EVisualNovelPlaybackMode.Skip;
						if (backgroundId != 0)
						{
							_003Cdate_003E5__3 = _003Ccontext_003E5__2.Date;
							val2 = solarSchoolRootView.LoadVisualNovelBackgroundAsync(backgroundId, _003Cdate_003E5__3).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CSetVisualNovelBackgroundAsync_003Ed__122>(ref val2, ref this);
								return;
							}
							goto IL_013c;
						}
						((UUIItem)solarSchoolRootView.GetTexture(5)).SetUIActive(false);
						((UUIItem)solarSchoolRootView.GetTexture(10)).SetUIActive(false);
						solarSchoolRootView.BackgroundId = 0;
						solarSchoolRootView.BackgroundPath = string.Empty;
						_003Ccontext_003E5__2.SetBackground(0);
						UniTaskCompletionSource? backgroundReady = solarSchoolRootView.BackgroundReady;
						if (backgroundReady != null)
						{
							backgroundReady.TrySetResult();
						}
						UniTaskCompletionSource? backgroundSwitchStarted = solarSchoolRootView.BackgroundSwitchStarted;
						if (backgroundSwitchStarted != null)
						{
							backgroundSwitchStarted.TrySetResult();
						}
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_013c:
					result = val2.GetResult();
					_003Ctexture_003E5__4 = result;
					val3 = _003Ccontext_003E5__2.WaitUntilResumedAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetVisualNovelBackgroundAsync_003Ed__122>(ref val, ref this);
						return;
					}
					goto IL_01ad;
					IL_01ad:
					val.GetResult();
					if (_003Ctexture_003E5__4 != null && !_003Ccontext_003E5__2.IsStopped && solarSchoolRootView.VisualNovelContext == _003Ccontext_003E5__2)
					{
						bool useNightPic = SolarSchoolTimeData.UseNightPic((ESolarSchoolTimeSlot)_003Cdate_003E5__3.PeriodId);
						bool flag = solarSchoolRootView.GetAvgBackgroundPath(backgroundId, useNightPic) != solarSchoolRootView.BackgroundPath;
						bool flag2 = solarSchoolRootView.BackgroundId == 0;
						if (flag && !flag2)
						{
							UUITexture? texture = solarSchoolRootView.GetTexture(10);
							((UUITextureBase)texture).SetTexture(((UUITextureBase)solarSchoolRootView.GetTexture(5)).GetTexture());
							((UUIItem)texture).SetUIActive(true);
						}
						solarSchoolRootView.SetVisualNovelBackground(backgroundId, _003Cdate_003E5__3, _003Ctexture_003E5__4);
						solarSchoolRootView.BackgroundEnterPending = false;
						if (flag)
						{
							string sequenceName = (flag2 ? "Bg_In" : "Bg_Switch");
							val3 = solarSchoolRootView.PlayVisualNovelBackgroundSequenceAsync(sequenceName);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetVisualNovelBackgroundAsync_003Ed__122>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003Ctexture_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003Ctexture_003E5__4 = null;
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
	private struct _003CShowLocationRoleAsync_003Ed__154 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolRootView _003C_003E4__this;

		public int roleSpineId;

		public bool playVoice;

		private SolarSchoolCharacterSpineItem _003CspineItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRootView solarSchoolRootView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
				}
				if (solarSchoolRootView.LocationCharacterSpineItem != null)
				{
					goto IL_011d;
				}
				UUIItem item = solarSchoolRootView.GetItem(4);
				if (item != null)
				{
					_003CspineItem_003E5__2 = new SolarSchoolCharacterSpineItem();
					_003CspineItem_003E5__2.EnablePortraitTransform();
					_003CspineItem_003E5__2.EnableRootPinnedToOrigin();
					UniTask val3 = _003CspineItem_003E5__2.CreateThenShowByResourceIdAsync("PnlSpineParentItem", item);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowLocationRoleAsync_003Ed__154>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] RoleRootItem 缺失，无法显示地点角色立绘", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_0186:
				result = val2.GetResult();
				goto end_IL_000e;
				IL_011d:
				val2 = solarSchoolRootView.LocationCharacterSpineItem.ShowByRoleSpineAsync(roleSpineId, playVoice).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowLocationRoleAsync_003Ed__154>(ref val2, ref this);
					return;
				}
				goto IL_0186;
				IL_00e0:
				val.GetResult();
				_003CspineItem_003E5__2.Character?.SetBlinkEnabled(enabled: true);
				_003CspineItem_003E5__2.SetChatBubbleEnabled(enabled: false);
				solarSchoolRootView.LocationCharacterSpineItem = _003CspineItem_003E5__2;
				_003CspineItem_003E5__2 = null;
				goto IL_011d;
				end_IL_000e:;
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

	private const string BackgroundSwitchSequence = "Bg_Switch";

	public const string BehaviorBackgroundSwitchSequence = "Bg_Switch01";

	private const string BackgroundEnterSequence = "Bg_In";

	private const string BackgroundExitSequence = "Bg_Out";

	private const string SeasonFxSwitchSequence = "Fx_Switch";

	private const string SeasonFxEnterSequence = "Fx_In";

	private const string SeasonFxExitSequence = "Fx_Out";

	private const string SeasonFxSwitchEvent = "Switch";

	private const string LocationRoleStartSequence = "Role_Start";

	private const string LocationRoleCloseSequence = "Role_Close";

	private const string VisualNovelShakeSequence = "Shake";

	private const string BackgroundSpineAnimation = "idle";

	private const string LocationRoleTaskName = "SolarSchoolLocationRole";

	private readonly List<SolarSchoolCharacterSpineItem> SceneCharacterItems = new List<SolarSchoolCharacterSpineItem>();

	private readonly List<SolarSchoolCharacterTextureItem> SceneTextureCharacterItems = new List<SolarSchoolCharacterTextureItem>();

	private readonly List<SolarSchoolCharacterSpineItem> IdleCharacterItems = new List<SolarSchoolCharacterSpineItem>();

	private readonly List<SolarSchoolCharacterTextureItem> IdleTextureCharacterItems = new List<SolarSchoolCharacterTextureItem>();

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolDateItem? Date;

	private SolarSchoolLocationNameItem? LocationName;

	private SolarSchoolFestivalTips? FestivalTips;

	private SolarSchoolShopButtonItem? ShopButton;

	private SolarSchoolCharacterSpineItem? LocationCharacterSpineItem;

	private UniTaskCompletionSource? BackgroundReady;

	private UniTaskCompletionSource? BackgroundSwitchStarted;

	private UniTaskCompletionSource? BackgroundSpineReady;

	private LoadAsyncPromise<USpineAtlasAsset>? BackgroundSpineAtlasLoad;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? BackgroundSpineSkeletonLoad;

	private int BackgroundSpineRequestVersion;

	private bool BackgroundSpineShown;

	private string BackgroundSpineAtlasPath = string.Empty;

	private string BackgroundSpineSkeletonDataPath = string.Empty;

	private string PendingBackgroundSpineAtlasPath = string.Empty;

	private string PendingBackgroundSpineSkeletonDataPath = string.Empty;

	private int BackgroundId;

	private string BackgroundPath = string.Empty;

	private bool BackgroundEnterPending;

	private string SeasonFxResId = string.Empty;

	private string PendingSeasonFxResId = string.Empty;

	private AUIBaseActor? SeasonFxActor;

	private string? VisualNovelBackgroundSequence;

	private bool VisualNovelBackgroundCompleted;

	private CustomPromise<bool>? VisualNovelShakePromise;

	private int VisualNovelShakeVersion;

	private float? VisualNovelPlaybackRate;

	private bool VisualNovelPaused;

	private string? DayTransitionSeqName;

	private Action? DayTransitionFinish;

	private bool DateVisible = true;

	private bool VisualNovelDateVisible = true;

	private bool VisualNovelRoleShown;

	private bool LocationRoleShown;

	private int LocationRoleRequestVersion;

	private int HudHideCount;

	private bool CaptionDesiredVisible;

	private bool FestivalTipsDesiredVisible;

	private bool ShopButtonDesiredVisible;

	private bool LocationNameDesiredVisible;

	private bool InvitationTagDesiredVisible;

	public VisualNovelContext? VisualNovelContext { get; private set; }

	public VisualNovelScene? Scene { get; private set; }

	public SolarSchoolVisualNovelView VisualNovelView => GetVisualNovelView();

	public ECommonChildViewName? CurrentChildViewName => GetCurChildView()?.ViewName;

	private bool HudVisible => HudHideCount == 0;

	public void MarkCurrentLocationPresentFinished()
	{
		(GetCurChildView() as SolarSchoolLocationPanel)?.MarkPresentFinished();
	}

	public void SetVisualNovelDateVisible(bool visible)
	{
		VisualNovelDateVisible = visible;
		ApplyDateVisible();
	}

	public void PushHudHide()
	{
		HudHideCount++;
		if (HudHideCount == 1)
		{
			ApplyHudVisible();
		}
	}

	public void PopHudHide()
	{
		if (HudHideCount != 0)
		{
			HudHideCount--;
			if (HudHideCount == 0)
			{
				ApplyHudVisible();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayVisualNovelShakeAsync_003Ed__77))]
	internal UniTask PlayVisualNovelShakeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayVisualNovelShakeAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayVisualNovelShakeAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void FinishVisualNovelShake()
	{
		VisualNovelShakeVersion++;
		StopVisualNovelShake();
	}

	private void StopVisualNovelShake()
	{
		CustomPromise<bool>? visualNovelShakePromise = VisualNovelShakePromise;
		VisualNovelShakePromise = null;
		if (visualNovelShakePromise == null)
		{
			UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
			if (uiViewSequence == null || !uiViewSequence.HasSequenceNameInPlaying("Shake"))
			{
				goto IL_0041;
			}
		}
		UiViewSequence?.StopSequenceByKey("Shake", needEvent: true, toLastFrame: true);
		goto IL_0041;
		IL_0041:
		visualNovelShakePromise?.SetResult(true);
	}

	internal void SetVisualNovelPlayback(float? playbackRate, bool paused)
	{
		VisualNovelPlaybackRate = playbackRate;
		VisualNovelPaused = paused;
		if (RootActor != null)
		{
			SolarSchoolVisualNovelView.ApplySequencePlayback(RootActor, playbackRate ?? 1f, paused);
		}
	}

	private void OnVisualNovelSequenceStarted(string sequenceName)
	{
		if (VisualNovelPlaybackRate.HasValue)
		{
			SolarSchoolVisualNovelView.ApplySequencePlayback(RootActor, VisualNovelPlaybackRate.Value, VisualNovelPaused);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnRegisterViewData()
	{
		ViewModel = new SolarSchoolRootViewModel
		{
			SetBackgroundByLocation = SetActivityBackgroundByLocation,
			SetBackgroundById = SetBackgroundByAvgBackgroundId,
			ApplyBackgroundSpine = SetBackgroundSpine,
			ApplyRootUiParams = ApplyRootUiParams,
			ApplyInvitationTag = ApplyInvitationTag,
			ApplyFestivalTips = ApplyFestivalTips,
			ApplyFatiguePreview = ApplyFatiguePreview,
			ApplyClearFatiguePreview = ApplyClearFatiguePreview,
			ApplyHoldFatigueUntilSettled = ApplyHoldFatigueUntilSettled,
			ApplyLocationRole = ApplyLocationRole,
			SnapTimeSlotPhase = SnapTimeSlotPhase,
			RefreshDate = RefreshDate,
			SnapTimeDisplay = SnapTimeDisplay,
			PlayDayTransition = PlayDayTransition,
			StopDayTransition = StopDayTransition,
			FocusMapOnHome = FocusMapOnHome,
			PushDateToNextDay = PushDateToNextDay,
			PlayEndingTimeTransition = PlayEndingTimeTransition,
			StopTimeSlotTransition = StopTimeSlotTransition,
			RefreshDateVisible = ApplyDateVisible
		};
	}

	protected override void OnRegisterDefaultChildView()
	{
		DefaultChildViewName = ECommonChildViewName.SolarSchoolMain;
	}

	protected override void OnRegisterContentItem()
	{
		ContentItem = GetItem(3);
	}

	protected override UUIItem OnGetBlurRootItem()
	{
		return GetChildBlurRootItem(GetCurChildView()) ?? base.OnGetBlurRootItem();
	}

	private static UUIItem? GetChildBlurRootItem(CommonChildViewBase? childView)
	{
		if (!(childView is SolarSchoolVisualNovelView solarSchoolVisualNovelView))
		{
			if (childView is SolarSchoolBehaviorExecutePanel solarSchoolBehaviorExecutePanel)
			{
				return solarSchoolBehaviorExecutePanel.GetBehaviorBlurRootItem();
			}
			return null;
		}
		return solarSchoolVisualNovelView.CgBlurRootItem;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__88))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnSeasonTimeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnSeasonTimeChanged);
	}

	[AsyncStateMachine(typeof(_003CEnterVisualNovelAsync_003Ed__91))]
	public UniTask EnterVisualNovelAsync(VisualNovelContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterVisualNovelAsync_003Ed__91 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterVisualNovelAsync_003Ed__91>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExitVisualNovelAsync_003Ed__92))]
	public UniTask ExitVisualNovelAsync(bool skipCloseSequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExitVisualNovelAsync_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skipCloseSequence = skipCloseSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitVisualNovelAsync_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseVisualNovelViewAsync_003Ed__93))]
	public UniTask CloseVisualNovelViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseVisualNovelViewAsync_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseVisualNovelViewAsync_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshMapPanel()
	{
		GetMapPanel()?.RefreshLocations();
	}

	public void NotifyMapAppear()
	{
		GetMapPanel()?.NotifyAppear();
	}

	private SolarSchoolMapPanel? GetMapPanel()
	{
		return GetCurChildView() as SolarSchoolMapPanel;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return GetCurChildView()?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private bool PlayEndingTimeTransition(VisualNovelDate date, Action onFinish)
	{
		ESolarSchoolMapTimePhase mapTimePhase = SolarSchoolTimeData.GetMapTimePhase((ESolarSchoolTimeSlot)date.PeriodId);
		bool result = Date?.PlayTimeSlotTransition(mapTimePhase, onFinish) ?? false;
		SolarSchoolDateItem? date2 = Date;
		if (date2 != null)
		{
			date2.SetDate(date.Month, date.Day, date.PeriodId);
			return result;
		}
		return result;
	}

	private void RefreshDate()
	{
		if (SolarSchoolGamePlayModel.Instance.GetCurrentStateType() != ESolarSchoolStageStateType.DayEnd || !UiManager.Instance.IsViewOpen(EUiViewName.SolarSchoolDayChangeLoadingView))
		{
			Date?.Refresh();
		}
	}

	private void SnapTimeDisplay()
	{
		Date?.Refresh();
		GetMapPanel()?.SnapMapTimePhase(SolarSchoolGamePlayModel.Instance.TimeData.DisplayMapTimePhase);
	}

	private void SnapTimeSlotPhase(ESolarSchoolMapTimePhase phase)
	{
		GetMapPanel()?.SnapMapTimePhase(phase);
	}

	private void StopTimeSlotTransition()
	{
		GetMapPanel()?.StopMapTimePhaseTransition();
		Date?.StopTimeSlotTransition();
	}

	private string GetDayTransitionSequence(ESolarSchoolTimeTransition transitionType)
	{
		if (transitionType != ESolarSchoolTimeTransition.DayMid)
		{
			return string.Empty;
		}
		return SolarSchoolUtils.GetDayTransitionSequenceName(SolarSchoolGamePlayModel.Instance.TimeData.CurrentMapTimePhase);
	}

	private bool PlayDayTransition(ESolarSchoolTimeTransition transitionType, Action onFinish)
	{
		string dayTransitionSequence = GetDayTransitionSequence(transitionType);
		if (string.IsNullOrEmpty(dayTransitionSequence) || UiViewSequence == null)
		{
			return false;
		}
		StopDayTransition();
		DayTransitionSeqName = dayTransitionSequence;
		DayTransitionFinish = onFinish;
		PlaySequence(dayTransitionSequence, null, blockClick: true);
		GetMapPanel()?.PlayDayTransitionSequence(dayTransitionSequence);
		return true;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Date_Change")
		{
			PushDateToNextDay();
		}
		else if (eventName == "Switch")
		{
			ApplyPendingSeasonFxSystem();
		}
	}

	private void OnDayTransitionSequenceFinish(string sequenceName)
	{
		if (!(sequenceName != DayTransitionSeqName))
		{
			DayTransitionSeqName = null;
			GetMapPanel()?.StopDayTransitionSequence();
			Action? dayTransitionFinish = DayTransitionFinish;
			DayTransitionFinish = null;
			dayTransitionFinish?.Invoke();
		}
	}

	private void StopDayTransition()
	{
		string dayTransitionSeqName = DayTransitionSeqName;
		if (dayTransitionSeqName != null)
		{
			DayTransitionSeqName = null;
			DayTransitionFinish = null;
			UiViewSequence?.StopSequenceByKey(dayTransitionSeqName, needEvent: false, toLastFrame: true);
			GetMapPanel()?.StopDayTransitionSequence();
		}
	}

	private void FocusMapOnHome()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityHomeLocation = SolarSchoolConfig.Instance.GetActivityHomeLocation(SolarSchoolGamePlayModel.Instance.ActivityId);
		if (activityHomeLocation.HasValue)
		{
			SolarSchoolMapPanel? mapPanel = GetMapPanel();
			if (mapPanel != null)
			{
				SolarSchoolLocation value = activityHomeLocation.Value;
				mapPanel.FocusOnLocation(value.Id, 0.75, playTips: false);
			}
		}
	}

	private void PushDateToNextDay()
	{
		Date?.SetDateByDayIndexDuringDayTransition(SolarSchoolGamePlayModel.Instance.GetDayEndTargetDayIndex(), ESolarSchoolTimeSlot.Morning);
	}

	protected override void OnBeforeDestroy()
	{
		HideBackgroundSpine();
		VisualNovelContext?.Player.Stop();
		FinishVisualNovelShake();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		AUIBaseActor? seasonFxActor = SeasonFxActor;
		if (seasonFxActor != null)
		{
			((FScriptDelegate)seasonFxActor.OnSequencePlayEvent).Unbind();
		}
		SeasonFxActor = null;
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__111))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__111 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__111>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareCharactersAsync_003Ed__112))]
	private UniTask PrepareCharactersAsync(IReadOnlyList<int> characterIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareCharactersAsync_003Ed__112 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterIds = characterIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareCharactersAsync_003Ed__112>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateIdleCharacterItemAsync_003Ed__113))]
	private UniTask CreateIdleCharacterItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateIdleCharacterItemAsync_003Ed__113 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateIdleCharacterItemAsync_003Ed__113>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateIdleTextureCharacterItemAsync_003Ed__114))]
	private UniTask CreateIdleTextureCharacterItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateIdleTextureCharacterItemAsync_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateIdleTextureCharacterItemAsync_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisualNovelCharacter? AcquireCharacter(int characterId)
	{
		VisualNovelContext visualNovelContext = VisualNovelContext;
		if (visualNovelContext == null || visualNovelContext.IsStopped || WaitToDestroy || IsDestroyOrDestroying)
		{
			return null;
		}
		if (visualNovelContext.Assets.GetCharacterTexture(characterId) != null)
		{
			return AcquireTextureCharacter(visualNovelContext, characterId);
		}
		if (visualNovelContext.Assets.GetSpineAssets(characterId) == null)
		{
			return null;
		}
		if (IdleCharacterItems.Count == 0)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "AVG Spine 角色槽没有预先创建", new ReadOnlySpan<(string, object)>(("characterId", (object)characterId)));
			return null;
		}
		SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem = IdleCharacterItems[IdleCharacterItems.Count - 1];
		IdleCharacterItems.RemoveAt(IdleCharacterItems.Count - 1);
		solarSchoolCharacterSpineItem.SetAssetCache(visualNovelContext.Assets);
		solarSchoolCharacterSpineItem.Character.SetBlinkEnabled(enabled: true);
		solarSchoolCharacterSpineItem.Character.ApplyInitialVisibility(visible: false);
		SceneCharacterItems.Add(solarSchoolCharacterSpineItem);
		return solarSchoolCharacterSpineItem.Character;
	}

	private VisualNovelCharacter? AcquireTextureCharacter(VisualNovelContext context, int characterId)
	{
		if (IdleTextureCharacterItems.Count == 0)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "AVG 图片角色槽没有预先创建", new ReadOnlySpan<(string, object)>(("characterId", (object)characterId)));
			return null;
		}
		SolarSchoolCharacterTextureItem solarSchoolCharacterTextureItem = IdleTextureCharacterItems[IdleTextureCharacterItems.Count - 1];
		IdleTextureCharacterItems.RemoveAt(IdleTextureCharacterItems.Count - 1);
		solarSchoolCharacterTextureItem.SetAssetCache(context.Assets);
		SceneTextureCharacterItems.Add(solarSchoolCharacterTextureItem);
		return solarSchoolCharacterTextureItem.Character;
	}

	private void ApplyVisualNovelCharacterOrder(IReadOnlyList<VisualNovelCharacter> characters)
	{
		List<UUIItem> list = new List<UUIItem>(characters.Count);
		List<int> list2 = new List<int>(characters.Count);
		foreach (VisualNovelCharacter character in characters)
		{
			UUIItem visualNovelCharacterItem = GetVisualNovelCharacterItem(character);
			if (visualNovelCharacterItem != null)
			{
				list.Add(visualNovelCharacterItem);
				list2.Add(visualNovelCharacterItem.GetHierarchyIndex());
			}
		}
		list2.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetHierarchyIndex(list2[i]);
		}
	}

	private UUIItem? GetVisualNovelCharacterItem(VisualNovelCharacter character)
	{
		foreach (SolarSchoolCharacterSpineItem sceneCharacterItem in SceneCharacterItems)
		{
			if (sceneCharacterItem.Character == character)
			{
				return sceneCharacterItem.GetRootItem();
			}
		}
		foreach (SolarSchoolCharacterTextureItem sceneTextureCharacterItem in SceneTextureCharacterItems)
		{
			if (sceneTextureCharacterItem.Character == character)
			{
				return sceneTextureCharacterItem.GetRootItem();
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CReleaseCharacterAsync_003Ed__119))]
	private UniTask ReleaseCharacterAsync(VisualNovelCharacter character)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReleaseCharacterAsync_003Ed__119 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.character = character;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReleaseCharacterAsync_003Ed__119>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SolarSchoolVisualNovelView GetVisualNovelView()
	{
		if (GetCurChildView() is SolarSchoolVisualNovelView result)
		{
			return result;
		}
		Log.Instance.Error((ELogModule)115, (ELogAuthor)44, "SolarSchoolRootView 当前子页面不是视觉小说界面", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	internal void SetVisualNovelTime(VisualNovelDate date, bool isFullScreen)
	{
		VisualNovelContext?.SetDate(date);
		VisualNovelContext? visualNovelContext = VisualNovelContext;
		if (visualNovelContext != null && visualNovelContext.DateVisible)
		{
			Date?.SetDate(date.Month, date.Day, date.PeriodId);
		}
	}

	[AsyncStateMachine(typeof(_003CSetVisualNovelBackgroundAsync_003Ed__122))]
	internal UniTask SetVisualNovelBackgroundAsync(int backgroundId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetVisualNovelBackgroundAsync_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.backgroundId = backgroundId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetVisualNovelBackgroundAsync_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayVisualNovelBackgroundSequenceAsync_003Ed__123))]
	private UniTask PlayVisualNovelBackgroundSequenceAsync(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayVisualNovelBackgroundSequenceAsync_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayVisualNovelBackgroundSequenceAsync_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void FinishVisualNovelBackground()
	{
		VisualNovelBackgroundCompleted = true;
		string visualNovelBackgroundSequence = VisualNovelBackgroundSequence;
		if (visualNovelBackgroundSequence != null)
		{
			UiViewSequence?.StopSequenceByKey(visualNovelBackgroundSequence, needEvent: true, toLastFrame: true);
		}
	}

	internal UniTask<UTexture?> LoadVisualNovelBackgroundAsync(int backgroundId, VisualNovelDate date)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		bool useNightPic = SolarSchoolTimeData.UseNightPic((ESolarSchoolTimeSlot)date.PeriodId);
		string avgBackgroundPath = GetAvgBackgroundPath(backgroundId, useNightPic);
		if (string.IsNullOrEmpty(avgBackgroundPath))
		{
			return UniTask.FromResult<UTexture>((UTexture)null);
		}
		if (avgBackgroundPath == BackgroundPath)
		{
			return UniTask.FromResult<UTexture>(((UUITextureBase)GetTexture(5)).GetTexture());
		}
		return LoadVisualNovelBackgroundAsync(avgBackgroundPath);
	}

	internal void SetVisualNovelBackground(int backgroundId, VisualNovelDate date, UTexture texture)
	{
		HideBackgroundSpine();
		UUITexture? texture2 = GetTexture(5);
		((UUITextureBase)texture2).SetTexture(texture);
		((UUIItem)texture2).SetUIActive(true);
		BackgroundId = backgroundId;
		bool useNightPic = SolarSchoolTimeData.UseNightPic((ESolarSchoolTimeSlot)date.PeriodId);
		BackgroundPath = GetAvgBackgroundPath(backgroundId, useNightPic);
		VisualNovelContext?.SetBackground(backgroundId);
		UniTaskCompletionSource? backgroundReady = BackgroundReady;
		if (backgroundReady != null)
		{
			backgroundReady.TrySetResult();
		}
	}

	public UniTask WaitBackgroundReadyAsync()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		UniTask[] array = new UniTask[2];
		UniTaskCompletionSource? backgroundReady = BackgroundReady;
		array[0] = ((backgroundReady != null) ? backgroundReady.Task : UniTask.CompletedTask);
		UniTaskCompletionSource? backgroundSpineReady = BackgroundSpineReady;
		array[1] = ((backgroundSpineReady != null) ? backgroundSpineReady.Task : UniTask.CompletedTask);
		return UniTask.WhenAll(array);
	}

	public UniTask WaitBackgroundSwitchStartedAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? backgroundSwitchStarted = BackgroundSwitchStarted;
		if (backgroundSwitchStarted == null)
		{
			return UniTask.CompletedTask;
		}
		return backgroundSwitchStarted.Task;
	}

	protected override void OnChildViewSwitch(CommonChildViewBase? lastView, CommonChildViewBase curView)
	{
		if (GetChildBlurRootItem(lastView) != null)
		{
			RefreshUiBlurBehaviour();
		}
		HideBackgroundSpine();
		ClearRootUi();
		ApplyBackgroundOnChildViewSwitch(lastView, curView);
		ApplySeasonFxOnChildViewSwitch(lastView, curView);
	}

	private void ApplyBackgroundOnChildViewSwitch(CommonChildViewBase? lastView, CommonChildViewBase curView)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool num = (lastView as SolarSchoolChildViewBase)?.BackgroundVisible ?? true;
		bool flag = (curView as SolarSchoolChildViewBase)?.BackgroundVisible ?? true;
		if (num != flag)
		{
			if (flag)
			{
				BackgroundEnterPending = true;
				return;
			}
			BackgroundEnterPending = false;
			UniTaskExtensions.Forget(PlayBackgroundSequenceAsync("Bg_Out"));
		}
	}

	private void ApplySeasonFxOnChildViewSwitch(CommonChildViewBase? lastView, CommonChildViewBase curView)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		bool num = (lastView as SolarSchoolChildViewBase)?.SeasonFxVisible ?? true;
		bool flag = (curView as SolarSchoolChildViewBase)?.SeasonFxVisible ?? true;
		if (num != flag)
		{
			if (flag)
			{
				ApplySeasonFx(playEnter: true);
			}
			else
			{
				UniTaskExtensions.Forget(PlaySeasonFxSequenceAsync("Fx_Out"));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBackgroundSequenceAsync_003Ed__132))]
	private UniTask PlayBackgroundSequenceAsync(string sequenceName, float playbackRate = 1f, bool skipSequence = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBackgroundSequenceAsync_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.playbackRate = playbackRate;
		obj.skipSequence = skipSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBackgroundSequenceAsync_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSeasonTimeChanged()
	{
		ApplySeasonFx(playEnter: false);
	}

	private string GetSeasonFxResId()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolTimeData timeData = instance.TimeData;
		if (timeData == null)
		{
			return string.Empty;
		}
		Nullable datePeriod = SolarSchoolConfig.Instance.GetDatePeriod(instance.ActivityId, timeData.DayIndex);
		object obj;
		if (!datePeriod.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolDatePeriod valueOrDefault = datePeriod.GetValueOrDefault();
			obj = valueOrDefault.SeasonFxRes;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	private void ApplySeasonFx(bool playEnter)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara uiNiagara = GetUiNiagara(11);
		if (uiNiagara == null)
		{
			return;
		}
		string seasonFxResId = GetSeasonFxResId();
		if (seasonFxResId == SeasonFxResId)
		{
			if (playEnter && !string.IsNullOrEmpty(seasonFxResId))
			{
				if (PendingSeasonFxResId == seasonFxResId)
				{
					PendingSeasonFxResId = string.Empty;
					UniTaskExtensions.Forget(PlaySeasonFxEnterAsync(seasonFxResId, uiNiagara));
				}
				else
				{
					UniTaskExtensions.Forget(PlaySeasonFxSequenceAsync("Fx_In"));
				}
			}
			return;
		}
		if (string.IsNullOrEmpty(seasonFxResId))
		{
			SeasonFxResId = string.Empty;
			PendingSeasonFxResId = string.Empty;
			((UUIItem)uiNiagara).SetUIActive(false);
			return;
		}
		SeasonFxResId = seasonFxResId;
		((UUIItem)uiNiagara).SetUIActive(true);
		if (playEnter)
		{
			PendingSeasonFxResId = string.Empty;
			UniTaskExtensions.Forget(PlaySeasonFxEnterAsync(seasonFxResId, uiNiagara));
		}
		else
		{
			PendingSeasonFxResId = seasonFxResId;
			UniTaskExtensions.Forget(PlaySeasonFxSequenceAsync("Fx_Switch"));
		}
	}

	private void ApplyPendingSeasonFxSystem()
	{
		string pendingSeasonFxResId = PendingSeasonFxResId;
		if (!string.IsNullOrEmpty(pendingSeasonFxResId))
		{
			PendingSeasonFxResId = string.Empty;
			UUINiagara uiNiagara = GetUiNiagara(11);
			if (uiNiagara != null)
			{
				SetNiagaraSystemByPath(pendingSeasonFxResId, uiNiagara);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySeasonFxEnterAsync_003Ed__137))]
	private UniTask PlaySeasonFxEnterAsync(string resId, UUINiagara niagara)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySeasonFxEnterAsync_003Ed__137 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resId = resId;
		obj.niagara = niagara;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySeasonFxEnterAsync_003Ed__137>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySeasonFxSequenceAsync_003Ed__138))]
	private UniTask PlaySeasonFxSequenceAsync(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySeasonFxSequenceAsync_003Ed__138 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySeasonFxSequenceAsync_003Ed__138>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetBackgroundSpine((string AtlasResourceId, string SkeletonDataResourceId)? resourceIds)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		if (!resourceIds.HasValue || WaitToDestroy || IsDestroyOrDestroying)
		{
			HideBackgroundSpine();
			return;
		}
		(string AtlasResourceId, string SkeletonDataResourceId) value = resourceIds.Value;
		string item = value.AtlasResourceId;
		string item2 = value.SkeletonDataResourceId;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(item);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(item2);
		if (string.IsNullOrEmpty(resourcePath) || string.IsNullOrEmpty(resourcePath2))
		{
			HideBackgroundSpine();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("atlasResourceId", item);
			buffer[1] = ("skeletonDataResourceId", item2);
			instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院主界面背景 Spine 未配置资源", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if ((!(resourcePath == PendingBackgroundSpineAtlasPath) || !(resourcePath2 == PendingBackgroundSpineSkeletonDataPath)) && (!BackgroundSpineShown || !(resourcePath == BackgroundSpineAtlasPath) || !(resourcePath2 == BackgroundSpineSkeletonDataPath)))
		{
			HideBackgroundSpine();
			USpineSkeletonAnimationComponent spine = GetSpine(14);
			if (spine == null || !((UnrealObject)spine).IsValid())
			{
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院主界面缺少背景 Spine 组件", new ReadOnlySpan<(string, object)>(("index", (object)14)));
				return;
			}
			if (resourcePath == BackgroundSpineAtlasPath && resourcePath2 == BackgroundSpineSkeletonDataPath && ((USpineSkeletonComponent)spine).Atlas != null && ((UnrealObject)((USpineSkeletonComponent)spine).Atlas).IsValid() && ((USpineSkeletonComponent)spine).SkeletonData != null && ((UnrealObject)((USpineSkeletonComponent)spine).SkeletonData).IsValid())
			{
				ShowBackgroundSpine(spine);
				return;
			}
			PendingBackgroundSpineAtlasPath = resourcePath;
			PendingBackgroundSpineSkeletonDataPath = resourcePath2;
			UniTaskExtensions.Forget(LoadBackgroundSpineAsync(ready: BackgroundSpineReady = new UniTaskCompletionSource(), atlasPath: resourcePath, skeletonDataPath: resourcePath2, requestVersion: BackgroundSpineRequestVersion, spine: spine));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadBackgroundSpineAsync_003Ed__140))]
	private UniTask LoadBackgroundSpineAsync(string atlasPath, string skeletonDataPath, int requestVersion, USpineSkeletonAnimationComponent spine, UniTaskCompletionSource ready)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBackgroundSpineAsync_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonDataPath = skeletonDataPath;
		obj.requestVersion = requestVersion;
		obj.spine = spine;
		obj.ready = ready;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBackgroundSpineAsync_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowBackgroundSpine(USpineSkeletonAnimationComponent spine)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)spine).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		UUIItem val = (UUIItem)(object)((obj is UUIItem) ? obj : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院背景 Spine 缺少 UI 节点", default(ReadOnlySpan<(string, object)>));
			return;
		}
		((UActorComponent)spine).SetActive(true, false);
		spine.ClearTracks();
		((USpineSkeletonComponent)spine).SetToSetupPose();
		spine.SetAnimation(0, "idle", true);
		spine.SetTimeScale(1f);
		val.SetUIActive(true);
		BackgroundSpineShown = true;
	}

	private void HideBackgroundSpine()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		BackgroundSpineShown = false;
		BackgroundSpineRequestVersion++;
		PendingBackgroundSpineAtlasPath = string.Empty;
		PendingBackgroundSpineSkeletonDataPath = string.Empty;
		LoadAsyncPromise<USpineAtlasAsset>? backgroundSpineAtlasLoad = BackgroundSpineAtlasLoad;
		LoadAsyncPromise<USpineSkeletonDataAsset> backgroundSpineSkeletonLoad = BackgroundSpineSkeletonLoad;
		UniTaskCompletionSource backgroundSpineReady = BackgroundSpineReady;
		BackgroundSpineAtlasLoad = null;
		BackgroundSpineSkeletonLoad = null;
		BackgroundSpineReady = null;
		USpineSkeletonAnimationComponent spine = GetSpine(14);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			AActor owner = ((UActorComponent)spine).GetOwner();
			UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
			UUIItem val = (UUIItem)(object)((obj is UUIItem) ? obj : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.SetUIActive(false);
			}
			((UActorComponent)spine).SetActive(false, false);
		}
		backgroundSpineAtlasLoad?.CancelAsyncLoad();
		backgroundSpineSkeletonLoad?.CancelAsyncLoad();
		if (backgroundSpineReady != null)
		{
			backgroundSpineReady.TrySetResult();
		}
	}

	private void SetBackground(int backgroundId, string backgroundPath, string switchSequence = "Bg_Switch")
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		UUITexture backgroundTexture = GetTexture(5);
		if (backgroundTexture == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)44, "SolarSchoolRootView 缺少背景 Texture 组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool entering = BackgroundEnterPending || BackgroundId == 0;
		BackgroundEnterPending = false;
		if (backgroundPath == BackgroundPath)
		{
			((UUIItem)backgroundTexture).SetUIActive(true);
			if (entering)
			{
				UniTaskExtensions.Forget(PlayBackgroundSequenceAsync("Bg_In"));
			}
			return;
		}
		UTexture previousTexture = ((UUITextureBase)backgroundTexture).GetTexture();
		UniTaskCompletionSource? backgroundReady = BackgroundReady;
		if (backgroundReady != null)
		{
			backgroundReady.TrySetResult();
		}
		UniTaskCompletionSource? backgroundSwitchStarted = BackgroundSwitchStarted;
		if (backgroundSwitchStarted != null)
		{
			backgroundSwitchStarted.TrySetResult();
		}
		UniTaskCompletionSource promise = new UniTaskCompletionSource();
		UniTaskCompletionSource startedPromise = new UniTaskCompletionSource();
		BackgroundReady = promise;
		BackgroundSwitchStarted = startedPromise;
		SetTextureByPath(backgroundPath, backgroundTexture, null, (bool loaded) =>
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			if (!loaded)
			{
				startedPromise.TrySetResult();
				promise.TrySetResult();
			}
			else
			{
				BackgroundId = backgroundId;
				BackgroundPath = backgroundPath;
				((UUIItem)backgroundTexture).SetUIActive(true);
				UniTaskExtensions.Forget(PlayBackgroundSwitchAsync(entering, previousTexture, promise, startedPromise, switchSequence));
			}
		});
	}

	[AsyncStateMachine(typeof(_003CPlayBackgroundSwitchAsync_003Ed__144))]
	private UniTask PlayBackgroundSwitchAsync(bool entering, UTexture? previousTexture, UniTaskCompletionSource promise, UniTaskCompletionSource startedPromise, string switchSequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBackgroundSwitchAsync_003Ed__144 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entering = entering;
		obj.previousTexture = previousTexture;
		obj.promise = promise;
		obj.startedPromise = startedPromise;
		obj.switchSequence = switchSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBackgroundSwitchAsync_003Ed__144>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadVisualNovelBackgroundAsync_003Ed__145))]
	private UniTask<UTexture?> LoadVisualNovelBackgroundAsync(string backgroundPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVisualNovelBackgroundAsync_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture>.Create();
		obj._003C_003E4__this = this;
		obj.backgroundPath = backgroundPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVisualNovelBackgroundAsync_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetActivityBackgroundByLocation(int locationId, string? switchSequence)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		if (location.HasValue)
		{
			SolarSchoolLocation value = location.Value;
			if (value.BackgroundId != 0)
			{
				value = location.Value;
				SetBackgroundByAvgBackgroundId(value.BackgroundId, switchSequence);
			}
		}
	}

	private void SetBackgroundByAvgBackgroundId(int backgroundId)
	{
		SetBackgroundByAvgBackgroundId(backgroundId, null);
	}

	private void SetBackgroundByAvgBackgroundId(int backgroundId, string? switchSequence)
	{
		ESolarSchoolTimeSlot slot = SolarSchoolGamePlayModel.Instance.TimeData?.DisplaySlot ?? ESolarSchoolTimeSlot.Day;
		string avgBackgroundPath = GetAvgBackgroundPath(backgroundId, SolarSchoolTimeData.UseNightPic(slot));
		if (!string.IsNullOrEmpty(avgBackgroundPath))
		{
			SetBackground(backgroundId, avgBackgroundPath, switchSequence ?? "Bg_Switch");
		}
	}

	private string GetAvgBackgroundPath(int backgroundId, bool useNightPic)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (backgroundId == 0)
		{
			return string.Empty;
		}
		Nullable config = ConfigAvgBackgroundById.GetConfig(backgroundId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院找不到 AVG 背景配置", new ReadOnlySpan<(string, object)>(("backgroundId", (object)backgroundId)));
			return string.Empty;
		}
		AvgBackground value;
		string text;
		if (!useNightPic)
		{
			value = config.Value;
			text = value.DayPicPath;
		}
		else
		{
			value = config.Value;
			text = value.NightPicPath;
		}
		if (string.IsNullOrEmpty(text))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("backgroundId", backgroundId);
			buffer[1] = ("useNightPic", useNightPic);
			instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院 AVG 背景资源路径为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		return text;
	}

	private void ApplyLocationRole()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass150_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass150_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.roleSpineId = ViewModel.LocationRoleSpineId;
		if (CS_0024_003C_003E8__locals6.roleSpineId == 0)
		{
			HideLocationRole();
			return;
		}
		CS_0024_003C_003E8__locals6.playVoice = ViewModel.LocationRolePlayVoice;
		CS_0024_003C_003E8__locals6.version = ++LocationRoleRequestVersion;
		UiAsyncTask task = new UiAsyncTask("SolarSchoolLocationRole", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass150_0._003C_003CApplyLocationRole_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass150_0._003C_003CApplyLocationRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass150_0._003C_003CApplyLocationRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void HideLocationRole()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass151_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass151_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.spineItem = LocationCharacterSpineItem;
		if (CS_0024_003C_003E8__locals4.spineItem != null && LocationRoleShown)
		{
			LocationRoleShown = false;
			LocationRoleRequestVersion++;
			UiAsyncTask task = new UiAsyncTask("SolarSchoolLocationRole", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass151_0._003C_003CHideLocationRole_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass151_0._003C_003CHideLocationRole_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass151_0._003C_003CHideLocationRole_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	[AsyncStateMachine(typeof(_003CHideLocationRoleForVisualNovelAsync_003Ed__152))]
	private UniTask HideLocationRoleForVisualNovelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideLocationRoleForVisualNovelAsync_003Ed__152 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideLocationRoleForVisualNovelAsync_003Ed__152>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLocationRoleSequenceAsync_003Ed__153))]
	private UniTask PlayLocationRoleSequenceAsync(string sequenceName, bool blockClick = false, bool skipSequence = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLocationRoleSequenceAsync_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj.skipSequence = skipSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLocationRoleSequenceAsync_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowLocationRoleAsync_003Ed__154))]
	private UniTask<bool> ShowLocationRoleAsync(int roleSpineId, bool playVoice)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowLocationRoleAsync_003Ed__154 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleSpineId = roleSpineId;
		obj.playVoice = playVoice;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowLocationRoleAsync_003Ed__154>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCaptionBack()
	{
		CloseCurChildView();
	}

	private void ClearRootUi()
	{
		ApplyRootUiParams(new SolarSchoolRootUiParams());
	}

	private void ApplyRootUiParams(SolarSchoolRootUiParams uiParams)
	{
		ApplyCaption(uiParams.Caption);
		ApplyFestivalTips(uiParams.FestivalTips);
		ApplyShopButton(uiParams.ShopButtonVisible);
		ApplyLocationName(uiParams.LocationName);
		ApplyInvitationTag(uiParams.InvitationTagVisible);
	}

	private void ApplyCaption(SolarSchoolCaptionParams? uiParams)
	{
		if (Caption != null)
		{
			CaptionDesiredVisible = uiParams != null;
			Caption.SetUiActive(CaptionDesiredVisible && HudVisible);
			if (uiParams != null)
			{
				Caption.SetBackVisible(uiParams.BackVisible);
				Caption.SetCloseVisible(uiParams.CloseVisible);
				Caption.SetSetVisible(uiParams.SetVisible);
				Caption.SetTipCostVisible(uiParams.TipCostVisible);
				Caption.SetOverviewVisible(uiParams.OverviewVisible);
				Caption.SetBackpackVisible(uiParams.BackpackVisible);
				Caption.SetHelpGroupId(uiParams.HelpGroupId);
			}
		}
	}

	private void ApplyFatiguePreview(int fatigue)
	{
		Caption?.SetFatiguePreview(fatigue);
	}

	private void ApplyClearFatiguePreview()
	{
		Caption?.ClearFatiguePreview();
	}

	private void ApplyHoldFatigueUntilSettled(int fatigue)
	{
		Caption?.HoldFatigueUntilSettled(fatigue);
	}

	private void ApplyFestivalTips(SolarSchoolFestivalTipsParams? uiParams)
	{
		if (FestivalTips == null)
		{
			return;
		}
		FestivalTipsDesiredVisible = uiParams != null;
		if (uiParams == null)
		{
			FestivalTips.SetUiActive(visibility: false);
			return;
		}
		FestivalTips.SetTipsText(uiParams.TextId);
		if (HudVisible)
		{
			FestivalTips.PlayShow();
		}
		else
		{
			FestivalTips.SetUiActive(visibility: false);
		}
	}

	private void ApplyShopButton(bool visible)
	{
		ShopButtonDesiredVisible = visible;
		if (ShopButtonDesiredVisible && HudVisible)
		{
			ShopButton?.PlayShow();
		}
		else
		{
			ShopButton?.SetUiActive(visibility: false);
		}
	}

	private void OnShopButtonClick()
	{
		if (SolarSchoolGamePlayModel.Instance.TryOpenAvailableShop())
		{
			ApplyShopButton(visible: false);
		}
	}

	private void ApplyLocationName(SolarSchoolLocationNameParams? uiParams)
	{
		if (LocationName != null)
		{
			LocationNameDesiredVisible = uiParams != null;
			LocationName.SetUiActive(LocationNameDesiredVisible && HudVisible);
			if (uiParams != null)
			{
				LocationName.SetLocationName(uiParams.TextId);
			}
		}
	}

	private void ApplyHudVisible()
	{
		Caption?.SetUiActive(CaptionDesiredVisible && HudVisible);
		if (FestivalTipsDesiredVisible && HudVisible)
		{
			FestivalTips?.PlayShow();
		}
		else
		{
			FestivalTips?.SetUiActive(visibility: false);
		}
		if (ShopButtonDesiredVisible && HudVisible)
		{
			ShopButton?.PlayShow();
		}
		else
		{
			ShopButton?.SetUiActive(visibility: false);
		}
		LocationName?.SetUiActive(LocationNameDesiredVisible && HudVisible);
		ApplyDateVisible();
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(InvitationTagDesiredVisible && HudVisible);
		}
	}

	private void ApplyInvitationTag(bool visible)
	{
		InvitationTagDesiredVisible = visible;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(InvitationTagDesiredVisible && HudVisible);
		}
	}

	private void ApplyDateVisible()
	{
		bool flag = DateVisible && VisualNovelDateVisible && HudVisible && !SolarSchoolGamePlayModel.Instance.IsDateHiddenByEnding;
		Date?.SetUiActive(flag);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}
}
